namespace SpaceInvaders.Views.GAMES.Snake_Protocol_Form
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            startButton = new Button();
            snapButton = new Button();
            txtScore = new Label();
            txtHighScore = new Label();
            gameTimer = new System.Windows.Forms.Timer(components);
            btnBack = new Button();
            label2 = new Label();
            pnlBorderGlow = new Panel();
            dataGridView1 = new DataGridView();
            label1 = new Label();
            pictureBox2 = new PictureBox();
            picCanvas = new PictureBox();
            lblScore = new Label();
            panel1 = new Panel();
            pnlHud = new Panel();
            lblTitle = new Label();
            lblLeaderboards = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picCanvas).BeginInit();
            pnlHud.SuspendLayout();
            SuspendLayout();
            // 
            // startButton
            // 
            startButton.BackColor = Color.FromArgb(18, 18, 18);
            startButton.FlatAppearance.BorderColor = Color.Aqua;
            startButton.FlatAppearance.BorderSize = 2;
            startButton.FlatStyle = FlatStyle.Flat;
            startButton.Font = new Font("Segoe UI Black", 25.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            startButton.ForeColor = Color.Aqua;
            startButton.Location = new Point(357, 737);
            startButton.Margin = new Padding(3, 4, 3, 4);
            startButton.Name = "startButton";
            startButton.Size = new Size(517, 100);
            startButton.TabIndex = 2;
            startButton.Text = "START";
            startButton.UseVisualStyleBackColor = false;
            startButton.Click += StartGame;
            // 
            // snapButton
            // 
            snapButton.Location = new Point(-200, -251);
            snapButton.Margin = new Padding(3, 4, 3, 4);
            snapButton.Name = "snapButton";
            snapButton.Size = new Size(10, 12);
            snapButton.TabIndex = 4;
            snapButton.Text = "Snap";
            snapButton.UseVisualStyleBackColor = true;
            snapButton.Visible = false;
            snapButton.Click += TakeSnapShot;
            // 
            // txtScore
            // 
            txtScore.AutoSize = true;
            txtScore.Location = new Point(-200, -251);
            txtScore.Name = "txtScore";
            txtScore.Size = new Size(61, 20);
            txtScore.TabIndex = 5;
            txtScore.Text = "Score: 0";
            txtScore.Visible = false;
            // 
            // txtHighScore
            // 
            txtHighScore.AutoSize = true;
            txtHighScore.Location = new Point(-200, -251);
            txtHighScore.Name = "txtHighScore";
            txtHighScore.Size = new Size(97, 20);
            txtHighScore.TabIndex = 6;
            txtHighScore.Text = "High Score: 0";
            txtHighScore.Visible = false;
            // 
            // gameTimer
            // 
            gameTimer.Tick += GameTimerEvent;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.FromArgb(18, 18, 18);
            btnBack.FlatAppearance.BorderColor = Color.Aqua;
            btnBack.FlatAppearance.BorderSize = 2;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new Font("Segoe UI Black", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBack.ForeColor = Color.Aqua;
            btnBack.Location = new Point(998, 737);
            btnBack.Margin = new Padding(3, 4, 3, 4);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(195, 75);
            btnBack.TabIndex = 3;
            btnBack.Text = "GO BACK";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI Black", 22F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(128, 255, 255);
            label2.Location = new Point(1037, 497);
            label2.Name = "label2";
            label2.Size = new Size(133, 50);
            label2.TabIndex = 9;
            label2.Text = "ALIEN";
            label2.Click += label2_Click;
            // 
            // pnlBorderGlow
            // 
            pnlBorderGlow.Location = new Point(342, 183);
            pnlBorderGlow.Margin = new Padding(3, 4, 3, 4);
            pnlBorderGlow.Name = "pnlBorderGlow";
            pnlBorderGlow.Size = new Size(600, 493);
            pnlBorderGlow.TabIndex = 12;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(27, 228);
            dataGridView1.Margin = new Padding(3, 4, 3, 4);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.RowTemplate.Height = 24;
            dataGridView1.Size = new Size(290, 491);
            dataGridView1.TabIndex = 13;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Arial Narrow", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.DarkTurquoise;
            label1.Location = new Point(1013, 581);
            label1.Name = "label1";
            label1.Size = new Size(190, 33);
            label1.TabIndex = 14;
            label1.Text = "enemy detected";
            label1.Click += label1_Click;
            // 
            // pictureBox2
            // 
            pictureBox2.BackColor = Color.Transparent;
            pictureBox2.Image = Properties.Resources.alien_04;
            pictureBox2.Location = new Point(998, 183);
            pictureBox2.Margin = new Padding(3, 4, 3, 4);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(221, 284);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 8;
            pictureBox2.TabStop = false;
            // 
            // picCanvas
            // 
            picCanvas.BackColor = Color.Transparent;
            picCanvas.Location = new Point(357, 189);
            picCanvas.Margin = new Padding(3, 4, 3, 4);
            picCanvas.Name = "picCanvas";
            picCanvas.Size = new Size(575, 477);
            picCanvas.TabIndex = 1;
            picCanvas.TabStop = false;
            picCanvas.Click += picCanvas_Click;
            picCanvas.Paint += UpdatePictureBoxGraphics;
            // 
            // lblScore
            // 
            lblScore.AutoSize = true;
            lblScore.BackColor = Color.Transparent;
            lblScore.Font = new Font("Arial Narrow", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblScore.ForeColor = Color.DarkTurquoise;
            lblScore.Location = new Point(50, 777);
            lblScore.Name = "lblScore";
            lblScore.Size = new Size(87, 33);
            lblScore.TabIndex = 15;
            lblScore.Text = "Score:";
            lblScore.Click += lblScore_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(6, 12, 20);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(3, 4, 3, 4);
            panel1.Name = "panel1";
            panel1.Size = new Size(1280, 900);
            panel1.TabIndex = 0;
            // 
            // pnlHud
            // 
            pnlHud.BackColor = Color.Transparent;
            pnlHud.Controls.Add(lblTitle);
            pnlHud.Controls.Add(lblLeaderboards);
            pnlHud.Controls.Add(pnlBorderGlow);
            pnlHud.Controls.Add(picCanvas);
            pnlHud.Controls.Add(dataGridView1);
            pnlHud.Controls.Add(pictureBox2);
            pnlHud.Controls.Add(label2);
            pnlHud.Controls.Add(label1);
            pnlHud.Controls.Add(lblScore);
            pnlHud.Controls.Add(startButton);
            pnlHud.Controls.Add(btnBack);
            pnlHud.Controls.Add(snapButton);
            pnlHud.Controls.Add(txtScore);
            pnlHud.Controls.Add(txtHighScore);
            pnlHud.Location = new Point(0, 0);
            pnlHud.Margin = new Padding(3, 4, 3, 4);
            pnlHud.Name = "pnlHud";
            pnlHud.Size = new Size(1280, 900);
            pnlHud.TabIndex = 1;
            pnlHud.Paint += pnlHud_Paint;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Segoe UI Black", 28F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.Aqua;
            lblTitle.Location = new Point(425, 73);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(445, 62);
            lblTitle.TabIndex = 30;
            lblTitle.Text = "SPACE PROTOCOL";
            // 
            // lblLeaderboards
            // 
            lblLeaderboards.AutoSize = true;
            lblLeaderboards.BackColor = Color.Transparent;
            lblLeaderboards.Font = new Font("Segoe UI Black", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLeaderboards.ForeColor = Color.Aqua;
            lblLeaderboards.Location = new Point(73, 180);
            lblLeaderboards.Name = "lblLeaderboards";
            lblLeaderboards.Size = new Size(206, 32);
            lblLeaderboards.TabIndex = 31;
            lblLeaderboards.Text = "LEADERBOARDS";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Black;
            ClientSize = new Size(1280, 900);
            Controls.Add(pnlHud);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(3, 4, 3, 4);
            Name = "Form1";
            Text = "Snake Protocol";
            Load += Form1_Load;
            KeyDown += KeyIsDown;
            KeyUp += KeyIsUp;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)picCanvas).EndInit();
            pnlHud.ResumeLayout(false);
            pnlHud.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Button startButton;
        private System.Windows.Forms.Button snapButton;
        private System.Windows.Forms.PictureBox picCanvas;
        private System.Windows.Forms.Label txtScore;
        private System.Windows.Forms.Label txtHighScore;
        private System.Windows.Forms.Timer gameTimer;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Panel pnlBorderGlow;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblScore;

        private Panel panel1;

        private Panel pnlHud;
        private Label lblTitle;
        private Label lblLeaderboards;
    }
}
