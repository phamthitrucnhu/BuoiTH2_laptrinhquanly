namespace QuanLyBanHangg.forms
{
    partial class frmNhanVien
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            groupBox2 = new GroupBox();
            dataGridView1 = new DataGridView();
            ID = new DataGridViewTextBoxColumn();
            TenDangNhap = new DataGridViewTextBoxColumn();
            QuyenHan = new DataGridViewTextBoxColumn();
            DienThoai = new DataGridViewTextBoxColumn();
            DiaChi = new DataGridViewTextBoxColumn();
            HoVaTen = new DataGridViewTextBoxColumn();
            txtDiaChi = new TextBox();
            txtDienThoai = new TextBox();
            label3 = new Label();
            label2 = new Label();
            btnXuat = new Button();
            btnNhap = new Button();
            btnTimKiem = new Button();
            label1 = new Label();
            txtHoVaTen = new TextBox();
            btnThoat = new Button();
            btnThem = new Button();
            btnHuyBo = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnLuu = new Button();
            groupBox1 = new GroupBox();
            cboQuyenHan = new ComboBox();
            label5 = new Label();
            label6 = new Label();
            label4 = new Label();
            txtTenDangNhap = new TextBox();
            txtMatKhau = new TextBox();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(dataGridView1);
            groupBox2.Location = new Point(29, 217);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(742, 194);
            groupBox2.TabIndex = 16;
            groupBox2.TabStop = false;
            groupBox2.Text = "Danh Sach Nhan Vien";
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { ID, TenDangNhap, QuyenHan, DienThoai, DiaChi, HoVaTen });
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.Location = new Point(3, 19);
            dataGridView1.MultiSelect = false;
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(736, 172);
            dataGridView1.TabIndex = 0;
            // 
            // ID
            // 
            ID.HeaderText = "ID";
            ID.Name = "ID";
            // 
            // TenDangNhap
            // 
            TenDangNhap.HeaderText = "Ten Dang Nhap";
            TenDangNhap.Name = "TenDangNhap";
            // 
            // QuyenHan
            // 
            QuyenHan.HeaderText = "Quyen Han";
            QuyenHan.Name = "QuyenHan";
            // 
            // DienThoai
            // 
            DienThoai.HeaderText = "Dien Thoai";
            DienThoai.Name = "DienThoai";
            // 
            // DiaChi
            // 
            DiaChi.HeaderText = "Dia Chi";
            DiaChi.Name = "DiaChi";
            // 
            // HoVaTen
            // 
            HoVaTen.DataPropertyName = "HoVaTen";
            HoVaTen.HeaderText = "Ho Va Ten";
            HoVaTen.Name = "HoVaTen";
            // 
            // txtDiaChi
            // 
            txtDiaChi.Location = new Point(86, 86);
            txtDiaChi.Name = "txtDiaChi";
            txtDiaChi.Size = new Size(169, 23);
            txtDiaChi.TabIndex = 18;
            // 
            // txtDienThoai
            // 
            txtDienThoai.Location = new Point(90, 52);
            txtDienThoai.Name = "txtDienThoai";
            txtDienThoai.Size = new Size(99, 23);
            txtDienThoai.TabIndex = 17;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(21, 89);
            label3.Name = "label3";
            label3.Size = new Size(45, 15);
            label3.TabIndex = 15;
            label3.Text = "Dia Chi";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(21, 66);
            label2.Name = "label2";
            label2.Size = new Size(63, 15);
            label2.TabIndex = 16;
            label2.Text = "Dien Thoai";
            // 
            // btnXuat
            // 
            btnXuat.Location = new Point(667, 102);
            btnXuat.Name = "btnXuat";
            btnXuat.Size = new Size(69, 23);
            btnXuat.TabIndex = 15;
            btnXuat.Text = "Xuat";
            btnXuat.UseVisualStyleBackColor = true;
            // 
            // btnNhap
            // 
            btnNhap.Location = new Point(667, 62);
            btnNhap.Name = "btnNhap";
            btnNhap.Size = new Size(69, 23);
            btnNhap.TabIndex = 6;
            btnNhap.Text = "Nhap";
            btnNhap.UseVisualStyleBackColor = true;
            // 
            // btnTimKiem
            // 
            btnTimKiem.Location = new Point(667, 22);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(69, 23);
            btnTimKiem.TabIndex = 9;
            btnTimKiem.Text = "Tim kiem";
            btnTimKiem.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(21, 29);
            label1.Name = "label1";
            label1.Size = new Size(59, 15);
            label1.TabIndex = 0;
            label1.Text = "Ho Va Ten";
            // 
            // txtHoVaTen
            // 
            txtHoVaTen.Location = new Point(86, 21);
            txtHoVaTen.Name = "txtHoVaTen";
            txtHoVaTen.Size = new Size(169, 23);
            txtHoVaTen.TabIndex = 1;
            // 
            // btnThoat
            // 
            btnThoat.Location = new Point(591, 102);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(56, 23);
            btnThoat.TabIndex = 8;
            btnThoat.Text = "Thoat";
            btnThoat.UseVisualStyleBackColor = true;
            btnThoat.Click += btnThoat_Click;
            // 
            // btnThem
            // 
            btnThem.Location = new Point(510, 22);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(60, 23);
            btnThem.TabIndex = 3;
            btnThem.Text = "Them";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // btnHuyBo
            // 
            btnHuyBo.Location = new Point(591, 62);
            btnHuyBo.Name = "btnHuyBo";
            btnHuyBo.Size = new Size(56, 23);
            btnHuyBo.TabIndex = 7;
            btnHuyBo.Text = "Huy bo";
            btnHuyBo.UseVisualStyleBackColor = true;
            btnHuyBo.Click += btnHuyBo_Click;
            // 
            // btnSua
            // 
            btnSua.Location = new Point(510, 62);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(60, 23);
            btnSua.TabIndex = 4;
            btnSua.Text = "Sua";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(510, 102);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(60, 23);
            btnXoa.TabIndex = 5;
            btnXoa.Text = "Xoa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnLuu
            // 
            btnLuu.Location = new Point(591, 22);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(56, 23);
            btnLuu.TabIndex = 6;
            btnLuu.Text = "Luu";
            btnLuu.UseVisualStyleBackColor = true;
            btnLuu.Click += btnLuu_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(cboQuyenHan);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(txtTenDangNhap);
            groupBox1.Controls.Add(txtMatKhau);
            groupBox1.Controls.Add(txtDiaChi);
            groupBox1.Controls.Add(txtDienThoai);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(btnXuat);
            groupBox1.Controls.Add(btnNhap);
            groupBox1.Controls.Add(btnTimKiem);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(txtHoVaTen);
            groupBox1.Controls.Add(btnThoat);
            groupBox1.Controls.Add(btnThem);
            groupBox1.Controls.Add(btnHuyBo);
            groupBox1.Controls.Add(btnSua);
            groupBox1.Controls.Add(btnLuu);
            groupBox1.Controls.Add(btnXoa);
            groupBox1.Location = new Point(29, 39);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(742, 148);
            groupBox1.TabIndex = 15;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thong Tin Khach Hang";
            // 
            // cboQuyenHan
            // 
            cboQuyenHan.FormattingEnabled = true;
            cboQuyenHan.Items.AddRange(new object[] { "Quan ly", "Nhan vien" });
            cboQuyenHan.Location = new Point(389, 91);
            cboQuyenHan.Name = "cboQuyenHan";
            cboQuyenHan.Size = new Size(111, 23);
            cboQuyenHan.TabIndex = 23;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(295, 94);
            label5.Name = "label5";
            label5.Size = new Size(65, 15);
            label5.TabIndex = 17;
            label5.Text = "Quyen han";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(295, 51);
            label6.Name = "label6";
            label6.Size = new Size(58, 15);
            label6.TabIndex = 22;
            label6.Text = "Mat Khau";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(295, 21);
            label4.Name = "label4";
            label4.Size = new Size(88, 15);
            label4.TabIndex = 21;
            label4.Text = "Ten Dang Nhap";
            // 
            // txtTenDangNhap
            // 
            txtTenDangNhap.Location = new Point(389, 18);
            txtTenDangNhap.Name = "txtTenDangNhap";
            txtTenDangNhap.Size = new Size(111, 23);
            txtTenDangNhap.TabIndex = 20;
            // 
            // txtMatKhau
            // 
            txtMatKhau.Location = new Point(389, 48);
            txtMatKhau.Name = "txtMatKhau";
            txtMatKhau.Size = new Size(111, 23);
            txtMatKhau.TabIndex = 19;
            // 
            // frmNhanVien
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "frmNhanVien";
            Text = "frmNhanVien";
            Load += frmNhanVien_Load;
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox2;
        private DataGridView dataGridView1;
        private TextBox txtDiaChi;
        private TextBox txtDienThoai;
        private Label label3;
        private Label label2;
        private Button btnXuat;
        private Button btnNhap;
        private Button btnTimKiem;
        private Label label1;
        private TextBox txtHoVaTen;
        private Button btnThoat;
        private Button btnThem;
        private Button btnHuyBo;
        private Button btnSua;
        private Button btnXoa;
        private Button btnLuu;
        private GroupBox groupBox1;
        private Label label5;
        private Label label6;
        private Label label4;
        private TextBox txtTenDangNhap;
        private TextBox txtMatKhau;
        private DataGridViewTextBoxColumn ID;
        private DataGridViewTextBoxColumn TenDangNhap;
        private DataGridViewTextBoxColumn QuyenHan;
        private DataGridViewTextBoxColumn DienThoai;
        private DataGridViewTextBoxColumn DiaChi;
        private DataGridViewTextBoxColumn HoVaTen;
        private ComboBox cboQuyenHan;
    }
}