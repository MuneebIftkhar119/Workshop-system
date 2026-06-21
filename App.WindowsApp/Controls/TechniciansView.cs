using App.Core.Enums;
using App.Core.Interfaces;
using App.Core.Models;
using App.WindowsApp.Forms;

namespace App.WindowsApp.Controls;

public partial class TechniciansView : UserControl
{
    private readonly ITechnicianService _service;
    private readonly MainForm _mainForm;
    private List<Technician> _current = new();

    public TechniciansView(ITechnicianService service, MainForm mainForm)
    {
        InitializeComponent();
        _service = service;
        _mainForm = mainForm;
        LoadData();
    }

    private void LoadData()
    {
        _current = _service.GetAll();
        Bind(_current);
        _mainForm.SetStatus("Technicians loaded", _current.Count);
    }

    private void Bind(List<Technician> list)
    {
        bindingSource.DataSource = list.Select(t => new
        {
            t.TechnicianId,
            t.FullName,
            t.Specialization,
            t.Phone,
            Active = t.IsActive ? "Yes" : "No"
        }).ToList();
    }

    private Technician? GetSelected()
    {
        if (dgv.CurrentRow == null) return null;
        var id = dgv.CurrentRow.Cells["TechnicianId"].Value?.ToString();
        return _current.FirstOrDefault(t => t.TechnicianId == id);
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
        using var form = new TechnicianForm(FormMode.Add, null);
        if (form.ShowDialog() == DialogResult.OK && form.ResultTechnician != null)
        {
            _service.Add(form.ResultTechnician);
            LoadData();
            _mainForm.SetStatus("Technician added", _current.Count);
        }
    }

    private void btnEdit_Click(object sender, EventArgs e)
    {
        var selected = GetSelected();
        if (selected == null)
        {
            MessageBox.Show("Please select a technician to edit.", "No Selection",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        using var form = new TechnicianForm(FormMode.Edit, selected);
        if (form.ShowDialog() == DialogResult.OK && form.ResultTechnician != null)
        {
            _service.Update(form.ResultTechnician);
            LoadData();
            _mainForm.SetStatus("Technician updated", _current.Count);
        }
    }

    private void btnView_Click(object sender, EventArgs e)
    {
        var selected = GetSelected();
        if (selected == null)
        {
            MessageBox.Show("Please select a technician to view.", "No Selection",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        using var form = new TechnicianForm(FormMode.View, selected);
        form.ShowDialog();
    }

    private void btnDelete_Click(object sender, EventArgs e)
    {
        var selected = GetSelected();
        if (selected == null)
        {
            MessageBox.Show("Please select a technician to delete.", "No Selection",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var confirm = MessageBox.Show(
            $"Are you sure you want to delete '{selected.FullName}'?",
            "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

        if (confirm == DialogResult.Yes)
        {
            _service.Delete(selected.TechnicianId);
            LoadData();
            _mainForm.SetStatus("Technician deleted", _current.Count);
        }
    }

    private void btnRefresh_Click(object sender, EventArgs e)
    {
        txtSearch.Text = string.Empty;
        LoadData();
        _mainForm.SetStatus("Refreshed", _current.Count);
    }
}
