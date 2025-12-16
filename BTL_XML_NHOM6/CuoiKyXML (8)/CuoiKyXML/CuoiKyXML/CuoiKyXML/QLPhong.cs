using System;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace CuoiKyXML
{
    public partial class QLPhong : Form
    {
        public QLPhong()
        {
            InitializeComponent();
            this.Load += QLPhong_Load;
            btnLammoi.Click += btnLammoi_Click;
            btnTim.Click += btnTim_Click;
            // wire the 'Tình trạng phòng' button (named button18 in designer)
            this.button18.Click += button18_Click;
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void quảnLýKháchTrọToolStripMenuItem_Click(object sender, EventArgs e)
        {
            NavigationHelper.Navigate<QLKhach>(this);
        }

        private void quảnLýHoáĐơnToolStripMenuItem_Click(object sender, EventArgs e)
        {
            NavigationHelper.Navigate<QLHoaDon>(this);
        }

        private void quảnLýHợpĐồngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            NavigationHelper.Navigate<QLHopDong>(this);
        }

        private void quảnLýPhòngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                LoadRooms();
                MessageBox.Show("Đã làm mới danh sách phòng.", "Hoàn tất", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách phòng:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void báoCáoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            NavigationHelper.Navigate<ThongKe>(this);
        }

        private void QLPhong_Load(object sender, EventArgs e)
        {
            try
            {
                LoadRooms();
                ccbTinhtrang.Items.Clear();
                ccbTinhtrang.Items.AddRange(new string[] { "Trống", "Đang sử dụng" });
                if (ccbTinhtrang.Items.Count > 0) ccbTinhtrang.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu phòng:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadRooms()
        {
            var dt = DatabaseHelper.GetAllRooms();
            dataGridView1.DataSource = dt;
            dataGridView1.AutoResizeColumns();
        }

        private void btnLammoi_Click(object sender, EventArgs e)
        {
            LoadRooms();
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            try
            {
                string keyword = txtMaphong.Text.Trim();
                if (string.IsNullOrEmpty(keyword))
                {
                    LoadRooms();
                    return;
                }

                var dt = DatabaseHelper.GetAllRooms();
                string safe = keyword.Replace("'", "''");

                DataView dv = dt.DefaultView;

                // Nếu người dùng nhập số => ưu tiên so khớp chính xác RoomID hoặc RoomCode = P{số}
                if (safe.All(char.IsDigit))
                {
                    string pCode = "P" + safe;
                    dv.RowFilter = string.Format(
                        "Convert(RoomID, 'System.Int32') = {0} OR RoomCode = '{1}' OR RoomCode = '{2}'",
                        safe, pCode.Replace("'", "''"), safe);
                }
                else
                {
                    // chuỗi khác => so khớp chính xác mã phòng, sau đó mới LIKE
                    dv.RowFilter = string.Format(
                        "RoomCode = '{0}' OR RoomCode LIKE '%{0}%'",
                        safe);
                }

                DataTable filtered = dv.ToTable();

                if (filtered.Rows.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy phòng phù hợp.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                dataGridView1.DataSource = filtered;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tìm phòng:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Designer wires panel17.Paint; keep stub to avoid missing method errors
        private void panel17_Paint(object sender, PaintEventArgs e)
        {
        }

        private void button18_Click(object sender, EventArgs e)
        {
            try
            {
                // if TinhTrang is already open, bring it to front
                foreach (Form f in Application.OpenForms)
                {
                    if (f is TinhTrang)
                    {
                        f.BringToFront();
                        f.Activate();
                        return;
                    }
                }

                TinhTrang tt = new TinhTrang();
                tt.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi mở Tình trạng phòng:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
