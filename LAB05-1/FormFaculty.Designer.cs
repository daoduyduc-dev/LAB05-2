namespace LAB05_1.UI
{
    partial class FormFaculty
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.GroupBox grpFaculty;
        private System.Windows.Forms.GroupBox grpMajor;
        private System.Windows.Forms.Label lblFacultyID;
        private System.Windows.Forms.Label lblFacultyName;
        private System.Windows.Forms.TextBox txtFacultyID;
        private System.Windows.Forms.TextBox txtFacultyName;
        private System.Windows.Forms.Button btnAddFaculty;
        private System.Windows.Forms.Button btnUpdateFaculty;
        private System.Windows.Forms.Button btnDeleteFaculty;
        private System.Windows.Forms.DataGridView dgvFaculty;

        private System.Windows.Forms.Label lblMajorID;
        private System.Windows.Forms.Label lblMajorName;
        private System.Windows.Forms.TextBox txtMajorID;
        private System.Windows.Forms.TextBox txtMajorName;
        private System.Windows.Forms.Button btnAddMajor;
        private System.Windows.Forms.Button btnUpdateMajor;
        private System.Windows.Forms.Button btnDeleteMajor;
        private System.Windows.Forms.DataGridView dgvMajor;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.grpFaculty = new System.Windows.Forms.GroupBox();
            this.lblFacultyID = new System.Windows.Forms.Label();
            this.lblFacultyName = new System.Windows.Forms.Label();
            this.txtFacultyID = new System.Windows.Forms.TextBox();
            this.txtFacultyName = new System.Windows.Forms.TextBox();
            this.btnAddFaculty = new System.Windows.Forms.Button();
            this.btnUpdateFaculty = new System.Windows.Forms.Button();
            this.btnDeleteFaculty = new System.Windows.Forms.Button();
            this.dgvFaculty = new System.Windows.Forms.DataGridView();

            this.grpMajor = new System.Windows.Forms.GroupBox();
            this.lblMajorID = new System.Windows.Forms.Label();
            this.lblMajorName = new System.Windows.Forms.Label();
            this.txtMajorID = new System.Windows.Forms.TextBox();
            this.txtMajorName = new System.Windows.Forms.TextBox();
            this.btnAddMajor = new System.Windows.Forms.Button();
            this.btnUpdateMajor = new System.Windows.Forms.Button();
            this.btnDeleteMajor = new System.Windows.Forms.Button();
            this.dgvMajor = new System.Windows.Forms.DataGridView();

            ((System.ComponentModel.ISupportInitialize)(this.dgvFaculty)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMajor)).BeginInit();
            this.grpFaculty.SuspendLayout();
            this.grpMajor.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpFaculty
            // 
            this.grpFaculty.Controls.Add(this.lblFacultyID);
            this.grpFaculty.Controls.Add(this.lblFacultyName);
            this.grpFaculty.Controls.Add(this.txtFacultyID);
            this.grpFaculty.Controls.Add(this.txtFacultyName);
            this.grpFaculty.Controls.Add(this.btnAddFaculty);
            this.grpFaculty.Controls.Add(this.btnUpdateFaculty);
            this.grpFaculty.Controls.Add(this.btnDeleteFaculty);
            this.grpFaculty.Controls.Add(this.dgvFaculty);
            this.grpFaculty.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpFaculty.Location = new System.Drawing.Point(20, 20);
            this.grpFaculty.Name = "grpFaculty";
            this.grpFaculty.Size = new System.Drawing.Size(760, 250);
            this.grpFaculty.TabIndex = 0;
            this.grpFaculty.TabStop = false;
            this.grpFaculty.Text = "QUẢN LÝ KHOA";
            // 
            // lblFacultyID
            // 
            this.lblFacultyID.AutoSize = true;
            this.lblFacultyID.Location = new System.Drawing.Point(25, 40);
            this.lblFacultyID.Name = "lblFacultyID";
            this.lblFacultyID.Size = new System.Drawing.Size(88, 23);
            this.lblFacultyID.Text = "Mã khoa:";
            // 
            // lblFacultyName
            // 
            this.lblFacultyName.AutoSize = true;
            this.lblFacultyName.Location = new System.Drawing.Point(25, 80);
            this.lblFacultyName.Name = "lblFacultyName";
            this.lblFacultyName.Size = new System.Drawing.Size(93, 23);
            this.lblFacultyName.Text = "Tên khoa:";
            // 
            // txtFacultyID
            // 
            this.txtFacultyID.Location = new System.Drawing.Point(130, 38);
            this.txtFacultyID.ReadOnly = true;
            this.txtFacultyID.Size = new System.Drawing.Size(150, 30);
            // 
            // txtFacultyName
            // 
            this.txtFacultyName.Location = new System.Drawing.Point(130, 78);
            this.txtFacultyName.Size = new System.Drawing.Size(200, 30);
            // 
            // btnAddFaculty
            // 
            this.btnAddFaculty.Location = new System.Drawing.Point(360, 38);
            this.btnAddFaculty.Name = "btnAddFaculty";
            this.btnAddFaculty.Size = new System.Drawing.Size(90, 30);
            this.btnAddFaculty.Text = "Thêm";
            this.btnAddFaculty.Click += new System.EventHandler(this.btnAddFaculty_Click);
            // 
            // btnUpdateFaculty
            // 
            this.btnUpdateFaculty.Location = new System.Drawing.Point(460, 38);
            this.btnUpdateFaculty.Name = "btnUpdateFaculty";
            this.btnUpdateFaculty.Size = new System.Drawing.Size(90, 30);
            this.btnUpdateFaculty.Text = "Sửa";
            this.btnUpdateFaculty.Click += new System.EventHandler(this.btnUpdateFaculty_Click);
            // 
            // btnDeleteFaculty
            // 
            this.btnDeleteFaculty.Location = new System.Drawing.Point(560, 38);
            this.btnDeleteFaculty.Name = "btnDeleteFaculty";
            this.btnDeleteFaculty.Size = new System.Drawing.Size(90, 30);
            this.btnDeleteFaculty.Text = "Xóa";
            this.btnDeleteFaculty.Click += new System.EventHandler(this.btnDeleteFaculty_Click);
            // 
            // dgvFaculty
            // 
            this.dgvFaculty.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvFaculty.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvFaculty.Location = new System.Drawing.Point(25, 120);
            this.dgvFaculty.Name = "dgvFaculty";
            this.dgvFaculty.RowHeadersWidth = 51;
            this.dgvFaculty.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvFaculty.Size = new System.Drawing.Size(710, 110);
            this.dgvFaculty.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvFaculty_CellClick);
            // 
            // grpMajor
            // 
            this.grpMajor.Controls.Add(this.lblMajorID);
            this.grpMajor.Controls.Add(this.lblMajorName);
            this.grpMajor.Controls.Add(this.txtMajorID);
            this.grpMajor.Controls.Add(this.txtMajorName);
            this.grpMajor.Controls.Add(this.btnAddMajor);
            this.grpMajor.Controls.Add(this.btnUpdateMajor);
            this.grpMajor.Controls.Add(this.btnDeleteMajor);
            this.grpMajor.Controls.Add(this.dgvMajor);
            this.grpMajor.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpMajor.Location = new System.Drawing.Point(20, 290);
            this.grpMajor.Name = "grpMajor";
            this.grpMajor.Size = new System.Drawing.Size(760, 250);
            this.grpMajor.TabIndex = 1;
            this.grpMajor.TabStop = false;
            this.grpMajor.Text = "QUẢN LÝ CHUYÊN NGÀNH";
            // 
            // lblMajorID
            // 
            this.lblMajorID.AutoSize = true;
            this.lblMajorID.Location = new System.Drawing.Point(25, 40);
            this.lblMajorID.Name = "lblMajorID";
            this.lblMajorID.Size = new System.Drawing.Size(126, 23);
            this.lblMajorID.Text = "Mã chuyên ngành:";
            // 
            // lblMajorName
            // 
            this.lblMajorName.AutoSize = true;
            this.lblMajorName.Location = new System.Drawing.Point(25, 80);
            this.lblMajorName.Name = "lblMajorName";
            this.lblMajorName.Size = new System.Drawing.Size(133, 23);
            this.lblMajorName.Text = "Tên chuyên ngành:";
            // 
            // txtMajorID
            // 
            this.txtMajorID.Location = new System.Drawing.Point(170, 38);
            this.txtMajorID.ReadOnly = true;
            this.txtMajorID.Size = new System.Drawing.Size(120, 30);
            // 
            // txtMajorName
            // 
            this.txtMajorName.Location = new System.Drawing.Point(170, 78);
            this.txtMajorName.Size = new System.Drawing.Size(200, 30);
            // 
            // btnAddMajor
            // 
            this.btnAddMajor.Location = new System.Drawing.Point(400, 38);
            this.btnAddMajor.Size = new System.Drawing.Size(90, 30);
            this.btnAddMajor.Text = "Thêm";
            this.btnAddMajor.Click += new System.EventHandler(this.btnAddMajor_Click);
            // 
            // btnUpdateMajor
            // 
            this.btnUpdateMajor.Location = new System.Drawing.Point(500, 38);
            this.btnUpdateMajor.Size = new System.Drawing.Size(90, 30);
            this.btnUpdateMajor.Text = "Sửa";
            this.btnUpdateMajor.Click += new System.EventHandler(this.btnUpdateMajor_Click);
            // 
            // btnDeleteMajor
            // 
            this.btnDeleteMajor.Location = new System.Drawing.Point(600, 38);
            this.btnDeleteMajor.Size = new System.Drawing.Size(90, 30);
            this.btnDeleteMajor.Text = "Xóa";
            this.btnDeleteMajor.Click += new System.EventHandler(this.btnDeleteMajor_Click);
            // 
            // dgvMajor
            // 
            this.dgvMajor.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMajor.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMajor.Location = new System.Drawing.Point(25, 120);
            this.dgvMajor.Name = "dgvMajor";
            this.dgvMajor.RowHeadersWidth = 51;
            this.dgvMajor.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMajor.Size = new System.Drawing.Size(710, 110);
            this.dgvMajor.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvMajor_CellClick);
            // 
            // FormFaculty
            // 
            this.ClientSize = new System.Drawing.Size(800, 570);
            this.Controls.Add(this.grpFaculty);
            this.Controls.Add(this.grpMajor);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quản lý Khoa và Chuyên ngành";
            this.Load += new System.EventHandler(this.FormFaculty_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvFaculty)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMajor)).EndInit();
            this.grpFaculty.ResumeLayout(false);
            this.grpFaculty.PerformLayout();
            this.grpMajor.ResumeLayout(false);
            this.grpMajor.PerformLayout();
            this.ResumeLayout(false);
        }
        #endregion
    }
}
