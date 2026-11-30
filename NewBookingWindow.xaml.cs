using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using HotelProj.Entities;
using HotelProj.Enums;
using HotelProj.Persistence;

namespace HotelProj
{
    public partial class NewBookingWindow : Window
    {
      
        public class RoomItem
        {
            public int Id { get; set; }
            public string DisplayText { get; set; }
            public decimal Price { get; set; }
        }

        public NewBookingWindow()
        {
            InitializeComponent();
            LoadData();

          
            DpCheckIn.SelectedDate = DateTime.Today;
            DpCheckOut.SelectedDate = DateTime.Today.AddDays(1);
        }

        private void LoadData()
        {
            using (var db = new HotelDbContext())
            {
           
                CmbGuest.ItemsSource = db.Guests.ToList();

            
                var freeRooms = db.Rooms
                    .Where(r => r.Status == RoomStatus.Free)
                    .Select(r => new RoomItem
                    {
                        Id = r.Id,
                        DisplayText = $"№{r.Number} (цена: {r.PricePerNight:C})",
                        Price = r.PricePerNight
                    }).ToList();

                CmbRoom.ItemsSource = freeRooms;
            }
        }

        private void CmbRoom_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            CalculateTotal();
        }

        private void Date_Changed(object sender, SelectionChangedEventArgs e)
        {
            CalculateTotal();
        }

        private void CalculateTotal()
        {
            if (CmbRoom.SelectedItem is RoomItem room && DpCheckIn.SelectedDate.HasValue && DpCheckOut.SelectedDate.HasValue)
            {
                DateTime checkIn = DpCheckIn.SelectedDate.Value;
                DateTime checkOut = DpCheckOut.SelectedDate.Value;

                if (checkOut > checkIn)
                {
                    int days = (checkOut - checkIn).Days;
                    decimal total = days * room.Price;
                    TxtTotalPrice.Text = $"{total:C}";
                }
                else
                {
                    TxtTotalPrice.Text = "0 ₽";
                }
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (CmbGuest.SelectedItem == null || CmbRoom.SelectedItem == null || !DpCheckIn.SelectedDate.HasValue || !DpCheckOut.SelectedDate.HasValue)
            {
                MessageBox.Show("Заполните все поля!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var selectedGuest = CmbGuest.SelectedItem as Guest;
            var selectedRoom = CmbRoom.SelectedItem as RoomItem;
            DateTime checkIn = DpCheckIn.SelectedDate.Value;
            DateTime checkOut = DpCheckOut.SelectedDate.Value;

            if (checkOut <= checkIn)
            {
                MessageBox.Show("Дата выезда должна быть позже даты заезда!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            
            using (var db = new HotelDbContext())
            {
                var overlapping = db.Bookings.Any(b => b.RoomId == selectedRoom.Id
                    && b.Status != BookingStatus.Cancelled
                    && b.CheckIn < checkOut && b.CheckOut > checkIn);

                if (overlapping)
                {
                    MessageBox.Show("Номер уже забронирован на эти даты!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                int days = (checkOut - checkIn).Days;
                decimal total = days * selectedRoom.Price;

                var booking = new Booking
                {
                    GuestId = selectedGuest.Id,
                    RoomId = selectedRoom.Id,
                    CheckIn = checkIn,
                    CheckOut = checkOut,
                    TotalPrice = total,
                    Status = BookingStatus.Booked,
                    CreatedBy = AppSession.CurrentUser.Id 
                };

                db.Bookings.Add(booking);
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