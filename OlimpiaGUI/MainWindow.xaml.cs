using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Microsoft.Data.Sqlite;
using Microsoft.Win32;

namespace OlimpiaGUI
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private string connenctionString = "Filename=olimpia.db";
        private SqliteConnection connection;
        private List<Versenyzo> dataList = [];
        public MainWindow()
        {
            InitializeComponent();
            connection = new SqliteConnection(connenctionString);
            connection.Open();
        }

        private void createDbButton_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Title = "Open text file";
            dialog.Filter = "*.txt (Text files)|*.txt|*.* (All files)|*.*";
            dialog.RestoreDirectory = true;
            if (dialog.ShowDialog() == true)
            {
                string commandText = "CREATE TABLE versenyzok(id INTEGER PRIMARY KEY AUTOINCREMENT, ev INTEGER, nev VARCHAR(100), orszag VARCHAR(100), sportag VARCHAR(100), helyezes INTEGER)";
                SqliteCommand command = new SqliteCommand(commandText, connection);
                command.ExecuteNonQuery();
                foreach(var item in File.ReadAllLines(dialog.FileName, Encoding.UTF8).Skip(1))
                {
                    string[] parts = item.Split(';');
                    commandText = "INSERT INTO versenyzok(ev, nev, orszag, sportag, helyezes) VALUES(@ev, @nev, @orszag, @sportag, @helyezes)";
                    command = new SqliteCommand(commandText, connection);
                    command.Parameters.AddWithValue("@ev", parts[0]);
                    command.Parameters.AddWithValue("@nev", parts[1]);
                    command.Parameters.AddWithValue("@orszag", parts[2]);
                    command.Parameters.AddWithValue("@sportag", parts[3]);
                    command.Parameters.AddWithValue("@helyezes", parts[4]);
                    command.ExecuteNonQuery();
                }
            }
        }

        private void showDbButton_Click(object sender, RoutedEventArgs e)
        {
            string queryText = "SELECT * FROM versenyzok";
            SqliteCommand command = new SqliteCommand(queryText, connection);
            SqliteDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                int ev = reader.GetInt32(1);
                string nev = reader.GetString(2);
                string orszag = reader.GetString(3);
                string sportag = reader.GetString(4);
                int helyezes = reader.GetInt32(5);
                dataList.Add(new Versenyzo(ev, nev, orszag, sportag, helyezes));
            }
            resultTable.ItemsSource = dataList;
        }

        private void restoreBtn_Click(object sender, RoutedEventArgs e)
        {
            resultTable.ItemsSource = dataList;
        }

        private void showHun_Click(object sender, RoutedEventArgs e)
        {
            //összes versenyzők száma
            var versenyzok = dataList.Count;
            //összes magyar versenyzők száma
            var magyarVersenyzok = dataList.Where(v => v.Orszag == "HUN").Count();
            //magyar versenyzők aránya
            var arany = (double)magyarVersenyzok / versenyzok * 100;
            MessageBox.Show($"Összes versenyzők száma: {versenyzok}\n Összes magyar versenyzők száma: {magyarVersenyzok}\n Magyar versenyzők aránya: {arany.ToString("0.00")} %");
            resultTable.ItemsSource = dataList.Where(v => v.Orszag == "HUN").ToList();
        }
    }
}