namespace App.WindowsApp.Forms;

partial class JobCardForm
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
        lblVehicle = new Label();
        lblTechnician = new Label();
        lblDescription = new Label();
        lblStatus = new Label();
        lblLabour = new Label();
        cmbVehicle = new ComboBox();
        cmbTechnician = new ComboBox();
        txtDescription = new TextBox();
        cmbStatus = new ComboBox();
        txtLabourCost = new TextBox();
        btnSave = new Button();
        btnCancel = new Button();
        SuspendLayout();

        lblVehicle.Text = "Vehicle:";
        lblVehicle.Location = new Point(20, 25);
        lblVehicle.AutoSize = true;

        lblTechnician.Text = "Technician:";
        lblTechnician.Location = new Point(20, 65);
        lblTechnician.AutoSize = true;

        lblDescription.Text = "Description:";
        lblDescription.Location = new Point(20, 105);
        lblDescription.AutoSize = true;

        lblStatus.Text = "Status:";
        lblStatus.Location = new Point(20, 175);
        lblStatus.AutoSize = true;

        lblLabour.Text = "Labour Cost:";
        lblLabour.Location = new Point(20, 215);
        lblLabour.AutoSize = true;

        cmbVehicle.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbVehicle.Location = new Point(130, 22);
        cmbVehicle.Size = new Size(240, 23);
        cmbVehicle.Name = "cmbVehicle";

        cmbTechnician.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbTechnician.Location = new Point(130, 62);
        cmbTechnician.Size = new Size(240, 23);
        cmbTechnician.Name = "cmbTechnician";

        txtDescription.Location = new Point(130, 102);
        txtDescription.Size = new Size(240, 60);
        txtDescription.Multiline = true;
        txtDescription.Name = "txtDescription";

        cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbStatus.Location = new Point(130, 172);
        cmbStatus.Size = new Size(150, 23);
        cmbStatus.Name = "cmbStatus";

        txtLabourCost.Location = new Point(130, 212);
        txtLabourCost.Size = new Size(120, 23);
        txtLabourCost.Name = "txtLabourCost";

        btnSave.Text = "Save";
        btnSave.BackColor = Color.FromArgb(39, 174, 96);
        btnSave.ForeColor = Color.White;
        btnSave.FlatStyle = FlatStyle.Flat;
        btnSave.Location = new Point(110, 260);
        btnSave.Size = new Size(100, 35);
        btnSave.Name = "btnSave";
        btnSave.Click += btnSave_Click;

        btnCancel.Text = "Cancel";
        btnCancel.BackColor = Color.FromArgb(231, 76, 60);
        btnCancel.ForeColor = Color.White;
        btnCancel.FlatStyle = FlatStyle.Flat;
        btnCancel.Location = new Point(230, 260);
        btnCancel.Size = new Size(100, 35);
        btnCancel.Name = "btnCancel";
        btnCancel.Click += btnCancel_Click;

        ClientSize = new Size(400, 320);
        Controls.Add(lblVehicle);
        Controls.Add(lblTechnician);
        Controls.Add(lblDescription);
        Controls.Add(lblStatus);
        Controls.Add(lblLabour);
        Controls.Add(cmbVehicle);
        Controls.Add(cmbTechnician);
        Controls.Add(txtDescription);
        Controls.Add(cmbStatus);
        Controls.Add(txtLabourCost);
        Controls.Add(btnSave);
        Controls.Add(btnCancel);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "JobCardForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Job Card";
        ResumeLayout(false);
        PerformLayout();
    }

    private Label lblVehicle;
    private Label lblTechnician;
    private Label lblDescription;
    private Label lblStatus;
    private Label lblLabour;
    private ComboBox cmbVehicle;
    private ComboBox cmbTechnician;
    private TextBox txtDescription;
    private ComboBox cmbStatus;
    private TextBox txtLabourCost;
    private Button btnSave;
    private Button btnCancel;
}
