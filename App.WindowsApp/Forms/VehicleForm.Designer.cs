namespace App.WindowsApp.Forms;

partial class VehicleForm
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
        lblCustomer = new Label();
        lblMake = new Label();
        lblModel = new Label();
        lblYear = new Label();
        lblPlate = new Label();
        lblColor = new Label();
        cmbCustomer = new ComboBox();
        txtMake = new TextBox();
        txtModel = new TextBox();
        txtYear = new TextBox();
        txtPlate = new TextBox();
        txtColor = new TextBox();
        btnSave = new Button();
        btnCancel = new Button();
        SuspendLayout();

        lblCustomer.Text = "Customer:";
        lblCustomer.Location = new Point(20, 25);
        lblCustomer.AutoSize = true;

        lblMake.Text = "Make:";
        lblMake.Location = new Point(20, 65);
        lblMake.AutoSize = true;

        lblModel.Text = "Model:";
        lblModel.Location = new Point(20, 105);
        lblModel.AutoSize = true;

        lblYear.Text = "Year:";
        lblYear.Location = new Point(20, 145);
        lblYear.AutoSize = true;

        lblPlate.Text = "License Plate:";
        lblPlate.Location = new Point(20, 185);
        lblPlate.AutoSize = true;

        lblColor.Text = "Color:";
        lblColor.Location = new Point(20, 225);
        lblColor.AutoSize = true;

        cmbCustomer.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbCustomer.Location = new Point(130, 22);
        cmbCustomer.Size = new Size(230, 23);
        cmbCustomer.Name = "cmbCustomer";

        txtMake.Location = new Point(130, 62);
        txtMake.Size = new Size(230, 23);
        txtMake.Name = "txtMake";

        txtModel.Location = new Point(130, 102);
        txtModel.Size = new Size(230, 23);
        txtModel.Name = "txtModel";

        txtYear.Location = new Point(130, 142);
        txtYear.Size = new Size(100, 23);
        txtYear.Name = "txtYear";

        txtPlate.Location = new Point(130, 182);
        txtPlate.Size = new Size(230, 23);
        txtPlate.Name = "txtPlate";

        txtColor.Location = new Point(130, 222);
        txtColor.Size = new Size(150, 23);
        txtColor.Name = "txtColor";

        btnSave.Text = "Save";
        btnSave.BackColor = Color.FromArgb(39, 174, 96);
        btnSave.ForeColor = Color.White;
        btnSave.FlatStyle = FlatStyle.Flat;
        btnSave.Location = new Point(110, 270);
        btnSave.Size = new Size(100, 35);
        btnSave.Name = "btnSave";
        btnSave.Click += btnSave_Click;

        btnCancel.Text = "Cancel";
        btnCancel.BackColor = Color.FromArgb(231, 76, 60);
        btnCancel.ForeColor = Color.White;
        btnCancel.FlatStyle = FlatStyle.Flat;
        btnCancel.Location = new Point(230, 270);
        btnCancel.Size = new Size(100, 35);
        btnCancel.Name = "btnCancel";
        btnCancel.Click += btnCancel_Click;

        ClientSize = new Size(400, 330);
        Controls.Add(lblCustomer);
        Controls.Add(lblMake);
        Controls.Add(lblModel);
        Controls.Add(lblYear);
        Controls.Add(lblPlate);
        Controls.Add(lblColor);
        Controls.Add(cmbCustomer);
        Controls.Add(txtMake);
        Controls.Add(txtModel);
        Controls.Add(txtYear);
        Controls.Add(txtPlate);
        Controls.Add(txtColor);
        Controls.Add(btnSave);
        Controls.Add(btnCancel);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "VehicleForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Vehicle";
        ResumeLayout(false);
        PerformLayout();
    }

    private Label lblCustomer;
    private Label lblMake;
    private Label lblModel;
    private Label lblYear;
    private Label lblPlate;
    private Label lblColor;
    private ComboBox cmbCustomer;
    private TextBox txtMake;
    private TextBox txtModel;
    private TextBox txtYear;
    private TextBox txtPlate;
    private TextBox txtColor;
    private Button btnSave;
    private Button btnCancel;
}
