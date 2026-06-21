using App.Core.Enums;
using App.Core.Interfaces;
using App.Core.Models;
using App.WindowsApp.Forms;

namespace App.WindowsApp.Controls;

public partial class CustomersView : UserControl
{
    private readonly ICustomerService _service;
    private readonly MainForm _mainForm;
    private List<Customer> _current = new();

    public CustomersView(ICustomerService service, MainForm mainForm)
    {
        InitializeComponent();
        _service = service;
        _mainForm = mainForm;
        LoadData();
    }

    private void LoadData()
    {
        _current = _service.GetAll();
        bindingSource.DataSource = _current
            .Select(c => new
            {
                c.CustomerId,
                c.FullName,
                c.Phone,
                c.Email,
                Registered = c.RegisteredAt.ToString("dd/MM/yyyy")
            }).ToList();

        _mainForm.SetStatus("Customers loaded", _current.Count);
    }

    private Customer? GetSelected()
    {
        if (dgv.CurrentRow == null) return null;
        var id = dgv.CurrentRow.Cells["CustomerId"].Value?.ToString();
        return _current.FirstOrDefault(c => c.CustomerId == id);
    }

    private void txtSearch_TextChanged(object sender, EventArgs e)
    {
        var keyword = txtSearch.Text.Trim();
        _current = string.IsNullOrEmpty(keyword) ? _service.GetAll() : _service.Search(keyword);
        bindingSource.DataSource = _current
            .Select(c => new { c.CustomerId, c.FullName, c.Phone, c.Email, Registered = c.RegisteredAt.ToString("dd/MM/yyyy") })
            .ToList();
        _mainForm.SetStatus("Search applied", _current.Count);
    }

    private void dgv_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
    {
        // Column sorting on header click (recommended feature)
        dgv.Sort(dgv.Columns[e.ColumnIndex], System.ComponentModel.ListSortDirection.Ascending);
    }

    private void btnAdd_Click(object sender, EventArgs e)
    {
        using var form = new CustomerForm(FormMode.Add, null);
        if (form.ShowDialog() == DialogResult.OK && form.ResultCustomer != null)
        {
            _service.Add(form.ResultCustomer);
            LoadData();
            _mainForm.SetStatus("Customer added", _current.Count);
        }
    }

    private void btnEdit_Click(object sender, EventArgs e)
    {
        var selected = GetSelected();
        if (selected == null)
        {
            MessageBox.Show("Please select a customer to edit.", "No Selection",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        using var form = new CustomerForm(FormMode.Edit, selected);
        if (form.ShowDialog() == DialogResult.OK && form.ResultCustomer != null)
        {
            _service.Update(form.ResultCustomer);
            LoadData();
            _mainForm.SetStatus("Customer updated", _current.Count);
        }
    }

    private void btnView_Click(object sender, EventArgs e)
    {
        var selected = GetSelected();
        if (selected == null)
        {
            MessageBox.Show("Please select a customer to view.", "No Selection",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        using var form = new CustomerForm(FormMode.View, selected);
        form.ShowDialog();
    }

    private void btnDelete_Click(object sender, EventArgs e)
    {
        var selected = GetSelected();
        if (selected == null)
        {
            MessageBox.Show("Please select a customer to delete.", "No Selection",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var confirm = MessageBox.Show(
            $"Are you sure you want to delete '{selected.FullName}'?",
            "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

        if (confirm == DialogResult.Yes)
        {
            _service.Delete(selected.CustomerId);
            LoadData();
            _mainForm.SetStatus("Customer deleted", _current.Count);
        }
    }

    private void btnRefresh_Click(object sender, EventArgs e)
    {
        txtSearch.Text = string.Empty;
        LoadData();
        _mainForm.SetStatus("Refreshed", _current.Count);
    }
}
