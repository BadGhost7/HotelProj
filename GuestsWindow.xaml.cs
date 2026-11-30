using System.Linq;
using System.Windows;
using HotelProj.Persistence;

namespace HotelProj
{
    public partial class GuestsWindow : Window
    {
        public GuestsWindow()
        {
            InitializeComponent();
            LoadGuests();
        }

        private void LoadGuests()
        {
            using (var db = new HotelDbContext())
            {
                GridGuests.ItemsSource = db.Guests.ToList();
            }
        }

        private void BtnAddGuest_Click(object sender, RoutedEventArgs e)
        {
            var addWindow = new AddGuestWindow();
            addWindow.Owner = this;

            if (addWindow.ShowDialog() == true)
            {
                LoadGuests();
            }
        }
    }
}