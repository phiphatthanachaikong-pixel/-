namespace โปรแกรมบันทึกข้อมูลผุ้ขอรับบริการ
{
    partial class โปรแกรมบันทึกข้อมูลผู้ขอรับบริการล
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
            label1 = new Label();
            groupBox1 = new GroupBox();
            dateTimePicker1 = new DateTimePicker();
            STT = new ComboBox();
            ST = new ComboBox();
            CT = new TextBox();
            DT = new TextBox();
            RN = new TextBox();
            RID = new TextBox();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            dgvRequests = new DataGridView();
            btnSave = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRequests).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(248, 47);
            label1.Name = "label1";
            label1.Size = new Size(164, 15);
            label1.TabIndex = 0;
            label1.Text = "โปรแกรมบันทึกข้อมูลผุ้ขอรับบริการ";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(dateTimePicker1);
            groupBox1.Controls.Add(btnDelete);
            groupBox1.Controls.Add(btnUpdate);
            groupBox1.Controls.Add(btnSave);
            groupBox1.Controls.Add(STT);
            groupBox1.Controls.Add(ST);
            groupBox1.Controls.Add(CT);
            groupBox1.Controls.Add(DT);
            groupBox1.Controls.Add(RN);
            groupBox1.Controls.Add(RID);
            groupBox1.Controls.Add(label8);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Location = new Point(21, 73);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(268, 400);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "ข้อมูล";
            groupBox1.UseWaitCursor = true;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(104, 124);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(144, 23);
            dateTimePicker1.TabIndex = 2;
            dateTimePicker1.UseWaitCursor = true;
            // 
            // STT
            // 
            STT.FormattingEnabled = true;
            STT.Location = new Point(103, 230);
            STT.Name = "STT";
            STT.Size = new Size(145, 23);
            STT.TabIndex = 13;
            STT.UseWaitCursor = true;
            // 
            // ST
            // 
            ST.FormattingEnabled = true;
            ST.Location = new Point(103, 93);
            ST.Name = "ST";
            ST.Size = new Size(145, 23);
            ST.TabIndex = 12;
            ST.UseWaitCursor = true;
            // 
            // CT
            // 
            CT.Location = new Point(104, 197);
            CT.Name = "CT";
            CT.Size = new Size(144, 23);
            CT.TabIndex = 11;
            CT.UseWaitCursor = true;
            // 
            // DT
            // 
            DT.Location = new Point(104, 163);
            DT.Name = "DT";
            DT.Size = new Size(144, 23);
            DT.TabIndex = 10;
            DT.UseWaitCursor = true;
            // 
            // RN
            // 
            RN.Location = new Point(104, 59);
            RN.Name = "RN";
            RN.Size = new Size(144, 23);
            RN.TabIndex = 8;
            RN.UseWaitCursor = true;
            // 
            // RID
            // 
            RID.Location = new Point(104, 29);
            RID.Name = "RID";
            RID.Size = new Size(144, 23);
            RID.TabIndex = 7;
            RID.UseWaitCursor = true;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(14, 233);
            label8.Name = "label8";
            label8.Size = new Size(39, 15);
            label8.TabIndex = 6;
            label8.Text = "Status";
            label8.UseWaitCursor = true;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(14, 197);
            label7.Name = "label7";
            label7.Size = new Size(49, 15);
            label7.TabIndex = 5;
            label7.Text = "Contact";
            label7.UseWaitCursor = true;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(14, 166);
            label6.Name = "label6";
            label6.Size = new Size(37, 15);
            label6.TabIndex = 4;
            label6.Text = "Detail";
            label6.UseWaitCursor = true;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(14, 130);
            label5.Name = "label5";
            label5.Size = new Size(73, 15);
            label5.TabIndex = 3;
            label5.Text = "RequestDate";
            label5.UseWaitCursor = true;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(14, 96);
            label4.Name = "label4";
            label4.Size = new Size(68, 15);
            label4.TabIndex = 2;
            label4.Text = "ServiceType";
            label4.UseWaitCursor = true;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(14, 62);
            label3.Name = "label3";
            label3.Size = new Size(81, 15);
            label3.TabIndex = 1;
            label3.Text = "RequestName";
            label3.UseWaitCursor = true;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(14, 32);
            label2.Name = "label2";
            label2.Size = new Size(60, 15);
            label2.TabIndex = 0;
            label2.Text = "RequestID";
            label2.UseWaitCursor = true;
            // 
            // dgvRequests
            // 
            dgvRequests.AllowUserToAddRows = false;
            dgvRequests.AllowUserToDeleteRows = false;
            dgvRequests.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRequests.Location = new Point(305, 81);
            dgvRequests.MultiSelect = false;
            dgvRequests.Name = "dgvRequests";
            dgvRequests.ReadOnly = true;
            dgvRequests.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRequests.Size = new Size(455, 392);
            dgvRequests.TabIndex = 2;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(15, 269);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(233, 30);
            btnSave.TabIndex = 3;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(15, 305);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(233, 30);
            btnUpdate.TabIndex = 4;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(15, 341);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(233, 30);
            btnDelete.TabIndex = 5;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // โปรแกรมบันทึกข้อมูลผู้ขอรับบริการล
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(784, 561);
            Controls.Add(dgvRequests);
            Controls.Add(groupBox1);
            Controls.Add(label1);
            Name = "โปรแกรมบันทึกข้อมูลผู้ขอรับบริการล";
            Text = "โปรแกรมบันทึกข้อมูลผู้ขอรับบริการ";
            Load += Form_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRequests).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private GroupBox groupBox1;
        private ComboBox STT;
        private ComboBox ST;
        private TextBox CT;
        private TextBox DT;
        private TextBox RN;
        private TextBox RID;
        private Label label8;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private DateTimePicker dateTimePicker1;
        private DataGridView dgvRequests;
        private Button btnSave;
        private Button btnUpdate;
        private Button btnDelete;
    }
}
