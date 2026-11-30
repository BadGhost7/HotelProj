using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using HotelProj.Entities;
using HotelProj.Enums;
using HotelProj.Persistence;

namespace HotelProj
{
    
    public class RoomViewModel
    {
        public int Id { get; set; }
        public string Number { get; set; }
        public string StatusText { get; set; }
        public Brush Color { get; set; }
        public RoomStatus Status { get; set; }
        public decimal PricePerNight { get; set; }
    }

    public partial class RoomsWindow : Window
    {
        public RoomsWindow()
        {
            InitializeComponent();
            LoadRooms();
        }

        private void LoadRooms()
        {
            using (var db = new HotelDbContext())
            {
                
                var rooms = db.Rooms.ToList();
                var viewModels = new List<RoomViewModel>();

                foreach (var room in rooms)
                {
                    string statusText = "";
                    Brush color = Brushes.Gray;

                    switch (room.Status)
                    {
                        case RoomStatus.Free:
                            statusText = "Свободен";
                            color = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#27AE60")); 
                            break;
                        case RoomStatus.Occupied:
                            statusText = "Занят";
                            color = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#E74C3C")); 
                            break;
                        case RoomStatus.Repair:
                            statusText = "Ремонт";
                            color = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#F39C12")); 
                            break;
                    }

                    viewModels.Add(new RoomViewModel
                    {
                        Id = room.Id,
                        Number = room.Number,
                        Status = room.Status,
                        StatusText = statusText,
                        Color = color,
                        PricePerNight = room.PricePerNight
                    });
                }

                RoomsControl.ItemsSource = viewModels;
            }
        }

        private void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadRooms();
        }

        private void Room_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is int roomId)
            {
              
                var editWindow = new EditRoomWindow(roomId);
                editWindow.Owner = this;

               
                if (editWindow.ShowDialog() == true)
                {
                    LoadRooms();
                }
            }
        }
    }
}