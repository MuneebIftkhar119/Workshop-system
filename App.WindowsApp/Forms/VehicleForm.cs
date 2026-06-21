using App.Core.Enums;
using App.Core.Models;
using App.WindowsApp.Helpers;

namespace App.WindowsApp.Forms;

public partial class VehicleForm : Form
{
    private readonly FormMode _mode;
    private readonly Vehicle? _existing;

    public Vehicle? ResultVehicle { get; private set; }

    public VehicleForm(FormMode mode, Vehicle? existing, List<Customer> customers)
    {
        InitializeComponent();
        _mode = mode;
        _existing = existing;

        cmbCustomer.DataSource    = customers;
        cmbCustomer.DisplayMember = "FullName";
        cmbCustomer.ValueMember   = "CustomerId";

        ApplyMode();
    }

    private void ApplyMode()
    {
        if (_existing != null)
        {
            cmbCustomer.SelectedValue = _existing.CustomerId;
            txtMake.Text  = _existing.Make;
            txtModel.Text = _existing.Model;
            txtYear.Text  = _existing.Year.ToString();
            txtPlate.Text = _existing.LicensePlate;
            txtColor.Text = _existing.Color;
        }

        switch (_mode)
        {
            case FormMode.Add:
                Text = "Add Vehicle";
                break;
            case FormMode.Edit:
                Text = "Edit Vehicle";
                break;
            case FormMode.View:
                Text = "View Vehicle";
                cmbCustomer.Enabled = false;
                txtMake.Enabled     = false;
                txtModel.Enabled    = false;
                txtYear.Enabled     = false;
                txtPlate.Enabled    = false;
                txtColor.Enabled    = false;
                btnSave.Visible     = false;
                btnCancel.Text      = "Close";
                break;
        }
    }

    private void btnSave_Click(object sender, EventArgs e)
    {
        if (!Validate(out string error))
        {
            MessageBox.Show(error, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        ResultVehicle = new Vehicle
        {
            VehicleId    = _existing?.VehicleId ?? IdGenerator.New("VEH"),
            CustomerId   = (string)cmbCustomer.SelectedValue!,
            Make         = txtMake.Text.Trim(),
            Model        = txtModel.Text.Trim(),
            Year         = int.Parse(txtYear.Text.Trim()),
            LicensePlate = txtPlate.Text.Trim(),
            Color        = txtColor.Text.Trim()
        };

        DialogResult = DialogResult.OK;
        Close();
    }

    private bool Validate(out string error)
    {
        if (cmbCustomer.SelectedValue == null)
        {
            error = "Please select a customer.";
            return false;
        }

        if (string.IsNullOrWhiteSpace(txtMake.Text))
        {
            error = "Make is required.";
            return false;
        }

        if (string.IsNullOrWhiteSpace(txtPlate.Text))
        {
            error = "License Plate is required.";
            return false;
        }

        if (!int.TryParse(txtYear.Text.Trim(), out int year) || year < 1950 || year > DateTime.Now.Year + 1)
        {
            error = $"Enter a valid year between 1950 and {DateTime.Now.Year + 1}.";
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
