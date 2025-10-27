using System.Drawing;
using System.Windows.Forms;

namespace LOGIN
{
    partial class Form1 : Form
    {
        private Label lblTitle;
        private Label label1;
        private Label label2;
        private TextBox tb_email;
        private TextBox tb_matkhau;
        private Button btn_dangnhap;
        private LinkLabel linkLabel1;
        private LinkLabel linkLabel2;

        private void InitializeComponent()
        {
            SuspendLayout();

            // Form
            this.BackColor = Color.FromArgb(255, 230, 230);
            this.ClientSize = new Size(480, 360);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Đăng nhập - SynHeart";

            // Title
            lblTitle = new Label();
            lblTitle.Text = "💖 SynHeart 💖";
            lblTitle.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(255, 80, 100);
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblTitle.Dock = DockStyle.Top;
            lblTitle.Height = 90;
            this.Controls.Add(lblTitle);

            // Email
            label1 = new Label();
            label1.Text = "Email";
            label1.Font = new Font("Segoe UI", 11);
            label1.Location = new Point(80, 120);
            label1.ForeColor = Color.FromArgb(70, 70, 70);
            this.Controls.Add(label1);

            tb_email = new TextBox();
            tb_email.Font = new Font("Segoe UI", 11);
            tb_email.Location = new Point(180, 115);
            tb_email.Width = 200;
            this.Controls.Add(tb_email);

            // Mật khẩu
            label2 = new Label();
            label2.Text = "Mật khẩu";
            label2.Font = new Font("Segoe UI", 11);
            label2.Location = new Point(80, 170);
            label2.ForeColor = Color.FromArgb(70, 70, 70);
            this.Controls.Add(label2);

            tb_matkhau = new TextBox();
            tb_matkhau.Font = new Font("Segoe UI", 11);
            tb_matkhau.Location = new Point(180, 165);
            tb_matkhau.Width = 200;
            tb_matkhau.UseSystemPasswordChar = true;
            this.Controls.Add(tb_matkhau);

            // Đăng nhập
            btn_dangnhap = new Button();
            btn_dangnhap.Text = "Đăng Nhập";
            btn_dangnhap.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btn_dangnhap.BackColor = Color.FromArgb(255, 111, 145);
            btn_dangnhap.FlatStyle = FlatStyle.Flat;
            btn_dangnhap.FlatAppearance.BorderSize = 0;
            btn_dangnhap.ForeColor = Color.White;
            btn_dangnhap.Location = new Point(160, 230);
            btn_dangnhap.Size = new Size(160, 40);
            btn_dangnhap.Click += button1_Click;
            this.Controls.Add(btn_dangnhap);

            // Quên mật khẩu
            linkLabel1 = new LinkLabel();
            linkLabel1.Text = "Quên mật khẩu?";
            linkLabel1.Font = new Font("Segoe UI", 10);
            linkLabel1.Location = new Point(100, 290);
            linkLabel1.LinkColor = Color.FromArgb(0, 102, 204);
            linkLabel1.LinkClicked += linkLabel1_LinkClicked;
            this.Controls.Add(linkLabel1);

            // Đăng ký
            linkLabel2 = new LinkLabel();
            linkLabel2.Text = "Đăng ký";
            linkLabel2.Font = new Font("Segoe UI", 10);
            linkLabel2.Location = new Point(260, 290);
            linkLabel2.LinkColor = Color.FromArgb(0, 102, 204);
            linkLabel2.LinkClicked += linkLabel2_LinkClicked;
            this.Controls.Add(linkLabel2);

            ResumeLayout(false);
            PerformLayout();
        }
    }
}
