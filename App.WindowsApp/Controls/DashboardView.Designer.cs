using LiveChartsCore.SkiaSharpView.WinForms;

namespace App.WindowsApp.Controls;

partial class DashboardView
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblTitle = new Label();
        pnlCards = new Panel();
        cardCustomers = new Panel();
        lblCardCustomersValue = new Label();
        lblCardCustomersTitle = new Label();
        cardVehicles = new Panel();
        lblCardVehiclesValue = new Label();
        lblCardVehiclesTitle = new Label();
        cardActiveJobs = new Panel();
        lblCardActiveJobsValue = new Label();
        lblCardActiveJobsTitle = new Label();
        cardLowStock = new Panel();
        lblCardLowStockValue = new Label();
        lblCardLowStockTitle = new Label();
        pnlCharts = new Panel();
        lblStatusChartTitle = new Label();
        pieChart = new PieChart();
        lblRevenueChartTitle = new Label();
        barChart = new CartesianChart();
        lblLoading = new Label();

        pnlCards.SuspendLayout();
        cardCustomers.SuspendLayout();
        cardVehicles.SuspendLayout();
        cardActiveJobs.SuspendLayout();
        cardLowStock.SuspendLayout();
        pnlCharts.SuspendLayout();
        SuspendLayout();

        // lblTitle
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        lblTitle.Location = new Point(0, 0);
        lblTitle.Text = "Dashboard";

        // lblLoading
        lblLoading.AutoSize = true;
        lblLoading.ForeColor = Color.Gray;
        lblLoading.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
        lblLoading.Location = new Point(160, 6);
        lblLoading.Text = "Loading...";
        lblLoading.Visible = false;

        // pnlCards
        pnlCards.Controls.Add(cardCustomers);
        pnlCards.Controls.Add(cardVehicles);
        pnlCards.Controls.Add(cardActiveJobs);
        pnlCards.Controls.Add(cardLowStock);
        pnlCards.Location = new Point(0, 45);
        pnlCards.Size = new Size(920, 110);

        // cardCustomers
        cardCustomers.BackColor = Color.FromArgb(13, 110, 253);
        cardCustomers.Controls.Add(lblCardCustomersValue);
        cardCustomers.Controls.Add(lblCardCustomersTitle);
        cardCustomers.Location = new Point(0, 0);
        cardCustomers.Size = new Size(215, 100);

        lblCardCustomersTitle.ForeColor = Color.White;
        lblCardCustomersTitle.Text = "Total Customers";
        lblCardCustomersTitle.Location = new Point(15, 15);
        lblCardCustomersTitle.AutoSize = true;

        lblCardCustomersValue.ForeColor = Color.White;
        lblCardCustomersValue.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
        lblCardCustomersValue.Text = "0";
        lblCardCustomersValue.Location = new Point(15, 40);
        lblCardCustomersValue.AutoSize = true;

        // cardVehicles
        cardVehicles.BackColor = Color.FromArgb(25, 135, 84);
        cardVehicles.Controls.Add(lblCardVehiclesValue);
        cardVehicles.Controls.Add(lblCardVehiclesTitle);
        cardVehicles.Location = new Point(235, 0);
        cardVehicles.Size = new Size(215, 100);

        lblCardVehiclesTitle.ForeColor = Color.White;
        lblCardVehiclesTitle.Text = "Total Vehicles";
        lblCardVehiclesTitle.Location = new Point(15, 15);
        lblCardVehiclesTitle.AutoSize = true;

        lblCardVehiclesValue.ForeColor = Color.White;
        lblCardVehiclesValue.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
        lblCardVehiclesValue.Text = "0";
        lblCardVehiclesValue.Location = new Point(15, 40);
        lblCardVehiclesValue.AutoSize = true;

        // cardActiveJobs
        cardActiveJobs.BackColor = Color.FromArgb(255, 140, 0);
        cardActiveJobs.Controls.Add(lblCardActiveJobsValue);
        cardActiveJobs.Controls.Add(lblCardActiveJobsTitle);
        cardActiveJobs.Location = new Point(470, 0);
        cardActiveJobs.Size = new Size(215, 100);

        lblCardActiveJobsTitle.ForeColor = Color.White;
        lblCardActiveJobsTitle.Text = "Active Job Cards";
        lblCardActiveJobsTitle.Location = new Point(15, 15);
        lblCardActiveJobsTitle.AutoSize = true;

        lblCardActiveJobsValue.ForeColor = Color.White;
        lblCardActiveJobsValue.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
        lblCardActiveJobsValue.Text = "0";
        lblCardActiveJobsValue.Location = new Point(15, 40);
        lblCardActiveJobsValue.AutoSize = true;

        // cardLowStock
        cardLowStock.BackColor = Color.FromArgb(220, 53, 69);
        cardLowStock.Controls.Add(lblCardLowStockValue);
        cardLowStock.Controls.Add(lblCardLowStockTitle);
        cardLowStock.Location = new Point(705, 0);
        cardLowStock.Size = new Size(215, 100);

        lblCardLowStockTitle.ForeColor = Color.White;
        lblCardLowStockTitle.Text = "Low Stock Parts";
        lblCardLowStockTitle.Location = new Point(15, 15);
        lblCardLowStockTitle.AutoSize = true;

        lblCardLowStockValue.ForeColor = Color.White;
        lblCardLowStockValue.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
        lblCardLowStockValue.Text = "0";
        lblCardLowStockValue.Location = new Point(15, 40);
        lblCardLowStockValue.AutoSize = true;

        // pnlCharts
        pnlCharts.Controls.Add(lblStatusChartTitle);
        pnlCharts.Controls.Add(pieChart);
        pnlCharts.Controls.Add(lblRevenueChartTitle);
        pnlCharts.Controls.Add(barChart);
        pnlCharts.Location = new Point(0, 170);
        pnlCharts.Size = new Size(920, 400);

        lblStatusChartTitle.AutoSize = true;
        lblStatusChartTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblStatusChartTitle.Location = new Point(0, 0);
        lblStatusChartTitle.Text = "Job Status Distribution";

        pieChart.Location = new Point(0, 30);
        pieChart.Size = new Size(440, 360);
        pieChart.Name = "pieChart";

        lblRevenueChartTitle.AutoSize = true;
        lblRevenueChartTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblRevenueChartTitle.Location = new Point(470, 0);
        lblRevenueChartTitle.Text = "Monthly Revenue (Completed Jobs)";

        barChart.Location = new Point(470, 30);
        barChart.Size = new Size(450, 360);
        barChart.Name = "barChart";

        // DashboardView
        AutoScroll = true;
        Controls.Add(pnlCharts);
        Controls.Add(pnlCards);
        Controls.Add(lblLoading);
        Controls.Add(lblTitle);
        Name = "DashboardView";
        Size = new Size(950, 600);

        pnlCards.ResumeLayout(false);
        cardCustomers.ResumeLayout(false);
        cardCustomers.PerformLayout();
        cardVehicles.ResumeLayout(false);
        cardVehicles.PerformLayout();
        cardActiveJobs.ResumeLayout(false);
        cardActiveJobs.PerformLayout();
        cardLowStock.ResumeLayout(false);
        cardLowStock.PerformLayout();
        pnlCharts.ResumeLayout(false);
        pnlCharts.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    private Label lblTitle;
    private Label lblLoading;
    private Panel pnlCards;
    private Panel cardCustomers;
    private Label lblCardCustomersValue;
    private Label lblCardCustomersTitle;
    private Panel cardVehicles;
    private Label lblCardVehiclesValue;
    private Label lblCardVehiclesTitle;
    private Panel cardActiveJobs;
    private Label lblCardActiveJobsValue;
    private Label lblCardActiveJobsTitle;
    private Panel cardLowStock;
    private Label lblCardLowStockValue;
    private Label lblCardLowStockTitle;
    private Panel pnlCharts;
    private Label lblStatusChartTitle;
    private PieChart pieChart;
    private Label lblRevenueChartTitle;
    private CartesianChart barChart;
}
