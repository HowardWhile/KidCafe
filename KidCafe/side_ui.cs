using System;
using System.Collections.Generic;
using System.DirectoryServices.AccountManagement;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KidCafe
{
    partial class MainForm
    {
        /// <summary>
        /// 顯示密碼輸入對話框
        /// </summary>
        private string PromptPassword()
        {
            using (Form form = new Form())
            using (TextBox textBox = new TextBox())
            using (Button okButton = new Button())
            using (Button cancelButton = new Button())
            {
                form.Text = "密碼確認";
                form.StartPosition = FormStartPosition.CenterParent;
                form.FormBorderStyle = FormBorderStyle.FixedDialog;
                form.MinimizeBox = false;
                form.MaximizeBox = false;
                form.Width = 300;
                form.Height = 150;

                textBox.PasswordChar = '*';
                textBox.Width = 250;
                textBox.Top = 20;
                textBox.Left = 15;

                okButton.Text = "確定";
                okButton.Top = 60;
                okButton.Left = 50;
                okButton.DialogResult = DialogResult.OK;

                cancelButton.Text = "取消";
                cancelButton.Top = 60;
                cancelButton.Left = 150;
                cancelButton.DialogResult = DialogResult.Cancel;

                form.Controls.Add(textBox);
                form.Controls.Add(okButton);
                form.Controls.Add(cancelButton);
                form.AcceptButton = okButton;
                form.CancelButton = cancelButton;

                if (form.ShowDialog() == DialogResult.OK)
                {
                    return textBox.Text;
                }
                return null;
            }
        }

        /// <summary>
        /// 驗證目前登入使用者密碼
        /// </summary>
        private bool ValidateCurrentUserPassword(string password)
        {
            if (string.IsNullOrEmpty(password))
                return false;

            try
            {
                using (PrincipalContext pc = new PrincipalContext(ContextType.Machine))
                {
                    string userName = Environment.UserName;
                    return pc.ValidateCredentials(userName, password);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("驗證過程出錯：" + ex.Message, "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

    }
}
