namespace Khin_Zaw_Oo_ADI
{
    partial class RegistrationForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RegistrationForm));
            this.guna2BorderlessForm1 = new Guna.UI2.WinForms.Guna2BorderlessForm(this.components);
            this.guna2PictureBox1 = new Guna.UI2.WinForms.Guna2PictureBox();
            this.guna2GradientPanel1 = new Guna.UI2.WinForms.Guna2GradientPanel();
            this.register_button = new Guna.UI2.WinForms.Guna2GradientButton();
            this.checkbox_showpasswords = new Guna.UI2.WinForms.Guna2CheckBox();
            this.lblPasswordNotSameError = new System.Windows.Forms.Label();
            this.lblPasswordValidationError = new System.Windows.Forms.Label();
            this.lblUsernameDuplicationError = new System.Windows.Forms.Label();
            this.txtconfirmpassword = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtpassword = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtusername = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblHeading = new System.Windows.Forms.Label();
            this.back_button = new Guna.UI2.WinForms.Guna2CircleButton();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox1)).BeginInit();
            this.guna2GradientPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // guna2BorderlessForm1
            // 
            this.guna2BorderlessForm1.ContainerControl = this;
            this.guna2BorderlessForm1.DockIndicatorTransparencyValue = 0.6D;
            this.guna2BorderlessForm1.TransparentWhileDrag = true;
            // 
            // guna2PictureBox1
            // 
            this.guna2PictureBox1.Dock = System.Windows.Forms.DockStyle.Right;
            this.guna2PictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("guna2PictureBox1.Image")));
            this.guna2PictureBox1.ImageRotate = 0F;
            this.guna2PictureBox1.Location = new System.Drawing.Point(421, 0);
            this.guna2PictureBox1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.guna2PictureBox1.Name = "guna2PictureBox1";
            this.guna2PictureBox1.Size = new System.Drawing.Size(412, 584);
            this.guna2PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.guna2PictureBox1.TabIndex = 0;
            this.guna2PictureBox1.TabStop = false;
            // 
            // guna2GradientPanel1
            // 
            this.guna2GradientPanel1.Controls.Add(this.register_button);
            this.guna2GradientPanel1.Controls.Add(this.checkbox_showpasswords);
            this.guna2GradientPanel1.Controls.Add(this.lblPasswordNotSameError);
            this.guna2GradientPanel1.Controls.Add(this.lblPasswordValidationError);
            this.guna2GradientPanel1.Controls.Add(this.lblUsernameDuplicationError);
            this.guna2GradientPanel1.Controls.Add(this.txtconfirmpassword);
            this.guna2GradientPanel1.Controls.Add(this.txtpassword);
            this.guna2GradientPanel1.Controls.Add(this.txtusername);
            this.guna2GradientPanel1.Controls.Add(this.lblHeading);
            this.guna2GradientPanel1.Controls.Add(this.back_button);
            this.guna2GradientPanel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.guna2GradientPanel1.FillColor = System.Drawing.Color.Linen;
            this.guna2GradientPanel1.FillColor2 = System.Drawing.Color.PaleGoldenrod;
            this.guna2GradientPanel1.Location = new System.Drawing.Point(0, 0);
            this.guna2GradientPanel1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.guna2GradientPanel1.Name = "guna2GradientPanel1";
            this.guna2GradientPanel1.Size = new System.Drawing.Size(434, 584);
            this.guna2GradientPanel1.TabIndex = 1;
            // 
            // register_button
            // 
            this.register_button.BackColor = System.Drawing.Color.Transparent;
            this.register_button.BorderRadius = 13;
            this.register_button.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.register_button.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.register_button.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.register_button.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.register_button.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.register_button.FillColor = System.Drawing.Color.Indigo;
            this.register_button.FillColor2 = System.Drawing.Color.SlateBlue;
            this.register_button.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.register_button.ForeColor = System.Drawing.Color.White;
            this.register_button.Location = new System.Drawing.Point(147, 508);
            this.register_button.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.register_button.Name = "register_button";
            this.register_button.Size = new System.Drawing.Size(149, 44);
            this.register_button.TabIndex = 12;
            this.register_button.Text = "REGISTER";
            this.register_button.Click += new System.EventHandler(this.register_button_Click);
            // 
            // checkbox_showpasswords
            // 
            this.checkbox_showpasswords.AutoSize = true;
            this.checkbox_showpasswords.BackColor = System.Drawing.Color.Transparent;
            this.checkbox_showpasswords.CheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.checkbox_showpasswords.CheckedState.BorderRadius = 0;
            this.checkbox_showpasswords.CheckedState.BorderThickness = 0;
            this.checkbox_showpasswords.CheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.checkbox_showpasswords.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checkbox_showpasswords.Location = new System.Drawing.Point(63, 456);
            this.checkbox_showpasswords.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.checkbox_showpasswords.Name = "checkbox_showpasswords";
            this.checkbox_showpasswords.Size = new System.Drawing.Size(166, 22);
            this.checkbox_showpasswords.TabIndex = 11;
            this.checkbox_showpasswords.Text = "Show the passwords";
            this.checkbox_showpasswords.UncheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(137)))), ((int)(((byte)(149)))));
            this.checkbox_showpasswords.UncheckedState.BorderRadius = 0;
            this.checkbox_showpasswords.UncheckedState.BorderThickness = 0;
            this.checkbox_showpasswords.UncheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(137)))), ((int)(((byte)(149)))));
            this.checkbox_showpasswords.UseVisualStyleBackColor = false;
