
using ClosedXML.Excel;
using QuanLyBanHang.Data;
using System.Data;

namespace QuanLyBanHang.Forms
{
    partial class frmHoaDon
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            groupBox1 = new GroupBox();
            dgvHoaDon = new DataGridView();
            ID = new DataGridViewTextBoxColumn();
            NhanVien = new DataGridViewTextBoxColumn();
            KhachHang = new DataGridViewTextBoxColumn();
            TongTien = new DataGridViewTextBoxColumn();
            NgayLap = new DataGridViewTextBoxColumn();
            ChiTiet = new DataGridViewLinkColumn();
            btnLapHoaDon = new Button();
            btnInHoaDon = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnThoat = new Button();
            btnTimKiem = new Button();
            btnXuat = new Button();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHoaDon).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(dgvHoaDon);
            groupBox1.Location = new Point(20, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1328, 285);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Danh sách hoá đơn";
            // 
            // dgvHoaDon
            // 
            dgvHoaDon.AllowUserToAddRows = false;
            dgvHoaDon.AllowUserToDeleteRows = false;
            dgvHoaDon.AllowUserToResizeRows = false;
            dgvHoaDon.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHoaDon.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHoaDon.Columns.AddRange(new DataGridViewColumn[] { ID, NhanVien, KhachHang, TongTien, NgayLap, ChiTiet });
            dgvHoaDon.Location = new Point(18, 26);
            dgvHoaDon.Name = "dgvHoaDon";
            dgvHoaDon.RowHeadersWidth = 51;
            dgvHoaDon.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHoaDon.Size = new Size(1303, 253);
            dgvHoaDon.TabIndex = 0;
            dgvHoaDon.CellContentClick += dataGridView_CellContentClick;
            // 
            // ID
            // 
            ID.DataPropertyName = "ID";
            ID.HeaderText = "ID";
            ID.MinimumWidth = 6;
            ID.Name = "ID";
            // 
            // NhanVien
            // 
            NhanVien.DataPropertyName = "NhanVien";
            NhanVien.HeaderText = "Nhân viên";
            NhanVien.MinimumWidth = 6;
            NhanVien.Name = "NhanVien";
            // 
            // KhachHang
            // 
            KhachHang.DataPropertyName = "KhachHang";
            KhachHang.HeaderText = "Khách hàng";
            KhachHang.MinimumWidth = 6;
            KhachHang.Name = "KhachHang";
            // 
            // TongTien
            // 
            TongTien.DataPropertyName = "TongTien";
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.Format = "N2";
            dataGridViewCellStyle3.NullValue = "1000";
            TongTien.DefaultCellStyle = dataGridViewCellStyle3;
            TongTien.HeaderText = "Tổng tiền";
            TongTien.MinimumWidth = 6;
            TongTien.Name = "TongTien";
            // 
            // NgayLap
            // 
            NgayLap.DataPropertyName = "NgayLap";
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle4.Format = "d";
            dataGridViewCellStyle4.NullValue = null;
            NgayLap.DefaultCellStyle = dataGridViewCellStyle4;
            NgayLap.HeaderText = "Ngày lập";
            NgayLap.MinimumWidth = 6;
            NgayLap.Name = "NgayLap";
            // 
            // ChiTiet
            // 
            ChiTiet.DataPropertyName = "ChiTiet";
            ChiTiet.HeaderText = "Chi tiết";
            ChiTiet.MinimumWidth = 6;
            ChiTiet.Name = "ChiTiet";
            ChiTiet.Resizable = DataGridViewTriState.True;
            ChiTiet.SortMode = DataGridViewColumnSortMode.Automatic;
            // 
            // btnLapHoaDon
            // 
            btnLapHoaDon.Location = new Point(64, 367);
            btnLapHoaDon.Name = "btnLapHoaDon";
            btnLapHoaDon.Size = new Size(138, 29);
            btnLapHoaDon.TabIndex = 1;
            btnLapHoaDon.Text = "Lập hoá đơn mới";
            btnLapHoaDon.UseVisualStyleBackColor = true;
            btnLapHoaDon.Click += btnLapHoaDon_Click;
            // 
            // btnInHoaDon
            // 
            btnInHoaDon.Location = new Point(270, 367);
            btnInHoaDon.Name = "btnInHoaDon";
            btnInHoaDon.Size = new Size(94, 29);
            btnInHoaDon.TabIndex = 2;
            btnInHoaDon.Text = "In hoá đơn";
            btnInHoaDon.UseVisualStyleBackColor = true;
            btnInHoaDon.Click += btnInHoaDon_Click;
            // 
            // btnSua
            // 
            btnSua.Location = new Point(510, 367);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(94, 29);
            btnSua.TabIndex = 3;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(710, 367);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(94, 29);
            btnXoa.TabIndex = 4;
            btnXoa.Text = "Xoá";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnThoat
            // 
            btnThoat.Location = new Point(887, 367);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(94, 29);
            btnThoat.TabIndex = 5;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            btnThoat.Click += btnThoat_Click;
            // 
            // btnTimKiem
            // 
            btnTimKiem.Location = new Point(1061, 367);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(94, 29);
            btnTimKiem.TabIndex = 6;
            btnTimKiem.Text = "Tìm kiếm";
            btnTimKiem.UseVisualStyleBackColor = true;
            btnTimKiem.Click += btnTimKiem_Click;
            // 
            // btnXuat
            // 
            btnXuat.Location = new Point(1228, 367);
            btnXuat.Name = "btnXuat";
            btnXuat.Size = new Size(94, 29);
            btnXuat.TabIndex = 7;
            btnXuat.Text = "Xuất Excel";
            btnXuat.UseVisualStyleBackColor = true;
            btnXuat.Click += btnXuat_Click;
            // 
            // frmHoaDon
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1422, 479);
            Controls.Add(btnXuat);
            Controls.Add(btnTimKiem);
            Controls.Add(btnThoat);
            Controls.Add(btnXoa);
            Controls.Add(btnSua);
            Controls.Add(btnInHoaDon);
            Controls.Add(btnLapHoaDon);
            Controls.Add(groupBox1);
            Name = "frmHoaDon";
            Text = "Hoá đơn";
            groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvHoaDon).EndInit();
            ResumeLayout(false);
        }

        private void btnXuat_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Title = "Xuất dữ liệu Hóa Đơn ra tập tin Excel";
            // ClosedXML hoạt động tốt nhất với định dạng .xlsx mới
            saveFileDialog.Filter = "Tập tin Excel|*.xlsx";
            saveFileDialog.FileName = "HoaDon_ChiTiet_" + DateTime.Now.ToString("dd_MM_yyyy") + ".xlsx";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    // ========================================================
                    // 1. CHUẨN BỊ BẢNG 1: DANH SÁCH HÓA ĐƠN
                    // ========================================================
                    DataTable dtHoaDon = new DataTable();
                    dtHoaDon.Columns.AddRange(new DataColumn[] {
                new DataColumn("ID Hóa Đơn", typeof(int)),
                new DataColumn("ID Nhân Viên", typeof(int)),
                new DataColumn("Tên Nhân Viên", typeof(string)),
                new DataColumn("ID Khách Hàng", typeof(int)),
                new DataColumn("Tên Khách Hàng", typeof(string)),
                new DataColumn("Ngày Lập", typeof(DateTime)),
                new DataColumn("Ghi Chú", typeof(string)),
                new DataColumn("Tổng Tiền", typeof(double))
            });

                    // Lấy dữ liệu từ DB và map sang class DanhSachHoaDon của bạn
                    var dsHoaDon = context.HoaDon.Select(h => new DanhSachHoaDon
                    {
                        ID = h.ID,
                        NhanVienID = h.NhanVienID,
                        HoVaTenNhanVien = h.NhanVien.HoVaTen, // Lấy tên NV từ bảng NhanVien
                        KhachHangID = h.KhachHangID,
                        HoVaTenKhachHang = h.KhachHang.HoVaTen, // Lấy tên KH từ bảng KhachHang
                        NgayLap = h.NgayLap,
                        GhiChuHoaDon = h.GhiChuHoaDon,
                        // Tự động tính tổng tiền của hóa đơn dựa trên số lượng * đơn giá của các chi tiết
                        TongTienHoaDon = h.HoaDon_ChiTiet.Sum(ct => (double)(ct.SoLuongBan * ct.DonGiaBan))
                    }).ToList();

                    // Đổ danh sách vừa lấy được vào DataTable
                    foreach (var hd in dsHoaDon)
                    {
                        dtHoaDon.Rows.Add(hd.ID, hd.NhanVienID, hd.HoVaTenNhanVien, hd.KhachHangID, hd.HoVaTenKhachHang, hd.NgayLap, hd.GhiChuHoaDon ?? "", hd.TongTienHoaDon ?? 0);
                    }


                    // ========================================================
                    // 2. CHUẨN BỊ BẢNG 2: CHI TIẾT HÓA ĐƠN
                    // ========================================================
                    DataTable dtChiTiet = new DataTable();
                    dtChiTiet.Columns.AddRange(new DataColumn[] {
                new DataColumn("ID Chi Tiết", typeof(int)),
                new DataColumn("ID Hóa Đơn", typeof(int)),
                new DataColumn("ID Sản Phẩm", typeof(int)),
                new DataColumn("Tên Sản Phẩm", typeof(string)),
                new DataColumn("Số Lượng Bán", typeof(short)),
                new DataColumn("Đơn Giá Bán", typeof(int)),
                new DataColumn("Thành Tiền", typeof(int))
            });

                    // Lấy dữ liệu từ DB và map sang class DanhSachHoaDon_ChiTiet
                    var dsChiTiet = context.HoaDon_ChiTiet.Select(ct => new DanhSachHoaDon_ChiTiet
                    {
                        ID = ct.ID,
                        HoaDonID = ct.HoaDonID,
                        SanPhamID = ct.SanPhamID,
                        TenSanPham = ct.SanPham.TenSanPham, // Lấy tên SP từ bảng SanPham
                        SoLuongBan = ct.SoLuongBan,
                        DonGiaBan = ct.DonGiaBan,
                        ThanhTien = ct.SoLuongBan * ct.DonGiaBan // Tính thành tiền
                    }).ToList();

                    // Đổ danh sách vào DataTable
                    foreach (var ct in dsChiTiet)
                    {
                        dtChiTiet.Rows.Add(ct.ID, ct.HoaDonID, ct.SanPhamID, ct.TenSanPham, ct.SoLuongBan, ct.DonGiaBan, ct.ThanhTien);
                    }


                    // ========================================================
                    // 3. XUẤT RA EXCEL BẰNG CLOSEDXML
                    // ========================================================
                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        // Thêm bảng 1 vào Sheet 1
                        var sheet1 = wb.Worksheets.Add(dtHoaDon, "HoaDon");
                        sheet1.Columns().AdjustToContents(); // Tự động kéo giãn độ rộng cột cho vừa với chữ

                        // Thêm bảng 2 vào Sheet 2
                        var sheet2 = wb.Worksheets.Add(dtChiTiet, "ChiTietHoaDon");
                        sheet2.Columns().AdjustToContents();

                        // Lưu file lại
                        wb.SaveAs(saveFileDialog.FileName);
                        MessageBox.Show("Đã xuất thành công 2 sheet ra tập tin Excel.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xuất Excel: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void btnInHoaDon_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void dataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            throw new NotImplementedException();
        }

        #endregion

        private GroupBox groupBox1;
        private DataGridView dgvHoaDon;
        private Button btnLapHoaDon;
        private Button btnInHoaDon;
        private Button btnSua;
        private Button btnXoa;
        private Button btnThoat;
        private Button btnTimKiem;
        private Button btnXuat;
        private DataGridViewTextBoxColumn ID;
        private DataGridViewTextBoxColumn NhanVien;
        private DataGridViewTextBoxColumn KhachHang;
        private DataGridViewTextBoxColumn TongTien;
        private DataGridViewTextBoxColumn NgayLap;
        private DataGridViewLinkColumn ChiTiet;
    }
}