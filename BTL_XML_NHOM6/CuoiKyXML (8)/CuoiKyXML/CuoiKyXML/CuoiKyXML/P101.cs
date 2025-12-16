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
    public partial class P101 : Form
    {
        private string maPhong = "P101";
        private int roomID = 0;
        private int currentCustomerID = 0;

        public P101()
        {
            InitializeComponent();
        }

        private void P101_Load(object sender, EventArgs e)
        {
            // Khởi tạo ComboBox tình trạng
            cbbTinhtrang.Items.Add("Trống");
            cbbTinhtrang.Items.Add("Đang sử dụng");
            cbbTinhtrang.Items.Add("Đang sửa chữa");

            // Load dữ liệu từ Database
            LoadRoomData();
            LoadContractData();
            LoadCustomersInRoom();
            SetupDataGridView();
        }

        private void SetupDataGridView()
        {
            dgvThongTin.AutoGenerateColumns = true;
        }

        private void LoadRoomData()
        {
            try
            {
                DataRow room = DatabaseHelper.GetRoomByCode(maPhong);
                if (room != null)
                {
                    roomID = Convert.ToInt32(room["RoomID"]);
                    cbbTinhtrang.Text = room["Status"].ToString();
                }
                else
                {
                    MessageBox.Show("Không tìm thấy phòng " + maPhong, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi load dữ liệu phòng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadContractData()
        {
            try
            {
                if (roomID > 0)
                {
                    DataRow contract = DatabaseHelper.GetContractByRoomID(roomID);
                    if (contract != null)
                    {
                        txtGiaphong.Text = contract["PriceRoom"].ToString();
                        txtGiadien.Text = contract["PriceElectric"].ToString();
                        txtGianuoc.Text = contract["PriceWater"].ToString();
                        txtVesinh.Text = contract["PriceCleaning"].ToString();
                        txtGuixe.Text = contract["PriceInternet"].ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi load hợp đồng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadCustomersInRoom()
        {
            try
            {
                if (roomID > 0)
                {
                    DataTable dt = DatabaseHelper.GetRoomCustomers(roomID);
                    if (dt.Rows.Count > 0)
                    {
                        DataRow customer = dt.Rows[0]; // Lấy khách đầu tiên
                        txtHoten.Text = customer["FullName"].ToString();
                        if (customer["BirthYear"] != DBNull.Value)
                            nudNamsinh.Value = Convert.ToInt32(customer["BirthYear"]);
                        txtSdt.Text = customer["Phone"] != DBNull.Value ? customer["Phone"].ToString() : "";
                        txtCccd.Text = customer["CCCD"] != DBNull.Value ? customer["CCCD"].ToString() : "";
                        txtQuequan.Text = customer["Address"] != DBNull.Value ? customer["Address"].ToString() : "";
                        txtLoaixe.Text = customer["VehicleType"] != DBNull.Value ? customer["VehicleType"].ToString() : "";
                        txtBienso.Text = customer["VehiclePlate"] != DBNull.Value ? customer["VehiclePlate"].ToString() : "";
                        currentCustomerID = Convert.ToInt32(customer["CustomerID"]);
                        nudSoluong.Value = dt.Rows.Count;
                        nudLuongxe.Value = dt.Rows.Count; // Giả sử mỗi người có 1 xe
                    }
                    else
                    {
                        ClearCustomerFields();
                    }

                    dgvThongTin.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi load khách thuê: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearCustomerFields()
        {
            txtHoten.Clear();
            nudNamsinh.Value = 1990;
            txtSdt.Clear();
            txtCccd.Clear();
            txtQuequan.Clear();
            txtLoaixe.Clear();
            txtBienso.Clear();
            nudSoluong.Value = 0;
            nudLuongxe.Value = 0;
            currentCustomerID = 0;
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                if (roomID == 0)
                {
                    MessageBox.Show("Không tìm thấy phòng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Cập nhật trạng thái phòng
                DatabaseHelper.UpdateRoomStatus(maPhong, cbbTinhtrang.Text);

                // Lưu hợp đồng (nếu có thay đổi giá)
                if (!string.IsNullOrWhiteSpace(txtGiaphong.Text))
                {
                    int priceRoom = int.TryParse(txtGiaphong.Text, out int pr) ? pr : 0;
                    int priceElectric = int.TryParse(txtGiadien.Text, out int pe) ? pe : 0;
                    int priceWater = int.TryParse(txtGianuoc.Text, out int pw) ? pw : 0;
                    int priceInternet = int.TryParse(txtGuixe.Text, out int pi) ? pi : 0;
                    int priceCleaning = int.TryParse(txtVesinh.Text, out int pc) ? pc : 0;

                    if (priceRoom > 0)
                    {
                        DatabaseHelper.InsertContract(roomID, DateTime.Now, priceRoom, priceElectric, priceWater, priceInternet, priceCleaning);
                    }
                }

                MessageBox.Show("Lưu thông tin phòng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadRoomData();
                LoadContractData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                if (currentCustomerID == 0)
                {
                    MessageBox.Show("Không có khách thuê để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult result = MessageBox.Show(
                    "Bạn có chắc chắn muốn xóa khách thuê này khỏi phòng?",
                    "Xác nhận",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    DatabaseHelper.RemoveCustomerFromRoom(roomID, currentCustomerID);
                    MessageBox.Show("Xóa khách thuê thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearCustomerFields();
                    LoadCustomersInRoom();
                    LoadRoomData(); // Cập nhật lại trạng thái phòng
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
