using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using ServiceRequestApp.Data;
using ServiceRequestApp.Models;

namespace โปรแกรมบันทึกข้อมูลผุ้ขอรับบริการ
{
    public partial class โปรแกรมบันทึกข้อมูลผู้ขอรับบริการล : Form
    {
        private readonly Database _db = new Database();

        public โปรแกรมบันทึกข้อมูลผู้ขอรับบริการล()
        {
            InitializeComponent();
        }

        private void Form_Load(object? sender, EventArgs e)
        {
            // populate comboboxes for ServiceType and Status
            ST.Items.AddRange(new[] { "Installation", "Repair", "Consultation", "Other" });
            STT.Items.AddRange(new[] { "New", "In Progress", "Completed", "Cancelled" });

            LoadDataGrid();

            dgvRequests.CellClick += DgvRequests_CellClick;
        }

        private void LoadDataGrid()
        {
            var list = _db.ListAll();
            // Map to anonymous objects or bind to list directly
            dgvRequests.DataSource = list.Select(r => new
            {
                r.RequestID,
                r.RequesterName,
                r.ServiceType,
                RequestDate = r.RequestDate.ToString("yyyy-MM-dd"),
                r.Detail,
                r.Contact,
                r.Status
            }).ToList();
        }

        private void DgvRequests_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvRequests.Rows[e.RowIndex];
            try
            {
                RID.Text = row.Cells["RequestID"].Value?.ToString() ?? string.Empty;
                RN.Text = row.Cells["RequesterName"].Value?.ToString() ?? string.Empty;
                ST.Text = row.Cells["ServiceType"].Value?.ToString() ?? string.Empty;
                dateTimePicker1.Value = DateTime.TryParse(row.Cells["RequestDate"].Value?.ToString(), out var dt) ? dt : DateTime.Now;
                DT.Text = row.Cells["Detail"].Value?.ToString() ?? string.Empty;
                CT.Text = row.Cells["Contact"].Value?.ToString() ?? string.Empty;
                STT.Text = row.Cells["Status"].Value?.ToString() ?? string.Empty;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error selecting row: {ex.Message}");
            }
        }

        private void btnSave_Click(object? sender, EventArgs e)
        {
            var req = new ServiceRequest
            {
                RequesterName = RN.Text.Trim(),
                ServiceType = ST.Text.Trim(),
                RequestDate = dateTimePicker1.Value,
                Detail = DT.Text.Trim(),
                Contact = CT.Text.Trim(),
                Status = STT.Text.Trim()
            };

            if (!_db.Save(req, out var error))
            {
                MessageBox.Show($"Save failed: {error}");
                return;
            }

            MessageBox.Show("Saved successfully.");
            ClearInputs();
            LoadDataGrid();
        }

        private void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(RID.Text, out var id))
            {
                MessageBox.Show("Please select a valid record to update.");
                return;
            }

            var req = new ServiceRequest
            {
                RequestID = id,
                RequesterName = RN.Text.Trim(),
                ServiceType = ST.Text.Trim(),
                RequestDate = dateTimePicker1.Value,
                Detail = DT.Text.Trim(),
                Contact = CT.Text.Trim(),
                Status = STT.Text.Trim()
            };

            if (!_db.Update(req, out var error))
            {
                MessageBox.Show($"Update failed: {error}");
                return;
            }

            MessageBox.Show("Updated successfully.");
            ClearInputs();
            LoadDataGrid();
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(RID.Text, out var id))
            {
                MessageBox.Show("Please select a valid record to delete.");
                return;
            }

            var confirm = MessageBox.Show("Delete selected record?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm != DialogResult.Yes) return;

            if (!_db.Delete(id, out var error))
            {
                MessageBox.Show($"Delete failed: {error}");
                return;
            }

            MessageBox.Show("Deleted successfully.");
            ClearInputs();
            LoadDataGrid();
        }

        private void ClearInputs()
        {
            RID.Text = string.Empty;
            RN.Text = string.Empty;
            ST.Text = string.Empty;
            dateTimePicker1.Value = DateTime.Now;
            DT.Text = string.Empty;
            CT.Text = string.Empty;
            STT.Text = string.Empty;
        }
    }
}
