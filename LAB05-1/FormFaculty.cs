using System;
using System.Data;
using System.Windows.Forms;
using LAB05_1.BUS;

namespace LAB05_1.UI
{
    public partial class FormFaculty : Form
    {
        private FacultyBUS facultyBUS = new FacultyBUS();
        private MajorBUS majorBUS = new MajorBUS();

        public FormFaculty()
        {
            InitializeComponent();
            LoadFaculties();
        }

        private void LoadFaculties()
        {
            dgvFaculty.DataSource = facultyBUS.GetAll();
            if (dgvFaculty.Columns.Contains("FacultyID")) dgvFaculty.Columns["FacultyID"].HeaderText = "Mã khoa";
            if (dgvFaculty.Columns.Contains("FacultyName")) dgvFaculty.Columns["FacultyName"].HeaderText = "Tên khoa";
        }

        private void dgvFaculty_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            txtFacultyID.Text = dgvFaculty.Rows[e.RowIndex].Cells["FacultyID"].Value.ToString();
            txtFacultyName.Text = dgvFaculty.Rows[e.RowIndex].Cells["FacultyName"].Value.ToString();
            int fid = int.Parse(txtFacultyID.Text);
            LoadMajors(fid);
        }

        private void btnAddFaculty_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFacultyName.Text))
            {
                MessageBox.Show("Vui lòng nhập tên khoa!");
                return;
            }
            facultyBUS.Insert(txtFacultyName.Text.Trim());
            LoadFaculties();
            FormActiveRefreshStudent();
        }

        private void btnUpdateFaculty_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFacultyID.Text))
            {
                MessageBox.Show("Chọn khoa để sửa!");
                return;
            }
            facultyBUS.Update(int.Parse(txtFacultyID.Text), txtFacultyName.Text.Trim());
            LoadFaculties();
            FormActiveRefreshStudent();
        }

        private void btnDeleteFaculty_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFacultyID.Text))
            {
                MessageBox.Show("Chọn khoa để xóa!");
                return;
            }

            try
            {
                facultyBUS.Delete(int.Parse(txtFacultyID.Text));
                LoadFaculties();
                dgvMajor.DataSource = null; // reset majors
                FormActiveRefreshStudent();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể xóa vì đang có chuyên ngành hoặc sinh viên thuộc khoa này.\n\nChi tiết: " + ex.Message);
            }
        }

        private void LoadMajors(int facultyID)
        {
            dgvMajor.DataSource = majorBUS.GetByFaculty(facultyID);
            if (dgvMajor.Columns.Contains("MajorID")) dgvMajor.Columns["MajorID"].HeaderText = "Mã chuyên ngành";
            if (dgvMajor.Columns.Contains("Name")) dgvMajor.Columns["Name"].HeaderText = "Tên chuyên ngành";
            if (dgvMajor.Columns.Contains("FacultyID")) dgvMajor.Columns["FacultyID"].Visible = false;
        }

        private void dgvMajor_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            txtMajorID.Text = dgvMajor.Rows[e.RowIndex].Cells["MajorID"].Value.ToString();
            txtMajorName.Text = dgvMajor.Rows[e.RowIndex].Cells["Name"].Value.ToString();
        }

        private void btnAddMajor_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtFacultyID.Text))
            {
                MessageBox.Show("Hãy chọn khoa trước khi thêm chuyên ngành!");
                return;
            }

            majorBUS.Insert(txtMajorName.Text.Trim(), int.Parse(txtFacultyID.Text));
            LoadMajors(int.Parse(txtFacultyID.Text));
            FormActiveRefreshStudent();
        }

        private void btnUpdateMajor_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMajorID.Text))
            {
                MessageBox.Show("Hãy chọn chuyên ngành cần sửa!");
                return;
            }

            majorBUS.Update(int.Parse(txtMajorID.Text), txtMajorName.Text.Trim(), int.Parse(txtFacultyID.Text));
            LoadMajors(int.Parse(txtFacultyID.Text));
            FormActiveRefreshStudent();
        }

        private void btnDeleteMajor_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMajorID.Text))
            {
                MessageBox.Show("Chọn chuyên ngành để xóa!");
                return;
            }

            try
            {
                majorBUS.Delete(int.Parse(txtMajorID.Text));
                LoadMajors(int.Parse(txtFacultyID.Text));
                FormActiveRefreshStudent();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể xóa chuyên ngành: " + ex.Message);
            }
        }

        private void FormActiveRefreshStudent()
        {
            // Khi có thay đổi thì làm mới dữ liệu FormStudent nếu đang mở
            foreach (Form f in Application.OpenForms)
            {
                if (f is FormStudent fs)
                {
                    fs.Invoke(new Action(() => fs.LoadStudents()));
                }
            }
        }

        private void FormFaculty_Load(object sender, EventArgs e)
        {

        }
    }
}
