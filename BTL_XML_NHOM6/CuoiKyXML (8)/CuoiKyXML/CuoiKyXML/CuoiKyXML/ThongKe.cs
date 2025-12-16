using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CuoiKyXML
{
    public partial class ThongKe : Form
    {
        public ThongKe()
        {
            InitializeComponent();
            // initialize controls and events
            // ensure numeric ranges are valid before assigning Value
            try
            {
                this.nudThang.Minimum = 1;
                this.nudThang.Maximum = 12;
            }
            catch { }
            try
            {
                this.nudNam.Minimum = 2000;
                this.nudNam.Maximum = DateTime.Now.Year + 5;
            }
            catch { }

            this.Load += ThongKe_Load;
            this.nudThang.ValueChanged += Nud_ValueChanged;
            this.nudNam.ValueChanged += Nud_ValueChanged;
        }

        private void quảnLýHợpĐồngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            NavigationHelper.Navigate<QLHopDong>(this);
        }
        private void quảnLýPhòngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            NavigationHelper.Navigate<QLPhong>(this);
        }
        private void quảnLýKháchTrọToolStripMenuItem_Click(object sender, EventArgs e)
        {
            NavigationHelper.Navigate<QLKhach>(this);
        }
        private void quảnLýHoáĐơnToolStripMenuItem_Click(object sender, EventArgs e)
        {
            NavigationHelper.Navigate<QLHoaDon>(this);
        }

        private void ThongKe_Load(object sender, EventArgs e)
        {
            // default to current month/year (safe because we set ranges in ctor)
            try
            {
                this.nudNam.Value = Math.Min(Math.Max(this.nudNam.Minimum, DateTime.Now.Year), this.nudNam.Maximum);
            }
            catch { this.nudNam.Value = DateTime.Now.Year; }
            try
            {
                this.nudThang.Value = Math.Min(Math.Max(this.nudThang.Minimum, DateTime.Now.Month), this.nudThang.Maximum);
            }
            catch { this.nudThang.Value = DateTime.Now.Month; }

            LoadStatistics();
        }

        private void Nud_ValueChanged(object sender, EventArgs e)
        {
            LoadStatistics();
        }

        private void LoadStatistics()
        {
            try
            {
                int month = Convert.ToInt32(this.nudThang.Value);
                int year = Convert.ToInt32(this.nudNam.Value);

                var dt = DatabaseHelper.ExecuteDataTable(
                    "SELECT * FROM v_BillDetail WHERE Month = @Month AND Year = @Year ORDER BY RoomCode",
                    CommandType.Text,
                    new SqlParameter("@Month", month),
                    new SqlParameter("@Year", year)
                );

                this.dataGridView1.DataSource = dt;
                this.dataGridView1.AutoResizeColumns();

                // compute totals
                long total = 0;
                foreach (DataRow r in dt.Rows)
                {
                    if (r["TotalAmount"] != DBNull.Value)
                    {
                        long v;
                        if (long.TryParse(r["TotalAmount"].ToString(), out v)) total += v;
                    }
                }

                this.lb6.Text = total.ToString("N0"); // monthly total

                // yearly total: sum all records for the year
                var dtYear = DatabaseHelper.ExecuteDataTable(
                    "SELECT TotalAmount FROM v_BillDetail WHERE Year = @Year",
                    CommandType.Text,
                    new SqlParameter("@Year", year)
                );
                long totalYear = 0;
                foreach (DataRow r in dtYear.Rows)
                {
                    if (r["TotalAmount"] != DBNull.Value)
                    {
                        long v;
                        if (long.TryParse(r["TotalAmount"].ToString(), out v)) totalYear += v;
                    }
                }
                this.lb7.Text = totalYear.ToString("N0");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu thống kê:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
