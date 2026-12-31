using QuanLySinhVien.BLL;

namespace QuanLySinhVienDepApp.GUI
{
    public partial class FormChinh : Form
    {
        private readonly SinhVienBLL sinhVienBLL = new SinhVienBLL();
        private readonly KhoaBLL khoaBLL = new KhoaBLL();
        private int idDangChon = 0;

        public FormChinh()
        {
            InitializeComponent();
            Load += FormChinh_Load;
            dgvSinhVien.CellClick += dgvSinhVien_CellClick;
        }

        private void FormChinh_Load(object? sender, EventArgs e)
        {
            try
            {
                TaiDanhSachKhoa();
                TaiLaiDanhSachSinhVien();
                LamMoiForm();
            }
            catch (Exception ex)
            {
                lblTrangThai.Text = "Lỗi kết nối CSDL";
                MessageBox.Show(
                    $"Không kết nối được SQL Server LocalDB:\n{ex.Message}",
                    "Lỗi CSDL",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void TaiDanhSachKhoa()
        {
            var dsKhoa = khoaBLL.LayDanhSach();
            cboKhoa.DataSource = dsKhoa;
            cboKhoa.DisplayMember = "TenKhoa";
            cboKhoa.ValueMember = "Id";
        }

        private void TaiLaiDanhSachSinhVien()
        {
            var ds = sinhVienBLL.LayDanhSach()
                .Select(sv => new
                {
                    sv.Id,
                    sv.MaSV,
                    sv.HoTen,
                    sv.NgaySinh,
                    sv.GioiTinh,
                    Khoa = sv.Khoa?.TenKhoa,
                    sv.KhoaId,
                    sv.DiemTB
                })
                .ToList();

            dgvSinhVien.DataSource = ds;
            lblTongSinhVien.Text = $"Tổng số sinh viên: {ds.Count}";
        }

        private void LamMoiForm()
        {
            idDangChon = 0;
            txtMaSV.Clear();
            txtMaSV.Enabled = true;
            txtHoTen.Clear();
            dtpNgaySinh.Value = DateTime.Today;
            rdoNam.Checked = true;
            txtDiemTB.Clear();
            if (cboKhoa.Items.Count > 0) cboKhoa.SelectedIndex = 0;
            lblTrangThai.Text = "Sẵn sàng";
        }

        private void dgvSinhVien_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvSinhVien.Rows[e.RowIndex];
            idDangChon = Convert.ToInt32(row.Cells["Id"].Value);
            txtMaSV.Text = row.Cells["MaSV"].Value?.ToString() ?? "";
            txtMaSV.Enabled = false;
            txtHoTen.Text = row.Cells["HoTen"].Value?.ToString() ?? "";
            if (row.Cells["NgaySinh"].Value is DateTime dt) dtpNgaySinh.Value = dt;
            string gt = row.Cells["GioiTinh"].Value?.ToString() ?? "Nam";
            rdoNam.Checked = gt == "Nam";
            rdoNu.Checked = gt != "Nam";
            if (row.Cells["KhoaId"].Value != null) cboKhoa.SelectedValue = Convert.ToInt32(row.Cells["KhoaId"].Value);
            txtDiemTB.Text = row.Cells["DiemTB"].Value?.ToString() ?? "";
        }

        private void btnThem_Click(object? sender, EventArgs e)
        {
            try
            {
                sinhVienBLL.ThemMoi(
                    txtMaSV.Text,
                    txtHoTen.Text,
                    dtpNgaySinh.Value,
                    rdoNam.Checked ? "Nam" : "Nữ",
                    cboKhoa.SelectedValue is int kId ? kId : 0,
                    txtDiemTB.Text
                );
                MessageBox.Show("Thêm sinh viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LamMoiForm();
                TaiLaiDanhSachSinhVien();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Không thể thêm sinh viên", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnSua_Click(object? sender, EventArgs e)
        {
            if (idDangChon == 0) return;
            try
            {
                sinhVienBLL.CapNhat(
                    idDangChon,
                    txtMaSV.Text,
                    txtHoTen.Text,
                    dtpNgaySinh.Value,
                    rdoNam.Checked ? "Nam" : "Nữ",
                    cboKhoa.SelectedValue is int kId ? kId : 0,
                    txtDiemTB.Text
                );
                MessageBox.Show("Cập nhật thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LamMoiForm();
                TaiLaiDanhSachSinhVien();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi cập nhật", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnXoa_Click(object? sender, EventArgs e)
        {
            if (idDangChon == 0) return;
            try
            {
                sinhVienBLL.Xoa(idDangChon);
                MessageBox.Show("Xóa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LamMoiForm();
                TaiLaiDanhSachSinhVien();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi xóa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnLamMoi_Click(object? sender, EventArgs e) => LamMoiForm();

        private void btnThemKhoaNhanh_Click(object? sender, EventArgs e)
        {
            using var frm = new FormThemKhoa();
            if (frm.ShowDialog(this) == DialogResult.OK)
            {
                TaiDanhSachKhoa();
                lblTrangThai.Text = "Đã cập nhật danh sách khoa";
            }
        }

        private void mnuQuanLyKhoa_Click(object? sender, EventArgs e)
        {
            using var frm = new FormQuanLyKhoa();
            frm.ShowDialog(this);
            TaiDanhSachKhoa();
            TaiLaiDanhSachSinhVien();
        }

        private void mnuTimKiem_Click(object? sender, EventArgs e)
        {
            using var frm = new FormTimKiemSinhVien();
            frm.ShowDialog(this);
        }

        private void mnuThoat_Click(object? sender, EventArgs e)
        {
            Close();
        }
    }
}