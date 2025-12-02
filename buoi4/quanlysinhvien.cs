using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace buoi4
{
    public partial class quanlysinhvien : Form
    {
        public quanlysinhvien()
        {
            InitializeComponent();

            // Wire events
            btnthemsua.Click += btnthemsua_Click;
            btnxoa.Click += btnxoa_Click;
            dataGridView1.CellClick += dataGridView1_CellClick;

            // Initialize counts
            UpdateGenderCounts();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void btnthemsua_Click(object sender, EventArgs e)
        {
            // Validate inputs
            var ma = txtmasv.Text?.Trim();
            var hoten = txthoten.Text?.Trim();
            var dtbText = txtdtb.Text?.Trim();
            var chuyennganh = cbchuyennganh.SelectedItem != null ? cbchuyennganh.SelectedItem.ToString() : string.Empty;
            var gioitinh = rdnam.Checked ? "Nam" : (rdnu.Checked ? "Nữ" : string.Empty);

            if (string.IsNullOrEmpty(ma))
            {
                MessageBox.Show("Bạn phải nhập mã sinh viên.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtmasv.Focus();
                return;
            }

            if (string.IsNullOrEmpty(hoten))
            {
                MessageBox.Show("Bạn phải nhập họ tên.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txthoten.Focus();
                return;
            }

            double dtb;
            if (!double.TryParse(dtbText, out dtb))
            {
                MessageBox.Show("Điểm trung bình phải là số.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtdtb.Focus();
                return;
            }

            // If a row is selected, perform edit
            if (dataGridView1.CurrentRow != null && dataGridView1.CurrentRow.Selected)
            {
                var row = dataGridView1.CurrentRow;
                row.Cells[0].Value = ma;
                row.Cells[1].Value = hoten;
                row.Cells[2].Value = gioitinh;
                row.Cells[3].Value = dtb.ToString("0.##");
                row.Cells[4].Value = chuyennganh;
            }
            else
            {
                // Add new row
                dataGridView1.Rows.Add(ma, hoten, gioitinh, dtb.ToString("0.##"), chuyennganh);
            }

            UpdateGenderCounts();
            ClearInputFields();
        }

        private void btnxoa_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null || !dataGridView1.CurrentRow.Selected)
            {
                MessageBox.Show("Vui lòng chọn một sinh viên để xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var confirm = MessageBox.Show("Bạn có chắc muốn xóa sinh viên này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                dataGridView1.Rows.RemoveAt(dataGridView1.CurrentRow.Index);
                UpdateGenderCounts();
                ClearInputFields();
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dataGridView1.Rows[e.RowIndex];

            txtmasv.Text = row.Cells[0].Value?.ToString();
            txthoten.Text = row.Cells[1].Value?.ToString();
            var gioitinh = row.Cells[2].Value?.ToString();
            if (gioitinh == "Nam")
            {
                rdnam.Checked = true;
            }
            else if (gioitinh == "Nữ")
            {
                rdnu.Checked = true;
            }
            else
            {
                rdnam.Checked = rdnu.Checked = false;
            }

            txtdtb.Text = row.Cells[3].Value?.ToString();

            var cn = row.Cells[4].Value?.ToString();
            if (!string.IsNullOrEmpty(cn))
            {
                cbchuyennganh.SelectedItem = cn;
            }
            else
            {
                cbchuyennganh.SelectedIndex = -1;
            }

            // select the row so edit/delete work
            row.Selected = true;
        }

        private void UpdateGenderCounts()
        {
            int nam = 0, nu = 0;
            foreach (DataGridViewRow r in dataGridView1.Rows)
            {
                var g = r.Cells[2].Value?.ToString();
                if (string.Equals(g, "Nam", StringComparison.OrdinalIgnoreCase)) nam++;
                else if (string.Equals(g, "Nữ", StringComparison.OrdinalIgnoreCase) || string.Equals(g, "Nu", StringComparison.OrdinalIgnoreCase)) nu++;
            }

            txtsvnam.Text = nam.ToString();
            txtsvnu.Text = nu.ToString();
        }

        private void ClearInputFields()
        {
            txtmasv.Clear();
            txthoten.Clear();
            txtdtb.Clear();
            rdnam.Checked = false;
            rdnu.Checked = false;
            cbchuyennganh.SelectedIndex = -1;

            // clear selection in grid
            dataGridView1.ClearSelection();
        }
    }
}
