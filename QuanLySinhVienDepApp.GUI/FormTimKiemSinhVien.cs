using QuanLySinhVien.BLL;
using QuanLySinhVien.DAL.Models;

namespace QuanLySinhVienDepApp.GUI
{
    public partial class FormTimKiemSinhVien : Form
    {
        private readonly SinhVienBLL sinhVienBLL = new SinhVienBLL();
        private readonly KhoaBLL khoaBLL = new KhoaBLL();

        public FormTimKiemSinhVien()
        {
            InitializeComponent();
            Load += FormTimKiemSinhVien_Load;
        }

        private void FormTimKiemSinhVien_Load(object? sender, EventArgs e)
        {
            var dsKhoa = new List<Khoa> { new Khoa { Id = 0, TenKhoa = "-- Tất cả khoa --" } };
            dsKhoa.AddRange(khoaBLL.LayDanhSach());

            cboKhoa.DataSource = dsKhoa;
            cboKhoa.DisplayMember = "TenKhoa";
            cboKhoa.ValueMember = "Id";

            numDiemTu.Value = 0;
            numDiemDen.Value = 10;
            chkBaoGomChuaCoDiem.Checked = true;

            btnTimKiem_Click(sender, EventArgs.Empty);
        }

        private void btnTimKiem_Click(object? sender, EventArgs e)
        {
            try
            {
                int? khoaId = cboKhoa.SelectedValue is int id && id > 0 ? id : null;
                var ketQua = sinhVienBLL.TimKiem(
                    txtTuKhoa.Text,
                    khoaId,
                    (double)numDiemTu.Value,
                    (double)numDiemDen.Value,
                    chkBaoGomChuaCoDiem.Checked
                );

                dgvKetQua.DataSource = ketQua
                    .Select(sv => new
                    {
                        sv.Id,
                        sv.MaSV,
                        sv.HoTen,
                        sv.NgaySinh,
                        sv.GioiTinh,
                        Khoa = sv.Khoa?.TenKhoa,
                        sv.DiemTB
                    })
                    .ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi tìm kiếm", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnDatLai_Click(object sender, EventArgs e)
        {
            txtTuKhoa.Clear();
            cboKhoa.SelectedIndex = 0;
            numDiemTu.Value = 0;
            numDiemDen.Value = 10;
            chkBaoGomChuaCoDiem.Checked = true;
            btnTimKiem_Click(sender, EventArgs.Empty);
        }
    }
}