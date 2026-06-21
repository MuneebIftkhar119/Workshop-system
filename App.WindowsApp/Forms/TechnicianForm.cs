using System.Text.RegularExpressions;
using App.Core.Enums;
using App.Core.Models;
using App.WindowsApp.Helpers;

namespace App.WindowsApp.Forms;

public partial class TechnicianForm : Form
{
    private readonly FormMode _mode;
    private readonly Technician? _existing;

    public Technician? ResultTechnician { get; private set; }

    public TechnicianForm(FormMode mode, Technician? existing)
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
            txtFullName.Text       = _existing.FullName;
            txtSpecialization.Text = _existing.Specialization;
            txtPhone.Text          = _existing.Phone;
            chkActive.Checked      = _existing.IsActive;
        }

        switch (_mode)
        {
            case FormMode.Add:
                Text = "Add Technician";
                break;
            case FormMode.Edit:
                Text = "Edit Technician";
                break;
            case FormMode.View:
                Text = "View Technician";
                txtFullName.Enabled       = false;
                txtSpecialization.Enabled = false;
                txtPhone.Enabled          = false;
                chkActive.Enabled         = false;
                btnSave.Visible           = false;
                btnCancel.Text            = "Close";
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

        ResultTechnician = new Technician
        {
            TechnicianId   = _existing?.TechnicianId ?? IdGenerator.New("TEC"),
            FullName       = txtFullName.Text.Trim(),
            Specialization = txtSpecialization.Text.Trim(),
            Phone          = txtPhone.Text.Trim(),
            IsActive       = chkActive.Checked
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
