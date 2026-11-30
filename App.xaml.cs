using System;
using System.Linq;
using System.Windows;
using HotelProj.Persistence;
using HotelProj.Entities;
using HotelProj.Enums;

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

               
                var admin = db.Users.FirstOrDefault(u => u.Login == "admin");
                if (admin != null)
                {
                    if (admin.Role != UserRole.Admin)
                    {
                        admin.Role = UserRole.Admin;
                        db.SaveChanges(); 
                    }
                }
               

               
                if (!db.Users.Any())
                {
                    db.Users.Add(new User { Login = "admin", Password = "123", FullName = "Администратор", Role = UserRole.Admin });
                    db.SaveChanges();
                }

                if (!db.Rooms.Any())
                {
                    var standard = new Category { Name = "Стандарт", BasePrice = 2500 };
                    var lux = new Category { Name = "Люкс", BasePrice = 5000 };
                    db.Categories.AddRange(standard, lux);
                    db.SaveChanges();

                    
                    for (int floor = 1; floor <= 5; floor++)
                    {
                        for (int roomNum = 1; roomNum <= 5; roomNum++)
                        {
                            string number = $"{floor}0{roomNum}"; 
                                                                 
                            bool isLux = (roomNum == 1);

                            db.Rooms.Add(new Room
                            {
                                Number = number,
                                Floor = floor,
                                Capacity = isLux ? 3 : 2,
                                PricePerNight = isLux ? 5000 : 2500,
                                CategoryId = isLux ? lux.Id : standard.Id,
                                Status = RoomStatus.Free
                            });
                        }
                    }
                    db.SaveChanges();
                }

                if (!db.Guests.Any())
                {
                    db.Guests.Add(new Guest { FullName = "Иванов Иван", Passport = "1111 222222", Phone = "+79990001122", Email = "ivan@mail.ru" });
                    db.SaveChanges();
                }

                if (!db.Bookings.Any())
                {
                    var guest = db.Guests.First();
                    var room = db.Rooms.First();
                    var user = db.Users.First();

                    db.Bookings.Add(new Booking
                    {
                        GuestId = guest.Id,
                        RoomId = room.Id,
                        CheckIn = DateTime.Today,
                        CheckOut = DateTime.Today.AddDays(3),
                        Status = BookingStatus.CheckedIn,
                        TotalPrice = 7500,
                        CreatedBy = user.Id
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