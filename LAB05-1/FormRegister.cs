using System;
using System.Data;
using System.Windows.Forms;
using LAB05_1.BUS;

namespace LAB05_1.UI
{
    public partial class FormRegister : Form
    {
        private FacultyBUS facultyBUS = new FacultyBUS();
        private MajorBUS majorBUS = new MajorBUS();
        private StudentBUS studentBUS = new StudentBUS();

        public FormRegister()
        {
            InitializeComponent();
            LoadFaculties();
        }

        private void LoadFaculties()
        {
            cboFaculty.DataSource = facultyBUS.GetAll();
            cboFaculty.DisplayMember = "FacultyName";
            cboFaculty.ValueMember = "FacultyID";
            cboFaculty.SelectedIndex = -1;
        }

        private void cboFaculty_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboFaculty.SelectedValue == null || cboFaculty.SelectedValue is DataRowView) return;
            int fid = Convert.ToInt32(cboFaculty.SelectedValue);

            cboMajor.DataSource = majorBUS.GetByFaculty(fid);
            cboMajor.DisplayMember = "Name";
            cboMajor.ValueMember = "MajorID";

            dgvRegister.DataSource = studentBUS.GetNoMajorByFaculty(fid);
            FormatGrid();
        }

        private void FormatGrid()
        {
            if (!dgvRegister.Columns.Contains("Chọn"))
            {
                var col = new DataGridViewCheckBoxColumn()
                {
                    Name = "Chọn",
                    HeaderText = "Chọn",
                    Width = 60
                };
                dgvRegister.Columns.Insert(0, col);
            }

            if (dgvRegister.Columns.Contains("StudentID")) dgvRegister.Columns["StudentID"].HeaderText = "MSSV";
            if (dgvRegister.Columns.Contains("FullName")) dgvRegister.Columns["FullName"].HeaderText = "Họ tên";
            if (dgvRegister.Columns.Contains("AverageScore")) dgvRegister.Columns["AverageScore"].HeaderText = "ĐTB";
            if (dgvRegister.Columns.Contains("FacultyName")) dgvRegister.Columns["FacultyName"].HeaderText = "Khoa";
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            if (cboMajor.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn chuyên ngành!");
                return;
            }

            int mid = Convert.ToInt32(cboMajor.SelectedValue);
            int count = 0;

            foreach (DataGridViewRow row in dgvRegister.Rows)
            {
                if (row.Cells["Chọn"].Value != null && (bool)row.Cells["Chọn"].Value)
                {
                    string sid = row.Cells["StudentID"].Value.ToString();
                    studentBUS.RegisterMajor(sid, mid);
                    count++;
                }
            }

            MessageBox.Show($"Đã đăng ký chuyên ngành cho {count} sinh viên.", "Thành công");
            cboFaculty_SelectedIndexChanged(null, null);

            // Làm mới form sinh viên nếu đang mở
            foreach (Form f in Application.OpenForms)
            {
                if (f is FormStudent fs)
                {
                    fs.Invoke(new Action(() => fs.LoadStudents()));
                }
            }
        }
    }
}
