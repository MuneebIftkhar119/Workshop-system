namespace App.WindowsApp.Forms;

partial class TechnicianForm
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
        lblFullName = new Label();
        lblSpecialization = new Label();
        lblPhone = new Label();
        chkActive = new CheckBox();
        txtFullName = new TextBox();
        txtSpecialization = new TextBox();
        txtPhone = new TextBox();
        btnSave = new Button();
        btnCancel = new Button();
        SuspendLayout();

        lblFullName.Text = "Full Name:";
        lblFullName.Location = new Point(20, 25);
        lblFullName.AutoSize = true;

        lblSpecialization.Text = "Specialization:";
        lblSpecialization.Location = new Point(20, 65);
        lblSpecialization.AutoSize = true;

        lblPhone.Text = "Phone:";
        lblPhone.Location = new Point(20, 105);
        lblPhone.AutoSize = true;

        txtFullName.Location = new Point(140, 22);
        txtFullName.Size = new Size(200, 23);
        txtFullName.Name = "txtFullName";

        txtSpecialization.Location = new Point(140, 62);
        txtSpecialization.Size = new Size(200, 23);
        txtSpecialization.Name = "txtSpecialization";

        txtPhone.Location = new Point(140, 102);
        txtPhone.Size = new Size(200, 23);
        txtPhone.Name = "txtPhone";

        chkActive.Text = "Active";
        chkActive.Location = new Point(140, 140);
        chkActive.AutoSize = true;
        chkActive.Checked = true;

        btnSave.Text = "Save";
        btnSave.BackColor = Color.FromArgb(39, 174, 96);
        btnSave.ForeColor = Color.White;
        btnSave.FlatStyle = FlatStyle.Flat;
        btnSave.Location = new Point(100, 180);
        btnSave.Size = new Size(100, 35);
        btnSave.Name = "btnSave";
        btnSave.Click += btnSave_Click;

        btnCancel.Text = "Cancel";
        btnCancel.BackColor = Color.FromArgb(231, 76, 60);
        btnCancel.ForeColor = Color.White;
        btnCancel.FlatStyle = FlatStyle.Flat;
        btnCancel.Location = new Point(220, 180);
        btnCancel.Size = new Size(100, 35);
        btnCancel.Name = "btnCancel";
        btnCancel.Click += btnCancel_Click;

        ClientSize = new Size(380, 240);
        Controls.Add(lblFullName);
        Controls.Add(lblSpecialization);
        Controls.Add(lblPhone);
        Controls.Add(txtFullName);
        Controls.Add(txtSpecialization);
        Controls.Add(txtPhone);
        Controls.Add(chkActive);
        Controls.Add(btnSave);
        Controls.Add(btnCancel);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "TechnicianForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Technician";
        ResumeLayout(false);
        PerformLayout();
    }

    private Label lblFullName;
    private Label lblSpecialization;
    private Label lblPhone;
    private CheckBox chkActive;
    private TextBox txtFullName;
    private TextBox txtSpecialization;
    private TextBox txtPhone;
    private Button btnSave;
    private Button btnCancel;
}
