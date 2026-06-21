namespace App.WindowsApp.Controls;

partial class CustomersView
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
        components = new System.ComponentModel.Container();
        pnlToolbar = new Panel();
        btnRefresh = new Button();
        btnDelete = new Button();
        btnView = new Button();
        btnEdit = new Button();
        btnAdd = new Button();
        lblTitle = new Label();
        pnlSearch = new Panel();
        txtSearch = new TextBox();
        dgv = new DataGridView();
        bindingSource = new BindingSource(components);

        pnlToolbar.SuspendLayout();
        pnlSearch.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgv).BeginInit();
        ((System.ComponentModel.ISupportInitialize)bindingSource).BeginInit();
        SuspendLayout();

        // lblTitle
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        lblTitle.Location = new Point(0, 0);
        lblTitle.Text = "Customers";

        // pnlToolbar
        pnlToolbar.Controls.Add(btnAdd);
        pnlToolbar.Controls.Add(btnEdit);
        pnlToolbar.Controls.Add(btnView);
        pnlToolbar.Controls.Add(btnDelete);
        pnlToolbar.Controls.Add(btnRefresh);
        pnlToolbar.Dock = DockStyle.Top;
        pnlToolbar.Location = new Point(0, 40);
        pnlToolbar.Size = new Size(950, 45);

        // btnAdd
        btnAdd.BackColor = Color.FromArgb(39, 174, 96);
        btnAdd.FlatStyle = FlatStyle.Flat;
        btnAdd.ForeColor = Color.White;
        btnAdd.Location = new Point(0, 5);
        btnAdd.Size = new Size(90, 32);
        btnAdd.Text = "Add";
        btnAdd.UseVisualStyleBackColor = false;
        btnAdd.Click += btnAdd_Click;

        // btnEdit
        btnEdit.BackColor = Color.FromArgb(243, 156, 18);
        btnEdit.FlatStyle = FlatStyle.Flat;
        btnEdit.ForeColor = Color.White;
        btnEdit.Location = new Point(100, 5);
        btnEdit.Size = new Size(90, 32);
        btnEdit.Text = "Edit";
        btnEdit.UseVisualStyleBackColor = false;
        btnEdit.Click += btnEdit_Click;

        // btnView
        btnView.BackColor = Color.FromArgb(52, 152, 219);
        btnView.FlatStyle = FlatStyle.Flat;
        btnView.ForeColor = Color.White;
        btnView.Location = new Point(200, 5);
        btnView.Size = new Size(90, 32);
        btnView.Text = "View";
        btnView.UseVisualStyleBackColor = false;
        btnView.Click += btnView_Click;

        // btnDelete
        btnDelete.BackColor = Color.FromArgb(231, 76, 60);
        btnDelete.FlatStyle = FlatStyle.Flat;
        btnDelete.ForeColor = Color.White;
        btnDelete.Location = new Point(300, 5);
        btnDelete.Size = new Size(90, 32);
        btnDelete.Text = "Delete";
        btnDelete.UseVisualStyleBackColor = false;
        btnDelete.Click += btnDelete_Click;

        // btnRefresh
        btnRefresh.BackColor = Color.FromArgb(108, 117, 125);
        btnRefresh.FlatStyle = FlatStyle.Flat;
        btnRefresh.ForeColor = Color.White;
        btnRefresh.Location = new Point(400, 5);
        btnRefresh.Size = new Size(90, 32);
        btnRefresh.Text = "Refresh";
        btnRefresh.UseVisualStyleBackColor = false;
        btnRefresh.Click += btnRefresh_Click;

        // pnlSearch
        pnlSearch.Controls.Add(txtSearch);
        pnlSearch.Dock = DockStyle.Top;
        pnlSearch.Location = new Point(0, 85);
        pnlSearch.Size = new Size(950, 35);

        // txtSearch
        txtSearch.Location = new Point(0, 5);
        txtSearch.PlaceholderText = "Search by name, phone, or email...";
        txtSearch.Size = new Size(320, 23);
        txtSearch.TextChanged += txtSearch_TextChanged;

        // dgv
        dgv.AllowUserToAddRows = false;
        dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgv.Dock = DockStyle.Fill;
        dgv.Location = new Point(0, 120);
        dgv.ReadOnly = true;
        dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgv.MultiSelect = false;
        dgv.DataSource = bindingSource;
        dgv.ColumnHeaderMouseClick += dgv_ColumnHeaderMouseClick;

        // CustomersView
        AutoScroll = true;
        Controls.Add(dgv);
        Controls.Add(pnlSearch);
        Controls.Add(pnlToolbar);
        Controls.Add(lblTitle);
        Name = "CustomersView";
        Size = new Size(950, 600);

        pnlToolbar.ResumeLayout(false);
        pnlSearch.ResumeLayout(false);
        pnlSearch.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgv).EndInit();
        ((System.ComponentModel.ISupportInitialize)bindingSource).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    private Label lblTitle;
    private Panel pnlToolbar;
    private Button btnAdd;
    private Button btnEdit;
    private Button btnView;
    private Button btnDelete;
    private Button btnRefresh;
    private Panel pnlSearch;
    private TextBox txtSearch;
    private DataGridView dgv;
    private BindingSource bindingSource;
}
