using System.Text.RegularExpressions;
using App.Core.Enums;
using App.Core.Models;
using App.WindowsApp.Helpers;

namespace App.WindowsApp.Forms;

/// <summary>
/// Single mode-driven form handling Add / Edit / View for Customer,
/// as required by the project spec.
/// </summary>
public partial class CustomerForm : Form
{
    private readonly FormMode _mode;
    private readonly Customer? _existing;

    public Customer? ResultCustomer { get; private set; }

    public CustomerForm(FormMode mode, Customer? existing)
    {
        InitializeComponent();
        _mode = mode;
        _existing = existing;

        ApplyMode();
    }

    private void ApplyMode()
    {
        if (_existing != null)
        {
            txtFullName.Text = _existing.FullName;
            txtPhone.Text    = _existing.Phone;
            txtEmail.Text    = _existing.Email;
        }

        switch (_mode)
        {
            case FormMode.Add:
                Text = "Add Customer";
                break;
            case FormMode.Edit:
                Text = "Edit Customer";
                break;
            case FormMode.View:
                Text = "View Customer";
                txtFullName.Enabled = false;
                txtPhone.Enabled    = false;
                txtEmail.Enabled    = false;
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

        ResultCustomer = new Customer
        {
            CustomerId   = _existing?.CustomerId ?? IdGenerator.New("CUS"),
            FullName     = txtFullName.Text.Trim(),
            Phone        = txtPhone.Text.Trim(),
            Email        = txtEmail.Text.Trim(),
            RegisteredAt = _existing?.RegisteredAt ?? DateTime.Now
        };

        DialogResult = DialogResult.OK;
        Close();
    }

    private bool Validate(out string error)
    {
        if (string.IsNullOrWhiteSpace(txtFullName.Text))
        {
            error = "Full Name is required.";
            return false;
        }

        if (!string.IsNullOrWhiteSpace(txtEmail.Text) &&
            !Regex.IsMatch(txtEmail.Text.Trim(), @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
        {
            error = "Please enter a valid email address.";
            return false;
        }

        if (!string.IsNullOrWhiteSpace(txtPhone.Text) &&
            !Regex.IsMatch(txtPhone.Text.Trim(), @"^[0-9+\-\s()]{7,20}$"))
        {
            error = "Please enter a valid phone number.";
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
