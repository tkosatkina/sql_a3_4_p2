namespace tkosatkina_assignment3_4_part2
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.buttonLoadData = new System.Windows.Forms.Button();
            this.chartTransactions = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.labelTotalTransactions = new System.Windows.Forms.Label();
            this.labelTotalRevenue = new System.Windows.Forms.Label();
            this.buttonExit = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.chartTransactions)).BeginInit();
            this.SuspendLayout();
            // 
            // buttonLoadData
            // 
            this.buttonLoadData.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.buttonLoadData.Location = new System.Drawing.Point(30, 24);
            this.buttonLoadData.Name = "buttonLoadData";
            this.buttonLoadData.Size = new System.Drawing.Size(120, 30);
            this.buttonLoadData.TabIndex = 0;
            this.buttonLoadData.Text = "Load Data";
            this.buttonLoadData.UseVisualStyleBackColor = false;
            this.buttonLoadData.Click += new System.EventHandler(this.buttonLoadData_Click);
            // 
            // chartTransactions
            // 
            this.chartTransactions.BackColor = System.Drawing.Color.WhiteSmoke;
            this.chartTransactions.BorderlineDashStyle = System.Windows.Forms.DataVisualization.Charting.ChartDashStyle.DashDot;
            chartArea1.AxisY.MajorGrid.LineColor = System.Drawing.Color.Silver;
            chartArea1.AxisY.MajorGrid.LineDashStyle = System.Windows.Forms.DataVisualization.Charting.ChartDashStyle.Dot;
            chartArea1.Name = "ChartArea1";
            this.chartTransactions.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            this.chartTransactions.Legends.Add(legend1);
            this.chartTransactions.Location = new System.Drawing.Point(30, 110);
            this.chartTransactions.Name = "chartTransactions";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            this.chartTransactions.Series.Add(series1);
            this.chartTransactions.Size = new System.Drawing.Size(739, 415);
            this.chartTransactions.TabIndex = 1;
            this.chartTransactions.Text = "Monthly Revenue";
            // 
            // labelTotalTransactions
            // 
            this.labelTotalTransactions.AutoSize = true;
            this.labelTotalTransactions.Location = new System.Drawing.Point(27, 70);
            this.labelTotalTransactions.Name = "labelTotalTransactions";
            this.labelTotalTransactions.Size = new System.Drawing.Size(122, 16);
            this.labelTotalTransactions.TabIndex = 2;
            this.labelTotalTransactions.Text = "Total Transactions:";
            // 
            // labelTotalRevenue
            // 
            this.labelTotalRevenue.AutoSize = true;
            this.labelTotalRevenue.Location = new System.Drawing.Point(251, 70);
            this.labelTotalRevenue.Name = "labelTotalRevenue";
            this.labelTotalRevenue.Size = new System.Drawing.Size(99, 16);
            this.labelTotalRevenue.TabIndex = 3;
            this.labelTotalRevenue.Text = "Total Revenue:";
            // 
            // buttonExit
            // 
            this.buttonExit.Location = new System.Drawing.Point(694, 28);
            this.buttonExit.Name = "buttonExit";
            this.buttonExit.Size = new System.Drawing.Size(80, 30);
            this.buttonExit.TabIndex = 4;
            this.buttonExit.Text = "Exit";
            this.buttonExit.UseVisualStyleBackColor = true;
            this.buttonExit.Click += new System.EventHandler(this.buttonExit_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 553);
            this.Controls.Add(this.buttonExit);
            this.Controls.Add(this.labelTotalRevenue);
            this.Controls.Add(this.labelTotalTransactions);
            this.Controls.Add(this.chartTransactions);
            this.Controls.Add(this.buttonLoadData);
            this.Name = "Form1";
            this.Text = "Sales Data Visualization";
            ((System.ComponentModel.ISupportInitialize)(this.chartTransactions)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button buttonLoadData;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartTransactions;
        private System.Windows.Forms.Label labelTotalTransactions;
        private System.Windows.Forms.Label labelTotalRevenue;
        private System.Windows.Forms.Button buttonExit;
    }
}

