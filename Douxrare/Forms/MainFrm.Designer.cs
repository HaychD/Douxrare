namespace Douxrare.Forms
{
    partial class MainFrm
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
            this.components = new System.ComponentModel.Container();
            this.guna2Panel1 = new Guna.UI2.WinForms.Guna2Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.itemBox = new Guna.UI2.WinForms.Guna2GroupBox();
            this.resetBtn = new Guna.UI2.WinForms.Guna2Button();
            this.label2 = new System.Windows.Forms.Label();
            this.itemIdsTxt = new Guna.UI2.WinForms.Guna2TextBox();
            this.applyBtn = new Guna.UI2.WinForms.Guna2Button();
            this.loginBox = new Guna.UI2.WinForms.Guna2GroupBox();
            this.userTxt = new Guna.UI2.WinForms.Guna2TextBox();
            this.btnLogin = new Guna.UI2.WinForms.Guna2Button();
            this.passTxt = new Guna.UI2.WinForms.Guna2TextBox();
            this.GunaMsg = new Guna.UI2.WinForms.Guna2MessageDialog();
            this.genderToggle = new Guna.UI2.WinForms.Guna2ToggleSwitch();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.label3 = new System.Windows.Forms.Label();
            this.guna2Panel1.SuspendLayout();
            this.itemBox.SuspendLayout();
            this.loginBox.SuspendLayout();
            this.SuspendLayout();
            // 
            // guna2Panel1
            // 
            this.guna2Panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(36)))), ((int)(((byte)(36)))));
            this.guna2Panel1.Controls.Add(this.label1);
            this.guna2Panel1.Controls.Add(this.itemBox);
            this.guna2Panel1.Controls.Add(this.loginBox);
            this.guna2Panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.guna2Panel1.Location = new System.Drawing.Point(0, 0);
            this.guna2Panel1.Name = "guna2Panel1";
            this.guna2Panel1.Size = new System.Drawing.Size(414, 528);
            this.guna2Panel1.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Consolas", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(193)))), ((int)(((byte)(200)))), ((int)(((byte)(207)))));
            this.label1.Location = new System.Drawing.Point(179, 214);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(56, 15);
            this.label1.TabIndex = 3;
            this.label1.Text = "~ Khora";
            // 
            // itemBox
            // 
            this.itemBox.BackColor = System.Drawing.Color.Transparent;
            this.itemBox.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(192)))), ((int)(((byte)(214)))));
            this.itemBox.BorderRadius = 6;
            this.itemBox.BorderStyle = System.Drawing.Drawing2D.DashStyle.Custom;
            this.itemBox.BorderThickness = 2;
            this.itemBox.Controls.Add(this.label3);
            this.itemBox.Controls.Add(this.genderToggle);
            this.itemBox.Controls.Add(this.resetBtn);
            this.itemBox.Controls.Add(this.label2);
            this.itemBox.Controls.Add(this.itemIdsTxt);
            this.itemBox.Controls.Add(this.applyBtn);
            this.itemBox.CustomBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(192)))), ((int)(((byte)(214)))));
            this.itemBox.CustomBorderThickness = new System.Windows.Forms.Padding(2, 35, 2, 2);
            this.itemBox.Enabled = false;
            this.itemBox.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(36)))), ((int)(((byte)(36)))));
            this.itemBox.Font = new System.Drawing.Font("Consolas", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.itemBox.ForeColor = System.Drawing.Color.Black;
            this.itemBox.Location = new System.Drawing.Point(13, 235);
            this.itemBox.Name = "itemBox";
            this.itemBox.Size = new System.Drawing.Size(389, 281);
            this.itemBox.TabIndex = 4;
            this.itemBox.Text = "Item Softer Box";
            this.itemBox.UseTransparentBackground = true;
            // 
            // resetBtn
            // 
            this.resetBtn.Animated = true;
            this.resetBtn.AutoRoundedCorners = true;
            this.resetBtn.BorderRadius = 17;
            this.resetBtn.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.resetBtn.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.resetBtn.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.resetBtn.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.resetBtn.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(192)))), ((int)(((byte)(214)))));
            this.resetBtn.Font = new System.Drawing.Font("Consolas", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.resetBtn.ForeColor = System.Drawing.Color.White;
            this.resetBtn.Location = new System.Drawing.Point(193, 99);
            this.resetBtn.Name = "resetBtn";
            this.resetBtn.Size = new System.Drawing.Size(144, 36);
            this.resetBtn.TabIndex = 6;
            this.resetBtn.Text = "Reset Avatar";
            this.resetBtn.Click += new System.EventHandler(this.resetBtn_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Consolas", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(192)))), ((int)(((byte)(214)))));
            this.label2.Location = new System.Drawing.Point(7, 138);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(371, 75);
            this.label2.TabIndex = 5;
            this.label2.Text = "Make sure to separate items by \'|\' and colors by \',\'\r\n      For default colors, j" +
    "ust put #DEF instead\r\n\r\n     Optionally, add more \':\' with your item\r\n         t" +
    "o adjust it\'s size:spacing:angle";
            // 
            // itemIdsTxt
            // 
            this.itemIdsTxt.Animated = true;
            this.itemIdsTxt.AutoRoundedCorners = true;
            this.itemIdsTxt.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(192)))), ((int)(((byte)(214)))));
            this.itemIdsTxt.BorderRadius = 17;
            this.itemIdsTxt.BorderThickness = 2;
            this.itemIdsTxt.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.itemIdsTxt.DefaultText = "";
            this.itemIdsTxt.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.itemIdsTxt.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.itemIdsTxt.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.itemIdsTxt.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.itemIdsTxt.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(44)))), ((int)(((byte)(52)))));
            this.itemIdsTxt.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(192)))), ((int)(((byte)(214)))));
            this.itemIdsTxt.Font = new System.Drawing.Font("Consolas", 9.75F);
            this.itemIdsTxt.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(193)))), ((int)(((byte)(200)))), ((int)(((byte)(207)))));
            this.itemIdsTxt.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(192)))), ((int)(((byte)(214)))));
            this.itemIdsTxt.Location = new System.Drawing.Point(48, 57);
            this.itemIdsTxt.Name = "itemIdsTxt";
            this.itemIdsTxt.PasswordChar = '\0';
            this.itemIdsTxt.PlaceholderText = "ItemID/Actor:#DEF/#000000,#FFFFFF ...";
            this.itemIdsTxt.SelectedText = "";
            this.itemIdsTxt.Size = new System.Drawing.Size(289, 36);
            this.itemIdsTxt.TabIndex = 0;
            this.itemIdsTxt.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // applyBtn
            // 
            this.applyBtn.Animated = true;
            this.applyBtn.AutoRoundedCorners = true;
            this.applyBtn.BorderRadius = 17;
            this.applyBtn.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.applyBtn.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.applyBtn.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.applyBtn.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.applyBtn.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(192)))), ((int)(((byte)(214)))));
            this.applyBtn.Font = new System.Drawing.Font("Consolas", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.applyBtn.ForeColor = System.Drawing.Color.White;
            this.applyBtn.Location = new System.Drawing.Point(48, 99);
            this.applyBtn.Name = "applyBtn";
            this.applyBtn.Size = new System.Drawing.Size(144, 36);
            this.applyBtn.TabIndex = 2;
            this.applyBtn.Text = "Apply Items";
            this.applyBtn.Click += new System.EventHandler(this.applyBtn_Click);
            // 
            // loginBox
            // 
            this.loginBox.BackColor = System.Drawing.Color.Transparent;
            this.loginBox.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(121)))), ((int)(((byte)(143)))));
            this.loginBox.BorderRadius = 6;
            this.loginBox.BorderStyle = System.Drawing.Drawing2D.DashStyle.Custom;
            this.loginBox.BorderThickness = 2;
            this.loginBox.Controls.Add(this.userTxt);
            this.loginBox.Controls.Add(this.btnLogin);
            this.loginBox.Controls.Add(this.passTxt);
            this.loginBox.CustomBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(121)))), ((int)(((byte)(143)))));
            this.loginBox.CustomBorderThickness = new System.Windows.Forms.Padding(2, 35, 2, 2);
            this.loginBox.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(36)))), ((int)(((byte)(36)))));
            this.loginBox.Font = new System.Drawing.Font("Consolas", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.loginBox.ForeColor = System.Drawing.Color.Black;
            this.loginBox.Location = new System.Drawing.Point(13, 12);
            this.loginBox.Name = "loginBox";
            this.loginBox.Size = new System.Drawing.Size(389, 196);
            this.loginBox.TabIndex = 3;
            this.loginBox.Text = "Login Box";
            this.loginBox.UseTransparentBackground = true;
            // 
            // userTxt
            // 
            this.userTxt.Animated = true;
            this.userTxt.AutoRoundedCorners = true;
            this.userTxt.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(121)))), ((int)(((byte)(143)))));
            this.userTxt.BorderRadius = 17;
            this.userTxt.BorderThickness = 2;
            this.userTxt.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.userTxt.DefaultText = "";
            this.userTxt.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.userTxt.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.userTxt.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.userTxt.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.userTxt.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(44)))), ((int)(((byte)(52)))));
            this.userTxt.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(121)))), ((int)(((byte)(143)))));
            this.userTxt.Font = new System.Drawing.Font("Consolas", 9.75F);
            this.userTxt.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(193)))), ((int)(((byte)(200)))), ((int)(((byte)(207)))));
            this.userTxt.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(121)))), ((int)(((byte)(143)))));
            this.userTxt.Location = new System.Drawing.Point(92, 55);
            this.userTxt.Name = "userTxt";
            this.userTxt.PasswordChar = '\0';
            this.userTxt.PlaceholderText = "Actor Name";
            this.userTxt.SelectedText = "";
            this.userTxt.Size = new System.Drawing.Size(200, 36);
            this.userTxt.TabIndex = 0;
            this.userTxt.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // btnLogin
            // 
            this.btnLogin.Animated = true;
            this.btnLogin.AutoRoundedCorners = true;
            this.btnLogin.BorderRadius = 17;
            this.btnLogin.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnLogin.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnLogin.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnLogin.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnLogin.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(121)))), ((int)(((byte)(143)))));
            this.btnLogin.Font = new System.Drawing.Font("Consolas", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogin.ForeColor = System.Drawing.Color.White;
            this.btnLogin.Location = new System.Drawing.Point(92, 139);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(200, 36);
            this.btnLogin.TabIndex = 2;
            this.btnLogin.Text = "Login";
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            // 
            // passTxt
            // 
            this.passTxt.Animated = true;
            this.passTxt.AutoRoundedCorners = true;
            this.passTxt.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(121)))), ((int)(((byte)(143)))));
            this.passTxt.BorderRadius = 17;
            this.passTxt.BorderThickness = 2;
            this.passTxt.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.passTxt.DefaultText = "";
            this.passTxt.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.passTxt.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.passTxt.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.passTxt.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.passTxt.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(44)))), ((int)(((byte)(52)))));
            this.passTxt.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(121)))), ((int)(((byte)(143)))));
            this.passTxt.Font = new System.Drawing.Font("Consolas", 9.75F);
            this.passTxt.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(193)))), ((int)(((byte)(200)))), ((int)(((byte)(207)))));
            this.passTxt.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(121)))), ((int)(((byte)(143)))));
            this.passTxt.Location = new System.Drawing.Point(92, 97);
            this.passTxt.Name = "passTxt";
            this.passTxt.PasswordChar = '●';
            this.passTxt.PlaceholderText = "Password";
            this.passTxt.SelectedText = "";
            this.passTxt.Size = new System.Drawing.Size(200, 36);
            this.passTxt.TabIndex = 1;
            this.passTxt.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.passTxt.UseSystemPasswordChar = true;
            // 
            // GunaMsg
            // 
            this.GunaMsg.Buttons = Guna.UI2.WinForms.MessageDialogButtons.OK;
            this.GunaMsg.Caption = null;
            this.GunaMsg.Icon = Guna.UI2.WinForms.MessageDialogIcon.None;
            this.GunaMsg.Parent = this;
            this.GunaMsg.Style = Guna.UI2.WinForms.MessageDialogStyle.Dark;
            this.GunaMsg.Text = null;
            // 
            // genderToggle
            // 
            this.genderToggle.Animated = true;
            this.genderToggle.CheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.genderToggle.CheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.genderToggle.CheckedState.InnerBorderColor = System.Drawing.Color.White;
            this.genderToggle.CheckedState.InnerColor = System.Drawing.Color.White;
            this.genderToggle.Location = new System.Drawing.Point(175, 220);
            this.genderToggle.Name = "genderToggle";
            this.genderToggle.Size = new System.Drawing.Size(35, 20);
            this.genderToggle.TabIndex = 7;
            this.genderToggle.UncheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(137)))), ((int)(((byte)(149)))));
            this.genderToggle.UncheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(137)))), ((int)(((byte)(149)))));
            this.genderToggle.UncheckedState.InnerBorderColor = System.Drawing.Color.White;
            this.genderToggle.UncheckedState.InnerColor = System.Drawing.Color.White;
            this.genderToggle.CheckedChanged += new System.EventHandler(this.genderToggle_CheckedChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Consolas", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(192)))), ((int)(((byte)(214)))));
            this.label3.Location = new System.Drawing.Point(35, 243);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(315, 30);
            this.label3.TabIndex = 8;
            this.label3.Text = "Use this toggle to change your avatar gender\r\nduring the softing process";
            // 
            // MainFrm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(414, 528);
            this.Controls.Add(this.guna2Panel1);
            this.MaximizeBox = false;
            this.MaximumSize = new System.Drawing.Size(430, 567);
            this.MinimumSize = new System.Drawing.Size(430, 567);
            this.Name = "MainFrm";
            this.Opacity = 0.9D;
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Douxrare | Avatar Builder v1.0";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainFrm_FormClosing);
            this.guna2Panel1.ResumeLayout(false);
            this.guna2Panel1.PerformLayout();
            this.itemBox.ResumeLayout(false);
            this.itemBox.PerformLayout();
            this.loginBox.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2Panel guna2Panel1;
        private Guna.UI2.WinForms.Guna2GroupBox loginBox;
        private Guna.UI2.WinForms.Guna2Button btnLogin;
        private Guna.UI2.WinForms.Guna2TextBox passTxt;
        private Guna.UI2.WinForms.Guna2TextBox userTxt;
        private Guna.UI2.WinForms.Guna2GroupBox itemBox;
        private Guna.UI2.WinForms.Guna2TextBox itemIdsTxt;
        private Guna.UI2.WinForms.Guna2Button applyBtn;
        private System.Windows.Forms.Label label1;
        private Guna.UI2.WinForms.Guna2MessageDialog GunaMsg;
        private System.Windows.Forms.Label label2;
        private Guna.UI2.WinForms.Guna2Button resetBtn;
        private Guna.UI2.WinForms.Guna2ToggleSwitch genderToggle;
        private System.Windows.Forms.ToolTip toolTip1;
        private System.Windows.Forms.Label label3;
    }
}