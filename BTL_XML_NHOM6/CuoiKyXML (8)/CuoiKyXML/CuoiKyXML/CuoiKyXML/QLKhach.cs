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
    public partial class QLKhach : Form
    {
        private bool isEditing = false;
        private string currentCCCD = "";
        private int currentCustomerID = 0;

        public QLKhach()
        {
            InitializeComponent();
        }

        private void QLKhach_Load(object sender, EventArgs e)
        {
            SetupDataGridView();
            LoadDataToGrid();
        }

        private void SetupDataGridView()
        {
            dataGridView1.AutoGenerateColumns = true;
            dataGridView1.SelectionChanged += DataGridView1_SelectionChanged;
        }

        private void DataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = dataGridView1.SelectedRows[0];
                if (dataGridView1.DataSource is DataTable dt && selectedRow.Index < dt.Rows.Count)
                {
                    DataRow row = dt.Rows[selectedRow.Index];
                    LoadDataToForm(row);
                    if (row["CustomerID"] != DBNull.Value)
                        currentCustomerID = Convert.ToInt32(row["CustomerID"]);
                }
            }
        }

        private void LoadDataToForm(DataRow row)
        {
            if (row == null) return;

            txtHoten.Text = row["FullName"] != DBNull.Value ? row["FullName"].ToString() : "";
            txtNamsinh.Text = row["BirthYear"] != DBNull.Value ? row["BirthYear"].ToString() : "";
            txtSdt.Text = row["Phone"] != DBNull.Value ? row["Phone"].ToString() : "";
            txtCccd.Text = row["CCCD"] != DBNull.Value ? row["CCCD"].ToString() : "";
            txtBiensoxe.Text = row["VehiclePlate"] != DBNull.Value ? row["VehiclePlate"].ToString() : "";
            txtTenxe.Text = row["VehicleType"] != DBNull.Value ? row["VehicleType"].ToString() : "";
            txtQuequan.Text = row["Address"] != DBNull.Value ? row["Address"].ToString() : "";
            currentCCCD = txtCccd.Text;
            isEditing = true;
        }

        private void LoadDataToGrid()
        {
            try
            {
                DataTable dt = DatabaseHelper.GetAllCustomers();
                dataGridView1.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Loi khi load du lieu: " + ex.Message, "Loi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtHoten.Text))
                {
                    MessageBox.Show("Vui long nhap ho ten!", "Thong bao", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int? birthYear = null;
                if (!string.IsNullOrWhiteSpace(txtNamsinh.Text) && int.TryParse(txtNamsinh.Text, out int by))
                {
                    birthYear = by;
                }

                int customerID = DatabaseHelper.InsertCustomer(
                    txtHoten.Text,
                    birthYear,
                    txtSdt.Text,
                    txtCccd.Text,
                    txtQuequan.Text,
                    txtTenxe.Text,
                    txtBiensoxe.Text
                );

                MessageBox.Show("Them khach tro thanh cong!", "Thong bao", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
                LoadDataToGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Loi khi them du lieu: " + ex.Message, "Loi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                if (currentCustomerID == 0)
                {
                    MessageBox.Show("Vui long chon khach tro can sua tu danh sach!", "Thong bao", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtHoten.Text))
                {
                    MessageBox.Show("Vui long nhap ho ten!", "Thong bao", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int? birthYear = null;
                if (!string.IsNullOrWhiteSpace(txtNamsinh.Text) && int.TryParse(txtNamsinh.Text, out int by))
                {
                    birthYear = by;
                }

                DatabaseHelper.UpdateCustomer(
                    currentCustomerID,
                    txtHoten.Text,
                    birthYear,
                    txtSdt.Text,
                    txtCccd.Text,
                    txtQuequan.Text,
                    txtTenxe.Text,
                    txtBiensoxe.Text
                );

                MessageBox.Show("Sua thong tin khach tro thanh cong!", "Thong bao", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
                LoadDataToGrid();
                isEditing = false;
                currentCustomerID = 0;
                currentCCCD = "";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Loi khi sua du lieu: " + ex.Message, "Loi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                if (currentCustomerID == 0)
                {
                    MessageBox.Show("Vui long chon khach tro can xoa tu danh sach!", "Thong bao", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult result = MessageBox.Show(
                    "Ban co chac chan muon xoa khach tro nay?",
                    "Xac nhan",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    DatabaseHelper.DeleteCustomer(currentCustomerID);
                    MessageBox.Show("Xoa khach tro thanh cong!", "Thong bao", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearForm();
                    LoadDataToGrid();
                    isEditing = false;
                    currentCustomerID = 0;
                    currentCCCD = "";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Loi khi xoa du lieu: " + ex.Message, "Loi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTimkiem_Click(object sender, EventArgs e)
        {
            try
            {
                string searchTerm = txtMaphong.Text;
                if (string.IsNullOrWhiteSpace(searchTerm))
                {
                    LoadDataToGrid();
                    return;
                }

                DataTable dt = DatabaseHelper.GetAllCustomers();
                string safe = searchTerm.Replace("'", "''");
                bool isNumber = safe.All(char.IsDigit);

                if (isNumber && dt.Columns.Contains("CustomerID"))
                {
                    // Ưu tiên tìm đúng mã khách (CustomerID)
                    DataView dv = dt.DefaultView;
                    dv.RowFilter = string.Format("Convert(CustomerID, 'System.Int32') = {0}", safe);
                    DataTable filtered = dv.ToTable();
                    if (filtered.Rows.Count == 0)
                    {
                        MessageBox.Show("Không tìm thấy mã khách này.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    dataGridView1.DataSource = filtered;
                    return;
                }

                var filters = new List<string>();
                if (dt.Columns.Contains("CustomerID"))
                    filters.Add(string.Format("Convert(CustomerID, 'System.String') LIKE '%{0}%'", safe));
                if (dt.Columns.Contains("FullName"))
                    filters.Add(string.Format("FullName LIKE '%{0}%'", safe));
                if (dt.Columns.Contains("Phone"))
                    filters.Add(string.Format("Phone LIKE '%{0}%'", safe));
                if (dt.Columns.Contains("CCCD"))
                    filters.Add(string.Format("CCCD LIKE '%{0}%'", safe));
                if (dt.Columns.Contains("Address"))
                    filters.Add(string.Format("Address LIKE '%{0}%'", safe));
                if (dt.Columns.Contains("VehiclePlate"))
                    filters.Add(string.Format("VehiclePlate LIKE '%{0}%'", safe));
                if (dt.Columns.Contains("VehicleType"))
                    filters.Add(string.Format("VehicleType LIKE '%{0}%'", safe));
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

                DataView dvAll = dt.DefaultView;
                dvAll.RowFilter = string.Join(" OR ", filters);
                DataTable filteredAny = dvAll.ToTable();
                if (filteredAny.Rows.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy kết quả!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                dataGridView1.DataSource = filteredAny;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Loi khi tim kiem: " + ex.Message, "Loi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLammoi_Click(object sender, EventArgs e)
        {
            ClearForm();
            LoadDataToGrid();
            isEditing = false;
            currentCCCD = "";
        }

        private void ClearForm()
        {
            txtMaphong.Clear();
            txtHoten.Clear();
            txtNamsinh.Clear();
            txtSdt.Clear();
            txtCccd.Clear();
            txtBiensoxe.Clear();
            txtTenxe.Clear();
            txtQuequan.Clear();
            currentCustomerID = 0;
            currentCCCD = "";
            isEditing = false;
        }

        private DataTable GetGridCustomersAsDataTable()
        {
            DataTable dt = dataGridView1.DataSource as DataTable;
            if (dt != null)
            {
                DataTable copy = dt.Copy();
                if (string.IsNullOrWhiteSpace(copy.TableName))
                    copy.TableName = "Customers";
                return copy;
            }

            DataTable table = new DataTable("Customers");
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

        private void quảnLýPhòngToolStripMenuItem_Click(object sender, EventArgs e) => quanLyPhongToolStripMenuItem_Click(sender, e);
        private void quanLyPhongToolStripMenuItem_Click(object sender, EventArgs e)
        {
            NavigationHelper.Navigate<QLPhong>(this);
        }

        private void quảnLýHoáĐơnToolStripMenuItem_Click(object sender, EventArgs e) => quanLyHoaDonToolStripMenuItem_Click(sender, e);
        private void quanLyHoaDonToolStripMenuItem_Click(object sender, EventArgs e)
        {
            NavigationHelper.Navigate<QLHoaDon>(this);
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
                DataTable dt = DatabaseHelper.GetAllCustomers();
                bool ok = ExportHelper.ExportDataTableToXml(dt, "Customers.xml");
                if (ok)
                    MessageBox.Show("Xuat du lieu khach tro ra XML thanh cong.", "Hoan tat", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Loi khi xuat du lieu khach tro:\n" + ex.Message, "Loi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXuat_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = GetGridCustomersAsDataTable();
                bool ok = ExportHelper.ExportDataTableToXml(dt, "Customers.xml");
                if (ok)
                    MessageBox.Show("Xuat danh sach khach tro ra file XML thanh cong.", "Hoan tat", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Loi khi xuat khach tro:\n" + ex.Message, "Loi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
