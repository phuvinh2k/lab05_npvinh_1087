namespace QuanLySinhVienDepApp.GUI
{
    partial class FormChinh
    {
        private System.ComponentModel.IContainer components = null;

        private MenuStrip menuStrip1;
        private ToolStripMenuItem mnuTep;
        private ToolStripMenuItem mnuThoat;
        private ToolStripMenuItem mnuDuLieu;
        private ToolStripMenuItem mnuQuanLyKhoa;
        private ToolStripMenuItem mnuTimKiem;

        private Panel pnlHeader;
        private Label lblTieuDe;

        private GroupBox grpThongTin;
        private Label lblMaSV;
        private TextBox txtMaSV;
        private Label lblHoTen;
        private TextBox txtHoTen;
        private Label lblNgaySinh;
        private DateTimePicker dtpNgaySinh;
        private Label lblGioiTinh;
        private RadioButton rdoNam;
        private RadioButton rdoNu;
        private Label lblKhoa;
        private ComboBox cboKhoa;
        private Button btnThemKhoaNhanh;
        private Label lblDiemTB;
        private TextBox txtDiemTB;

        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private Button btnLamMoi;

        private DataGridView dgvSinhVien;

        private StatusStrip statusStrip1;
        private ToolStripStatusLabel lblTrangThai;
        private ToolStripStatusLabel lblTongSinhVien;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            menuStrip1 = new MenuStrip();
            mnuTep = new ToolStripMenuItem();
            mnuThoat = new ToolStripMenuItem();
            mnuDuLieu = new ToolStripMenuItem();
            mnuQuanLyKhoa = new ToolStripMenuItem();
            mnuTimKiem = new ToolStripMenuItem();
            pnlHeader = new Panel();
            lblTieuDe = new Label();
            grpThongTin = new GroupBox();
            lblMaSV = new Label();
            txtMaSV = new TextBox();
            lblHoTen = new Label();
            txtHoTen = new TextBox();
            lblNgaySinh = new Label();
            dtpNgaySinh = new DateTimePicker();
            lblGioiTinh = new Label();
            rdoNam = new RadioButton();
            rdoNu = new RadioButton();
            lblKhoa = new Label();
            cboKhoa = new ComboBox();
            btnThemKhoaNhanh = new Button();
            lblDiemTB = new Label();
            txtDiemTB = new TextBox();
            btnThem = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnLamMoi = new Button();
            dgvSinhVien = new DataGridView();
            statusStrip1 = new StatusStrip();
            lblTrangThai = new ToolStripStatusLabel();
            lblTongSinhVien = new ToolStripStatusLabel();
            menuStrip1.SuspendLayout();
            pnlHeader.SuspendLayout();
            grpThongTin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSinhVien).BeginInit();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { mnuTep, mnuDuLieu });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1050, 28);
            menuStrip1.TabIndex = 4;
            // 
            // mnuTep
            // 
            mnuTep.DropDownItems.AddRange(new ToolStripItem[] { mnuThoat });
            mnuTep.Name = "mnuTep";
            mnuTep.Size = new Size(48, 24);
            mnuTep.Text = "Tệp";
            // 
            // mnuThoat
            // 
            mnuThoat.Name = "mnuThoat";
            mnuThoat.Size = new Size(32, 19);
            mnuThoat.Text = "Thoát";
            mnuThoat.Click += mnuThoat_Click;
            // 
            // mnuDuLieu
            // 
            mnuDuLieu.DropDownItems.AddRange(new ToolStripItem[] { mnuQuanLyKhoa, mnuTimKiem });
            mnuDuLieu.Name = "mnuDuLieu";
            mnuDuLieu.Size = new Size(71, 24);
            mnuDuLieu.Text = "Dữ liệu";
            // 
            // mnuQuanLyKhoa
            // 
            mnuQuanLyKhoa.Name = "mnuQuanLyKhoa";
            mnuQuanLyKhoa.Size = new Size(214, 26);
            mnuQuanLyKhoa.Text = "Quản lý khoa";
            mnuQuanLyKhoa.Click += mnuQuanLyKhoa_Click;
            // 
            // mnuTimKiem
            // 
            mnuTimKiem.Name = "mnuTimKiem";
            mnuTimKiem.Size = new Size(214, 26);
            mnuTimKiem.Text = "Tìm kiếm sinh viên";
            mnuTimKiem.Click += mnuTimKiem_Click;
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(224, 236, 252);
            pnlHeader.Controls.Add(lblTieuDe);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 28);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1050, 68);
            pnlHeader.TabIndex = 2;
            // 
            // lblTieuDe
            // 
            lblTieuDe.Dock = DockStyle.Fill;
            lblTieuDe.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTieuDe.ForeColor = Color.FromArgb(14, 58, 122);
            lblTieuDe.Location = new Point(0, 0);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(1050, 68);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "QUẢN LÝ THÔNG TIN SINH VIÊN";
            lblTieuDe.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // grpThongTin
            // 
            grpThongTin.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            grpThongTin.Controls.Add(lblMaSV);
            grpThongTin.Controls.Add(txtMaSV);
            grpThongTin.Controls.Add(lblHoTen);
            grpThongTin.Controls.Add(txtHoTen);
            grpThongTin.Controls.Add(lblNgaySinh);
            grpThongTin.Controls.Add(dtpNgaySinh);
            grpThongTin.Controls.Add(lblGioiTinh);
            grpThongTin.Controls.Add(rdoNam);
            grpThongTin.Controls.Add(rdoNu);
            grpThongTin.Controls.Add(lblKhoa);
            grpThongTin.Controls.Add(cboKhoa);
            grpThongTin.Controls.Add(btnThemKhoaNhanh);
            grpThongTin.Controls.Add(lblDiemTB);
            grpThongTin.Controls.Add(txtDiemTB);
            grpThongTin.Controls.Add(btnThem);
            grpThongTin.Controls.Add(btnSua);
            grpThongTin.Controls.Add(btnXoa);
            grpThongTin.Controls.Add(btnLamMoi);
            grpThongTin.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grpThongTin.Location = new Point(14, 102);
            grpThongTin.Name = "grpThongTin";
            grpThongTin.Size = new Size(278, 452);
            grpThongTin.TabIndex = 0;
            grpThongTin.TabStop = false;
            grpThongTin.Text = "Thông Tin Sinh Viên";
            // 
            // lblMaSV
            // 
            lblMaSV.Font = new Font("Segoe UI", 9F);
            lblMaSV.Location = new Point(16, 28);
            lblMaSV.Name = "lblMaSV";
            lblMaSV.Size = new Size(100, 20);
            lblMaSV.TabIndex = 0;
            lblMaSV.Text = "Mã Số SV:";
            // 
            // txtMaSV
            // 
            txtMaSV.Font = new Font("Segoe UI", 9.5F);
            txtMaSV.Location = new Point(16, 50);
            txtMaSV.Name = "txtMaSV";
            txtMaSV.Size = new Size(244, 29);
            txtMaSV.TabIndex = 1;
            // 
            // lblHoTen
            // 
            lblHoTen.Font = new Font("Segoe UI", 9F);
            lblHoTen.Location = new Point(16, 86);
            lblHoTen.Name = "lblHoTen";
            lblHoTen.Size = new Size(100, 20);
            lblHoTen.TabIndex = 2;
            lblHoTen.Text = "Họ Tên:";
            // 
            // txtHoTen
            // 
            txtHoTen.Font = new Font("Segoe UI", 9.5F);
            txtHoTen.Location = new Point(16, 108);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new Size(244, 29);
            txtHoTen.TabIndex = 3;
            // 
            // lblNgaySinh
            // 
            lblNgaySinh.Font = new Font("Segoe UI", 9F);
            lblNgaySinh.Location = new Point(16, 144);
            lblNgaySinh.Name = "lblNgaySinh";
            lblNgaySinh.Size = new Size(100, 20);
            lblNgaySinh.TabIndex = 4;
            lblNgaySinh.Text = "Ngày sinh:";
            // 
            // dtpNgaySinh
            // 
            dtpNgaySinh.Font = new Font("Segoe UI", 9.5F);
            dtpNgaySinh.Format = DateTimePickerFormat.Short;
            dtpNgaySinh.Location = new Point(16, 166);
            dtpNgaySinh.Name = "dtpNgaySinh";
            dtpNgaySinh.Size = new Size(244, 29);
            dtpNgaySinh.TabIndex = 5;
            // 
            // lblGioiTinh
            // 
            lblGioiTinh.Font = new Font("Segoe UI", 9F);
            lblGioiTinh.Location = new Point(16, 202);
            lblGioiTinh.Name = "lblGioiTinh";
            lblGioiTinh.Size = new Size(100, 20);
            lblGioiTinh.TabIndex = 6;
            lblGioiTinh.Text = "Giới tính:";
            // 
            // rdoNam
            // 
            rdoNam.Font = new Font("Segoe UI", 9.5F);
            rdoNam.Location = new Point(16, 224);
            rdoNam.Name = "rdoNam";
            rdoNam.Size = new Size(68, 24);
            rdoNam.TabIndex = 7;
            rdoNam.Text = "Nam";
            // 
            // rdoNu
            // 
            rdoNu.Font = new Font("Segoe UI", 9.5F);
            rdoNu.Location = new Point(92, 224);
            rdoNu.Name = "rdoNu";
            rdoNu.Size = new Size(68, 24);
            rdoNu.TabIndex = 8;
            rdoNu.Text = "Nữ";
            // 
            // lblKhoa
            // 
            lblKhoa.Font = new Font("Segoe UI", 9F);
            lblKhoa.Location = new Point(16, 256);
            lblKhoa.Name = "lblKhoa";
            lblKhoa.Size = new Size(100, 20);
            lblKhoa.TabIndex = 9;
            lblKhoa.Text = "Khoa:";
            // 
            // cboKhoa
            // 
            cboKhoa.DropDownStyle = ComboBoxStyle.DropDownList;
            cboKhoa.Font = new Font("Segoe UI", 9.5F);
            cboKhoa.Location = new Point(16, 278);
            cboKhoa.Name = "cboKhoa";
            cboKhoa.Size = new Size(202, 29);
            cboKhoa.TabIndex = 10;
            // 
            // btnThemKhoaNhanh
            // 
            btnThemKhoaNhanh.BackColor = Color.FromArgb(242, 183, 5);
            btnThemKhoaNhanh.FlatAppearance.BorderSize = 0;
            btnThemKhoaNhanh.FlatStyle = FlatStyle.Flat;
            btnThemKhoaNhanh.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnThemKhoaNhanh.ForeColor = Color.Black;
            btnThemKhoaNhanh.Location = new Point(224, 278);
            btnThemKhoaNhanh.Name = "btnThemKhoaNhanh";
            btnThemKhoaNhanh.Size = new Size(36, 28);
            btnThemKhoaNhanh.TabIndex = 11;
            btnThemKhoaNhanh.Text = "+";
            btnThemKhoaNhanh.UseVisualStyleBackColor = false;
            btnThemKhoaNhanh.Click += btnThemKhoaNhanh_Click;
            // 
            // lblDiemTB
            // 
            lblDiemTB.Font = new Font("Segoe UI", 9F);
            lblDiemTB.Location = new Point(16, 314);
            lblDiemTB.Name = "lblDiemTB";
            lblDiemTB.Size = new Size(100, 20);
            lblDiemTB.TabIndex = 12;
            lblDiemTB.Text = "Điểm TB:";
            // 
            // txtDiemTB
            // 
            txtDiemTB.Font = new Font("Segoe UI", 9.5F);
            txtDiemTB.Location = new Point(16, 336);
            txtDiemTB.Name = "txtDiemTB";
            txtDiemTB.Size = new Size(125, 29);
            txtDiemTB.TabIndex = 13;
            // 
            // btnThem
            // 
            btnThem.BackColor = Color.FromArgb(25, 135, 84);
            btnThem.FlatAppearance.BorderSize = 0;
            btnThem.FlatStyle = FlatStyle.Flat;
            btnThem.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnThem.ForeColor = Color.White;
            btnThem.Location = new Point(16, 378);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(116, 34);
            btnThem.TabIndex = 14;
            btnThem.Text = "+ Thêm";
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += btnThem_Click;
            // 
            // btnSua
            // 
            btnSua.BackColor = Color.FromArgb(13, 110, 253);
            btnSua.FlatAppearance.BorderSize = 0;
            btnSua.FlatStyle = FlatStyle.Flat;
            btnSua.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnSua.ForeColor = Color.White;
            btnSua.Location = new Point(144, 378);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(116, 34);
            btnSua.TabIndex = 15;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = false;
            btnSua.Click += btnSua_Click;
            // 
            // btnXoa
            // 
            btnXoa.BackColor = Color.FromArgb(220, 53, 69);
            btnXoa.FlatAppearance.BorderSize = 0;
            btnXoa.FlatStyle = FlatStyle.Flat;
            btnXoa.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnXoa.ForeColor = Color.White;
            btnXoa.Location = new Point(16, 416);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(116, 30);
            btnXoa.TabIndex = 16;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = false;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnLamMoi
            // 
            btnLamMoi.BackColor = Color.FromArgb(108, 117, 125);
            btnLamMoi.FlatAppearance.BorderSize = 0;
            btnLamMoi.FlatStyle = FlatStyle.Flat;
            btnLamMoi.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnLamMoi.ForeColor = Color.White;
            btnLamMoi.Location = new Point(144, 416);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(116, 30);
            btnLamMoi.TabIndex = 17;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = false;
            btnLamMoi.Click += btnLamMoi_Click;
            // 
            // dgvSinhVien
            // 
            dgvSinhVien.AllowUserToAddRows = false;
            dgvSinhVien.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvSinhVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSinhVien.BackgroundColor = Color.White;
            dgvSinhVien.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(16, 68, 145);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvSinhVien.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvSinhVien.ColumnHeadersHeight = 36;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9.5F);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(13, 110, 253);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvSinhVien.DefaultCellStyle = dataGridViewCellStyle2;
            dgvSinhVien.EnableHeadersVisualStyles = false;
            dgvSinhVien.Location = new Point(302, 102);
            dgvSinhVien.MultiSelect = false;
            dgvSinhVien.Name = "dgvSinhVien";
            dgvSinhVien.ReadOnly = true;
            dgvSinhVien.RowHeadersVisible = false;
            dgvSinhVien.RowHeadersWidth = 51;
            dgvSinhVien.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSinhVien.Size = new Size(734, 452);
            dgvSinhVien.TabIndex = 1;
            // 
            // statusStrip1
            // 
            statusStrip1.BackColor = Color.FromArgb(240, 242, 245);
            statusStrip1.ImageScalingSize = new Size(20, 20);
            statusStrip1.Items.AddRange(new ToolStripItem[] { lblTrangThai, lblTongSinhVien });
            statusStrip1.Location = new Point(0, 558);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(1050, 26);
            statusStrip1.TabIndex = 3;
            // 
            // lblTrangThai
            // 
            lblTrangThai.Name = "lblTrangThai";
            lblTrangThai.Size = new Size(897, 20);
            lblTrangThai.Spring = true;
            lblTrangThai.Text = "Sẵn sàng";
            lblTrangThai.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblTongSinhVien
            // 
            lblTongSinhVien.Name = "lblTongSinhVien";
            lblTongSinhVien.Size = new Size(138, 20);
            lblTongSinhVien.Text = "Tổng số sinh viên: 0";
            // 
            // FormChinh
            // 
            BackColor = Color.FromArgb(245, 247, 250);
            ClientSize = new Size(1050, 584);
            Controls.Add(grpThongTin);
            Controls.Add(dgvSinhVien);
            Controls.Add(pnlHeader);
            Controls.Add(statusStrip1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            MinimumSize = new Size(880, 540);
            Name = "FormChinh";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản Lý Sinh Viên";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            pnlHeader.ResumeLayout(false);
            grpThongTin.ResumeLayout(false);
            grpThongTin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSinhVien).EndInit();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}