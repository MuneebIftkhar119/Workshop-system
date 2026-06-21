namespace App.WindowsApp.Forms;

partial class PartForm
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
        lblPartName = new Label();
        lblPartNumber = new Label();
        lblQuantity = new Label();
        lblThreshold = new Label();
        lblUnitPrice = new Label();
        txtPartName = new TextBox();
        txtPartNumber = new TextBox();
        txtQuantity = new TextBox();
        txtThreshold = new TextBox();
        txtUnitPrice = new TextBox();
        btnSave = new Button();
        btnCancel = new Button();
        SuspendLayout();

        lblPartName.Text = "Part Name:";
        lblPartName.Location = new Point(20, 25);
        lblPartName.AutoSize = true;

        lblPartNumber.Text = "Part Number:";
        lblPartNumber.Location = new Point(20, 65);
        lblPartNumber.AutoSize = true;

        lblQuantity.Text = "Quantity in Stock:";
        lblQuantity.Location = new Point(20, 105);
        lblQuantity.AutoSize = true;

        lblThreshold.Text = "Low Stock Alert at:";
        lblThreshold.Location = new Point(20, 145);
        lblThreshold.AutoSize = true;

        lblUnitPrice.Text = "Unit Price:";
        lblUnitPrice.Location = new Point(20, 185);
        lblUnitPrice.AutoSize = true;

        txtPartName.Location = new Point(160, 22);
        txtPartName.Size = new Size(200, 23);
        txtPartName.Name = "txtPartName";

        txtPartNumber.Location = new Point(160, 62);
        txtPartNumber.Size = new Size(200, 23);
        txtPartNumber.Name = "txtPartNumber";

        txtQuantity.Location = new Point(160, 102);
        txtQuantity.Size = new Size(120, 23);
        txtQuantity.Name = "txtQuantity";

        txtThreshold.Location = new Point(160, 142);
        txtThreshold.Size = new Size(120, 23);
        txtThreshold.Name = "txtThreshold";

        txtUnitPrice.Location = new Point(160, 182);
        txtUnitPrice.Size = new Size(120, 23);
        txtUnitPrice.Name = "txtUnitPrice";

        btnSave.Text = "Save";
        btnSave.BackColor = Color.FromArgb(39, 174, 96);
        btnSave.ForeColor = Color.White;
        btnSave.FlatStyle = FlatStyle.Flat;
        btnSave.Location = new Point(120, 230);
        btnSave.Size = new Size(100, 35);
        btnSave.Name = "btnSave";
        btnSave.Click += btnSave_Click;

        btnCancel.Text = "Cancel";
        btnCancel.BackColor = Color.FromArgb(231, 76, 60);
        btnCancel.ForeColor = Color.White;
        btnCancel.FlatStyle = FlatStyle.Flat;
        btnCancel.Location = new Point(240, 230);
        btnCancel.Size = new Size(100, 35);
        btnCancel.Name = "btnCancel";
        btnCancel.Click += btnCancel_Click;

        ClientSize = new Size(410, 290);
        Controls.Add(lblPartName);
        Controls.Add(lblPartNumber);
        Controls.Add(lblQuantity);
        Controls.Add(lblThreshold);
        Controls.Add(lblUnitPrice);
        Controls.Add(txtPartName);
        Controls.Add(txtPartNumber);
        Controls.Add(txtQuantity);
        Controls.Add(txtThreshold);
        Controls.Add(txtUnitPrice);
        Controls.Add(btnSave);
        Controls.Add(btnCancel);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "PartForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Spare Part";
        ResumeLayout(false);
        PerformLayout();
    }

    private Label lblPartName;
    private Label lblPartNumber;
    private Label lblQuantity;
    private Label lblThreshold;
    private Label lblUnitPrice;
    private TextBox txtPartName;
    private TextBox txtPartNumber;
    private TextBox txtQuantity;
    private TextBox txtThreshold;
    private TextBox txtUnitPrice;
    private Button btnSave;
    private Button btnCancel;
}
