using App.Core.Enums;
using App.Core.Models;
using App.WindowsApp.Helpers;

namespace App.WindowsApp.Forms;

public partial class JobCardForm : Form
{
    private readonly FormMode _mode;
    private readonly JobCard? _existing;

    public JobCard? ResultJobCard { get; private set; }

    public JobCardForm(FormMode mode, JobCard? existing, List<Vehicle> vehicles, List<Technician> technicians)
    {
        InitializeComponent();
        _mode = mode;
        _existing = existing;

        cmbVehicle.DataSource = vehicles
            .Select(v => new { v.VehicleId, Display = $"{v.LicensePlate} ({v.Make} {v.Model})" })
            .ToList();
        cmbVehicle.DisplayMember = "Display";
        cmbVehicle.ValueMember   = "VehicleId";

        var techList = new List<object> { new { TechnicianId = "", FullName = "-- Unassigned --" } };
        techList.AddRange(technicians.Select(t => new { t.TechnicianId, t.FullName }));
        cmbTechnician.DataSource    = techList;
        cmbTechnician.DisplayMember = "FullName";
        cmbTechnician.ValueMember   = "TechnicianId";

        cmbStatus.DataSource = Enum.GetValues<JobStatus>();

        ApplyMode();
    }

    private void ApplyMode()
    {
        if (_existing != null)
        {
            cmbVehicle.SelectedValue = _existing.VehicleId;
            cmbTechnician.SelectedValue = string.IsNullOrEmpty(_existing.TechnicianId) ? "" : _existing.TechnicianId;
            txtDescription.Text = _existing.Description;
            cmbStatus.SelectedItem = _existing.Status;
            txtLabourCost.Text = _existing.LabourCost.ToString();
        }
        else
        {
            cmbStatus.SelectedItem = JobStatus.Received;
        }

        switch (_mode)
        {
            case FormMode.Add:
                Text = "Create Job Card";
                cmbStatus.Enabled = false; // new jobs always start as Received
                break;
            case FormMode.Edit:
                Text = "Edit Job Card";
                break;
            case FormMode.View:
                Text = "View Job Card";
                cmbVehicle.Enabled     = false;
                cmbTechnician.Enabled  = false;
                txtDescription.Enabled = false;
                cmbStatus.Enabled      = false;
                txtLabourCost.Enabled  = false;
                btnSave.Visible        = false;
                btnCancel.Text         = "Close";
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

        decimal.TryParse(txtLabourCost.Text, out decimal labourCost);
        var newStatus = (JobStatus)cmbStatus.SelectedItem!;

        ResultJobCard = new JobCard
        {
            JobCardId    = _existing?.JobCardId ?? IdGenerator.New("JOB"),
            VehicleId    = (string)cmbVehicle.SelectedValue!,
            TechnicianId = (string)(cmbTechnician.SelectedValue ?? ""),
            Description  = txtDescription.Text.Trim(),
            Status       = newStatus,
            LabourCost   = labourCost,
            ReceivedAt   = _existing?.ReceivedAt ?? DateTime.Now,
            CompletedAt  = newStatus == JobStatus.Done && _existing?.CompletedAt == null
                ? DateTime.Now
                : _existing?.CompletedAt
        };

        DialogResult = DialogResult.OK;
        Close();
    }

    private bool Validate(out string error)
    {
        if (cmbVehicle.SelectedValue == null)
        {
            error = "Please select a vehicle.";
            return false;
        }

        if (string.IsNullOrWhiteSpace(txtDescription.Text))
        {
            error = "Description is required.";
            return false;
        }

        if (!decimal.TryParse(txtLabourCost.Text, out decimal cost) || cost < 0)
        {
            error = "Enter a valid, non-negative labour cost.";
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
