namespace App.WindowsApp;

partial class MainForm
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
        pnlSide = new Panel();
        lblAppTitle = new Label();
        btnDashboard = new Button();
        btnCustomers = new Button();
        btnVehicles = new Button();
        btnJobCards = new Button();
        btnParts = new Button();
        btnTechnicians = new Button();
        pnlContent = new Panel();
        statusStrip1 = new StatusStrip();
        lblStatusUser = new ToolStripStatusLabel();
        lblStatusRecordCount = new ToolStripStatusLabel();
        lblStatusLastAction = new ToolStripStatusLabel();

        pnlSide.SuspendLayout();
        statusStrip1.SuspendLayout();
        SuspendLayout();

        // pnlSide
        pnlSide.BackColor = Color.FromArgb(33, 37, 41);
        pnlSide.Controls.Add(btnTechnicians);
        pnlSide.Controls.Add(btnParts);
        pnlSide.Controls.Add(btnJobCards);
        pnlSide.Controls.Add(btnVehicles);
        pnlSide.Controls.Add(btnCustomers);
        pnlSide.Controls.Add(btnDashboard);
        pnlSide.Controls.Add(lblAppTitle);
        pnlSide.Dock = DockStyle.Left;
        pnlSide.Name = "pnlSide";
        pnlSide.Size = new Size(220, 661);

        // lblAppTitle
        lblAppTitle.AutoSize = true;
        lblAppTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        lblAppTitle.ForeColor = Color.White;
        lblAppTitle.Location = new Point(20, 25);
        lblAppTitle.Text = "Workshop System";

        // btnDashboard
        btnDashboard.FlatStyle = FlatStyle.Flat;
        btnDashboard.FlatAppearance.BorderSize = 0;
        btnDashboard.ForeColor = Color.White;
        btnDashboard.BackColor = Color.FromArgb(52, 58, 64);
        btnDashboard.Font = new Font("Segoe UI", 10F);
        btnDashboard.Location = new Point(0, 80);
        btnDashboard.Name = "btnDashboard";
        btnDashboard.Size = new Size(220, 45);
        btnDashboard.Text = "  📊  Dashboard";
        btnDashboard.TextAlign = ContentAlignment.MiddleLeft;
        btnDashboard.Click += NavButton_Click;

        // btnCustomers
        btnCustomers.FlatStyle = FlatStyle.Flat;
        btnCustomers.FlatAppearance.BorderSize = 0;
        btnCustomers.ForeColor = Color.White;
        btnCustomers.BackColor = Color.FromArgb(33, 37, 41);
        btnCustomers.Font = new Font("Segoe UI", 10F);
        btnCustomers.Location = new Point(0, 125);
        btnCustomers.Name = "btnCustomers";
        btnCustomers.Size = new Size(220, 45);
        btnCustomers.Text = "  👤  Customers";
        btnCustomers.TextAlign = ContentAlignment.MiddleLeft;
        btnCustomers.Click += NavButton_Click;

        // btnVehicles
        btnVehicles.FlatStyle = FlatStyle.Flat;
        btnVehicles.FlatAppearance.BorderSize = 0;
        btnVehicles.ForeColor = Color.White;
        btnVehicles.BackColor = Color.FromArgb(33, 37, 41);
        btnVehicles.Font = new Font("Segoe UI", 10F);
        btnVehicles.Location = new Point(0, 170);
        btnVehicles.Name = "btnVehicles";
        btnVehicles.Size = new Size(220, 45);
        btnVehicles.Text = "  🚗  Vehicles";
        btnVehicles.TextAlign = ContentAlignment.MiddleLeft;
        btnVehicles.Click += NavButton_Click;

        // btnJobCards
        btnJobCards.FlatStyle = FlatStyle.Flat;
        btnJobCards.FlatAppearance.BorderSize = 0;
        btnJobCards.ForeColor = Color.White;
        btnJobCards.BackColor = Color.FromArgb(33, 37, 41);
        btnJobCards.Font = new Font("Segoe UI", 10F);
        btnJobCards.Location = new Point(0, 215);
        btnJobCards.Name = "btnJobCards";
        btnJobCards.Size = new Size(220, 45);
        btnJobCards.Text = "  🔧  Job Cards";
        btnJobCards.TextAlign = ContentAlignment.MiddleLeft;
        btnJobCards.Click += NavButton_Click;

        // btnParts
        btnParts.FlatStyle = FlatStyle.Flat;
        btnParts.FlatAppearance.BorderSize = 0;
        btnParts.ForeColor = Color.White;
        btnParts.BackColor = Color.FromArgb(33, 37, 41);
        btnParts.Font = new Font("Segoe UI", 10F);
        btnParts.Location = new Point(0, 260);
        btnParts.Name = "btnParts";
        btnParts.Size = new Size(220, 45);
        btnParts.Text = "  🔩  Spare Parts";
        btnParts.TextAlign = ContentAlignment.MiddleLeft;
        btnParts.Click += NavButton_Click;

        // btnTechnicians
        btnTechnicians.FlatStyle = FlatStyle.Flat;
        btnTechnicians.FlatAppearance.BorderSize = 0;
        btnTechnicians.ForeColor = Color.White;
        btnTechnicians.BackColor = Color.FromArgb(33, 37, 41);
        btnTechnicians.Font = new Font("Segoe UI", 10F);
        btnTechnicians.Location = new Point(0, 305);
        btnTechnicians.Name = "btnTechnicians";
        btnTechnicians.Size = new Size(220, 45);
        btnTechnicians.Text = "  🧑‍🔧  Technicians";
        btnTechnicians.TextAlign = ContentAlignment.MiddleLeft;
        btnTechnicians.Click += NavButton_Click;

        // pnlContent
        pnlContent.BackColor = Color.White;
        pnlContent.Dock = DockStyle.Fill;
        pnlContent.Location = new Point(220, 0);
        pnlContent.Name = "pnlContent";
        pnlContent.Padding = new Padding(15);
        pnlContent.Size = new Size(980, 631);

        // statusStrip1
        statusStrip1.Items.AddRange(new ToolStripItem[] { lblStatusUser, lblStatusRecordCount, lblStatusLastAction });
        statusStrip1.Location = new Point(0, 639);
        statusStrip1.Name = "statusStrip1";
        statusStrip1.Size = new Size(1200, 22);

        // lblStatusUser
        lblStatusUser.Text = "User: Admin";
        lblStatusUser.BorderSides = ToolStripStatusLabelBorderSides.Right;
        lblStatusUser.Padding = new Padding(0, 0, 10, 0);

        // lblStatusRecordCount
        lblStatusRecordCount.Text = "Records: 0";
        lblStatusRecordCount.BorderSides = ToolStripStatusLabelBorderSides.Right;
        lblStatusRecordCount.Padding = new Padding(10, 0, 10, 0);
        lblStatusRecordCount.Margin = new Padding(10, 3, 0, 2);

        // lblStatusLastAction
        lblStatusLastAction.Text = "Ready";
        lblStatusLastAction.Spring = true;
        lblStatusLastAction.TextAlign = ContentAlignment.MiddleLeft;
        lblStatusLastAction.Padding = new Padding(10, 0, 0, 0);

        // MainForm
        ClientSize = new Size(1200, 661);
        Controls.Add(pnlContent);
        Controls.Add(pnlSide);
        Controls.Add(statusStrip1);
        MinimumSize = new Size(1000, 600);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Vehicle Repair Workshop System";

        pnlSide.ResumeLayout(false);
        pnlSide.PerformLayout();
        statusStrip1.ResumeLayout(false);
        statusStrip1.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    private Panel pnlSide;
    private Label lblAppTitle;
    private Button btnDashboard;
    private Button btnCustomers;
    private Button btnVehicles;
    private Button btnJobCards;
    private Button btnParts;
    private Button btnTechnicians;
    private Panel pnlContent;
    private StatusStrip statusStrip1;
    private ToolStripStatusLabel lblStatusUser;
    private ToolStripStatusLabel lblStatusRecordCount;
    private ToolStripStatusLabel lblStatusLastAction;
}
