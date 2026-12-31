namespace QuanLySinhVienDepApp.GUI
{
    partial class FormTimKiemSinhVien
    {
        private System.ComponentModel.IContainer components = null;

        private TextBox txtTuKhoa;
        private ComboBox cboKhoa;
        private NumericUpDown numDiemTu;
        private NumericUpDown numDiemDen;
        private CheckBox chkBaoGomChuaCoDiem;
        private Button btnTimKiem;
        private Button btnDatLai;
        private DataGridView dgvKetQua;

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
            txtTuKhoa = new TextBox();
            cboKhoa = new ComboBox();
            numDiemTu = new NumericUpDown();
            numDiemDen = new NumericUpDown();
            chkBaoGomChuaCoDiem = new CheckBox();
            btnTimKiem = new Button();
            btnDatLai = new Button();
            dgvKetQua = new DataGridView();

            ((System.ComponentModel.ISupportInitialize)numDiemTu).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numDiemDen).BeginInit();

            var lblTuKhoa = new Label { Text = "Từ khóa", Location = new Point(20, 23), AutoSize = true };
            var lblKhoa = new Label { Text = "Khoa", Location = new Point(320, 23), AutoSize = true };
            var lblDiemTu = new Label { Text = "Điểm từ", Location = new Point(20, 63), AutoSize = true };
            var lblDiemDen = new Label { Text = "Điểm đến", Location = new Point(215, 63), AutoSize = true };

            txtTuKhoa.Location = new Point(90, 20);
            txtTuKhoa.Size = new Size(205, 27);

            cboKhoa.Location = new Point(370, 20);
            cboKhoa.Size = new Size(220, 28);
            cboKhoa.DropDownStyle = ComboBoxStyle.DropDownList;

            numDiemTu.Location = new Point(90, 60);
            numDiemTu.Size = new Size(100, 27);
            numDiemTu.DecimalPlaces = 2;
            numDiemTu.Increment = 0.5M;
            numDiemTu.Minimum = 0;
            numDiemTu.Maximum = 10;

            numDiemDen.Location = new Point(285, 60);
            numDiemDen.Size = new Size(100, 27);
            numDiemDen.DecimalPlaces = 2;
            numDiemDen.Increment = 0.5M;
            numDiemDen.Minimum = 0;
            numDiemDen.Maximum = 10;
            numDiemDen.Value = 10;

            chkBaoGomChuaCoDiem.Text = "Bao gồm SV chưa có điểm";
            chkBaoGomChuaCoDiem.Location = new Point(405, 62);
            chkBaoGomChuaCoDiem.AutoSize = true;

            btnTimKiem.Text = "Tìm kiếm";
            btnTimKiem.Location = new Point(620, 20);
            btnTimKiem.Size = new Size(110, 32);
            btnTimKiem.Click += btnTimKiem_Click;

            btnDatLai.Text = "Đặt lại";
            btnDatLai.Location = new Point(620, 60);
            btnDatLai.Size = new Size(110, 32);
            btnDatLai.Click += btnDatLai_Click;

            dgvKetQua.Location = new Point(20, 112);
            dgvKetQua.Size = new Size(710, 310);
            dgvKetQua.ReadOnly = true;
            dgvKetQua.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvKetQua.MultiSelect = false;
            dgvKetQua.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            ClientSize = new Size(750, 445);
            Text = "Tìm kiếm sinh viên";
            StartPosition = FormStartPosition.CenterScreen;

            Controls.AddRange(new Control[]
            {
                lblTuKhoa, txtTuKhoa,
                lblKhoa, cboKhoa,
                lblDiemTu, numDiemTu,
                lblDiemDen, numDiemDen,
                chkBaoGomChuaCoDiem,
                btnTimKiem, btnDatLai,
                dgvKetQua
            });

            ((System.ComponentModel.ISupportInitialize)numDiemTu).EndInit();
            ((System.ComponentModel.ISupportInitialize)numDiemDen).EndInit();
        }
    }
}