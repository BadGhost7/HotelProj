using System.Windows;
using HotelProj.Persistence;
using HotelProj.Entities;
using HotelProj.Enums;
using System.Linq;

namespace HotelProj
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            using (var db = new HotelDbContext())
            {
                db.Database.EnsureCreated();
                if (!db.Users.Any())
                {
                   
                    db.Users.Add(new User
                    {
                        Login = "admin",
                        Password = "123",
                        FullName = "Главный Администратор",
                        Role = UserRole.Admin 
                    });
                    db.SaveChanges();
                }
            }

            var loginWindow = new LoginWindow();
            Application.Current.MainWindow = loginWindow;
            loginWindow.Show();
        }
    }
}