using System.Collections.ObjectModel;
using System.Linq;
using HotelProj.Entities;
using HotelProj.Persistence;
using Microsoft.EntityFrameworkCore;
namespace HotelProj.ViewModels
{
public class MainViewModel
    {
        public ObservaationCollection<Booking> ActiveBookings { get; set; }

        public string TotalRooms { get; set; }
        public string TotalGuests { get; set; }
        public tring ActiveBookingsCount { get; set; }
        public string TodayRevenue { get; set; }

        public MainViewModel(){
            ActiveBookings = new ObservaationCollection<Booking>();
            LoadData();
        }
        private void LoadData(){
            using (var db = new HotelDbContext()){
                db.Database.EnsureCreated();
                TotalRooms = db.Rooms.Count().ToString();
                TotalGuests = db.Guests.Count().ToString();
                var activeStatuses = new[] { Enums.BookingStatus.Booked, Enunms.BookingStatus.CheckedIn };
                var activeList = db.Bookings.Where(b => activeStatuses.Contains(b.Status)).ToList();
                ActiveBookingsCount = activeList.Count.ToString();


                var today = System.DateTime.Today;
                var todayPayments = db.Payments.Where(p => p.PaidAt.Date == today).ToList();
                TodayRevenue = todayPayments.Sum(p => p.Amount).ToString("C");


                var bookingsFromDb = db.Bookings.Include(b => b.Guest).Include(b => b.Room).ToList();
                foreach (var b in bookingsFromDb){
                    ActiveBookings.Add(b);
                }
            }
        }

    }

}