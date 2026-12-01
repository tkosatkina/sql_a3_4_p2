using System;
using System.Collections.Generic;
using System.IO;
using System.Globalization;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace tkosatkina_assignment3_4_part2
{
    public partial class Form1 : Form
    {
        private const int AXIS_X_INTERVAL = 1;
        private const int AXIS_Y_INTERVAL = 200;
        private const int AXIS_Y_MAX = 1000;

        public Form1()
        {
            InitializeComponent();
        }

        // List to store sales transactions
        private List<Transaction> transactions = new List<Transaction>();

        // Datatable to store mothly revenue
        private DataTable MonthlyRevenue = new DataTable();

        // Method that allows user to select and load a CSV file
        private void LoadData()
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Filter = "CSV files (*.csv)|*.csv";
                dialog.Title = "Select transactions report file";

                if(dialog.ShowDialog() == DialogResult.OK)
                {
                    // Clear previously loaded transactions and read the CSV file
                    transactions.Clear();

                    string[] lines = File.ReadAllLines(dialog.FileName);

                    // Skip the header row
                    foreach(string line in lines.Skip(1))
                    {
                        // Skip empty lines
                        if(string.IsNullOrWhiteSpace(line))
                        { continue; }

                        // Split row into individual values
                        string[] value = line.Split(',');

                        // Create transaction object
                        Transaction transaction = new Transaction()
                        {
                            TransactionId = int.Parse(value[0]),
                            OrderDate = DateTime.Parse(value[1]),   
                            Region = value[2],
                            Category = value[3],
                            Product = value[4],
                            UnitsSold = int.Parse(value[5]),
                            Revenue = decimal.Parse(value[6])
                        };

                        // Add transaction to the list
                        transactions.Add(transaction);
                    }
                }
            }
        }

        // Method to calculate and show summary info 
        private void ShowSummary()
        {
            // Calculate summary info
            int totalTransactions = transactions.Count;
            decimal totalRevenue = transactions.Sum(t => t.Revenue);

            // Display summary info
            labelTotalTransactions.Text = "Total Transactions: " + totalTransactions.ToString();
            labelTotalRevenue.Text = "Total Revenue: " + totalRevenue.ToString();
        }

        // Method to group transactions by month and calculate revenue for each month
        private void GetMonthlyRevenue()
        {
            MonthlyRevenue.Clear();
            MonthlyRevenue.Columns.Clear();

            // Define columns
            MonthlyRevenue.Columns.Add("Month", typeof(string));
            MonthlyRevenue.Columns.Add("Revenue", typeof(decimal));

            // Group transactions by month and calculate revenue
            var monthlyData = transactions.GroupBy(t => new DateTime(t.OrderDate.Year, t.OrderDate.Month, 1)).OrderBy(g => g.Key);

            // Add monthly revenue to datatable
            foreach (var monthly in monthlyData)
            {
                MonthlyRevenue.Rows.Add(monthly.Key.ToString("MMM yyyy"), monthly.Sum(t => t.Revenue));
            }
            
        }

        private void buttonLoadData_Click(object sender, EventArgs e)
        {
            LoadData();
            ShowSummary();
            ShowChart();
        }

        private void ShowChart()
        {
            GetMonthlyRevenue();
            
            // lear previously loaded data
            chartTransactions.Series.Clear();
            chartTransactions.ChartAreas.Clear();
            chartTransactions.Titles.Clear();

            // Create chart area
            ChartArea area = new ChartArea("MainArea");
            chartTransactions.ChartAreas.Add(area);

            // Create series
            Series series = new Series("Monthly Revenue");
            series.ChartType = SeriesChartType.Column;

            // X-axis and Y-axis
            series.XValueMember = "Month";
            series.XValueType = ChartValueType.String;

            series.YValueMembers = "Revenue";
            series.IsValueShownAsLabel = true;
            series.LabelFormat = "F2";

            chartTransactions.Series.Add(series);

            // Connect chart to datatable
            chartTransactions.DataSource = MonthlyRevenue;

            // Draw chart
            chartTransactions.DataBind();

            // set labels for each month
            for(int i = 0; i < series.Points.Count; i++)
            {
                series.Points[i].XValue = i + 1;
                series.Points[i].AxisLabel = MonthlyRevenue.Rows[i]["Month"].ToString();
            }

            // Set chart ans axis titles
            chartTransactions.Titles.Add("Monthly Revenue");
            area.AxisX.Title = "Month";
            area.AxisY.Title = "Revenue ($)";
            area.AxisX.Interval = AXIS_X_INTERVAL;

            area.AxisY.Interval = AXIS_Y_INTERVAL;
            area.AxisY.Maximum = AXIS_Y_MAX;

            // configure grid lines
            area.AxisY.MajorGrid.LineColor = Color.Silver;
            area.AxisX.MajorGrid.Enabled = false;
        }

        private void buttonExit_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
            "Are you sure you want to exit?",
            "Exit Application",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}
