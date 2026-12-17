namespace InventoryTracking
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.Label lblConfirm;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.TextBox txtConfirm;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Button btnRegister;
        private System.Windows.Forms.Button btnExit;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }
        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblUsername = new System.Windows.Forms.Label();
            this.lblPassword = new System.Windows.Forms.Label();
            this.lblConfirm = new System.Windows.Forms.Label();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.txtConfirm = new System.Windows.Forms.TextBox();
            this.btnLogin = new System.Windows.Forms.Button();
            this.btnRegister = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.SuspendLayout();
            this.lblTitle.Text = "Inventory Tracking - Employee Login";
            this.lblTitle.Location = new System.Drawing.Point(55, 30);
            this.lblTitle.Size = new System.Drawing.Size(325, 30);
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.lblUsername.Text = "Username:";
            this.lblUsername.Location = new System.Drawing.Point(65, 93);
            this.lblUsername.AutoSize = true;
            this.lblPassword.Text = "Password:";
            this.lblPassword.Location = new System.Drawing.Point(65, 132);
            this.lblPassword.AutoSize = true;
            this.lblConfirm.Text = "Confirm Password:";
            this.lblConfirm.Location = new System.Drawing.Point(25, 171);
            this.lblConfirm.AutoSize = true;
            this.txtUsername.Location = new System.Drawing.Point(165, 90);
            this.txtUsername.Size = new System.Drawing.Size(210, 20);
            this.txtPassword.Location = new System.Drawing.Point(165, 129);
            this.txtPassword.Size = new System.Drawing.Size(210, 20);
            this.txtPassword.UseSystemPasswordChar = true;
            this.txtConfirm.Location = new System.Drawing.Point(165, 168);
            this.txtConfirm.Size = new System.Drawing.Size(210, 20);
            this.txtConfirm.UseSystemPasswordChar = true;
            this.btnLogin.Text = "Login";
            this.btnLogin.Location = new System.Drawing.Point(55, 230);
            this.btnLogin.Size = new System.Drawing.Size(100, 32);
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            this.btnRegister.Text = "Create User";
            this.btnRegister.Location = new System.Drawing.Point(165, 230);
            this.btnRegister.Size = new System.Drawing.Size(100, 32);
            this.btnRegister.Click += new System.EventHandler(this.btnRegister_Click);
            this.btnExit.Text = "Exit";
            this.btnExit.Location = new System.Drawing.Point(275, 230);
            this.btnExit.Size = new System.Drawing.Size(100, 32);
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            this.ClientSize = new System.Drawing.Size(430, 310);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblUsername);
            this.Controls.Add(this.lblPassword);
            this.Controls.Add(this.lblConfirm);
            this.Controls.Add(this.txtUsername);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.txtConfirm);
            this.Controls.Add(this.btnLogin);
            this.Controls.Add(this.btnRegister);
            this.Controls.Add(this.btnExit);
            this.Name = "LoginForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Inventory System - Young";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
