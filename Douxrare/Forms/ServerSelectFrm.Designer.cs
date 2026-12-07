namespace Douxrare.Forms
{
    partial class ServerSelectFrm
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
            this.guna2Panel1 = new Guna.UI2.WinForms.Guna2Panel();
            this.serverTxt = new Guna.UI2.WinForms.Guna2ComboBox();
            this.btnSel = new Guna.UI2.WinForms.Guna2Button();
            this.label1 = new System.Windows.Forms.Label();
            this.guna2Panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // guna2Panel1
            // 
            this.guna2Panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(36)))), ((int)(((byte)(36)))));
            this.guna2Panel1.Controls.Add(this.label1);
            this.guna2Panel1.Controls.Add(this.serverTxt);
            this.guna2Panel1.Controls.Add(this.btnSel);
            this.guna2Panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.guna2Panel1.Location = new System.Drawing.Point(0, 0);
            this.guna2Panel1.Name = "guna2Panel1";
            this.guna2Panel1.Size = new System.Drawing.Size(290, 143);
            this.guna2Panel1.TabIndex = 1;
            // 
            // serverTxt
            // 
            this.serverTxt.AutoRoundedCorners = true;
            this.serverTxt.BackColor = System.Drawing.Color.Transparent;
            this.serverTxt.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(0)))), ((int)(((byte)(82)))));
            this.serverTxt.BorderRadius = 17;
            this.serverTxt.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.serverTxt.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.serverTxt.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(44)))), ((int)(((byte)(52)))));
            this.serverTxt.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(0)))), ((int)(((byte)(82)))));
            this.serverTxt.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(0)))), ((int)(((byte)(82)))));
            this.serverTxt.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.serverTxt.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(137)))), ((int)(((byte)(149)))));
            this.serverTxt.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(0)))), ((int)(((byte)(82)))));
            this.serverTxt.IntegralHeight = false;
            this.serverTxt.ItemHeight = 30;
            this.serverTxt.Items.AddRange(new object[] {
            "SELECT SERVER",
            "US",
            "GB",
            "CA",
            "AU",
            "NZ",
            "FR",
            "PL",
            "DE",
            "NL",
            "DK",
            "SE",
            "NO",
            "FI",
            "TR",
            "IE",
            "ES"});
            this.serverTxt.Location = new System.Drawing.Point(43, 31);
            this.serverTxt.Name = "serverTxt";
            this.serverTxt.Size = new System.Drawing.Size(200, 36);
            this.serverTxt.TabIndex = 3;
            this.serverTxt.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.serverTxt.TextTransform = Guna.UI2.WinForms.Enums.TextTransform.UpperCase;
            // 
            // btnSel
            // 
            this.btnSel.Animated = true;
            this.btnSel.AutoRoundedCorners = true;
            this.btnSel.BorderRadius = 17;
            this.btnSel.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnSel.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnSel.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnSel.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnSel.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(0)))), ((int)(((byte)(82)))));
            this.btnSel.Font = new System.Drawing.Font("Consolas", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSel.ForeColor = System.Drawing.Color.White;
            this.btnSel.Location = new System.Drawing.Point(43, 73);
            this.btnSel.Name = "btnSel";
            this.btnSel.Size = new System.Drawing.Size(200, 36);
            this.btnSel.TabIndex = 2;
            this.btnSel.Text = "Submit";
            this.btnSel.Click += new System.EventHandler(this.btnSel_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Consolas", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(193)))), ((int)(((byte)(200)))), ((int)(((byte)(207)))));
            this.label1.Location = new System.Drawing.Point(12, 119);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(56, 15);
            this.label1.TabIndex = 4;
            this.label1.Text = "~ Khora";
            // 
            // ServerSelectFrm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(290, 143);
            this.Controls.Add(this.guna2Panel1);
            this.MaximizeBox = false;
            this.MaximumSize = new System.Drawing.Size(306, 182);
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(306, 182);
            this.Name = "ServerSelectFrm";
            this.Opacity = 0.9D;
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Douxrare | Server Selection";
            this.Load += new System.EventHandler(this.ServerSelectFrm_Load);
            this.guna2Panel1.ResumeLayout(false);
            this.guna2Panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2Panel guna2Panel1;
        private Guna.UI2.WinForms.Guna2ComboBox serverTxt;
        private Guna.UI2.WinForms.Guna2Button btnSel;
        private System.Windows.Forms.Label label1;
    }
}