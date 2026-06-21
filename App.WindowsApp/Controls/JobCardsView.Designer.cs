namespace App.WindowsApp.Controls;

partial class JobCardsView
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
        lblFilter = new Label();
        cmbFilterStatus = new ComboBox();
        dgv = new DataGridView();
        bindingSource = new BindingSource(components);

        pnlToolbar.SuspendLayout();
        pnlSearch.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgv).BeginInit();
        ((System.ComponentModel.ISupportInitialize)bindingSource).BeginInit();
        SuspendLayout();

        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        lblTitle.Location = new Point(0, 0);
        lblTitle.Text = "Job Cards";

        pnlToolbar.Controls.Add(btnAdd);
        pnlToolbar.Controls.Add(btnEdit);
        pnlToolbar.Controls.Add(btnView);
        pnlToolbar.Controls.Add(btnDelete);
        pnlToolbar.Controls.Add(btnRefresh);
        pnlToolbar.Dock = DockStyle.Top;
        pnlToolbar.Location = new Point(0, 40);
        pnlToolbar.Size = new Size(950, 45);

        btnAdd.BackColor = Color.FromArgb(39, 174, 96);
        btnAdd.FlatStyle = FlatStyle.Flat;
        btnAdd.ForeColor = Color.White;
        btnAdd.Location = new Point(0, 5);
        btnAdd.Size = new Size(130, 32);
        btnAdd.Text = "Create Job Card";
        btnAdd.UseVisualStyleBackColor = false;
        btnAdd.Click += btnAdd_Click;

        btnEdit.BackColor = Color.FromArgb(243, 156, 18);
        btnEdit.FlatStyle = FlatStyle.Flat;
        btnEdit.ForeColor = Color.White;
        btnEdit.Location = new Point(140, 5);
        btnEdit.Size = new Size(90, 32);
        btnEdit.Text = "Edit";
        btnEdit.UseVisualStyleBackColor = false;
        btnEdit.Click += btnEdit_Click;

        btnView.BackColor = Color.FromArgb(52, 152, 219);
        btnView.FlatStyle = FlatStyle.Flat;
        btnView.ForeColor = Color.White;
        btnView.Location = new Point(240, 5);
        btnView.Size = new Size(90, 32);
        btnView.Text = "View";
        btnView.UseVisualStyleBackColor = false;
        btnView.Click += btnView_Click;

        btnDelete.BackColor = Color.FromArgb(231, 76, 60);
        btnDelete.FlatStyle = FlatStyle.Flat;
        btnDelete.ForeColor = Color.White;
        btnDelete.Location = new Point(340, 5);
        btnDelete.Size = new Size(90, 32);
        btnDelete.Text = "Delete";
        btnDelete.UseVisualStyleBackColor = false;
        btnDelete.Click += btnDelete_Click;

        btnRefresh.BackColor = Color.FromArgb(108, 117, 125);
        btnRefresh.FlatStyle = FlatStyle.Flat;
        btnRefresh.ForeColor = Color.White;
        btnRefresh.Location = new Point(440, 5);
        btnRefresh.Size = new Size(90, 32);
        btnRefresh.Text = "Refresh";
        btnRefresh.UseVisualStyleBackColor = false;
        btnRefresh.Click += btnRefresh_Click;

        pnlSearch.Controls.Add(txtSearch);
        pnlSearch.Controls.Add(lblFilter);
        pnlSearch.Controls.Add(cmbFilterStatus);
        pnlSearch.Dock = DockStyle.Top;
        pnlSearch.Location = new Point(0, 85);
        pnlSearch.Size = new Size(950, 35);

        txtSearch.Location = new Point(0, 5);
        txtSearch.PlaceholderText = "Search by description...";
        txtSearch.Size = new Size(300, 23);
        txtSearch.TextChanged += txtSearch_TextChanged;

        lblFilter.AutoSize = true;
        lblFilter.Location = new Point(320, 8);
        lblFilter.Text = "Status:";

        cmbFilterStatus.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbFilterStatus.Location = new Point(375, 5);
        cmbFilterStatus.Size = new Size(150, 23);
        cmbFilterStatus.SelectedIndexChanged += cmbFilterStatus_SelectedIndexChanged;

        dgv.AllowUserToAddRows = false;
        dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgv.Dock = DockStyle.Fill;
        dgv.Location = new Point(0, 120);
        dgv.ReadOnly = true;
        dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgv.MultiSelect = false;
        dgv.DataSource = bindingSource;
        dgv.ColumnHeaderMouseClick += dgv_ColumnHeaderMouseClick;

        AutoScroll = true;
        Controls.Add(dgv);
        Controls.Add(pnlSearch);
        Controls.Add(pnlToolbar);
        Controls.Add(lblTitle);
        Name = "JobCardsView";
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
    private Label lblFilter;
    private ComboBox cmbFilterStatus;
    private DataGridView dgv;
    private BindingSource bindingSource;
}
