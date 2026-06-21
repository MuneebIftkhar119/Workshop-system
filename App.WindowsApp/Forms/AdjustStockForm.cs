using App.Core.Models;

namespace App.WindowsApp.Forms;

public partial class AdjustStockForm : Form
{
    public int? QuantityChange { get; private set; }
    private readonly SparePart _part;

    public AdjustStockForm(SparePart part)
    {
        InitializeComponent();
        _part = part;
        lblPartName.Text = part.PartName;
        lblCurrentStock.Text = $"Current Stock: {part.QuantityInStock}";
    }

    private void btnSave_Click(object sender, EventArgs e)
    {
        if (!int.TryParse(txtChange.Text, out int qty) || qty <= 0)
        {
            MessageBox.Show("Enter a valid positive quantity.", "Validation Error",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        QuantityChange = rbAdd.Checked ? qty : -qty;

        if (_part.QuantityInStock + QuantityChange < 0)
        {
            MessageBox.Show("Stock cannot go below zero.", "Validation Error",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        DialogResult = DialogResult.OK;
        Close();
    }

    private void btnCancel_Click(object sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }
}
