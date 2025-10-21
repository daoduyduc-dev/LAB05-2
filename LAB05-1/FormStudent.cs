using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using LAB05_1.BUS;

namespace LAB05_1.UI
{
    public partial class FormStudent : Form
    {
        private StudentBUS studentBUS = new StudentBUS();
        private FacultyBUS facultyBUS = new FacultyBUS();
        private string imageFolder = Path.Combine(Application.StartupPath, "Images");

        public FormStudent()
        {
            InitializeComponent();
            LoadFaculty();
            LoadStudents();
        }

        private void LoadFaculty()
        {
            var dt = facultyBUS.GetAll();
            cboFaculty.DataSource = dt;
            cboFaculty.DisplayMember = "FacultyName";
            cboFaculty.ValueMember = "FacultyID";
            cboFaculty.SelectedIndex = -1;
        }

        public void LoadStudents()
        {
            var dt = studentBUS.GetAll(false);
            // đổi tiêu đề cột sang tiếng Việt
            dgvStudent.DataSource = dt;
            if (dgvStudent.Columns.Contains("StudentID")) dgvStudent.Columns["StudentID"].HeaderText = "MSSV";
            if (dgvStudent.Columns.Contains("FullName")) dgvStudent.Columns["FullName"].HeaderText = "Họ Tên";
            if (dgvStudent.Columns.Contains("FacultyName")) dgvStudent.Columns["FacultyName"].HeaderText = "Khoa";
            if (dgvStudent.Columns.Contains("AverageScore")) dgvStudent.Columns["AverageScore"].HeaderText = "ĐTB";
            if (dgvStudent.Columns.Contains("MajorName")) dgvStudent.Columns["MajorName"].HeaderText = "Chuyên ngành";
            // ẩn cột internal ids nếu có
            if (dgvStudent.Columns.Contains("FacultyID")) dgvStudent.Columns["FacultyID"].Visible = false;
            if (dgvStudent.Columns.Contains("MajorID")) dgvStudent.Columns["MajorID"].Visible = false;
        }

        public void LoadStudents(bool onlyNoMajor)
        {
            var dt = studentBUS.GetAll(onlyNoMajor);
            dgvStudent.DataSource = dt;

            // đổi tiêu đề cột sang tiếng Việt (không gọi lại LoadStudents())
            if (dgvStudent.Columns.Contains("StudentID")) dgvStudent.Columns["StudentID"].HeaderText = "MSSV";
            if (dgvStudent.Columns.Contains("FullName")) dgvStudent.Columns["FullName"].HeaderText = "Họ Tên";
            if (dgvStudent.Columns.Contains("FacultyName")) dgvStudent.Columns["FacultyName"].HeaderText = "Khoa";
            if (dgvStudent.Columns.Contains("AverageScore")) dgvStudent.Columns["AverageScore"].HeaderText = "ĐTB";
            if (dgvStudent.Columns.Contains("MajorName")) dgvStudent.Columns["MajorName"].HeaderText = "Chuyên ngành";

            if (dgvStudent.Columns.Contains("FacultyID")) dgvStudent.Columns["FacultyID"].Visible = false;
            if (dgvStudent.Columns.Contains("MajorID")) dgvStudent.Columns["MajorID"].Visible = false;
        }


        private void chkNoMajor_CheckedChanged(object sender, EventArgs e)
        {
            LoadStudents(chkNoMajor.Checked);
        }

        private void dgvStudent_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvStudent.Rows[e.RowIndex];
            txtStudentID.Text = row.Cells["StudentID"].Value?.ToString();
            txtFullName.Text = row.Cells["FullName"].Value?.ToString();
            txtAverageScore.Text = row.Cells["AverageScore"].Value?.ToString();
            // set cboFaculty by name (best effort)
            if (row.Cells["FacultyName"].Value != null)
                cboFaculty.Text = row.Cells["FacultyName"].Value.ToString();

            // load avatar from Images folder if exists (SVxxx.jpg/png)
            string jpg = Path.Combine(imageFolder, txtStudentID.Text + ".jpg");
            string png = Path.Combine(imageFolder, txtStudentID.Text + ".png");
            if (File.Exists(jpg))
            {
                using (var fs = new FileStream(jpg, FileMode.Open, FileAccess.Read)) picAvatar.Image = Image.FromStream(fs);
            }
            else if (File.Exists(png))
            {
                using (var fs = new FileStream(png, FileMode.Open, FileAccess.Read)) picAvatar.Image = Image.FromStream(fs);
            }
            else
                picAvatar.Image = null;
        }

        private void picAvatar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtStudentID.Text))
            {
                MessageBox.Show("Nhập mã SV trước khi chọn ảnh.");
                return;
            }
            if (!Directory.Exists(imageFolder)) Directory.CreateDirectory(imageFolder);

            using (var ofd = new OpenFileDialog { Filter = "Ảnh (*.jpg;*.png)|*.jpg;*.png" })
            {
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    string ext = Path.GetExtension(ofd.FileName);
                    string dest = Path.Combine(imageFolder, txtStudentID.Text + ext);

                    // dispose existing image to avoid lock
                    if (picAvatar.Image != null) { picAvatar.Image.Dispose(); picAvatar.Image = null; }

                    // copy and load from memory stream
                    File.Copy(ofd.FileName, dest, true);
                    using (var fs = new FileStream(dest, FileMode.Open, FileAccess.Read))
                    {
                        var ms = new MemoryStream();
                        fs.CopyTo(ms);
                        picAvatar.Image = Image.FromStream(new MemoryStream(ms.ToArray()));
                    }
                }
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            studentBUS.Add(txtStudentID.Text.Trim(), txtFullName.Text.Trim(), double.Parse(txtAverageScore.Text.Trim()), Convert.ToInt32(cboFaculty.SelectedValue));
            LoadStudents();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            studentBUS.Update(txtStudentID.Text.Trim(), txtFullName.Text.Trim(), double.Parse(txtAverageScore.Text.Trim()), Convert.ToInt32(cboFaculty.SelectedValue));
            LoadStudents();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            studentBUS.Delete(txtStudentID.Text.Trim());
            LoadStudents();
        }

        private void mnuFaculty_Click(object sender, EventArgs e)
        {
            var f = new FormFaculty();
            f.FormClosed += (s, ev) => { LoadFaculty(); LoadStudents(); };
            f.Show();
        }

        private void mnuRegister_Click(object sender, EventArgs e)
        {
            var r = new FormRegister();
            r.FormClosed += (s, ev) => LoadStudents();
            r.Show();
        }
    }
}
