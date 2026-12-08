namespace BTEmail
{
    partial class FrmSendEmail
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmSendEmail));
            lblFrom = new Label();
            lblPass = new Label();
            btnTo = new Label();
            lblSubject = new Label();
            lblAttachment = new Label();
            btnBrowse = new Button();
            lblBody = new Label();
            rtbBody = new RichTextBox();
            btnSend = new Button();
            txbFrom = new TextBox();
            txbPass = new TextBox();
            txbAttachment = new TextBox();
            txbSubject = new TextBox();
            txbTo = new TextBox();
            lblSMTP = new Label();
            rtbLog = new RichTextBox();
            SuspendLayout();
            // 
            // lblFrom
            // 
            lblFrom.AutoSize = true;
            lblFrom.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 163);
            lblFrom.Location = new Point(11, 9);
            lblFrom.Name = "lblFrom";
            lblFrom.Size = new Size(180, 28);
            lblFrom.TabIndex = 0;
            lblFrom.Text = " Email gửi (From):";
            // 
            // lblPass
            // 
            lblPass.AutoSize = true;
            lblPass.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 163);
            lblPass.Location = new Point(11, 53);
            lblPass.Name = "lblPass";
            lblPass.Size = new Size(216, 28);
            lblPass.TabIndex = 1;
            lblPass.Text = "Mật khẩu (Password):";
            // 
            // btnTo
            // 
            btnTo.AutoSize = true;
            btnTo.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 163);
            btnTo.Location = new Point(13, 97);
            btnTo.Name = "btnTo";
            btnTo.Size = new Size(164, 28);
            btnTo.TabIndex = 2;
            btnTo.Text = "Email nhận (To):";
            // 
            // lblSubject
            // 
            lblSubject.AutoSize = true;
            lblSubject.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 163);
            lblSubject.Location = new Point(11, 141);
            lblSubject.Name = "lblSubject";
            lblSubject.Size = new Size(178, 28);
            lblSubject.TabIndex = 3;
            lblSubject.Text = "Tiêu đề (Subject):";
            // 
            // lblAttachment
            // 
            lblAttachment.AutoSize = true;
            lblAttachment.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 163);
            lblAttachment.Location = new Point(11, 175);
            lblAttachment.Name = "lblAttachment";
            lblAttachment.Size = new Size(279, 28);
            lblAttachment.TabIndex = 4;
            lblAttachment.Text = "Tệp đính kèm (Attachment):";
            // 
            // btnBrowse
            // 
            btnBrowse.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnBrowse.BackColor = SystemColors.ControlLight;
            btnBrowse.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 163);
            btnBrowse.Location = new Point(496, 206);
            btnBrowse.Name = "btnBrowse";
            btnBrowse.Size = new Size(123, 36);
            btnBrowse.TabIndex = 5;
            btnBrowse.Text = "Chọn tệp";
            btnBrowse.UseVisualStyleBackColor = false;
            btnBrowse.Click += btnBrowse_Click;
            // 
            // lblBody
            // 
            lblBody.AutoSize = true;
            lblBody.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 163);
            lblBody.Location = new Point(11, 240);
            lblBody.Name = "lblBody";
            lblBody.Size = new Size(173, 28);
            lblBody.TabIndex = 6;
            lblBody.Text = "Nội dung (Body):";
            // 
            // rtbBody
            // 
            rtbBody.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            rtbBody.Location = new Point(11, 271);
            rtbBody.Name = "rtbBody";
            rtbBody.Size = new Size(608, 311);
            rtbBody.TabIndex = 7;
            rtbBody.Text = "";
            // 
            // btnSend
            // 
            btnSend.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnSend.BackColor = SystemColors.ActiveCaption;
            btnSend.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 163);
            btnSend.Location = new Point(11, 599);
            btnSend.Name = "btnSend";
            btnSend.Size = new Size(138, 46);
            btnSend.TabIndex = 8;
            btnSend.Text = "Gửi Email";
            btnSend.UseVisualStyleBackColor = false;
            btnSend.Click += btnSend_Click;
            // 
            // txbFrom
            // 
            txbFrom.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 163);
            txbFrom.Location = new Point(236, 9);
            txbFrom.Name = "txbFrom";
            txbFrom.Size = new Size(383, 31);
            txbFrom.TabIndex = 9;
            // 
            // txbPass
            // 
            txbPass.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 163);
            txbPass.Location = new Point(236, 53);
            txbPass.Name = "txbPass";
            txbPass.Size = new Size(383, 31);
            txbPass.TabIndex = 10;
            txbPass.UseSystemPasswordChar = true;
            // 
            // txbAttachment
            // 
            txbAttachment.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 163);
            txbAttachment.Location = new Point(11, 206);
            txbAttachment.Name = "txbAttachment";
            txbAttachment.Size = new Size(467, 31);
            txbAttachment.TabIndex = 11;
            // 
            // txbSubject
            // 
            txbSubject.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 163);
            txbSubject.Location = new Point(236, 141);
            txbSubject.Name = "txbSubject";
            txbSubject.Size = new Size(383, 31);
            txbSubject.TabIndex = 12;
            // 
            // txbTo
            // 
            txbTo.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 163);
            txbTo.Location = new Point(236, 97);
            txbTo.Name = "txbTo";
            txbTo.Size = new Size(383, 31);
            txbTo.TabIndex = 13;
            // 
            // lblSMTP
            // 
            lblSMTP.AutoSize = true;
            lblSMTP.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 163);
            lblSMTP.Location = new Point(649, 9);
            lblSMTP.Name = "lblSMTP";
            lblSMTP.Size = new Size(203, 28);
            lblSMTP.TabIndex = 14;
            lblSMTP.Text = " SMTP Protocol Log:";
            // 
            // rtbLog
            // 
            rtbLog.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            rtbLog.BackColor = Color.Black;
            rtbLog.ForeColor = Color.LightGreen;
            rtbLog.Location = new Point(649, 40);
            rtbLog.Name = "rtbLog";
            rtbLog.ReadOnly = true;
            rtbLog.Size = new Size(471, 601);
            rtbLog.TabIndex = 15;
            rtbLog.Text = "";
            // 
            // FrmSendEmail
            // 
            AutoScaleDimensions = new SizeF(120F, 120F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(1137, 656);
            Controls.Add(rtbLog);
            Controls.Add(lblSMTP);
            Controls.Add(txbTo);
            Controls.Add(txbSubject);
            Controls.Add(txbAttachment);
            Controls.Add(txbPass);
            Controls.Add(txbFrom);
            Controls.Add(btnSend);
            Controls.Add(rtbBody);
            Controls.Add(lblBody);
            Controls.Add(btnBrowse);
            Controls.Add(lblAttachment);
            Controls.Add(lblSubject);
            Controls.Add(btnTo);
            Controls.Add(lblPass);
            Controls.Add(lblFrom);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "FrmSendEmail";
            Text = "Send Email";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblFrom;
        private Label lblPass;
        private Label btnTo;
        private Label lblSubject;
        private Label lblAttachment;
        private Button btnBrowse;
        private Label lblBody;
        private RichTextBox rtbBody;
        private Button btnSend;
        private TextBox txbFrom;
        private TextBox txbPass;
        private TextBox txbAttachment;
        private TextBox txbSubject;
        private TextBox txbTo;
        private Label lblSMTP;
        private RichTextBox rtbLog;
    }
}
