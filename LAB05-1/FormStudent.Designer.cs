namespace LAB05_1.UI
{
    partial class FormStudent
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem mnuFaculty;
        private System.Windows.Forms.ToolStripMenuItem mnuRegister;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblID, lblName, lblScore, lblFaculty;
        private System.Windows.Forms.TextBox txtStudentID, txtFullName, txtAverageScore;
        private System.Windows.Forms.ComboBox cboFaculty;
        private System.Windows.Forms.CheckBox chkNoMajor;
        private System.Windows.Forms.DataGridView dgvStudent;
        private System.Windows.Forms.PictureBox picAvatar;
        private System.Windows.Forms.Button btnAdd, btnUpdate, btnDelete;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.mnuFaculty = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuRegister = new System.Windows.Forms.ToolStripMenuItem();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblID = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.lblScore = new System.Windows.Forms.Label();
            this.lblFaculty = new System.Windows.Forms.Label();
            this.txtStudentID = new System.Windows.Forms.TextBox();
            this.txtFullName = new System.Windows.Forms.TextBox();
            this.txtAverageScore = new System.Windows.Forms.TextBox();
            this.cboFaculty = new System.Windows.Forms.ComboBox();
            this.chkNoMajor = new System.Windows.Forms.CheckBox();
            this.dgvStudent = new System.Windows.Forms.DataGridView();
            this.picAvatar = new System.Windows.Forms.PictureBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStudent)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picAvatar)).BeginInit();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuFaculty,
            this.mnuRegister});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(900, 28);
            this.menuStrip1.TabIndex = 0;
            // 
            // mnuFaculty
            // 
            this.mnuFaculty.Name = "mnuFaculty";
            this.mnuFaculty.Size = new System.Drawing.Size(109, 24);
            this.mnuFaculty.Text = "Quản lý khoa";
            this.mnuFaculty.Click += new System.EventHandler(this.mnuFaculty_Click);
            // 
            // mnuRegister
            // 
            this.mnuRegister.Name = "mnuRegister";
            this.mnuRegister.Size = new System.Drawing.Size(172, 24);
            this.mnuRegister.Text = "Đăng ký chuyên ngành";
            this.mnuRegister.Click += new System.EventHandler(this.mnuRegister_Click);
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Arial", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.Red;
            this.lblTitle.Location = new System.Drawing.Point(330, 30);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(283, 32);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "QUẢN LÝ SINH VIÊN";
            // 
            // lblID
            // 
            this.lblID.Location = new System.Drawing.Point(30, 80);
            this.lblID.Name = "lblID";
            this.lblID.Size = new System.Drawing.Size(70, 23);
            this.lblID.TabIndex = 2;
            this.lblID.Text = "Mã SV:";
            // 
            // lblName
            // 
            this.lblName.Location = new System.Drawing.Point(30, 115);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(70, 23);
            this.lblName.TabIndex = 4;
            this.lblName.Text = "Họ tên:";
            // 
            // lblScore
            // 
            this.lblScore.Location = new System.Drawing.Point(30, 150);
            this.lblScore.Name = "lblScore";
            this.lblScore.Size = new System.Drawing.Size(70, 23);
            this.lblScore.TabIndex = 6;
            this.lblScore.Text = "Điểm TB:";
            // 
            // lblFaculty
            // 
            this.lblFaculty.Location = new System.Drawing.Point(30, 185);
            this.lblFaculty.Name = "lblFaculty";
            this.lblFaculty.Size = new System.Drawing.Size(59, 23);
            this.lblFaculty.TabIndex = 8;
            this.lblFaculty.Text = "Khoa:";
            // 
            // txtStudentID
            // 
            this.txtStudentID.Location = new System.Drawing.Point(110, 78);
            this.txtStudentID.Name = "txtStudentID";
            this.txtStudentID.Size = new System.Drawing.Size(180, 22);
            this.txtStudentID.TabIndex = 3;
            // 
            // txtFullName
            // 
            this.txtFullName.Location = new System.Drawing.Point(110, 113);
            this.txtFullName.Name = "txtFullName";
            this.txtFullName.Size = new System.Drawing.Size(180, 22);
            this.txtFullName.TabIndex = 5;
            // 
            // txtAverageScore
            // 
            this.txtAverageScore.Location = new System.Drawing.Point(110, 148);
            this.txtAverageScore.Name = "txtAverageScore";
            this.txtAverageScore.Size = new System.Drawing.Size(100, 22);
            this.txtAverageScore.TabIndex = 7;
            // 
            // cboFaculty
            // 
            this.cboFaculty.Location = new System.Drawing.Point(110, 182);
            this.cboFaculty.Name = "cboFaculty";
            this.cboFaculty.Size = new System.Drawing.Size(180, 24);
            this.cboFaculty.TabIndex = 9;
            // 
            // chkNoMajor
            // 
            this.chkNoMajor.Location = new System.Drawing.Point(660, 57);
            this.chkNoMajor.Name = "chkNoMajor";
            this.chkNoMajor.Size = new System.Drawing.Size(200, 46);
            this.chkNoMajor.TabIndex = 14;
            this.chkNoMajor.Text = "Chưa đăng ký chuyên ngành";
            this.chkNoMajor.CheckedChanged += new System.EventHandler(this.chkNoMajor_CheckedChanged);
            // 
            // dgvStudent
            // 
            this.dgvStudent.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvStudent.ColumnHeadersHeight = 29;
            this.dgvStudent.Location = new System.Drawing.Point(320, 110);
            this.dgvStudent.MultiSelect = false;
            this.dgvStudent.Name = "dgvStudent";
            this.dgvStudent.ReadOnly = true;
            this.dgvStudent.RowHeadersWidth = 51;
            this.dgvStudent.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvStudent.Size = new System.Drawing.Size(540, 360);
            this.dgvStudent.TabIndex = 15;
            this.dgvStudent.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvStudent_CellClick);
            // 
            // picAvatar
            // 
            this.picAvatar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picAvatar.Location = new System.Drawing.Point(30, 220);
            this.picAvatar.Name = "picAvatar";
            this.picAvatar.Size = new System.Drawing.Size(180, 180);
            this.picAvatar.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picAvatar.TabIndex = 10;
            this.picAvatar.TabStop = false;
            this.picAvatar.Click += new System.EventHandler(this.picAvatar_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(30, 420);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(70, 28);
            this.btnAdd.TabIndex = 11;
            this.btnAdd.Text = "Thêm";
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnUpdate
            // 
            this.btnUpdate.Location = new System.Drawing.Point(110, 420);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(70, 28);
            this.btnUpdate.TabIndex = 12;
            this.btnUpdate.Text = "Sửa";
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(190, 420);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(70, 28);
            this.btnDelete.TabIndex = 13;
            this.btnDelete.Text = "Xóa";
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // FormStudent
            // 
            this.ClientSize = new System.Drawing.Size(900, 480);
            this.Controls.Add(this.menuStrip1);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblID);
            this.Controls.Add(this.txtStudentID);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.txtFullName);
            this.Controls.Add(this.lblScore);
            this.Controls.Add(this.txtAverageScore);
            this.Controls.Add(this.lblFaculty);
            this.Controls.Add(this.cboFaculty);
            this.Controls.Add(this.picAvatar);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.chkNoMajor);
            this.Controls.Add(this.dgvStudent);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "FormStudent";
            this.Text = "Quản lý sinh viên";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStudent)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picAvatar)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}
