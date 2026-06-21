using App.Core.Enums;
using App.Core.Models;
using App.WindowsApp.Helpers;

namespace App.WindowsApp.Forms;

public partial class PartForm : Form
{
    private readonly FormMode _mode;
    private readonly SparePart? _existing;

    public SparePart? ResultPart { get; private set; }

    public PartForm(FormMode mode, SparePart? existing)
    {
        InitializeComponent();
        _mode = mode;
        _existing = existing;

        if (_existing == null)
            txtThreshold.Text = "5"; // sensible default for Add mode

        ApplyMode();
    }

    private void ApplyMode()
    {
        if (_existing != null)
        {
            txtPartName.Text   = _existing.PartName;
            txtPartNumber.Text = _existing.PartNumber;
            txtQuantity.Text   = _existing.QuantityInStock.ToString();
            txtThreshold.Text  = _existing.LowStockThreshold.ToString();
            txtUnitPrice.Text  = _existing.UnitPrice.ToString();
        }

        switch (_mode)
        {
            case FormMode.Add:
                Text = "Add Spare Part";
                break;
            case FormMode.Edit:
                Text = "Edit Spare Part";
                // Stock quantity is changed only via "Adjust Stock" to keep history honest
                txtQuantity.Enabled = false;
                break;
            case FormMode.View:
                Text = "View Spare Part";
                txtPartName.Enabled   = false;
                txtPartNumber.Enabled = false;
                txtQuantity.Enabled   = false;
                txtThreshold.Enabled  = false;
                txtUnitPrice.Enabled  = false;
                btnSave.Visible       = false;
                btnCancel.Text        = "Close";
                break;
        }
    }

    private void btnSave_Click(object sender, EventArgs e)
    {
        if (!Validate(out string error, out int quantity, out int threshold, out decimal price))
        {
            MessageBox.Show(error, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        ResultPart = new SparePart
        {
            PartId            = _existing?.PartId ?? IdGenerator.New("PRT"),
            PartName          = txtPartName.Text.Trim(),
            PartNumber        = txtPartNumber.Text.Trim(),
            QuantityInStock   = _existing?.QuantityInStock ?? quantity,
            LowStockThreshold = threshold,
            UnitPrice         = price
        };

        DialogResult = DialogResult.OK;
        Close();
    }

    private bool Validate(out string error, out int quantity, out int threshold, out decimal price)
    {
        quantity = 0;
        threshold = 0;
        price = 0;

        if (string.IsNullOrWhiteSpace(txtPartName.Text))
        {
            error = "Part Name is required.";
            return false;
        }

        if (_existing == null && (!int.TryParse(txtQuantity.Text, out quantity) || quantity < 0))
        {
            error = "Enter a valid, non-negative quantity.";
            return false;
        }

        if (!int.TryParse(txtThreshold.Text, out threshold) || threshold < 0)
        {
            error = "Enter a valid, non-negative low-stock threshold.";
            return false;
        }

        if (!decimal.TryParse(txtUnitPrice.Text, out price) || price < 0)
        {
            error = "Enter a valid, non-negative unit price.";
            return false;
        }

        error = string.Empty;
        return true;
    }

    private void btnCancel_Click(object sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }
}
