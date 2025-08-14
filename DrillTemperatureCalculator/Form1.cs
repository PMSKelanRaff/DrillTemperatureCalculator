using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DrillTemperatureCalculator
{
    public partial class DrillTemperatureCalculator : Form
    {
        private DataTable dataTable;
        private string mdbFilePath = string.Empty;

        public DrillTemperatureCalculator()
        {
            InitializeComponent();
            SetupDataGrid();
            tempTxtBox.TextChanged += TempTxtBox_TextChanged;
        }

        private void SetupDataGrid()
        {
            // Create a table with columns
            dataTable = new DataTable();
            dataTable.Columns.Add("Station ID", typeof(double));
            dataTable.Columns.Add("T100 (°C)", typeof(double));
            dataTable.Columns.Add("Time (HH:mm)", typeof(string));
            dataTable.Columns.Add("Surface Temp (°C)", typeof(double));
            dataTable.Columns.Add("Air Temp (°C)", typeof(double));

            // Bind to DataGridView
            dataGridView1.DataSource = dataTable;
            dataGridView1.Columns["T100 (°C)"].DefaultCellStyle.BackColor = Color.LightSalmon;
        }

        public static double CalculateT100(double T_IRT, double T_air_pd, double timeHours)
        {
            // Convert time to radians for sine calculation
            double part1 = 1.195 + (0.611 * T_IRT) + (0.418 * T_air_pd);
            double part2 = 0.361 * Math.Sin(2 * Math.PI * (timeHours - 18) / 24);
            double part3 = 0.121 * T_IRT * Math.Sin(2 * Math.PI * (timeHours - 14) / 24);

            return part1 + part2 + part3;
        }

        private void SelectProjectBtn_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Access Database (*.mdb)|*.mdb";
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    mdbFilePath = openFileDialog.FileName;
                    LoadDataFromMDB(mdbFilePath);
                }
            }
            // Example data input (replace with your own form inputs)
            //double T_IRT = 30.5;      // Example surface temperature
            //double T_air_pd = 18.2;   // Example average air temp prev day
            //double timeHours = 14.5;  // Example decimal hour

            //AddRow(T_IRT, T_air_pd, timeHours);
        }

        private void LoadDataFromMDB(string dbPath)
        {
            string connStr = $@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={dbPath};Persist Security Info=False;";

            if (!double.TryParse(tempTxtBox.Text, out double prevDayAirTemp))
            {
                MessageBox.Show("Please enter a valid temperature in tempTxtBox.");
                return;
            }

            using (OleDbConnection conn = new OleDbConnection(connStr))
            {
                try
                {
                    conn.Open();

                    string query = "SELECT StationID, SurfaceTemperature, Time FROM Stations"; // no longer need SurfaceTemperature

                    using (OleDbCommand cmd = new OleDbCommand(query, conn))
                    using (OleDbDataReader reader = cmd.ExecuteReader())
                    {
                        dataTable.Clear();

                        while (reader.Read())
                        {
                            double Station_ID = Convert.ToDouble(reader["StationID"]);
                            double T_irt = Convert.ToDouble(reader["SurfaceTemperature"]);

                            // Extract only HH:mm
                            DateTime dt = Convert.ToDateTime(reader["Time"]);
                            string timeStr = dt.ToString("HH:mm");

                            // Calculate T100 using the temp from tempTxtBox
                            double T100 = CalculateT100(T_irt, prevDayAirTemp, dt.Hour + dt.Minute / 60.0);

                            dataTable.Rows.Add(
                                Station_ID,
                                Math.Round(T100, 2),
                                timeStr,
                                Math.Round(T_irt, 2), // display the input temp
                                Math.Round(prevDayAirTemp, 2)
                            );
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error loading MDB data: {ex.Message}");
                }
            }
        }

        private void TempTxtBox_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(mdbFilePath))
            {
                LoadDataFromMDB(mdbFilePath);
            }
        }
    }
}
