using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using ViewModle; 
using Model;    



namespace Shopz0._1
{
    /// <summary>
    /// Interaction logic for CityPage.xaml
    /// </summary>
    public partial class CityPage : Page
    {

        CityDB cityDB = new CityDB();
        CityList lstCities;

        public CityPage()
        {
            InitializeComponent();
            LoadCities();

            lstCities = cityDB.SelectAll();
            lstView.ItemsSource = lstCities;

        }

        private void LoadCities()
        {
            CityDB cityDB = new CityDB();
            var cities = cityDB.SelectAll(); // מחזיר את כל הערים
            CityDataGrid.ItemsSource = cities; // מחברים ל-DataGrid
        }

        private void delete_city(object sender, RoutedEventArgs e)
        {
           
            // בודקים אם נבחרה עיר ב-DataGrid
            if (CityDataGrid.SelectedItem is City selectedCity)
            {
                // מחיקים מה-Database
                CityDB cityDb = new CityDB();
                cityDb.command.CommandText = "DELETE FROM City WHERE Id=@id";
                cityDb.command.Parameters.Clear();
                cityDb.command.Parameters.AddWithValue("@id", selectedCity.Id);
                cityDb.ExecuteCommand();

                CityDataGrid.ItemsSource = cityDb.SelectAll();


                MessageBox.Show("City deleted successfully!");
            }
            else
            {
                MessageBox.Show("Please select a city to delete.");
            }
        }

        private void add_city(object sender, RoutedEventArgs e)
        {
            string cityName = CityNameTextBox.Text.Trim();

            if (string.IsNullOrEmpty(cityName))
            {
                MessageBox.Show("חסר שם עיר להוספה");
                return;
            }

            try
            {
                // 2️⃣ חיבור ל-CityDB
                CityDB cityDb = new CityDB();

                // 3️⃣ הכנסה ל-Database (Id אוטומטי עם Identity)
                cityDb.command.CommandText = "INSERT INTO [dbo].[City] (CityName) VALUES (@name)";
                cityDb.command.Parameters.Clear();
                cityDb.command.Parameters.AddWithValue("@name", cityName);
                cityDb.ExecuteCommand();

                // 4️⃣ רענון ה-DataGrid כדי להראות את העיר החדשה
                CityDataGrid.ItemsSource = cityDb.SelectAll();

                // 5️⃣ רוקן את TextBox
                CityNameTextBox.Text = "";

                MessageBox.Show("העיר נוספה בהצלחה!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("שגיאה בהוספת העיר: " + ex.Message);
            }
        

        }

        private void CityDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }
    }
}


