using System.Windows;
using HotelProj.Persistence;
using HotelProj.Enums;

namespace HotelProj
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            using (var db = new HotelDbContext())
            {
                db.Database.EnsureCreated();
            }
            

           
            if (AppSession.CurrentUser == null || AppSession.CurrentUser.Role != UserRole.Admin)
            {
                BtnManageUsers.Visibility = Visibility.Collapsed;
            }
            else
            {
               
                BtnManageUsers.Visibility = Visibility.Visible;
            }
        }

        private void BtnManageUsers_Click(object sender, RoutedEventArgs e)
        {
            var userWindow = new ManageUsersWindow();
            userWindow.Owner = this;
            userWindow.ShowDialog();
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            var loginWindow = new LoginWindow();
            Application.Current.MainWindow = loginWindow;
            loginWindow.Show();
            this.Close();
        }
    }
}