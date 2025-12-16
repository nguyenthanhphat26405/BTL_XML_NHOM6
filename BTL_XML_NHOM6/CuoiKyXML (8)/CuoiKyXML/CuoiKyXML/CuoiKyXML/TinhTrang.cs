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
    public partial class TinhTrang : Form
    {
        public TinhTrang()
        {
            InitializeComponent();
            this.quảnLýPhòngToolStripMenuItem.Click += quảnLýPhòngToolStripMenuItem_Click;
        }

        private void TinhTrang_Load(object sender, EventArgs e)
        {

        }

        private void panel12_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel11_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button11_Click(object sender, EventArgs e)
        {
            NavigationHelper.Navigate<QLPhong>(this);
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

        private void quảnLýHợpĐồngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            NavigationHelper.Navigate<QLHopDong>(this);
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
            NavigationHelper.Navigate<ThongKe>(this);
        }

        private void btn101_Click(object sender, EventArgs e)
        {
            NavigationHelper.Navigate<P101>(this);
        }

        private void btn102_Click(object sender, EventArgs e)
        {
            NavigationHelper.Navigate<P102>(this);
        }

        private void btn103_Click(object sender, EventArgs e)
        {
            NavigationHelper.Navigate<P103>(this);
        }

        private void btn105_Click(object sender, EventArgs e)
        {
            NavigationHelper.Navigate<P105>(this);
        }

        private void btn106_Click(object sender, EventArgs e)
        {
            NavigationHelper.Navigate<P106>(this);
        }
    }
}
