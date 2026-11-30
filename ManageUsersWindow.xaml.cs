using System.Linq;
using System.Windows;
using System.Windows.Controls;
using HotelProj.Entities;
using HotelProj.Enums;
using HotelProj.Persistence;

namespace HotelProj
{
    public partial class ManageUsersWindow : Window
    {
        public ManageUsersWindow()
        {
            InitializeComponent();
            LoadUsers();
        }

        private void LoadUsers()
        {
            using (var db = new HotelDbContext())
            {
          
                GridUsers.ItemsSource = db.Users.ToList();
            }
        }

        private void BtnAddUser_Click(object sender, RoutedEventArgs e)
        {
        
            if (string.IsNullOrWhiteSpace(TxtNewLogin.Text) ||
                string.IsNullOrWhiteSpace(TxtNewPassword.Text) ||
                string.IsNullOrWhiteSpace(TxtNewFullName.Text))
            {
                MessageBox.Show("Заполните все поля (Логин, Пароль, ФИО)!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            using (var db = new HotelDbContext())
            {
                
                if (db.Users.Any(u => u.Login == TxtNewLogin.Text.Trim()))
                {
                    MessageBox.Show("Пользователь с таким логином уже существует!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                string roleStr = (CmbRole.SelectedItem as ComboBoxItem)?.Content.ToString();
                UserRole role = roleStr == "Admin" ? UserRole.Admin : UserRole.Receptionist;

                var newUser = new User
                {
                    Login = TxtNewLogin.Text.Trim(),
                    Password = TxtNewPassword.Text.Trim(), 
                    FullName = TxtNewFullName.Text.Trim(),
                    Role = role
                };

                db.Users.Add(newUser);
                db.SaveChanges(); 
            }

            
            TxtNewLogin.Clear();
            TxtNewPassword.Clear();
            TxtNewFullName.Clear();
            LoadUsers();
            MessageBox.Show("Сотрудник успешно добавлен!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnDeleteUser_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is int userId)
            {
               
                if (AppSession.CurrentUser != null && userId == AppSession.CurrentUser.Id)
                {
                    MessageBox.Show("Вы не можете удалить свою учетную запись!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var result = MessageBox.Show("Вы уверены, что хотите удалить этого сотрудника?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (result == MessageBoxResult.Yes)
                {
                    using (var db = new HotelDbContext())
                    {
                        var user = db.Users.Find(userId);
                        if (user != null)
                        {
                            db.Users.Remove(user);
                            db.SaveChanges();
                        }
                    }
                    LoadUsers();
                }
            }
        }
    }
}