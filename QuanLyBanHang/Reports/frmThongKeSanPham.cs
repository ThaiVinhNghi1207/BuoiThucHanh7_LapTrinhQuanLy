using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms; // Đảm bảo đã cài ReportViewerCore.WinForms
using QuanLyBanHang.Data;

namespace QuanLyBanHang.Reports
{
    public partial class frmThongKeSanPham : Form
    {
        QLBHDbContext context = new QLBHDbContext();
        QLBHDataSet.DanhSachSanPhamDataTable danhSachSanPhamDataTable = new QLBHDataSet.DanhSachSanPhamDataTable();

        public frmThongKeSanPham()
        {
            InitializeComponent();
        }

        private void frmThongKeSanPham_Load(object sender, EventArgs e)
        {
            try
            {
                // 1. Lấy dữ liệu từ Context
                var danhSachSanPham = context.SanPham.Select(r => new
                {
                    r.ID,
                    r.HangSanXuatID,
                    TenHangSanXuat = r.HangSanXuat.TenHangSanXuat,
                    r.LoaiSanPhamID,
                    TenLoai = r.LoaiSanPham.TenLoai,
                    r.TenSanPham,
                    r.DonGia,
                    r.SoLuong,
                    r.HinhAnh,
                    r.MoTa
                }).ToList();

                // 2. Đổ vào DataTable của DataSet
                danhSachSanPhamDataTable.Clear();
                foreach (var row in danhSachSanPham)
                {
                    danhSachSanPhamDataTable.AddDanhSachSanPhamRow(
                        row.ID, row.HangSanXuatID, row.TenHangSanXuat,
                        row.LoaiSanPhamID, row.TenLoai, row.TenSanPham,
                        row.DonGia, row.SoLuong, row.HinhAnh, row.MoTa);
                }

                // 3. Cấu hình ReportDataSource
                ReportDataSource reportDataSource = new ReportDataSource();
                reportDataSource.Name = "DanhSachSanPham"; // Tên này phải TRÙNG với tên Dataset trong file .rdlc
                reportDataSource.Value = (DataTable)danhSachSanPhamDataTable;

                // 4. Thiết lập ReportViewer
                reportViewer.LocalReport.DataSources.Clear();
                reportViewer.LocalReport.DataSources.Add(reportDataSource);

                // Đường dẫn động linh hoạt hơn
                string reportPath = Path.Combine(Application.StartupPath, "Reports", "rptThongKeSanPham.rdlc");

                // Nếu chạy trong lúc code (Debug), file có thể nằm ở thư mục gốc project
                if (!File.Exists(reportPath))
                {
                    reportPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "Reports", "rptThongKeSanPham.rdlc");
                }

                reportViewer.LocalReport.ReportPath = reportPath;

                // 5. Hiển thị
                reportViewer.SetDisplayMode(Microsoft.Reporting.WinForms.DisplayMode.PrintLayout);
                reportViewer.ZoomMode = Microsoft.Reporting.WinForms.ZoomMode.Percent;
                reportViewer.ZoomPercent = 100;

                reportViewer.RefreshReport();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hiển thị báo cáo: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}