namespace QuanLySinhVienDepApp.GUI
{
    partial class FormQuanLyKhoa
    {
        private System.ComponentModel.IContainer components = null;

        private DataGridView dgvKhoa;
        private TextBox txtTenKhoa;
        private TextBox txtNamThanhLap;
        private TextBox txtTongSoGV;
        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private Button btnLamMoi;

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
            dgvKhoa = new DataGridView();
            txtTenKhoa = new TextBox();
            txtNamThanhLap = new TextBox();
            txtTongSoGV = new TextBox();
            btnThem = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnLamMoi = new Button();

            var lblTenKhoa = new Label { Text = "Tên khoa", Location = new Point(20, 23), AutoSize = true };
            var lblNam = new Label { Text = "Năm thành lập", Location = new Point(20, 58), AutoSize = true };
            var lblGV = new Label { Text = "Tổng số GV", Location = new Point(20, 93), AutoSize = true };

            txtTenKhoa.Location = new Point(135, 20);
            txtTenKhoa.Size = new Size(240, 27);

            txtNamThanhLap.Location = new Point(135, 55);
            txtNamThanhLap.Size = new Size(240, 27);

            txtTongSoGV.Location = new Point(135, 90);
            txtTongSoGV.Size = new Size(240, 27);

            btnThem.Text = "Thêm";
            btnThem.Location = new Point(410, 20);
            btnThem.Size = new Size(100, 32);
            btnThem.Click += btnThem_Click;

            btnSua.Text = "Sửa";
            btnSua.Location = new Point(525, 20);
            btnSua.Size = new Size(100, 32);
            btnSua.Click += btnSua_Click;

            btnXoa.Text = "Xóa";
            btnXoa.Location = new Point(410, 62);
            btnXoa.Size = new Size(100, 32);
            btnXoa.Click += btnXoa_Click;

            btnLamMoi.Text = "Làm mới";
            btnLamMoi.Location = new Point(525, 62);
            btnLamMoi.Size = new Size(100, 32);
            btnLamMoi.Click += btnLamMoi_Click;

            dgvKhoa.Location = new Point(20, 140);
            dgvKhoa.Size = new Size(740, 280);
            dgvKhoa.ReadOnly = true;
            dgvKhoa.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvKhoa.MultiSelect = false;
            dgvKhoa.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            ClientSize = new Size(780, 440);
            Text = "Quản lý khoa";
            StartPosition = FormStartPosition.CenterScreen;

            Controls.AddRange(new Control[]
            {
                lblTenKhoa, txtTenKhoa,
                lblNam, txtNamThanhLap,
                lblGV, txtTongSoGV,
                btnThem, btnSua, btnXoa, btnLamMoi,
                dgvKhoa
            });
        }
    }
}