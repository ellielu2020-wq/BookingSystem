using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserBookingSystem {
    partial class LoginForm {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing) {
            if (disposing && (components != null)) {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent() {
            lblEmailPrompt = new Label();
            txtLoginEmail = new TextBox();
            btnLoginUser = new Button();
            btnOpenRegisterForm = new Button();
            lblLoginMessage = new Label();
            SuspendLayout();
            // 
            // lblEmailPrompt
            // 
            lblEmailPrompt.AutoSize = true;
            lblEmailPrompt.Location = new Point(68, 55);
            lblEmailPrompt.Name = "lblEmailPrompt";
            lblEmailPrompt.Size = new Size(46, 20);
            lblEmailPrompt.TabIndex = 0;
            lblEmailPrompt.Text = "Email";
            // 
            // txtLoginEmail
            // 
            txtLoginEmail.Location = new Point(155, 48);
            txtLoginEmail.Name = "txtLoginEmail";
            txtLoginEmail.Size = new Size(125, 27);
            txtLoginEmail.TabIndex = 1;
            // 
            // btnLoginUser
            // 
            btnLoginUser.Location = new Point(68, 199);
            btnLoginUser.Name = "btnLoginUser";
            btnLoginUser.Size = new Size(94, 29);
            btnLoginUser.TabIndex = 2;
            btnLoginUser.Text = "Login";
            btnLoginUser.UseVisualStyleBackColor = true;
            btnLoginUser.Click += btnLoginUser_Click;
            // 
            // btnOpenRegisterForm
            // 
            btnOpenRegisterForm.Location = new Point(68, 249);
            btnOpenRegisterForm.Name = "btnOpenRegisterForm";
            btnOpenRegisterForm.Size = new Size(94, 29);
            btnOpenRegisterForm.TabIndex = 3;
            btnOpenRegisterForm.Text = "Register";
            btnOpenRegisterForm.UseVisualStyleBackColor = true;
            btnOpenRegisterForm.Click += btnOpenRegisterForm_Click;
            // 
            // lblLoginMessage
            // 
            lblLoginMessage.AutoSize = true;
            lblLoginMessage.Location = new Point(251, 334);
            lblLoginMessage.Name = "lblLoginMessage";
            lblLoginMessage.Size = new Size(0, 20);
            lblLoginMessage.TabIndex = 4;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblLoginMessage);
            Controls.Add(btnOpenRegisterForm);
            Controls.Add(btnLoginUser);
            Controls.Add(txtLoginEmail);
            Controls.Add(lblEmailPrompt);
            Name = "LoginForm";
            Text = "UserLogin";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblEmailPrompt;
        private TextBox txtLoginEmail;
        private Button btnLoginUser;
        private Button btnOpenRegisterForm;
        private Label lblLoginMessage;
    }
}