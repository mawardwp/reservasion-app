namespace ReservasiApp
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            Label lblJumlah;
            lblJudul = new Label();
            lblNama = new Label();
            lblTanggal = new Label();
            lblCatatan = new Label();
            txtNama = new TextBox();
            numJumlah = new NumericUpDown();
            dtpTanggal = new DateTimePicker();
            txtCatatan = new TextBox();
            btnSubmit = new Button();
            LblHasil = new GroupBox();
            lblJumlah = new Label();
            ((System.ComponentModel.ISupportInitialize)numJumlah).BeginInit();
            SuspendLayout();
            // 
            // lblJumlah
            // 
            lblJumlah.AutoSize = true;
            lblJumlah.Font = new Font("Poppins", 14F);
            lblJumlah.ForeColor = Color.DarkRed;
            lblJumlah.Location = new Point(233, 226);
            lblJumlah.Name = "lblJumlah";
            lblJumlah.Size = new Size(112, 42);
            lblJumlah.TabIndex = 2;
            lblJumlah.Text = "Jumlah";
            // 
            // lblJudul
            // 
            lblJudul.AutoSize = true;
            lblJudul.Font = new Font("Edwardian Script ITC", 45F);
            lblJudul.ForeColor = Color.DarkRed;
            lblJudul.Location = new Point(233, 38);
            lblJudul.Name = "lblJudul";
            lblJudul.Size = new Size(469, 89);
            lblJudul.TabIndex = 0;
            lblJudul.Text = "Formulir Reservasi";
            // 
            // lblNama
            // 
            lblNama.AutoSize = true;
            lblNama.Font = new Font("Poppins", 14F);
            lblNama.ForeColor = Color.DarkRed;
            lblNama.Location = new Point(233, 171);
            lblNama.Name = "lblNama";
            lblNama.Size = new Size(93, 42);
            lblNama.TabIndex = 1;
            lblNama.Text = "Nama";
            lblNama.Click += lblNama_Click;
            // 
            // lblTanggal
            // 
            lblTanggal.AutoSize = true;
            lblTanggal.Font = new Font("Poppins", 14F);
            lblTanggal.ForeColor = Color.DarkRed;
            lblTanggal.Location = new Point(233, 282);
            lblTanggal.Name = "lblTanggal";
            lblTanggal.Size = new Size(119, 42);
            lblTanggal.TabIndex = 3;
            lblTanggal.Text = "Tanggal";
            // 
            // lblCatatan
            // 
            lblCatatan.AutoSize = true;
            lblCatatan.Font = new Font("Poppins", 14F);
            lblCatatan.ForeColor = Color.DarkRed;
            lblCatatan.Location = new Point(233, 341);
            lblCatatan.Name = "lblCatatan";
            lblCatatan.Size = new Size(120, 42);
            lblCatatan.TabIndex = 4;
            lblCatatan.Text = "Catatan";
            // 
            // txtNama
            // 
            txtNama.BackColor = Color.DarkRed;
            txtNama.Font = new Font("Poppins", 12F);
            txtNama.ForeColor = Color.White;
            txtNama.Location = new Point(433, 171);
            txtNama.Multiline = true;
            txtNama.Name = "txtNama";
            txtNama.Size = new Size(206, 34);
            txtNama.TabIndex = 5;
            // 
            // numJumlah
            // 
            numJumlah.BackColor = Color.DarkRed;
            numJumlah.Font = new Font("Poppins", 12F);
            numJumlah.ForeColor = Color.White;
            numJumlah.Location = new Point(433, 234);
            numJumlah.Name = "numJumlah";
            numJumlah.Size = new Size(206, 37);
            numJumlah.TabIndex = 6;
            // 
            // dtpTanggal
            // 
            dtpTanggal.CalendarFont = new Font("Poppins", 14F);
            dtpTanggal.CalendarForeColor = Color.DarkRed;
            dtpTanggal.CalendarMonthBackground = Color.DarkRed;
            dtpTanggal.CalendarTitleBackColor = Color.DarkRed;
            dtpTanggal.CalendarTitleForeColor = Color.DarkRed;
            dtpTanggal.CalendarTrailingForeColor = Color.DarkRed;
            dtpTanggal.Location = new Point(433, 287);
            dtpTanggal.Name = "dtpTanggal";
            dtpTanggal.Size = new Size(206, 27);
            dtpTanggal.TabIndex = 7;
            // 
            // txtCatatan
            // 
            txtCatatan.BackColor = Color.DarkRed;
            txtCatatan.Font = new Font("Poppins", 12F);
            txtCatatan.ForeColor = Color.White;
            txtCatatan.Location = new Point(433, 348);
            txtCatatan.Multiline = true;
            txtCatatan.Name = "txtCatatan";
            txtCatatan.Size = new Size(294, 95);
            txtCatatan.TabIndex = 8;
            // 
            // btnSubmit
            // 
            btnSubmit.Font = new Font("Poppins", 14F);
            btnSubmit.ForeColor = Color.DarkRed;
            btnSubmit.Location = new Point(401, 479);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new Size(143, 46);
            btnSubmit.TabIndex = 9;
            btnSubmit.Text = "Submit";
            btnSubmit.UseVisualStyleBackColor = true;
            btnSubmit.Click += btnSubmit_Click;
            // 
            // LblHasil
            // 
            LblHasil.BackColor = Color.DarkRed;
            LblHasil.Font = new Font("Edwardian Script ITC", 20F);
            LblHasil.ForeColor = Color.White;
            LblHasil.Location = new Point(806, 155);
            LblHasil.Name = "LblHasil";
            LblHasil.Size = new Size(410, 288);
            LblHasil.TabIndex = 10;
            LblHasil.TabStop = false;
            LblHasil.Text = "Menampilkan Data";
            LblHasil.Enter += groupBox1_Enter;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1395, 603);
            Controls.Add(LblHasil);
            Controls.Add(btnSubmit);
            Controls.Add(txtCatatan);
            Controls.Add(dtpTanggal);
            Controls.Add(numJumlah);
            Controls.Add(txtNama);
            Controls.Add(lblCatatan);
            Controls.Add(lblTanggal);
            Controls.Add(lblJumlah);
            Controls.Add(lblNama);
            Controls.Add(lblJudul);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)numJumlah).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblJudul;
        private Label lblNama;
        private Label lblTanggal;
        private Label lblCatatan;
        private TextBox txtNama;
        private NumericUpDown numJumlah;
        private DateTimePicker dtpTanggal;
        private TextBox txtCatatan;
        private Button btnSubmit;
        private GroupBox LblHasil;
    }
}
