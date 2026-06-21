namespace App.WindowsApp.Forms;

partial class AdjustStockForm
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
        lblCurrentStock = new Label();
        lblChange = new Label();
        txtChange = new TextBox();
        rbAdd = new RadioButton();
        rbRemove = new RadioButton();
        btnSave = new Button();
        btnCancel = new Button();
        SuspendLayout();

        lblPartName.AutoSize = true;
        lblPartName.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblPartName.Location = new Point(20, 20);

        lblCurrentStock.AutoSize = true;
        lblCurrentStock.ForeColor = Color.Gray;
        lblCurrentStock.Location = new Point(20, 50);

        rbAdd.Text = "Add Stock (+)";
        rbAdd.Location = new Point(20, 90);
        rbAdd.AutoSize = true;
        rbAdd.Checked = true;

        rbRemove.Text = "Remove Stock (-)";
        rbRemove.Location = new Point(160, 90);
        rbRemove.AutoSize = true;

        lblChange.Text = "Quantity:";
        lblChange.Location = new Point(20, 130);
        lblChange.AutoSize = true;

        txtChange.Location = new Point(100, 127);
        txtChange.Size = new Size(120, 23);
        txtChange.Name = "txtChange";

        btnSave.Text = "Apply";
        btnSave.BackColor = Color.FromArgb(39, 174, 96);
        btnSave.ForeColor = Color.White;
        btnSave.FlatStyle = FlatStyle.Flat;
        btnSave.Location = new Point(60, 175);
        btnSave.Size = new Size(100, 35);
        btnSave.Name = "btnSave";
        btnSave.Click += btnSave_Click;

        btnCancel.Text = "Cancel";
        btnCancel.BackColor = Color.FromArgb(231, 76, 60);
        btnCancel.ForeColor = Color.White;
        btnCancel.FlatStyle = FlatStyle.Flat;
        btnCancel.Location = new Point(180, 175);
        btnCancel.Size = new Size(100, 35);
        btnCancel.Name = "btnCancel";
        btnCancel.Click += btnCancel_Click;

        ClientSize = new Size(340, 230);
        Controls.Add(lblPartName);
        Controls.Add(lblCurrentStock);
        Controls.Add(rbAdd);
        Controls.Add(rbRemove);
        Controls.Add(lblChange);
        Controls.Add(txtChange);
        Controls.Add(btnSave);
        Controls.Add(btnCancel);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "AdjustStockForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Adjust Stock";
        ResumeLayout(false);
        PerformLayout();
    }

    private Label lblPartName;
    private Label lblCurrentStock;
    private Label lblChange;
    private TextBox txtChange;
    private RadioButton rbAdd;
    private RadioButton rbRemove;
    private Button btnSave;
    private Button btnCancel;
}
