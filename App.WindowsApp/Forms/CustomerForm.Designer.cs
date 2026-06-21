namespace App.WindowsApp.Forms;

partial class CustomerForm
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
        lblPhone = new Label();
        lblEmail = new Label();
        txtFullName = new TextBox();
        txtPhone = new TextBox();
        txtEmail = new TextBox();
        btnSave = new Button();
        btnCancel = new Button();
        SuspendLayout();

        // lblFullName
        lblFullName.Text = "Full Name:";
        lblFullName.Location = new Point(20, 25);
        lblFullName.AutoSize = true;

        // lblPhone
        lblPhone.Text = "Phone:";
        lblPhone.Location = new Point(20, 65);
        lblPhone.AutoSize = true;

        // lblEmail
        lblEmail.Text = "Email:";
        lblEmail.Location = new Point(20, 105);
        lblEmail.AutoSize = true;

        // txtFullName
        txtFullName.Location = new Point(130, 22);
        txtFullName.Size = new Size(220, 23);
        txtFullName.Name = "txtFullName";

        // txtPhone
        txtPhone.Location = new Point(130, 62);
        txtPhone.Size = new Size(220, 23);
        txtPhone.Name = "txtPhone";

        // txtEmail
        txtEmail.Location = new Point(130, 102);
        txtEmail.Size = new Size(220, 23);
        txtEmail.Name = "txtEmail";

        // btnSave
        btnSave.Text = "Save";
        btnSave.BackColor = Color.FromArgb(39, 174, 96);
        btnSave.ForeColor = Color.White;
        btnSave.FlatStyle = FlatStyle.Flat;
        btnSave.Location = new Point(100, 150);
        btnSave.Size = new Size(100, 35);
        btnSave.Name = "btnSave";
        btnSave.Click += btnSave_Click;

        // btnCancel
        btnCancel.Text = "Cancel";
        btnCancel.BackColor = Color.FromArgb(231, 76, 60);
        btnCancel.ForeColor = Color.White;
        btnCancel.FlatStyle = FlatStyle.Flat;
        btnCancel.Location = new Point(220, 150);
        btnCancel.Size = new Size(100, 35);
        btnCancel.Name = "btnCancel";
        btnCancel.Click += btnCancel_Click;

        // CustomerForm
        ClientSize = new Size(390, 210);
        Controls.Add(lblFullName);
        Controls.Add(lblPhone);
        Controls.Add(lblEmail);
        Controls.Add(txtFullName);
        Controls.Add(txtPhone);
        Controls.Add(txtEmail);
        Controls.Add(btnSave);
        Controls.Add(btnCancel);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "CustomerForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Customer";
        ResumeLayout(false);
        PerformLayout();
    }

    private Label lblFullName;
    private Label lblPhone;
    private Label lblEmail;
    private TextBox txtFullName;
    private TextBox txtPhone;
    private TextBox txtEmail;
    private Button btnSave;
    private Button btnCancel;
}
