namespace QuanLyBanHang.Forms
{
    partial class frmHangSanXuat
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
            groupBox2 = new GroupBox();
            dgvHangSanXuat = new DataGridView();
            colID = new DataGridViewTextBoxColumn();
            TenHangSanXuat = new DataGridViewTextBoxColumn();
            grpHangSanXuat = new GroupBox();
            btnThoat = new Button();
            btnLuu = new Button();
            btnHuyBo = new Button();
            btnXoa = new Button();
            btnSua = new Button();
            btnThem = new Button();
            label1 = new Label();
            txtTenHang = new TextBox();
            btnXuat = new Button();
            btnNhap = new Button();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHangSanXuat).BeginInit();
            grpHangSanXuat.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(dgvHangSanXuat);
            groupBox2.Location = new Point(25, 219);
            groupBox2.Margin = new Padding(3, 4, 3, 4);
            groupBox2.Name = "groupBox2";
            groupBox2.Padding = new Padding(3, 4, 3, 4);
            groupBox2.Size = new Size(875, 340);
            groupBox2.TabIndex = 3;
            groupBox2.TabStop = false;
            groupBox2.Text = "Danh Sach Hang San Xuat";
            // 
            // dgvHangSanXuat
            // 
            dgvHangSanXuat.AllowUserToAddRows = false;
            dgvHangSanXuat.AllowUserToDeleteRows = false;
            dgvHangSanXuat.AllowUserToResizeColumns = false;
            dgvHangSanXuat.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHangSanXuat.CellBorderStyle = DataGridViewCellBorderStyle.None;
            dgvHangSanXuat.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHangSanXuat.Columns.AddRange(new DataGridViewColumn[] { colID, TenHangSanXuat });
            dgvHangSanXuat.Dock = DockStyle.Fill;
            dgvHangSanXuat.Location = new Point(3, 24);
            dgvHangSanXuat.Margin = new Padding(3, 4, 3, 4);
            dgvHangSanXuat.MultiSelect = false;
            dgvHangSanXuat.Name = "dgvHangSanXuat";
            dgvHangSanXuat.RowHeadersWidth = 51;
            dgvHangSanXuat.Size = new Size(869, 312);
            dgvHangSanXuat.TabIndex = 0;
            // 
            // colID
            // 
            colID.DataPropertyName = "colID";
            colID.HeaderText = "ID";
            colID.MinimumWidth = 6;
            colID.Name = "colID";
            // 
            // TenHangSanXuat
            // 
            TenHangSanXuat.DataPropertyName = "TenHangSanXuat";
            TenHangSanXuat.HeaderText = "Tên hãng sản xuất";
            TenHangSanXuat.MinimumWidth = 6;
            TenHangSanXuat.Name = "TenHangSanXuat";
            // 
            // grpHangSanXuat
            // 
            grpHangSanXuat.Controls.Add(btnXuat);
            grpHangSanXuat.Controls.Add(btnNhap);
            grpHangSanXuat.Controls.Add(btnThoat);
            grpHangSanXuat.Controls.Add(btnLuu);
            grpHangSanXuat.Controls.Add(btnHuyBo);
            grpHangSanXuat.Controls.Add(btnXoa);
            grpHangSanXuat.Controls.Add(btnSua);
            grpHangSanXuat.Controls.Add(btnThem);
            grpHangSanXuat.Controls.Add(label1);
            grpHangSanXuat.Controls.Add(txtTenHang);
            grpHangSanXuat.Location = new Point(14, 43);
            grpHangSanXuat.Margin = new Padding(3, 4, 3, 4);
            grpHangSanXuat.Name = "grpHangSanXuat";
            grpHangSanXuat.Padding = new Padding(3, 4, 3, 4);
            grpHangSanXuat.Size = new Size(887, 133);
            grpHangSanXuat.TabIndex = 2;
            grpHangSanXuat.TabStop = false;
            grpHangSanXuat.Text = "Thông tin hãng sản xuất";
            grpHangSanXuat.Enter += grpHangSanXuat_Enter;
            // 
            // btnThoat
            // 
            btnThoat.Location = new Point(792, 77);
            btnThoat.Margin = new Padding(3, 4, 3, 4);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(86, 31);
            btnThoat.TabIndex = 6;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            btnThoat.Click += btnThoat_Click;
            // 
            // btnLuu
            // 
            btnLuu.ForeColor = Color.Lime;
            btnLuu.Location = new Point(574, 77);
            btnLuu.Margin = new Padding(3, 4, 3, 4);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(86, 31);
            btnLuu.TabIndex = 5;
            btnLuu.Text = "Luu";
            btnLuu.UseVisualStyleBackColor = true;
            btnLuu.Click += btnLuu_Click;
            // 
            // btnHuyBo
            // 
            btnHuyBo.ForeColor = Color.FromArgb(192, 64, 0);
            btnHuyBo.Location = new Point(679, 77);
            btnHuyBo.Margin = new Padding(3, 4, 3, 4);
            btnHuyBo.Name = "btnHuyBo";
            btnHuyBo.Size = new Size(86, 31);
            btnHuyBo.TabIndex = 5;
            btnHuyBo.Text = "Huỷ";
            btnHuyBo.UseVisualStyleBackColor = true;
            btnHuyBo.Click += btnHuyBo_Click;
            // 
            // btnXoa
            // 
            btnXoa.ForeColor = Color.Red;
            btnXoa.Location = new Point(470, 77);
            btnXoa.Margin = new Padding(3, 4, 3, 4);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(86, 31);
            btnXoa.TabIndex = 4;
            btnXoa.Text = "Xoá";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnSua
            // 
            btnSua.Location = new Point(360, 77);
            btnSua.Margin = new Padding(3, 4, 3, 4);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(86, 31);
            btnSua.TabIndex = 3;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            // 
            // btnThem
            // 
            btnThem.Location = new Point(249, 77);
            btnThem.Margin = new Padding(3, 4, 3, 4);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(86, 31);
            btnThem.TabIndex = 2;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(39, 33);
            label1.Name = "label1";
            label1.Size = new Size(127, 20);
            label1.TabIndex = 1;
            label1.Text = "Tên hãng sản xuất";
            // 
            // txtTenHang
            // 
            txtTenHang.Location = new Point(172, 30);
            txtTenHang.Margin = new Padding(3, 4, 3, 4);
            txtTenHang.Name = "txtTenHang";
            txtTenHang.Size = new Size(471, 27);
            txtTenHang.TabIndex = 0;
            // 
            // btnXuat
            // 
            btnXuat.Location = new Point(139, 79);
            btnXuat.Name = "btnXuat";
            btnXuat.Size = new Size(94, 29);
            btnXuat.TabIndex = 10;
            btnXuat.Text = "Xuất excel";
            btnXuat.UseVisualStyleBackColor = true;
            btnXuat.Click += btnXuat_Click;
            // 
            // btnNhap
            // 
            btnNhap.Location = new Point(39, 79);
            btnNhap.Name = "btnNhap";
            btnNhap.Size = new Size(94, 29);
            btnNhap.TabIndex = 9;
            btnNhap.Text = "Nhập ";
            btnNhap.UseVisualStyleBackColor = true;
            btnNhap.Click += btnNhap_Click;
            // 
            // frmHangSanXuat
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(991, 600);
            Controls.Add(groupBox2);
            Controls.Add(grpHangSanXuat);
            Margin = new Padding(3, 4, 3, 4);
            Name = "frmHangSanXuat";
            Text = "Hang San Xuat";
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvHangSanXuat).EndInit();
            grpHangSanXuat.ResumeLayout(false);
            grpHangSanXuat.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox2;
        private DataGridView dgvHangSanXuat;
        private GroupBox grpHangSanXuat;
        private Button btnThoat;
        private Button btnLuu;
        private Button btnHuyBo;
        private Button btnXoa;
        private Button btnSua;
        private Button btnThem;
        private Label label1;
        private TextBox txtTenHang;
        private DataGridViewTextBoxColumn colID;
        private DataGridViewTextBoxColumn TenHangSanXuat;
        private Button btnXuat;
        private Button btnNhap;
    }
}