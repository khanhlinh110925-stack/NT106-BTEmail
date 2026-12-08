using System;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace BTEmail
{
    public partial class FrmSendEmail : Form
    {
        public FrmSendEmail()
        {
            InitializeComponent();
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            using OpenFileDialog ofd = new()
            {
                Title = "Chọn tệp đính kèm",
                Filter = "Tất cả các tệp (*.*)|*.*"
            };
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                txbAttachment.Text = ofd.FileName;
            }
        }

        private async void btnSend_Click(object sender, EventArgs e)
        {
            string senderEmail = txbFrom.Text.Trim();
            string appPassword = txbPass.Text.Replace(" ", "").Trim();
            string recipientEmail = txbTo.Text.Trim();
            string subject = txbSubject.Text.Trim();
            string bodyText = rtbBody.Text;
            string attachmentPath = txbAttachment.Text.Trim();
            if (string.IsNullOrEmpty(senderEmail) || string.IsNullOrEmpty(appPassword) || string.IsNullOrEmpty(recipientEmail))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Email gửi, Mật khẩu ứng dụng và Email nhận!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            btnSend.Enabled = false;
            rtbLog.Clear();
            rtbLog.ForeColor = Color.LightGreen;
            using MemoryStream logStream = new();
            try
            {
                MimeMessage message = new();
                message.From.Add(new MailboxAddress("Khánh Linh", senderEmail));
                message.To.Add(MailboxAddress.Parse(recipientEmail));
                message.Subject = subject;
                BodyBuilder builder = new()
                {
                    TextBody = bodyText
                };
                if (!string.IsNullOrEmpty(attachmentPath) && File.Exists(attachmentPath))
                {
                    builder.Attachments.Add(attachmentPath);
                }
                message.Body = builder.ToMessageBody();
                using (ProtocolLogger logger = new(logStream, true))
                using (SmtpClient client = new(logger))
                {
                    await client.ConnectAsync("smtp.gmail.com", 465, SecureSocketOptions.SslOnConnect);
                    await client.AuthenticateAsync(senderEmail, appPassword);
                    await client.SendAsync(message);
                    await client.DisconnectAsync(true);
                }
                MessageBox.Show("Gửi email thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (AuthenticationException)
            {
                MessageBox.Show("Lỗi xác thực (535): Sai địa chỉ Gmail hoặc App Password.", "Lỗi đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (SmtpCommandException ex)
            {
                int statusCode = (int)ex.StatusCode;
                string errorType = (statusCode >= 400 && statusCode < 500)
                    ? "Lỗi tạm thời (4xx) - Có thể thử lại"
                    : "Lỗi vĩnh viễn (5xx) - Không thể gửi";
                MessageBox.Show($"{errorType}\nMã trả lời: {statusCode}\nChi tiết: {ex.Message}", "Lỗi giao thức SMTP", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Đã xảy ra lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                logStream.Position = 0;
                using StreamReader reader = new(logStream, Encoding.UTF8);
                string logContent = reader.ReadToEnd();
                rtbLog.Text = string.IsNullOrEmpty(logContent) ? "Không nhận được phản hồi từ server." : logContent;
                btnSend.Enabled = true;
            }
        }
    }
}