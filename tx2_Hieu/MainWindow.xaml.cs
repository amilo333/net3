using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using tx2_Hieu.Models;

namespace tx2_Hieu
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        
        QlbanHangContext db = new QlbanHangContext();

        //hàm load dữ liệu lên grid view
        public void HienThiDuLieu()
        {
            var query = from sp in db.SanPhams
                        orderby sp.DonGia
                        select new
                        {
                            sp.MaSp,
                            sp.TenSp,
                            sp.MaLoai,
                            sp.DonGia,
                            sp.SoLuong,
                            ThanhTien = sp.DonGia*sp.SoLuong,
                        };
            dgvSanPham.ItemsSource = query.ToList();
        }

        public void HienThiCB()
        {
            var query = from lsp in db.LoaiSanPhams
                        select lsp;
            cbLoai.ItemsSource = query.ToList();
            cbLoai.DisplayMemberPath = "TenLoai";
            cbLoai.SelectedValuePath = "MaLoai";
            cbLoai.SelectedIndex = 0;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            HienThiDuLieu();
            HienThiCB();
        }

        private bool CheckDL()
        {
            string tb = "";
            if (txtMaSP.Text == "" || txtTenSP.Text == "" || txtSoLuong.Text == "" || txtDonGia.Text == "")
            {
                tb += "\n Bạn cần nhập đầy đủ dữ liệu!";
            }

            if (!Regex.IsMatch(txtDonGia.Text, @"\d+")) // Nếu đơn giá nhập vào không phải là số
            {
                tb += "\n Đơn giá nhập vào phải là số!";
            }
            else
            {
                double dg = double.Parse(txtDonGia.Text);
                if (dg < 0)
                {
                    tb += "\n Đơn giá nhập vào phải là số dương!";
                }
            }

            if (!Regex.IsMatch(txtSoLuong.Text, @"\d+"))
            {
                tb += "\n Số lượng nhập vào phải là số!";
            }
            else
            {
                int sl = int.Parse(txtSoLuong.Text);
                if (sl < 0)
                {
                    tb += "\n Số lượng nhập vào phải là số dương!";
                }
            }

            if (tb != "")
            {
                MessageBox.Show(tb, "Thông Báo", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
            return true;
        }


        private void btnThem_Click(object sender, RoutedEventArgs e)
        {
            // Kiểm tra không cho nhập trùng mã sản phẩm
            var query = db.SanPhams.SingleOrDefault(t => t.MaSp.Equals(txtMaSP.Text));
            if (query != null)
            {
                MessageBox.Show("Mã sản phẩm này đã tồn tại!", "Thong Bao");
                HienThiDuLieu();
            }
            else
            {
                try
                {
                    if (CheckDL()) // Nếu DL nhập vào hợp lệ
                    {
                        SanPham spMoi = new SanPham();
                        spMoi.MaSp = txtMaSP.Text;
                        spMoi.TenSp = txtTenSP.Text;
                        spMoi.DonGia = double.Parse(txtDonGia.Text);
                        spMoi.SoLuong = int.Parse(txtSoLuong.Text);

                        LoaiSanPham itemSelected = (LoaiSanPham)cbLoai.SelectedItem;
                        spMoi.MaLoai = itemSelected.MaLoai;

                        db.SanPhams.Add(spMoi);
                        db.SaveChanges(); // Lưu thay đổi vào CSDL

                        MessageBox.Show("Thêm thành công!", "Thong Bao");
                        HienThiDuLieu();
                    }
                }
                catch (Exception e1)
                {
                    MessageBox.Show("Có lỗi khi thêm: " + e1.Message, "Thong Bao");
                }
            }

        }

        private void btnSua_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // xác định 1 sản phẩm cần sửa theo Mã
                var spSua = db.SanPhams.SingleOrDefault(t => t.MaSp.Equals(txtMaSP.Text));
                if (spSua != null)
                {
                    if (CheckDL())
                    {
                        spSua.TenSp = txtTenSP.Text;

                        LoaiSanPham itemSelected = (LoaiSanPham)cbLoai.SelectedItem;
                        spSua.MaLoai = itemSelected.MaLoai;

                        spSua.DonGia = double.Parse(txtDonGia.Text);
                        spSua.SoLuong = int.Parse(txtSoLuong.Text);

                        db.SaveChanges();
                        MessageBox.Show("Sửa thành công!", "Thong Bao");
                        HienThiDuLieu();
                    }
                }
                else
                {
                    MessageBox.Show("Không tìm thấy sản phẩm cần sửa!");
                }
            }
            catch (Exception e1)
            {
                MessageBox.Show("Có lỗi khi sửa: " + e1.Message, "Thong Bao");
            }

        }

        private void btnXoa_Click(object sender, RoutedEventArgs e)
        {
            // Lấy sản phẩm theo mã
            var spXoa = db.SanPhams.SingleOrDefault(t => t.MaSp.Equals(txtMaSP.Text));

            if (spXoa != null)
            {
                MessageBoxResult rs = MessageBox.Show(
                    "Bạn có chắc chắn muốn xóa?",
                    "Thông Báo",
                    MessageBoxButton.YesNo
                );

                if (rs == MessageBoxResult.Yes)
                {
                    db.SanPhams.Remove(spXoa);
                    db.SaveChanges();
                    HienThiDuLieu();
                }
            }
            else
            {
                MessageBox.Show("Không có sản phẩm này để xóa!", "Thông Báo");
            }
        }

        private void btnTim_Click(object sender, RoutedEventArgs e)
        {
            if (cbLoai.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn loại sản phẩm cần tìm!", "Thông Báo");
                return;
            }

            string maloai = cbLoai.SelectedValue.ToString();

            var sp = db.SanPhams
                       .Where(t => t.MaLoai == maloai)
                       .Select(t => new
                       {
                           t.MaSp,
                           t.TenSp,
                           t.MaLoai,
                           t.DonGia,
                           t.SoLuong,
                           ThanhTien = t.SoLuong * t.DonGia
                       })
                       .ToList();

            if (sp.Any())
                dgvSanPham.ItemsSource = sp;
            else
                MessageBox.Show("Không có sản phẩm thuộc loại này!", "Thông Báo");
        }

        private void btnThongKe_Click(object sender, RoutedEventArgs e)
        {
            Window1 window1 = new Window1();
            window1.Show();
        }

        private void dgvSanPham_SelectedCellsChanged(object sender, SelectedCellsChangedEventArgs e)
        {
            if (dgvSanPham.SelectedItem != null)
            {
                try
                {
                    dynamic sp = dgvSanPham.SelectedItem;

                    txtMaSP.Text = sp.MaSp;
                    txtTenSP.Text = sp.TenSp;
                    txtSoLuong.Text = sp.SoLuong.ToString();
                    txtDonGia.Text = sp.DonGia.ToString();

                    cbLoai.SelectedValue = sp.MaLoai;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Có lỗi khi chọn hàng: " + ex.Message, "Thông Báo");
                }
            }
        }
    }
}