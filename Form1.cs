using FIRST_Desktop_app;

namespace FIRST_Desktop_app
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            lblTitle = new Label();
            btnAdmin = new Button();
            btnUser = new Button();
            btnExit = new Button();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.BackColor = SystemColors.InactiveCaption;
            lblTitle.Location = new Point(152, 23);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(622, 60);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Library Management System";
            lblTitle.Click += label1_Click;
            // 
            // btnAdmin
            // 
            btnAdmin.BackColor = SystemColors.InactiveCaption;
            btnAdmin.FlatStyle = FlatStyle.Flat;
            btnAdmin.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAdmin.ForeColor = SystemColors.MenuHighlight;
            btnAdmin.Location = new Point(335, 148);
            btnAdmin.Name = "btnAdmin";
            btnAdmin.Size = new Size(220, 60);
            btnAdmin.TabIndex = 1;
            btnAdmin.Text = "Admin ";
            btnAdmin.UseVisualStyleBackColor = false;
            btnAdmin.Click += button1_Click;
            // 
            // btnUser
            // 
            btnUser.BackColor = SystemColors.InactiveCaption;
            btnUser.FlatStyle = FlatStyle.Flat;
            btnUser.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnUser.Location = new Point(335, 246);
            btnUser.Name = "btnUser";
            btnUser.Size = new Size(220, 60);
            btnUser.TabIndex = 2;
            btnUser.Text = "User ";
            btnUser.UseVisualStyleBackColor = false;
            btnUser.Click += button2_Click;
            // 
            // btnExit
            // 
            btnExit.BackColor = SystemColors.InactiveCaption;
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExit.Location = new Point(335, 349);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(220, 60);
            btnExit.TabIndex = 3;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += button3_Click;
            // 
            // Form1
            // 
            AutoSize = true;
            BackColor = SystemColors.ControlLight;
            ClientSize = new Size(978, 544);
            Controls.Add(btnExit);
            Controls.Add(btnUser);
            Controls.Add(btnAdmin);
            Controls.Add(lblTitle);
            Font = new Font("Segoe UI", 22F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ForeColor = SystemColors.MenuHighlight;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Library Management System";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();

        }

        private Label lblTitle;
        private Button btnAdmin;
        private Button btnUser;
        private Button btnExit;

        private void button2_Click(object sender, EventArgs e)
        {
            UserForm user = new UserForm();
            this.Hide();
            user.Show();

            
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        private void button1_Click(object sender, EventArgs e)
        {
            AdminForm admin = new AdminForm();
            this.Hide();
            admin.Show();

            
        }
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
