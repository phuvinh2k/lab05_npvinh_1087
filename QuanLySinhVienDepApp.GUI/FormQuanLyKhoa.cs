using QuanLySinhVien.BLL;

namespace QuanLySinhVienDepApp.GUI
{
    public partial class FormQuanLyKhoa : Form
    {
        private readonly KhoaBLL khoaBLL = new KhoaBLL();
        private int idDangChon = 0;

        public FormQuanLyKhoa()
        {
            InitializeComponent();
            Load += FormQuanLyKhoa_Load;
            dgvKhoa.CellClick += dgvKhoa_CellClick;
        }

        private void FormQuanLyKhoa_Load(object? sender, EventArgs e)
        {
            TaiLaiDanhSach();
            LamMoiForm();
        }

        private void TaiLaiDanhSach()
        {
            dgvKhoa.DataSource = khoaBLL.LayDanhSach()
                .Select(k => new
                {
                    k.Id,
                    k.TenKhoa,
                    k.NamThanhLap,
                    k.TongSoGiangVien
                })
                .ToList();
        }

        private void LamMoiForm()
        {
            idDangChon = 0;
            txtTenKhoa.Clear();
            txtNamThanhLap.Clear();
            txtTongSoGV.Clear();
        }

        private void dgvKhoa_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvKhoa.Rows[e.RowIndex];
            idDangChon = Convert.ToInt32(row.Cells["Id"].Value);
            txtTenKhoa.Text = row.Cells["TenKhoa"].Value?.ToString() ?? "";
            txtNamThanhLap.Text = row.Cells["NamThanhLap"].Value?.ToString() ?? "";
            txtTongSoGV.Text = row.Cells["TongSoGiangVien"].Value?.ToString() ?? "";
        }

        private int? ParseNullableInt(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return null;
            return int.TryParse(text.Trim(), out int val) ? val : -1;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                int? nam = ParseNullableInt(txtNamThanhLap.Text);
                int? gv = ParseNullableInt(txtTongSoGV.Text);
                if (nam == -1) throw new Exception("Năm thành lập không hợp lệ.");
                if (gv == -1) throw new Exception("Tổng số giảng viên không hợp lệ.");

                khoaBLL.ThemMoi(txtTenKhoa.Text, nam, gv);
                MessageBox.Show("Thêm khoa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LamMoiForm();
                TaiLaiDanhSach();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi thêm khoa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (idDangChon == 0) return;
            try
            {
                int? nam = ParseNullableInt(txtNamThanhLap.Text);
                int? gv = ParseNullableInt(txtTongSoGV.Text);
                if (nam == -1) throw new Exception("Năm thành lập không hợp lệ.");
                if (gv == -1) throw new Exception("Tổng số giảng viên không hợp lệ.");

                khoaBLL.CapNhat(idDangChon, txtTenKhoa.Text, nam, gv);
                MessageBox.Show("Cập nhật khoa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LamMoiForm();
                TaiLaiDanhSach();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi cập nhật", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (idDangChon == 0) return;
            try
            {
                khoaBLL.Xoa(idDangChon);
                MessageBox.Show("Xóa khoa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LamMoiForm();
                TaiLaiDanhSach();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Không thể xóa khoa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e) => LamMoiForm();
    }
}