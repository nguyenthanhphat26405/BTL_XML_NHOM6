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
    public partial class QLHopDong : Form
    {
        public QLHopDong()
        {
            InitializeComponent();
            this.Load += QLHopDong_Load;
            btnXuat.Click += btnXuat_Click;
            btnThem.Click += btnThem_Click;
            btnLammoi.Click += btnLammoi_Click;
            btnTimkiem.Click += btnTimkiem_Click;
            btnXuatXml.Click += btnXuatXml_Click;
        }

        private void quanLyPhongToolStripMenuItem_Click(object sender, EventArgs e)
        {
            NavigationHelper.Navigate<QLPhong>(this);
        }

        private void quanLyKhachTroToolStripMenuItem_Click(object sender, EventArgs e)
        {
            NavigationHelper.Navigate<QLKhach>(this);
        }

        private void quanLyHoaDonToolStripMenuItem_Click(object sender, EventArgs e)
        {
            NavigationHelper.Navigate<QLHoaDon>(this);
        }

        private void QLHopDong_Load(object sender, EventArgs e)
        {
            try
            {
                LoadContracts();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Loi khi hien thi hop dong:\n" + ex.Message, "Loi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadContracts()
        {
            DataTable dt = DatabaseHelper.GetAllContracts();
            dataGridView1.DataSource = dt;
            dataGridView1.AutoResizeColumns();
        }

        private void btnXuat_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = DatabaseHelper.GetAllContracts();
                bool ok = ExportHelper.ExportDataTableToCsv(dt, "Contracts.csv");
                if (ok)
                    MessageBox.Show("Xuat hop dong ra CSV thanh cong.", "Hoan tat", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Loi khi xuat hop dong:\n" + ex.Message, "Loi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXuatXml_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = GetGridContractsAsDataTable();
                if (string.IsNullOrWhiteSpace(dt.TableName))
                    dt.TableName = "Contracts";

                bool ok = ExportHelper.ExportDataTableToXml(dt, "Contracts.xml");
                if (ok)
                    MessageBox.Show("Xuat hop dong ra file XML thanh cong.", "Hoan tat", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Loi khi xuat hop dong ra XML:\n" + ex.Message, "Loi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLammoi_Click(object sender, EventArgs e)
        {
            ClearForm();
            LoadContracts();
        }

        private void btnTimkiem_Click(object sender, EventArgs e)
        {
            try
            {
                string search = txtMahopdong.Text.Trim();
                if (string.IsNullOrEmpty(search))
                {
                    LoadContracts();
                    return;
                }

                DataTable dt = DatabaseHelper.GetAllContracts();
                string safe = search.Replace("'", "''");
                bool isNumber = safe.All(char.IsDigit);
                List<string> filters = new List<string>();

                if (dt.Columns.Contains("ContractID"))
                {
                    if (isNumber)
                        filters.Add(string.Format("Convert(ContractID, 'System.Int32') = {0}", safe));
                    filters.Add(string.Format("Convert(ContractID, 'System.String') LIKE '%{0}%'", safe));
                }
                if (dt.Columns.Contains("RoomCode"))
                {
                    string alt = safe;
                    if (isNumber && !safe.StartsWith("P", StringComparison.OrdinalIgnoreCase))
                        alt = "P" + safe;
                    filters.Add(string.Format("RoomCode = '{0}' OR RoomCode = '{1}' OR RoomCode LIKE '%{0}%' OR RoomCode LIKE '%{1}%'", safe, alt.Replace("'", "''")));
                }

                if (filters.Count == 0)
                {
                    dataGridView1.DataSource = dt;
                    return;
                }

                DataView dv = dt.DefaultView;
                dv.RowFilter = string.Join(" OR ", filters);
                DataTable filtered = dv.ToTable();
                if (string.IsNullOrWhiteSpace(filtered.TableName)) filtered.TableName = "Contracts";
                if (filtered.Rows.Count == 0)
                {
                    MessageBox.Show("Khong tim thay hop dong phu hop.", "Thong bao", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                dataGridView1.DataSource = filtered;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Loi khi tim kiem hop dong:\n" + ex.Message, "Loi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearForm()
        {
            txtMahopdong.Clear();
            txtGiaphong.Clear();
            txtGiadien.Clear();
            txtGianuoc.Clear();
            txtGiavesinh.Clear();
            txtGiaxe.Clear();
            txtBatdau.Clear();
            txtHieuluc.Clear();
        }

        private int ParseIntOrZero(string text)
        {
            if (int.TryParse(text, out int value))
                return value;
            return 0;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                string roomInput = txtMahopdong.Text.Trim();
                if (string.IsNullOrWhiteSpace(roomInput))
                {
                    MessageBox.Show("Vui long nhap ma phong de tao hop dong.", "Thong bao", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int roomID;
                if (int.TryParse(roomInput, out int parsedId))
                {
                    roomID = parsedId;
                    DataRow roomById = DatabaseHelper.GetRoomById(roomID);
                    if (roomById == null)
                    {
                        MessageBox.Show("Phong nay khong ton tai. Vui long nhap RoomID hoac RoomCode hop le (vd: P101).", "Thong bao", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }
                else
                {
                    DataRow room = DatabaseHelper.GetRoomByCode(roomInput);
                    if (room == null || room["RoomID"] == DBNull.Value)
                    {
                        MessageBox.Show("Khong tim thay ma phong nay.", "Thong bao", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    roomID = Convert.ToInt32(room["RoomID"]);
                }

                DateTime startDate = DateTime.Today;
                if (!string.IsNullOrWhiteSpace(txtBatdau.Text) && !DateTime.TryParse(txtBatdau.Text, out startDate))
                {
                    MessageBox.Show("Ngay bat dau khong hop le. Vui long nhap lai (vd: 2024-12-31).", "Thong bao", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int priceRoom = ParseIntOrZero(txtGiaphong.Text);
                if (priceRoom <= 0)
                {
                    MessageBox.Show("Vui long nhap gia phong hop le.", "Thong bao", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                int priceElectric = ParseIntOrZero(txtGiadien.Text);
                int priceWater = ParseIntOrZero(txtGianuoc.Text);
                // map đúng theo nhãn: vệ sinh -> cleaning, ô còn lại -> internet/xe
                int priceCleaning = ParseIntOrZero(txtGiavesinh.Text);
                int priceInternet = ParseIntOrZero(txtGiaxe.Text);

                DatabaseHelper.InsertContract(roomID, startDate, priceRoom, priceElectric, priceWater, priceInternet, priceCleaning);
                MessageBox.Show("Them hop dong thanh cong.", "Hoan tat", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
                LoadContracts();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Loi khi them hop dong:\n" + ex.Message, "Loi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private DataTable GetGridContractsAsDataTable()
        {
            DataTable dt = dataGridView1.DataSource as DataTable;
            if (dt != null)
            {
                DataTable copy = dt.Copy();
                if (string.IsNullOrWhiteSpace(copy.TableName))
                    copy.TableName = "Contracts";
                return copy;
            }

            DataTable table = new DataTable("Contracts");
            foreach (DataGridViewColumn col in dataGridView1.Columns)
            {
                table.Columns.Add(col.HeaderText ?? col.Name);
            }

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.IsNewRow) continue;
                object[] values = new object[table.Columns.Count];
                for (int i = 0; i < table.Columns.Count; i++)
                {
                    values[i] = row.Cells[i].Value ?? string.Empty;
                }
                table.Rows.Add(values);
            }

            return table;
        }

        private void baoCaoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = DatabaseHelper.GetAllContracts();
                bool ok = ExportHelper.ExportDataTableToCsv(dt, "Contracts.csv");
                if (ok)
                    MessageBox.Show("Xuat danh sach hop dong ra file CSV thanh cong.", "Hoan tat", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Loi khi xuat hop dong:\n" + ex.Message, "Loi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
