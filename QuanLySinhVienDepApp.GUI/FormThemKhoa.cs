using QuanLySinhVien.BLL;

namespace QuanLySinhVienDepApp.GUI
{
    public partial class FormThemKhoa : Form
    {
        private readonly KhoaBLL khoaBLL = new KhoaBLL();

        public FormThemKhoa()
        {
            InitializeComponent();
        }

        private int? ParseNullableInt(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return null;
            return int.TryParse(text.Trim(), out int val) ? val : -1;
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                int? nam = ParseNullableInt(txtNamThanhLap.Text);
                int? gv = ParseNullableInt(txtTongSoGV.Text);
                if (nam == -1) throw new Exception("Năm thành lập không hợp lệ.");
                if (gv == -1) throw new Exception("Tổng số giảng viên không hợp lệ.");

                khoaBLL.ThemMoi(txtTenKhoa.Text, nam, gv);
                MessageBox.Show("Thêm khoa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi thêm khoa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}