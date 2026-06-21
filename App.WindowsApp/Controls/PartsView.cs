using App.Core.Enums;
using App.Core.Interfaces;
using App.Core.Models;
using App.WindowsApp.Forms;

namespace App.WindowsApp.Controls;

public partial class PartsView : UserControl
{
    private readonly IPartService _service;
    private readonly MainForm _mainForm;
    private List<SparePart> _current = new();

    public PartsView(IPartService service, MainForm mainForm)
    {
        InitializeComponent();
        _service = service;
        _mainForm = mainForm;
        LoadData();
    }

    private void LoadData()
    {
        _current = chkLowStockOnly.Checked ? _service.GetLowStock() : _service.GetAll();
        Bind(_current);
        _mainForm.SetStatus("Spare parts loaded", _current.Count);
    }

    private void Bind(List<SparePart> parts)
    {
        bindingSource.DataSource = parts.Select(p => new
        {
            p.PartId,
            p.PartName,
            p.PartNumber,
            Stock = p.QuantityInStock,
            LowAt = p.LowStockThreshold,
            UnitPrice = p.UnitPrice.ToString("C"),
            LowStock = p.IsLowStock ? "⚠ YES" : ""
        }).ToList();
    }

    private SparePart? GetSelected()
    {
        if (dgv.CurrentRow == null) return null;
        var id = dgv.CurrentRow.Cells["PartId"].Value?.ToString();
        return _current.FirstOrDefault(p => p.PartId == id);
    }

    private void txtSearch_TextChanged(object sender, EventArgs e)
    {
        var keyword = txtSearch.Text.Trim();
        _current = string.IsNullOrEmpty(keyword) ? _service.GetAll() : _service.Search(keyword);
        if (chkLowStockOnly.Checked)
            _current = _current.Where(p => p.IsLowStock).ToList();
        Bind(_current);
        _mainForm.SetStatus("Search applied", _current.Count);
    }

    private void chkLowStockOnly_CheckedChanged(object sender, EventArgs e)
    {
        LoadData();
    }

    private void dgv_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
    {
        dgv.Sort(dgv.Columns[e.ColumnIndex], System.ComponentModel.ListSortDirection.Ascending);
    }

    private void dgv_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
    {
        // Highlight low-stock rows in light red
        if (dgv.Columns[e.ColumnIndex].Name == "LowStock" &&
            e.Value != null && e.Value.ToString() == "⚠ YES")
        {
            dgv.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.MistyRose;
        }
    }

    private void btnAdd_Click(object sender, EventArgs e)
    {
        using var form = new PartForm(FormMode.Add, null);
        if (form.ShowDialog() == DialogResult.OK && form.ResultPart != null)
        {
            _service.Add(form.ResultPart);
            LoadData();
            _mainForm.SetStatus("Part added", _current.Count);
        }
    }

    private void btnEdit_Click(object sender, EventArgs e)
    {
        var selected = GetSelected();
        if (selected == null)
        {
            MessageBox.Show("Please select a part to edit.", "No Selection",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        using var form = new PartForm(FormMode.Edit, selected);
        if (form.ShowDialog() == DialogResult.OK && form.ResultPart != null)
        {
            _service.Update(form.ResultPart);
            LoadData();
            _mainForm.SetStatus("Part updated", _current.Count);
        }
    }

    private void btnView_Click(object sender, EventArgs e)
    {
        var selected = GetSelected();
        if (selected == null)
        {
            MessageBox.Show("Please select a part to view.", "No Selection",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        using var form = new PartForm(FormMode.View, selected);
        form.ShowDialog();
    }

    private void btnDelete_Click(object sender, EventArgs e)
    {
        var selected = GetSelected();
        if (selected == null)
        {
            MessageBox.Show("Please select a part to delete.", "No Selection",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var confirm = MessageBox.Show(
            $"Are you sure you want to delete '{selected.PartName}'?",
            "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

        if (confirm == DialogResult.Yes)
        {
            _service.Delete(selected.PartId);
            LoadData();
            _mainForm.SetStatus("Part deleted", _current.Count);
        }
    }

    private void btnAdjustStock_Click(object sender, EventArgs e)
    {
        var selected = GetSelected();
        if (selected == null)
        {
            MessageBox.Show("Please select a part first.", "No Selection",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        using var form = new AdjustStockForm(selected);
        if (form.ShowDialog() == DialogResult.OK && form.QuantityChange.HasValue)
        {
            _service.AdjustStock(selected.PartId, form.QuantityChange.Value);
            LoadData();
            _mainForm.SetStatus("Stock adjusted", _current.Count);
        }
    }

    private void btnRefresh_Click(object sender, EventArgs e)
    {
        txtSearch.Text = string.Empty;
        LoadData();
        _mainForm.SetStatus("Refreshed", _current.Count);
    }
}
