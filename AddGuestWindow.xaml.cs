using System.Linq;
using System.Windows;
using HotelProj.Entities;
using HotelProj.Persistence;

namespace HotelProj
{
    public partial class AddGuestWindow : Window
    {
        public AddGuestWindow()
        {
            InitializeComponent();
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtFullName.Text) ||
                string.IsNullOrWhiteSpace(TxtPassport.Text) ||
                string.IsNullOrWhiteSpace(TxtPhone.Text))
            {
                MessageBox.Show("Заполните все поля!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            using (var db = new HotelDbContext())
            {
                if (db.Guests.Any(g => g.Passport == TxtPassport.Text.Trim()))
                {
                    MessageBox.Show("Гость с таким паспортом уже существует!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var newGuest = new Guest
                {
                    FullName = TxtFullName.Text.Trim(),
                    Passport = TxtPassport.Text.Trim(),
                    Phone = TxtPhone.Text.Trim(),
                    Email = "нет" 
                };

                db.Guests.Add(newGuest);
                db.SaveChanges();
            }

            this.DialogResult = true;
            this.Close();
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }
    }
}