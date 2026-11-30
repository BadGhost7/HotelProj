using System.Windows;
using HotelProj.Persistence;
using HotelProj.Enums;
using HotelProj.ViewModels;
using HotelProj.Entities;

namespace HotelProj
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            DataContext = new MainViewModel();

            using (var db = new HotelDbContext())
            {
                db.Database.EnsureCreated();
            }

            if (AppSession.CurrentUser == null || AppSession.CurrentUser.Role != UserRole.Admin)
            {
                BtnManageUsers.Visibility = Visibility.Collapsed;
            }
        }

        private void BtnNewBooking_Click(object sender, RoutedEventArgs e)
        {
            var bookingWindow = new NewBookingWindow();
            bookingWindow.Owner = this;

            if (bookingWindow.ShowDialog() == true)
            {
                DataContext = new MainViewModel();
            }
        }

        private void BtnCheckIn_Click(object sender, RoutedEventArgs e)
        {
            if (sender is FrameworkElement btn && btn.Tag is Booking booking)
            {
                using (var db = new HotelDbContext())
                {
                    var b = db.Bookings.Find(booking.Id);
                    var r = db.Rooms.Find(booking.RoomId);

                    if (b != null && r != null)
                    {
                        b.Status = BookingStatus.CheckedIn;
                        r.Status = RoomStatus.Occupied;
                        db.SaveChanges();
                    }
                }
                DataContext = new MainViewModel();
            }
        }

        private void BtnCheckOut_Click(object sender, RoutedEventArgs e)
        {
            if (sender is FrameworkElement btn && btn.Tag is Booking booking)
            {
                using (var db = new HotelDbContext())
                {
                    var b = db.Bookings.Find(booking.Id);
                    var r = db.Rooms.Find(booking.RoomId);

                    if (b != null && r != null)
                    {
                        b.Status = BookingStatus.CheckedOut;
                        r.Status = RoomStatus.Free;
                        db.SaveChanges();
                    }
                }
                DataContext = new MainViewModel();
            }
        }

        private void BtnRooms_Click(object sender, RoutedEventArgs e)
        {
            var roomsWindow = new RoomsWindow();
            roomsWindow.Owner = this;
            roomsWindow.ShowDialog();
        }

        private void BtnManageUsers_Click(object sender, RoutedEventArgs e)
        {
            var userWindow = new ManageUsersWindow();
            userWindow.Owner = this;
            userWindow.ShowDialog();
        }
        private void BtnGuests_Click(object sender, RoutedEventArgs e)
        {
            var guestsWindow = new GuestsWindow();
            guestsWindow.Owner = this;
            guestsWindow.ShowDialog();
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