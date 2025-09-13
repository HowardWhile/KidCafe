namespace KidCafe
{
    partial class MainForm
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            _status = new StatusStrip();
            _dtxt_status = new ToolStripStatusLabel();
            tableLayoutPanel1 = new TableLayoutPanel();
            gbox_time_setting = new GroupBox();
            _time_picker = new DateTimePicker();
            _btn_enable = new CheckBox();
            timer_main = new System.Windows.Forms.Timer(components);
            app_notifyIcon = new NotifyIcon(components);
            menu_app_notifyicon = new ContextMenuStrip(components);
            open_ToolStripMenuItem = new ToolStripMenuItem();
            _status.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            gbox_time_setting.SuspendLayout();
            menu_app_notifyicon.SuspendLayout();
            SuspendLayout();
            // 
            // _status
            // 
            _status.Font = new Font("芫荽", 24F, FontStyle.Regular, GraphicsUnit.Point, 136);
            _status.Items.AddRange(new ToolStripItem[] { _dtxt_status });
            _status.Location = new Point(0, 186);
            _status.Name = "_status";
            _status.Size = new Size(284, 25);
            _status.TabIndex = 0;
            _status.Text = "statusStrip1";
            // 
            // _dtxt_status
            // 
            _dtxt_status.Font = new Font("芫荽", 12F, FontStyle.Regular, GraphicsUnit.Point, 136);
            _dtxt_status.Name = "_dtxt_status";
            _dtxt_status.Size = new Size(100, 20);
            _dtxt_status.Text = "_dtxt_status";
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Controls.Add(gbox_time_setting, 0, 0);
            tableLayoutPanel1.Controls.Add(_btn_enable, 0, 1);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 2;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Size = new Size(284, 186);
            tableLayoutPanel1.TabIndex = 1;
            // 
            // gbox_time_setting
            // 
            gbox_time_setting.Controls.Add(_time_picker);
            gbox_time_setting.Dock = DockStyle.Fill;
            gbox_time_setting.Location = new Point(3, 3);
            gbox_time_setting.Name = "gbox_time_setting";
            gbox_time_setting.Size = new Size(278, 87);
            gbox_time_setting.TabIndex = 0;
            gbox_time_setting.TabStop = false;
            gbox_time_setting.Text = "登出時間";
            // 
            // _time_picker
            // 
            _time_picker.CustomFormat = "HH:mm:ss";
            _time_picker.Dock = DockStyle.Fill;
            _time_picker.Format = DateTimePickerFormat.Time;
            _time_picker.Location = new Point(3, 19);
            _time_picker.Name = "_time_picker";
            _time_picker.RightToLeft = RightToLeft.No;
            _time_picker.ShowUpDown = true;
            _time_picker.Size = new Size(272, 23);
            _time_picker.TabIndex = 0;
            // 
            // _btn_enable
            // 
            _btn_enable.Appearance = Appearance.Button;
            _btn_enable.CheckAlign = ContentAlignment.MiddleCenter;
            _btn_enable.Dock = DockStyle.Fill;
            _btn_enable.Location = new Point(3, 96);
            _btn_enable.Name = "_btn_enable";
            _btn_enable.Size = new Size(278, 87);
            _btn_enable.TabIndex = 1;
            _btn_enable.Text = "Enable";
            _btn_enable.TextAlign = ContentAlignment.MiddleCenter;
            _btn_enable.UseVisualStyleBackColor = true;
            _btn_enable.CheckedChanged += _btn_enable_CheckedChanged;
            // 
            // timer_main
            // 
            timer_main.Tick += timer_main_Tick;
            // 
            // app_notifyIcon
            // 
            app_notifyIcon.ContextMenuStrip = menu_app_notifyicon;
            app_notifyIcon.Icon = (Icon)resources.GetObject("app_notifyIcon.Icon");
            app_notifyIcon.Text = "KidCafe";
            app_notifyIcon.Visible = true;
            app_notifyIcon.MouseDoubleClick += app_notifyIcon_MouseDoubleClick;
            // 
            // menu_app_notifyicon
            // 
            menu_app_notifyicon.Items.AddRange(new ToolStripItem[] { open_ToolStripMenuItem });
            menu_app_notifyicon.Name = "menu_app_notifyicon";
            menu_app_notifyicon.Size = new Size(99, 26);
            // 
            // open_ToolStripMenuItem
            // 
            open_ToolStripMenuItem.Name = "open_ToolStripMenuItem";
            open_ToolStripMenuItem.Size = new Size(180, 22);
            open_ToolStripMenuItem.Text = "開啟";
            //open_ToolStripMenuItem.Click += 開啟ToolStripMenuItem_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(284, 211);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(_status);
            Font = new Font("芫荽", 12F, FontStyle.Regular, GraphicsUnit.Point, 136);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MinimumSize = new Size(200, 200);
            Name = "MainForm";
            Text = "KidCafe";
            FormClosing += MainForm_FormClosing;
            Load += MainForm_Load;
            Resize += MainForm_Resize;
            _status.ResumeLayout(false);
            _status.PerformLayout();
            tableLayoutPanel1.ResumeLayout(false);
            gbox_time_setting.ResumeLayout(false);
            menu_app_notifyicon.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private StatusStrip _status;
        private TableLayoutPanel tableLayoutPanel1;
        private GroupBox gbox_time_setting;
        private DateTimePicker _time_picker;
        private ToolStripStatusLabel _dtxt_status;
        private CheckBox _btn_enable;
        private System.Windows.Forms.Timer timer_main;
        private NotifyIcon app_notifyIcon;
        private ContextMenuStrip menu_app_notifyicon;
        private ToolStripMenuItem open_ToolStripMenuItem;
    }
}
