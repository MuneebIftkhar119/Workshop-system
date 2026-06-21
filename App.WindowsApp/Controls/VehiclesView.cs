using App.Core.Enums;
using App.Core.Interfaces;
using App.Core.Models;
using App.WindowsApp.Forms;

namespace App.WindowsApp.Controls;

public partial class VehiclesView : UserControl
{
    private readonly IVehicleService _service;
    private readonly ICustomerService _customerService;
    private readonly MainForm _mainForm;
    private List<Vehicle> _current = new();

    public VehiclesView(IVehicleService service, ICustomerService customerService, MainForm mainForm)
    {
        InitializeComponent();
        _service = service;
        _customerService = customerService;
        _mainForm = mainForm;
        LoadData();
    }

    private void LoadData()
    {
        _current = _service.GetAll();
        Bind(_current);
        _mainForm.SetStatus("Vehicles loaded", _current.Count);
    }

    private void Bind(List<Vehicle> vehicles)
    {
        bindingSource.DataSource = vehicles.Select(v => new
        {
            v.VehicleId,
            Customer = v.CustomerName,
            v.Make,
            v.Model,
            v.Year,
            Plate = v.LicensePlate,
            v.Color
        }).ToList();
    }

    private Vehicle? GetSelected()
    {
        if (dgv.CurrentRow == null) return null;
        var id = dgv.CurrentRow.Cells["VehicleId"].Value?.ToString();
        return _current.FirstOrDefault(v => v.VehicleId == id);
    }

    private void txtSearch_TextChanged(object sender, EventArgs e)
    {
        var keyword = txtSearch.Text.Trim();
        _current = string.IsNullOrEmpty(keyword) ? _service.GetAll() : _service.Search(keyword);
        Bind(_current);
        _mainForm.SetStatus("Search applied", _current.Count);
    }

    private void dgv_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
    {
        dgv.Sort(dgv.Columns[e.ColumnIndex], System.ComponentModel.ListSortDirection.Ascending);
    }

    private void btnAdd_Click(object sender, EventArgs e)
    {
        using var form = new VehicleForm(FormMode.Add, null, _customerService.GetAll());
        if (form.ShowDialog() == DialogResult.OK && form.ResultVehicle != null)
        {
            _service.Add(form.ResultVehicle);
            LoadData();
            _mainForm.SetStatus("Vehicle added", _current.Count);
        }
    }

    private void btnEdit_Click(object sender, EventArgs e)
    {
        var selected = GetSelected();
        if (selected == null)
        {
            MessageBox.Show("Please select a vehicle to edit.", "No Selection",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        using var form = new VehicleForm(FormMode.Edit, selected, _customerService.GetAll());
        if (form.ShowDialog() == DialogResult.OK && form.ResultVehicle != null)
        {
            _service.Update(form.ResultVehicle);
            LoadData();
            _mainForm.SetStatus("Vehicle updated", _current.Count);
        }
    }

    private void btnView_Click(object sender, EventArgs e)
    {
        var selected = GetSelected();
        if (selected == null)
        {
            MessageBox.Show("Please select a vehicle to view.", "No Selection",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        using var form = new VehicleForm(FormMode.View, selected, _customerService.GetAll());
        form.ShowDialog();
    }

    private void btnDelete_Click(object sender, EventArgs e)
    {
        var selected = GetSelected();
        if (selected == null)
        {
            MessageBox.Show("Please select a vehicle to delete.", "No Selection",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var confirm = MessageBox.Show(
            $"Are you sure you want to delete '{selected.LicensePlate}'?",
            "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

        if (confirm == DialogResult.Yes)
        {
            _service.Delete(selected.VehicleId);
            LoadData();
            _mainForm.SetStatus("Vehicle deleted", _current.Count);
        }
    }

    private void btnRefresh_Click(object sender, EventArgs e)
    {
        txtSearch.Text = string.Empty;
        LoadData();
        _mainForm.SetStatus("Refreshed", _current.Count);
    }
}
