using System.Linq;
using System.Windows;
using System.Windows.Controls;
using HotelProj.Enums;
using HotelProj.Persistence;

namespace HotelProj
{
    public partial class EditRoomWindow : Window
    {
        private int _roomId;

        public EditRoomWindow(int roomId)
        {
            InitializeComponent();
            _roomId = roomId;
            LoadRoomData();
        }

        private void LoadRoomData()
        {
            using (var db = new HotelDbContext())
            {
                var room = db.Rooms.Find(_roomId);
                if (room != null)
                {
                    TxtTitle.Text = $"Номер {room.Number}";
                    TxtPrice.Text = room.PricePerNight.ToString();

                  
                    switch (room.Status)
                    {
                        case RoomStatus.Free: CmbStatus.SelectedIndex = 0; break;
                        case RoomStatus.Occupied: CmbStatus.SelectedIndex = 1; break;
                        case RoomStatus.Repair: CmbStatus.SelectedIndex = 2; break;
                    }
                }
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            
            if (!decimal.TryParse(TxtPrice.Text, out decimal price) || price < 0)
            {
                MessageBox.Show("Введите корректную цену!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            using (var db = new HotelDbContext())
            {
                var room = db.Rooms.Find(_roomId);
                if (room != null)
                {
                 
                    int statusIndex = CmbStatus.SelectedIndex;
                    if (statusIndex == 0) room.Status = RoomStatus.Free;
                    else if (statusIndex == 1) room.Status = RoomStatus.Occupied;
                    else if (statusIndex == 2) room.Status = RoomStatus.Repair;

                    
                    room.PricePerNight = price;

                    db.SaveChanges(); 
                }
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