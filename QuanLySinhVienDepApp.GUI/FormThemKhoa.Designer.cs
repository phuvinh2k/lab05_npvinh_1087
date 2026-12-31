namespace QuanLySinhVienDepApp.GUI
{
    partial class FormThemKhoa
    {
        private System.ComponentModel.IContainer components = null;

        private TextBox txtTenKhoa;
        private TextBox txtNamThanhLap;
        private TextBox txtTongSoGV;
        private Button btnLuu;
        private Button btnHuy;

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
            txtTenKhoa = new TextBox();
            txtNamThanhLap = new TextBox();
            txtTongSoGV = new TextBox();
            btnLuu = new Button();
            btnHuy = new Button();

            var lblTenKhoa = new Label { Text = "Tên khoa", Location = new Point(20, 23), AutoSize = true };
            var lblNam = new Label { Text = "Năm thành lập", Location = new Point(20, 63), AutoSize = true };
            var lblGV = new Label { Text = "Tổng số GV", Location = new Point(20, 103), AutoSize = true };

            txtTenKhoa.Location = new Point(135, 20);
            txtTenKhoa.Size = new Size(240, 27);

            txtNamThanhLap.Location = new Point(135, 60);
            txtNamThanhLap.Size = new Size(240, 27);

            txtTongSoGV.Location = new Point(135, 100);
            txtTongSoGV.Size = new Size(240, 27);

            btnLuu.Text = "Lưu";
            btnLuu.Location = new Point(135, 150);
            btnLuu.Size = new Size(105, 34);
            btnLuu.Click += btnLuu_Click;

            btnHuy.Text = "Hủy";
            btnHuy.Location = new Point(270, 150);
            btnHuy.Size = new Size(105, 34);
            btnHuy.Click += btnHuy_Click;

            ClientSize = new Size(405, 210);
            Text = "Thêm khoa";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;

            Controls.AddRange(new Control[]
            {
                lblTenKhoa, txtTenKhoa,
                lblNam, txtNamThanhLap,
                lblGV, txtTongSoGV,
                btnLuu, btnHuy
            });
        }
    }
}