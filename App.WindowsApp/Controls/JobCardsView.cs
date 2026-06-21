using App.Core.Enums;
using App.Core.Interfaces;
using App.Core.Models;
using App.WindowsApp.Forms;

namespace App.WindowsApp.Controls;

public partial class JobCardsView : UserControl
{
    private readonly IJobCardService _service;
    private readonly IVehicleService _vehicleService;
    private readonly ITechnicianService _technicianService;
    private readonly MainForm _mainForm;
    private List<JobCard> _current = new();
    private bool _loadingFilter;

    public JobCardsView(IJobCardService service, IVehicleService vehicleService,
        ITechnicianService technicianService, MainForm mainForm)
    {
        InitializeComponent();
        _service = service;
        _vehicleService = vehicleService;
        _technicianService = technicianService;
        _mainForm = mainForm;

        SetupFilter();
        LoadData();
    }

    private void SetupFilter()
    {
        _loadingFilter = true;
        var items = new List<string> { "All" };
        items.AddRange(Enum.GetNames<JobStatus>());
        cmbFilterStatus.DataSource = items;
        cmbFilterStatus.SelectedIndex = 0;
        _loadingFilter = false;
    }

    private void LoadData()
    {
        _current = _service.GetAll();
        Bind(_current);
        _mainForm.SetStatus("Job cards loaded", _current.Count);
    }

    private void Bind(List<JobCard> jobs)
    {
        bindingSource.DataSource = jobs.Select(j => new
        {
            j.JobCardId,
            Vehicle = j.VehiclePlate,
            Technician = j.TechnicianName,
            j.Description,
            Status = j.Status.ToString(),
            LabourCost = j.LabourCost.ToString("C"),
            Received = j.ReceivedAt.ToString("dd/MM/yyyy"),
            Completed = j.CompletedAt?.ToString("dd/MM/yyyy") ?? "-"
        }).ToList();
    }

    private JobCard? GetSelected()
    {
        if (dgv.CurrentRow == null) return null;
        var id = dgv.CurrentRow.Cells["JobCardId"].Value?.ToString();
        return _current.FirstOrDefault(j => j.JobCardId == id);
    }

    private void txtSearch_TextChanged(object sender, EventArgs e)
    {
        var keyword = txtSearch.Text.Trim();
        _current = string.IsNullOrEmpty(keyword) ? _service.GetAll() : _service.Search(keyword);
        Bind(_current);
        _mainForm.SetStatus("Search applied", _current.Count);
    }

    private void cmbFilterStatus_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (_loadingFilter) return;

        var selected = cmbFilterStatus.SelectedItem?.ToString();
        _current = (string.IsNullOrEmpty(selected) || selected == "All")
            ? _service.GetAll()
            : _service.GetByStatus(Enum.Parse<JobStatus>(selected));

        Bind(_current);
        _mainForm.SetStatus("Filter applied", _current.Count);
    }

    private void dgv_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
    {
        dgv.Sort(dgv.Columns[e.ColumnIndex], System.ComponentModel.ListSortDirection.Ascending);
    }

    private void btnAdd_Click(object sender, EventArgs e)
    {
        using var form = new JobCardForm(FormMode.Add, null,
            _vehicleService.GetAll(), _technicianService.GetAll());

        if (form.ShowDialog() == DialogResult.OK && form.ResultJobCard != null)
        {
            _service.Add(form.ResultJobCard);
            LoadData();
            _mainForm.SetStatus("Job card created", _current.Count);
        }
    }

    private void btnEdit_Click(object sender, EventArgs e)
    {
        var selected = GetSelected();
        if (selected == null)
        {
            MessageBox.Show("Please select a job card to edit.", "No Selection",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        using var form = new JobCardForm(FormMode.Edit, selected,
            _vehicleService.GetAll(), _technicianService.GetAll());

        if (form.ShowDialog() == DialogResult.OK && form.ResultJobCard != null)
        {
            _service.Update(form.ResultJobCard);
            LoadData();
            _mainForm.SetStatus("Job card updated", _current.Count);
        }
    }

    private void btnView_Click(object sender, EventArgs e)
    {
        var selected = GetSelected();
        if (selected == null)
        {
            MessageBox.Show("Please select a job card to view.", "No Selection",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        using var form = new JobCardForm(FormMode.View, selected,
            _vehicleService.GetAll(), _technicianService.GetAll());
        form.ShowDialog();
    }

    private void btnDelete_Click(object sender, EventArgs e)
    {
        var selected = GetSelected();
        if (selected == null)
        {
            MessageBox.Show("Please select a job card to delete.", "No Selection",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var confirm = MessageBox.Show(
            $"Are you sure you want to delete job card '{selected.JobCardId}'?",
            "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

        if (confirm == DialogResult.Yes)
        {
            _service.Delete(selected.JobCardId);
            LoadData();
            _mainForm.SetStatus("Job card deleted", _current.Count);
        }
    }

    private void btnRefresh_Click(object sender, EventArgs e)
    {
        txtSearch.Text = string.Empty;
        cmbFilterStatus.SelectedIndex = 0;
        LoadData();
        _mainForm.SetStatus("Refreshed", _current.Count);
    }
}
