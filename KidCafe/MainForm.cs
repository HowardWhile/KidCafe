using System;
using System.Windows.Forms;
using System.DirectoryServices.AccountManagement;
using System.Runtime.InteropServices;

namespace KidCafe
{
    public partial class MainForm : Form
    {
        [DllImport("user32.dll")]
        public static extern bool LockWorkStation();
        private DateTime logout_time = DateTime.MaxValue;
        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            System.Console.WriteLine("[MainForm_Load]");

            DateTime now = DateTime.Now;
            DateTime rounded = new DateTime(now.Year, now.Month, now.Day, now.Hour, now.Minute, 0);
            this._time_picker.Value = rounded.AddMinutes(30);

            this._time_picker.Format = DateTimePickerFormat.Custom;
            this._time_picker.CustomFormat = "HH:mm:ss";
            this._time_picker.ShowUpDown = true; // 用上下箭頭調整時間，不要顯示月曆

            this.reset_info();
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (this.timer_main.Enabled)
            {
                // 只要不是程式主動結束，就攔截關閉事件
                if (e.CloseReason == CloseReason.UserClosing)
                {
                    e.Cancel = true;             // 取消關閉
                    this.Hide();                 // 隱藏視窗
                    this.ShowInTaskbar = false;  // 從工作列移除
                    app_notifyIcon.Visible = true;  // 確保 NotifyIcon 顯示
                    app_notifyIcon.ShowBalloonTip(1000, "KidCafe", "程式仍在背景執行，點擊圖示可重新開啟", ToolTipIcon.Info);
                }
            }
        }

        private void reset_info()
        {
            this._dtxt_status.Text = "剩餘時間: 00:00:00";


        }

        private void _btn_enable_CheckedChanged(object sender, EventArgs e)
        {
            CheckBox ckbox = (CheckBox)sender;
            System.Console.WriteLine($"[CheckedChanged] {ckbox.Checked}");

            // 當取消勾選時，要求輸入密碼
            if (!ckbox.Checked)
            {
                string password = PromptPassword();
                if (!ValidateCurrentUserPassword(password))
                {
                    MessageBox.Show("密碼錯誤，操作取消", "驗證失敗",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);

                    // 還原狀態，保持勾選
                    ckbox.Checked = true;
                    return;
                }
            }

            // 勾選時鎖定時間設定，不讓更改
            this.gbox_time_setting.Enabled = !ckbox.Checked;
            ckbox.Text = ckbox.Checked ? "Disable" : "Enable";

            if (ckbox.Checked)
            {
                // 讀取目前選擇的時間作為登出時間
                this.logout_time = this._time_picker.Value;
                System.Console.WriteLine($"[Apply] logout_time: {this.logout_time}");

                // 啟用主計時器
                this.timer_main.Enabled = true;
            }
            else
            {
                // 取消勾選 → 重置資訊
                this.reset_info();

                // 停用主計時器
                this.timer_main.Enabled = false;
            }
        }


        private void timer_main_Tick(object sender, EventArgs e)
        {
            var sp = this.logout_time - System.DateTime.Now;
            this._dtxt_status.Text = $"剩餘時間: {(int)sp.TotalHours:D2}:{sp.Minutes:D2}:{sp.Seconds:D2}";
            this.app_notifyIcon.Text = this._dtxt_status.Text;

            if (sp.TotalSeconds <= 0)
            {
                System.Console.WriteLine("[Timer] 時間到，執行鎖定並關閉程式");

                try
                {
                    // 鎖定電腦 (等同按下 Win+L)
                    LockWorkStation();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("鎖定電腦失敗：" + ex.Message, "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                // 關閉程式
                this.timer_main.Enabled = false;
                Application.Exit();
            }
        }

        private void app_notifyIcon_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            // 雙擊圖示還原視窗
            this.Show();
            this.WindowState = FormWindowState.Normal;
        }

        private void MainForm_Resize(object sender, EventArgs e)
        {
            if (this.WindowState == FormWindowState.Minimized)
            {
                this.Hide();
                this.app_notifyIcon.Visible = true;
            }
        }
    }
}
