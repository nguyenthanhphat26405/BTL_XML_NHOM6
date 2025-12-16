using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CuoiKyXML
{
    public partial class QLHoaDon : Form
    {
        public QLHoaDon()
        {
            InitializeComponent();
            LoadBills();
            this.btnLammoi.Click += BtnLammoi_Click;
            this.btnXuat.Click += BtnXuat_Click;
            this.btnTimkiem.Click += BtnTimkiem_Click;
        }

        // bridge for designer (Unicode method names)
        private void quảnLýPhòngToolStripMenuItem_Click(object sender, EventArgs e) => quanLyPhongToolStripMenuItem_Click(sender, e);
        private void quanLyPhongToolStripMenuItem_Click(object sender, EventArgs e)
        {
            NavigationHelper.Navigate<QLPhong>(this);
        }

        private void quảnLýKháchTrọToolStripMenuItem_Click(object sender, EventArgs e) => quanLyKhachTroToolStripMenuItem_Click(sender, e);
        private void quanLyKhachTroToolStripMenuItem_Click(object sender, EventArgs e)
        {
            NavigationHelper.Navigate<QLKhach>(this);
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void quảnLýHợpĐồngToolStripMenuItem_Click(object sender, EventArgs e) => quanLyHopDongToolStripMenuItem_Click(sender, e);
        private void quanLyHopDongToolStripMenuItem_Click(object sender, EventArgs e)
        {
            NavigationHelper.Navigate<QLHopDong>(this);
        }

        private void báoCáoToolStripMenuItem_Click(object sender, EventArgs e) => baoCaoToolStripMenuItem_Click(sender, e);
        private void baoCaoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = DatabaseHelper.GetAllBills();
                bool ok = ExportHelper.ExportDataTableToCsv(dt, "Bills.csv");
                if (ok)
                    MessageBox.Show("Xuat danh sach hoa don ra file CSV thanh cong.", "Hoan tat", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Loi khi xuat hoa don:\n" + ex.Message, "Loi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadBills()
        {
            try
            {
                DataTable dt = DatabaseHelper.GetAllBills();
                this.dataGridView1.DataSource = dt;
                this.dataGridView1.AutoResizeColumns();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Loi khi tai danh sach hoa don:\n" + ex.Message, "Loi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnLammoi_Click(object sender, EventArgs e)
        {
            LoadBills();
        }

        private void BtnXuat_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = this.dataGridView1.DataSource as DataTable;
                if (dt == null)
                {
                    dt = new DataTable("Export");
                    foreach (DataGridViewColumn col in this.dataGridView1.Columns)
                    {
                        dt.Columns.Add(col.HeaderText ?? col.Name);
                    }
                    foreach (DataGridViewRow row in this.dataGridView1.Rows)
                    {
                        if (row.IsNewRow) continue;
                        var cells = new object[dt.Columns.Count];
                        for (int i = 0; i < dt.Columns.Count; i++)
                        {
                            cells[i] = row.Cells[i].Value ?? string.Empty;
                        }
                        dt.Rows.Add(cells);
                    }
                }

                bool ok = ExportHelper.ExportDataTableToExcelXml(dt, "DanhSachHoaDon.xml");
                if (ok) MessageBox.Show("Xuat hoa don ra file Excel (XML) thanh cong.", "Hoan tat", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Loi khi xuat hoa don:\n" + ex.Message, "Loi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnTimkiem_Click(object sender, EventArgs e)
        {
            try
            {
                string keyword = txtMaphong.Text.Trim();
                if (string.IsNullOrEmpty(keyword))
                {
                    LoadBills();
                    return;
                }

                DataTable dt = DatabaseHelper.GetAllBills();
                string safe = keyword.Replace("'", "''");
                bool isNumber = safe.All(char.IsDigit);

                // Nếu nhập số -> ưu tiên tìm đúng BillID
                if (isNumber && dt.Columns.Contains("BillID"))
                {
                    DataView dvBill = dt.DefaultView;
                    dvBill.RowFilter = string.Format("Convert(BillID, 'System.Int32') = {0}", safe);
                    DataTable filteredBill = dvBill.ToTable();
                    if (filteredBill.Rows.Count == 0)
                    {
                        MessageBox.Show("Không tìm thấy mã hóa đơn này.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    dataGridView1.DataSource = filteredBill;
                    return;
                }

                List<string> filters = new List<string>();

                if (dt.Columns.Contains("RoomCode"))
                {
                    string alt = safe;
                    if (isNumber && !safe.StartsWith("P", StringComparison.OrdinalIgnoreCase))
                        alt = "P" + safe;
                    filters.Add(string.Format("RoomCode = '{0}' OR RoomCode = '{1}' OR RoomCode LIKE '%{0}%' OR RoomCode LIKE '%{1}%'", safe, alt.Replace("'", "''")));
                }
                if (dt.Columns.Contains("BillID"))
                {
                    if (isNumber)
                        filters.Add(string.Format("Convert(BillID, 'System.Int32') = {0}", safe));
                    filters.Add(string.Format("Convert(BillID, 'System.String') LIKE '%{0}%'", safe));
                }
                if (dt.Columns.Contains("Month"))
                {
                    if (isNumber)
                        filters.Add(string.Format("Convert(Month, 'System.Int32') = {0}", safe));
                    filters.Add(string.Format("Convert(Month, 'System.String') LIKE '%{0}%'", safe));
                }
                if (dt.Columns.Contains("Year"))
                {
                    if (isNumber)
                        filters.Add(string.Format("Convert(Year, 'System.Int32') = {0}", safe));
                    filters.Add(string.Format("Convert(Year, 'System.String') LIKE '%{0}%'", safe));
                }

                if (filters.Count == 0)
                {
                    dataGridView1.DataSource = dt;
                    return;
                }

                DataView dv = dt.DefaultView;
                dv.RowFilter = string.Join(" OR ", filters);
                DataTable filtered = dv.ToTable();
                if (filtered.Rows.Count == 0)
                {
                    MessageBox.Show("Khong tim thay hoa don phu hop.", "Thong bao", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                dataGridView1.DataSource = filtered;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Loi khi tim kiem hoa don:\n" + ex.Message, "Loi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
