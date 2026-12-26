namespace LoanTech
{
    partial class login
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
            this.loginnn = new System.Windows.Forms.Label();
            this.registration = new System.Windows.Forms.Label();
            this.loginn = new System.Windows.Forms.GroupBox();
            this.register = new System.Windows.Forms.GroupBox();
            this.registerbtn = new System.Windows.Forms.Button();
            this.address = new System.Windows.Forms.TextBox();
            this.compass = new System.Windows.Forms.TextBox();
            this.registerPassword = new System.Windows.Forms.TextBox();
            this.registerUsername = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.loginbtn = new System.Windows.Forms.Button();
            this.password = new System.Windows.Forms.TextBox();
            this.username = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.loginn.SuspendLayout();
            this.register.SuspendLayout();
            this.SuspendLayout();
            // 
            // loginnn
            // 
            this.loginnn.BackColor = System.Drawing.Color.Tomato;
            this.loginnn.Font = new System.Drawing.Font("Arial Rounded MT Bold", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.loginnn.Location = new System.Drawing.Point(95, 87);
            this.loginnn.Name = "loginnn";
            this.loginnn.Size = new System.Drawing.Size(224, 59);
            this.loginnn.TabIndex = 0;
            this.loginnn.Text = "Log In";
            this.loginnn.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.loginnn.Click += new System.EventHandler(this.loginnn_Click);
            // 
            // registration
            // 
            this.registration.BackColor = System.Drawing.Color.White;
            this.registration.Font = new System.Drawing.Font("Arial Rounded MT Bold", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.registration.ForeColor = System.Drawing.Color.Tomato;
            this.registration.Location = new System.Drawing.Point(318, 87);
            this.registration.Name = "registration";
            this.registration.Size = new System.Drawing.Size(262, 59);
            this.registration.TabIndex = 1;
            this.registration.Text = "Register";
            this.registration.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.registration.Click += new System.EventHandler(this.registration_Click);
            // 
            // loginn
            // 
            this.loginn.BackColor = System.Drawing.Color.White;
            this.loginn.Controls.Add(this.register);
            this.loginn.Controls.Add(this.loginbtn);
            this.loginn.Controls.Add(this.password);
            this.loginn.Controls.Add(this.username);
            this.loginn.Controls.Add(this.label4);
            this.loginn.Controls.Add(this.label3);
            this.loginn.ForeColor = System.Drawing.Color.Black;
            this.loginn.Location = new System.Drawing.Point(13, 167);
            this.loginn.Name = "loginn";
            this.loginn.Size = new System.Drawing.Size(642, 496);
            this.loginn.TabIndex = 2;
            this.loginn.TabStop = false;
            // 
            // register
            // 
            this.register.Controls.Add(this.registerbtn);
            this.register.Controls.Add(this.address);
            this.register.Controls.Add(this.compass);
            this.register.Controls.Add(this.registerPassword);
            this.register.Controls.Add(this.registerUsername);
            this.register.Controls.Add(this.label8);
            this.register.Controls.Add(this.label7);
            this.register.Controls.Add(this.label6);
            this.register.Controls.Add(this.label5);
            this.register.Location = new System.Drawing.Point(0, 0);
            this.register.Name = "register";
            this.register.Size = new System.Drawing.Size(643, 496);
            this.register.TabIndex = 5;
            this.register.TabStop = false;
            this.register.Visible = false;
            // 
            // registerbtn
            // 
            this.registerbtn.BackColor = System.Drawing.Color.MediumTurquoise;
            this.registerbtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.registerbtn.ForeColor = System.Drawing.Color.Black;
            this.registerbtn.Location = new System.Drawing.Point(231, 420);
            this.registerbtn.Name = "registerbtn";
            this.registerbtn.Size = new System.Drawing.Size(198, 53);
            this.registerbtn.TabIndex = 8;
            this.registerbtn.Text = "Register";
            this.registerbtn.UseVisualStyleBackColor = false;
            this.registerbtn.Click += new System.EventHandler(this.registerbtn_Click);
            // 
            // address
            // 
            this.address.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.address.Location = new System.Drawing.Point(90, 360);
            this.address.Name = "address";
            this.address.Size = new System.Drawing.Size(477, 39);
            this.address.TabIndex = 7;
            // 
            // compass
            // 
            this.compass.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.compass.Location = new System.Drawing.Point(90, 265);
            this.compass.Name = "compass";
            this.compass.PasswordChar = '*';
            this.compass.Size = new System.Drawing.Size(477, 39);
            this.compass.TabIndex = 6;
            // 
            // registerPassword
            // 
            this.registerPassword.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.registerPassword.Location = new System.Drawing.Point(90, 169);
            this.registerPassword.Name = "registerPassword";
            this.registerPassword.PasswordChar = '*';
            this.registerPassword.Size = new System.Drawing.Size(477, 39);
            this.registerPassword.TabIndex = 5;
            // 
            // registerUsername
            // 
            this.registerUsername.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.registerUsername.Location = new System.Drawing.Point(90, 80);
            this.registerUsername.Name = "registerUsername";
            this.registerUsername.Size = new System.Drawing.Size(477, 39);
            this.registerUsername.TabIndex = 4;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(84, 325);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(118, 32);
            this.label8.TabIndex = 3;
            this.label8.Text = "Address";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(84, 230);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(251, 32);
            this.label7.TabIndex = 2;
            this.label7.Text = "Comfirm Password";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(84, 134);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(138, 32);
            this.label6.TabIndex = 1;
            this.label6.Text = "Password";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(84, 44);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(144, 32);
            this.label5.TabIndex = 0;
            this.label5.Text = "Username";
            // 
            // loginbtn
            // 
            this.loginbtn.BackColor = System.Drawing.Color.LimeGreen;
            this.loginbtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.loginbtn.Location = new System.Drawing.Point(198, 371);
            this.loginbtn.Name = "loginbtn";
            this.loginbtn.Size = new System.Drawing.Size(231, 55);
            this.loginbtn.TabIndex = 4;
            this.loginbtn.Text = "Login";
            this.loginbtn.UseVisualStyleBackColor = false;
            this.loginbtn.Click += new System.EventHandler(this.loginbtn_Click);
            // 
            // password
            // 
            this.password.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.password.Location = new System.Drawing.Point(90, 283);
            this.password.Name = "password";
            this.password.PasswordChar = '*';
            this.password.Size = new System.Drawing.Size(477, 39);
            this.password.TabIndex = 3;
            // 
            // username
            // 
            this.username.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.username.Location = new System.Drawing.Point(90, 155);
            this.username.Name = "username";
            this.username.Size = new System.Drawing.Size(477, 39);
            this.username.TabIndex = 2;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(90, 230);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(155, 32);
            this.label4.TabIndex = 1;
            this.label4.Text = "Password:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(84, 102);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(161, 32);
            this.label3.TabIndex = 0;
            this.label3.Text = "Username:";
            // 
            // login
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Black;
            this.ClientSize = new System.Drawing.Size(667, 675);
            this.Controls.Add(this.loginn);
            this.Controls.Add(this.registration);
            this.Controls.Add(this.loginnn);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "login";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "login";
            this.loginn.ResumeLayout(false);
            this.loginn.PerformLayout();
            this.register.ResumeLayout(false);
            this.register.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label loginnn;
        private System.Windows.Forms.Label registration;
        private System.Windows.Forms.GroupBox loginn;
        private System.Windows.Forms.Button loginbtn;
        private System.Windows.Forms.TextBox password;
        private System.Windows.Forms.TextBox username;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.GroupBox register;
        private System.Windows.Forms.Button registerbtn;
        private System.Windows.Forms.TextBox address;
        private System.Windows.Forms.TextBox compass;
        private System.Windows.Forms.TextBox registerPassword;
        private System.Windows.Forms.TextBox registerUsername;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
    }
}