namespace Smart_Library_Management_System
{
    partial class ReturnForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ReturnForm));
            this.picSideImage = new System.Windows.Forms.PictureBox();
            this.lblReturnBook = new System.Windows.Forms.Label();
            this.lblBookID = new System.Windows.Forms.Label();
            this.LBLBookTitle = new System.Windows.Forms.Label();
            this.lblStudentName = new System.Windows.Forms.Label();
            this.lblIssueDate = new System.Windows.Forms.Label();
            this.lblReturnDate = new System.Windows.Forms.Label();
            this.lblTotalDays = new System.Windows.Forms.Label();
            this.lblFine = new System.Windows.Forms.Label();
            this.lblSubheading = new System.Windows.Forms.Label();
            this.cmbBookID = new System.Windows.Forms.ComboBox();
            this.txtBookTitle = new System.Windows.Forms.TextBox();
            this.txtStudentName = new System.Windows.Forms.TextBox();
            this.txtTotalDays = new System.Windows.Forms.TextBox();
            this.txtFine = new System.Windows.Forms.TextBox();
            this.dtIssueDate = new System.Windows.Forms.DateTimePicker();
            this.dtReturnDate = new System.Windows.Forms.DateTimePicker();
            this.btnReturn = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnBack = new System.Windows.Forms.Button();
            this.pnlFine = new System.Windows.Forms.Panel();
            this.lblFineInfo = new System.Windows.Forms.Label();
            this.picIcon = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.picSideImage)).BeginInit();
            this.pnlFine.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picIcon)).BeginInit();
            this.SuspendLayout();
            // 
            // picSideImage
            // 
            this.picSideImage.Image = ((System.Drawing.Image)(resources.GetObject("picSideImage.Image")));
            this.picSideImage.Location = new System.Drawing.Point(0, 1);
            this.picSideImage.Name = "picSideImage";
            this.picSideImage.Size = new System.Drawing.Size(425, 712);
            this.picSideImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picSideImage.TabIndex = 0;
            this.picSideImage.TabStop = false;
            // 
            // lblReturnBook
            // 
            this.lblReturnBook.AutoSize = true;
            this.lblReturnBook.Font = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReturnBook.Location = new System.Drawing.Point(440, 21);
            this.lblReturnBook.Name = "lblReturnBook";
            this.lblReturnBook.Size = new System.Drawing.Size(334, 70);
            this.lblReturnBook.TabIndex = 1;
            this.lblReturnBook.Text = "Return Book";
            // 
            // lblBookID
            // 
            this.lblBookID.AutoSize = true;
            this.lblBookID.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBookID.Location = new System.Drawing.Point(456, 140);
            this.lblBookID.Name = "lblBookID";
            this.lblBookID.Size = new System.Drawing.Size(137, 37);
            this.lblBookID.TabIndex = 2;
            this.lblBookID.Text = "Book ID";
            // 
            // LBLBookTitle
            // 
            this.LBLBookTitle.AutoSize = true;
            this.LBLBookTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LBLBookTitle.Location = new System.Drawing.Point(456, 199);
            this.LBLBookTitle.Name = "LBLBookTitle";
            this.LBLBookTitle.Size = new System.Drawing.Size(169, 37);
            this.LBLBookTitle.TabIndex = 3;
            this.LBLBookTitle.Text = "Book Title";
            // 
            // lblStudentName
            // 
            this.lblStudentName.AutoSize = true;
            this.lblStudentName.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStudentName.Location = new System.Drawing.Point(456, 258);
            this.lblStudentName.Name = "lblStudentName";
            this.lblStudentName.Size = new System.Drawing.Size(234, 37);
            this.lblStudentName.TabIndex = 4;
            this.lblStudentName.Text = "Student Name";
            // 
            // lblIssueDate
            // 
            this.lblIssueDate.AutoSize = true;
            this.lblIssueDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblIssueDate.Location = new System.Drawing.Point(456, 315);
            this.lblIssueDate.Name = "lblIssueDate";
            this.lblIssueDate.Size = new System.Drawing.Size(178, 37);
            this.lblIssueDate.TabIndex = 5;
            this.lblIssueDate.Text = "Issue Date";
            // 
            // lblReturnDate
            // 
            this.lblReturnDate.AutoSize = true;
            this.lblReturnDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReturnDate.Location = new System.Drawing.Point(456, 378);
            this.lblReturnDate.Name = "lblReturnDate";
            this.lblReturnDate.Size = new System.Drawing.Size(199, 37);
            this.lblReturnDate.TabIndex = 6;
            this.lblReturnDate.Text = "Return Date";
            // 
            // lblTotalDays
            // 
            this.lblTotalDays.AutoSize = true;
            this.lblTotalDays.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalDays.Location = new System.Drawing.Point(456, 442);
            this.lblTotalDays.Name = "lblTotalDays";
            this.lblTotalDays.Size = new System.Drawing.Size(180, 37);
            this.lblTotalDays.TabIndex = 7;
            this.lblTotalDays.Text = "Total Days";
            // 
            // lblFine
            // 
            this.lblFine.AutoSize = true;
            this.lblFine.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFine.Location = new System.Drawing.Point(456, 501);
            this.lblFine.Name = "lblFine";
            this.lblFine.Size = new System.Drawing.Size(157, 37);
            this.lblFine.TabIndex = 8;
            this.lblFine.Text = "Fine (Rs)";
            // 
            // lblSubheading
            // 
            this.lblSubheading.AutoSize = true;
            this.lblSubheading.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold);
            this.lblSubheading.ForeColor = System.Drawing.Color.Red;
            this.lblSubheading.Location = new System.Drawing.Point(803, 48);
            this.lblSubheading.Name = "lblSubheading";
            this.lblSubheading.Size = new System.Drawing.Size(263, 37);
            this.lblSubheading.TabIndex = 9;
            this.lblSubheading.Text = "Fine Calculation";
            // 
            // cmbBookID
            // 
            this.cmbBookID.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.cmbBookID.FormattingEnabled = true;
            this.cmbBookID.Location = new System.Drawing.Point(723, 142);
            this.cmbBookID.Name = "cmbBookID";
            this.cmbBookID.Size = new System.Drawing.Size(298, 38);
            this.cmbBookID.TabIndex = 10;
            this.cmbBookID.SelectedIndexChanged += new System.EventHandler(this.cmbBookID_SelectedIndexChanged);
            // 
            // txtBookTitle
            // 
            this.txtBookTitle.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtBookTitle.Location = new System.Drawing.Point(723, 199);
            this.txtBookTitle.Name = "txtBookTitle";
            this.txtBookTitle.ReadOnly = true;
            this.txtBookTitle.Size = new System.Drawing.Size(298, 37);
            this.txtBookTitle.TabIndex = 11;
            
            // 
            // txtStudentName
            // 
            this.txtStudentName.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtStudentName.Location = new System.Drawing.Point(723, 260);
            this.txtStudentName.Name = "txtStudentName";
            this.txtStudentName.Size = new System.Drawing.Size(298, 37);
            this.txtStudentName.TabIndex = 12;
            // 
            // txtTotalDays
            // 
            this.txtTotalDays.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTotalDays.Location = new System.Drawing.Point(723, 442);
            this.txtTotalDays.Name = "txtTotalDays";
            this.txtTotalDays.ReadOnly = true;
            this.txtTotalDays.Size = new System.Drawing.Size(296, 37);
            this.txtTotalDays.TabIndex = 14;
          
            // 
            // txtFine
            // 
            this.txtFine.BackColor = System.Drawing.Color.White;
            this.txtFine.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFine.ForeColor = System.Drawing.Color.Red;
            this.txtFine.Location = new System.Drawing.Point(723, 503);
            this.txtFine.Name = "txtFine";
            this.txtFine.ReadOnly = true;
            this.txtFine.Size = new System.Drawing.Size(296, 37);
            this.txtFine.TabIndex = 15;
            // 
            // dtIssueDate
            // 
            this.dtIssueDate.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtIssueDate.Location = new System.Drawing.Point(723, 315);
            this.dtIssueDate.Name = "dtIssueDate";
            this.dtIssueDate.Size = new System.Drawing.Size(296, 37);
            this.dtIssueDate.TabIndex = 16;
            // 
            // dtReturnDate
            // 
            this.dtReturnDate.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtReturnDate.Location = new System.Drawing.Point(723, 381);
            this.dtReturnDate.Name = "dtReturnDate";
            this.dtReturnDate.Size = new System.Drawing.Size(298, 37);
            this.dtReturnDate.TabIndex = 17;
            this.dtReturnDate.ValueChanged += new System.EventHandler(this.dtReturnDate_ValueChanged);
            // 
            // btnReturn
            // 
            this.btnReturn.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReturn.Location = new System.Drawing.Point(463, 614);
            this.btnReturn.Name = "btnReturn";
            this.btnReturn.Size = new System.Drawing.Size(201, 62);
            this.btnReturn.TabIndex = 18;
            this.btnReturn.Text = "RETURN ";
            this.btnReturn.UseVisualStyleBackColor = true;
            this.btnReturn.Click += new System.EventHandler(this.btnReturn_Click);
            // 
            // btnClear
            // 
            this.btnClear.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClear.Location = new System.Drawing.Point(682, 614);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(183, 62);
            this.btnClear.TabIndex = 19;
            this.btnClear.Text = "CLEAR";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnBack
            // 
            this.btnBack.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBack.Location = new System.Drawing.Point(884, 614);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(199, 62);
            this.btnBack.TabIndex = 20;
            this.btnBack.Text = "BACK";
            this.btnBack.UseVisualStyleBackColor = true;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // pnlFine
            // 
            this.pnlFine.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pnlFine.Controls.Add(this.lblFineInfo);
            this.pnlFine.Location = new System.Drawing.Point(1140, 61);
            this.pnlFine.Name = "pnlFine";
            this.pnlFine.Size = new System.Drawing.Size(393, 175);
            this.pnlFine.TabIndex = 21;
            // 
            // lblFineInfo
            // 
            this.lblFineInfo.AutoSize = true;
            this.lblFineInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFineInfo.ForeColor = System.Drawing.Color.Red;
            this.lblFineInfo.Location = new System.Drawing.Point(58, 52);
            this.lblFineInfo.Name = "lblFineInfo";
            this.lblFineInfo.Size = new System.Drawing.Size(277, 64);
            this.lblFineInfo.TabIndex = 0;
            this.lblFineInfo.Text = "No fine for 7 Days\r\nRs 20 per extra day\r\n";
            // 
            // picIcon
            // 
            this.picIcon.Image = ((System.Drawing.Image)(resources.GetObject("picIcon.Image")));
            this.picIcon.Location = new System.Drawing.Point(1189, 272);
            this.picIcon.Name = "picIcon";
            this.picIcon.Size = new System.Drawing.Size(304, 268);
            this.picIcon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picIcon.TabIndex = 22;
            this.picIcon.TabStop = false;
            // 
            // ReturnForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Moccasin;
            this.ClientSize = new System.Drawing.Size(1583, 715);
            this.Controls.Add(this.picIcon);
            this.Controls.Add(this.pnlFine);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnReturn);
            this.Controls.Add(this.dtReturnDate);
            this.Controls.Add(this.dtIssueDate);
            this.Controls.Add(this.txtFine);
            this.Controls.Add(this.txtTotalDays);
            this.Controls.Add(this.txtStudentName);
            this.Controls.Add(this.txtBookTitle);
            this.Controls.Add(this.cmbBookID);
            this.Controls.Add(this.lblSubheading);
            this.Controls.Add(this.lblFine);
            this.Controls.Add(this.lblTotalDays);
            this.Controls.Add(this.lblReturnDate);
            this.Controls.Add(this.lblIssueDate);
            this.Controls.Add(this.lblStudentName);
            this.Controls.Add(this.LBLBookTitle);
            this.Controls.Add(this.lblBookID);
            this.Controls.Add(this.lblReturnBook);
            this.Controls.Add(this.picSideImage);
            this.Name = "ReturnForm";
            this.Text = "Return Book Form";
            this.Load += new System.EventHandler(this.ReturnForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.picSideImage)).EndInit();
            this.pnlFine.ResumeLayout(false);
            this.pnlFine.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picIcon)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox picSideImage;
        private System.Windows.Forms.Label lblReturnBook;
        private System.Windows.Forms.Label lblBookID;
        private System.Windows.Forms.Label LBLBookTitle;
        private System.Windows.Forms.Label lblStudentName;
        private System.Windows.Forms.Label lblIssueDate;
        private System.Windows.Forms.Label lblReturnDate;
        private System.Windows.Forms.Label lblTotalDays;
        private System.Windows.Forms.Label lblFine;
        private System.Windows.Forms.Label lblSubheading;
        private System.Windows.Forms.ComboBox cmbBookID;
        private System.Windows.Forms.TextBox txtBookTitle;
        private System.Windows.Forms.TextBox txtStudentName;
        private System.Windows.Forms.TextBox txtTotalDays;
        private System.Windows.Forms.TextBox txtFine;
        private System.Windows.Forms.DateTimePicker dtIssueDate;
        private System.Windows.Forms.DateTimePicker dtReturnDate;
        private System.Windows.Forms.Button btnReturn;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Panel pnlFine;
        private System.Windows.Forms.Label lblFineInfo;
        private System.Windows.Forms.PictureBox picIcon;
    }
}