//            this.checkbox_showpasswords.CheckedChanged += new System.EventHandler(this.checkbox_showpasswords_CheckedChanged);
            // 
            // lblPasswordNotSameError
            // 
            this.lblPasswordNotSameError.AutoSize = true;
            this.lblPasswordNotSameError.BackColor = System.Drawing.Color.Transparent;
            this.lblPasswordNotSameError.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPasswordNotSameError.ForeColor = System.Drawing.Color.Red;
            this.lblPasswordNotSameError.Location = new System.Drawing.Point(60, 419);
            this.lblPasswordNotSameError.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblPasswordNotSameError.Name = "lblPasswordNotSameError";
            this.lblPasswordNotSameError.Size = new System.Drawing.Size(180, 19);
            this.lblPasswordNotSameError.TabIndex = 10;
            this.lblPasswordNotSameError.Text = "Passwords must be same!";
            this.lblPasswordNotSameError.Visible = false;
            // 
            // lblPasswordValidationError
            // 
            this.lblPasswordValidationError.BackColor = System.Drawing.Color.Transparent;
            this.lblPasswordValidationError.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPasswordValidationError.ForeColor = System.Drawing.Color.Red;
            this.lblPasswordValidationError.Location = new System.Drawing.Point(61, 318);
            this.lblPasswordValidationError.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblPasswordValidationError.Name = "lblPasswordValidationError";
            this.lblPasswordValidationError.Size = new System.Drawing.Size(326, 45);
            this.lblPasswordValidationError.TabIndex = 9;
            this.lblPasswordValidationError.Text = "Password must be between EIGHT (8) and TWELVE (12) characters long and contain at" +
    " least ONE (1) lowercase and ONE (1) uppercase letter!";
            this.lblPasswordValidationError.Visible = false;
            // 
            // lblUsernameDuplicationError
            // 
            this.lblUsernameDuplicationError.AutoSize = true;
            this.lblUsernameDuplicationError.BackColor = System.Drawing.Color.Transparent;
            this.lblUsernameDuplicationError.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUsernameDuplicationError.ForeColor = System.Drawing.Color.Red;
            this.lblUsernameDuplicationError.Location = new System.Drawing.Point(60, 239);
            this.lblUsernameDuplicationError.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblUsernameDuplicationError.Name = "lblUsernameDuplicationError";
            this.lblUsernameDuplicationError.Size = new System.Drawing.Size(199, 19);
            this.lblUsernameDuplicationError.TabIndex = 8;
            this.lblUsernameDuplicationError.Text = "Username should be unique!";
            this.lblUsernameDuplicationError.Visible = false;
            // 
            // txtconfirmpassword
            // 
            this.txtconfirmpassword.BackColor = System.Drawing.Color.Transparent;
            this.txtconfirmpassword.BorderRadius = 12;
            this.txtconfirmpassword.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtconfirmpassword.DefaultText = "";
            this.txtconfirmpassword.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtconfirmpassword.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtconfirmpassword.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtconfirmpassword.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtconfirmpassword.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtconfirmpassword.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtconfirmpassword.ForeColor = System.Drawing.Color.Black;
            this.txtconfirmpassword.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtconfirmpassword.IconLeft = ((System.Drawing.Image)(resources.GetObject("txtconfirmpassword.IconLeft")));
            this.txtconfirmpassword.Location = new System.Drawing.Point(63, 366);
            this.txtconfirmpassword.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtconfirmpassword.Name = "txtconfirmpassword";
            this.txtconfirmpassword.PasswordChar = '⚝';
            this.txtconfirmpassword.PlaceholderForeColor = System.Drawing.Color.DarkSlateGray;
            this.txtconfirmpassword.PlaceholderText = "Confirm password";
            this.txtconfirmpassword.SelectedText = "";
            this.txtconfirmpassword.Size = new System.Drawing.Size(324, 39);
            this.txtconfirmpassword.TabIndex = 7;
            // 
            // txtpassword
            // 
            this.txtpassword.BackColor = System.Drawing.Color.Transparent;
            this.txtpassword.BorderRadius = 12;
            this.txtpassword.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtpassword.DefaultText = "";
            this.txtpassword.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtpassword.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtpassword.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtpassword.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtpassword.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtpassword.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtpassword.ForeColor = System.Drawing.Color.Black;
            this.txtpassword.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtpassword.IconLeft = ((System.Drawing.Image)(resources.GetObject("txtpassword.IconLeft")));
            this.txtpassword.Location = new System.Drawing.Point(63, 276);
            this.txtpassword.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtpassword.Name = "txtpassword";
            this.txtpassword.PasswordChar = '⚝';
            this.txtpassword.PlaceholderForeColor = System.Drawing.Color.DarkSlateGray;
            this.txtpassword.PlaceholderText = "Fill password";
            this.txtpassword.SelectedText = "";
            this.txtpassword.Size = new System.Drawing.Size(324, 39);
            this.txtpassword.TabIndex = 6;
            this.txtpassword.TextChanged += new System.EventHandler(this.txtpassword_TextChanged);
            // 
            // txtusername
            // 
            this.txtusername.BackColor = System.Drawing.Color.Transparent;
            this.txtusername.BorderRadius = 12;
            this.txtusername.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtusername.DefaultText = "";
            this.txtusername.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtusername.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtusername.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtusername.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtusername.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtusername.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtusername.ForeColor = System.Drawing.Color.Black;
            this.txtusername.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtusername.IconLeft = ((System.Drawing.Image)(resources.GetObject("txtusername.IconLeft")));
            this.txtusername.Location = new System.Drawing.Point(63, 181);
            this.txtusername.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtusername.Name = "txtusername";
            this.txtusername.PlaceholderForeColor = System.Drawing.Color.DarkSlateGray;
            this.txtusername.PlaceholderText = "Fill username";
            this.txtusername.SelectedText = "";
            this.txtusername.Size = new System.Drawing.Size(324, 38);
            this.txtusername.TabIndex = 5;
            // 
            // lblHeading
            // 
            this.lblHeading.BackColor = System.Drawing.Color.Transparent;
            this.lblHeading.Font = new System.Drawing.Font("Monotype Corsiva", 19.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHeading.Location = new System.Drawing.Point(58, 83);
            this.lblHeading.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.Size = new System.Drawing.Size(329, 67);
            this.lblHeading.TabIndex = 2;
            this.lblHeading.Text = "Now, you\'re going to register as a user";
            this.lblHeading.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // back_button
            // 
            this.back_button.BackColor = System.Drawing.Color.Transparent;
            this.back_button.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.back_button.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.back_button.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.back_button.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.back_button.FillColor = System.Drawing.Color.Black;
            this.back_button.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.back_button.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.back_button.Location = new System.Drawing.Point(9, 10);
            this.back_button.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.back_button.Name = "back_button";
            this.back_button.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            this.back_button.Size = new System.Drawing.Size(76, 47);
            this.back_button.TabIndex = 1;
            this.back_button.Text = "Back";
            this.back_button.Click += new System.EventHandler(this.back_button_Click);
            // 
            // RegistrationForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(833, 584);
            this.Controls.Add(this.guna2GradientPanel1);
            this.Controls.Add(this.guna2PictureBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "RegistrationForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "RegistrationForm";
            this.Load += new System.EventHandler(this.RegistrationForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox1)).EndInit();
            this.guna2GradientPanel1.ResumeLayout(false);
            this.guna2GradientPanel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2BorderlessForm guna2BorderlessForm1;
        private Guna.UI2.WinForms.Guna2PictureBox guna2PictureBox1;
        private Guna.UI2.WinForms.Guna2GradientPanel guna2GradientPanel1;
        private Guna.UI2.WinForms.Guna2CircleButton back_button;
        private System.Windows.Forms.Label lblHeading;
        private Guna.UI2.WinForms.Guna2TextBox txtpassword;
        private Guna.UI2.WinForms.Guna2TextBox txtusername;
        private System.Windows.Forms.Label lblUsernameDuplicationError;
        private Guna.UI2.WinForms.Guna2TextBox txtconfirmpassword;
        private System.Windows.Forms.Label lblPasswordNotSameError;
        private System.Windows.Forms.Label lblPasswordValidationError;
        private Guna.UI2.WinForms.Guna2CheckBox checkbox_showpasswords;
        private Guna.UI2.WinForms.Guna2GradientButton register_button;
    }
}