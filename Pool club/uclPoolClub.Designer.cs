namespace TrafficLight
{
    partial class uclPoolClub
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

        #region Component Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.TimerConst = new System.Windows.Forms.Timer(this.components);
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.lbl_Player = new System.Windows.Forms.Label();
            this.btn_EndGame = new System.Windows.Forms.Button();
            this.btn_StartOrStopGame = new System.Windows.Forms.Button();
            this.lbl_Timer = new System.Windows.Forms.Label();
            this.pbx_Billiardtable = new System.Windows.Forms.PictureBox();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbx_Billiardtable)).BeginInit();
            this.SuspendLayout();
            // 
            // TimerConst
            // 
            this.TimerConst.Interval = 1000;
            this.TimerConst.Tick += new System.EventHandler(this.TimerConst_Tick);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.lbl_Player);
            this.groupBox1.Controls.Add(this.btn_EndGame);
            this.groupBox1.Controls.Add(this.btn_StartOrStopGame);
            this.groupBox1.Controls.Add(this.lbl_Timer);
            this.groupBox1.Controls.Add(this.pbx_Billiardtable);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox1.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.ForeColor = System.Drawing.Color.White;
            this.groupBox1.Location = new System.Drawing.Point(0, 0);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(300, 252);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Table";
            // 
            // lbl_Player
            // 
            this.lbl_Player.AutoSize = true;
            this.lbl_Player.BackColor = System.Drawing.Color.Transparent;
            this.lbl_Player.Font = new System.Drawing.Font("Tahoma", 17F, System.Drawing.FontStyle.Bold);
            this.lbl_Player.ForeColor = System.Drawing.Color.White;
            this.lbl_Player.Location = new System.Drawing.Point(101, 23);
            this.lbl_Player.Name = "lbl_Player";
            this.lbl_Player.Size = new System.Drawing.Size(85, 28);
            this.lbl_Player.TabIndex = 18;
            this.lbl_Player.Text = "Player";
            // 
            // btn_EndGame
            // 
            this.btn_EndGame.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_EndGame.BackColor = System.Drawing.Color.Black;
            this.btn_EndGame.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btn_EndGame.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_EndGame.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.btn_EndGame.ForeColor = System.Drawing.Color.White;
            this.btn_EndGame.Location = new System.Drawing.Point(196, 134);
            this.btn_EndGame.Name = "btn_EndGame";
            this.btn_EndGame.Size = new System.Drawing.Size(90, 40);
            this.btn_EndGame.TabIndex = 17;
            this.btn_EndGame.Text = "End";
            this.btn_EndGame.UseVisualStyleBackColor = false;
            this.btn_EndGame.Click += new System.EventHandler(this.btn_EndGame_Click);
            // 
            // btn_StartOrStopGame
            // 
            this.btn_StartOrStopGame.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_StartOrStopGame.BackColor = System.Drawing.Color.Black;
            this.btn_StartOrStopGame.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btn_StartOrStopGame.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_StartOrStopGame.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.btn_StartOrStopGame.ForeColor = System.Drawing.Color.White;
            this.btn_StartOrStopGame.Location = new System.Drawing.Point(196, 79);
            this.btn_StartOrStopGame.Name = "btn_StartOrStopGame";
            this.btn_StartOrStopGame.Size = new System.Drawing.Size(90, 40);
            this.btn_StartOrStopGame.TabIndex = 16;
            this.btn_StartOrStopGame.Text = "Start";
            this.btn_StartOrStopGame.UseVisualStyleBackColor = false;
            this.btn_StartOrStopGame.Click += new System.EventHandler(this.btn_StartOrStopGame_Click_1);
            // 
            // lbl_Timer
            // 
            this.lbl_Timer.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lbl_Timer.Font = new System.Drawing.Font("Tahoma", 20F);
            this.lbl_Timer.ForeColor = System.Drawing.Color.White;
            this.lbl_Timer.Location = new System.Drawing.Point(29, 199);
            this.lbl_Timer.Name = "lbl_Timer";
            this.lbl_Timer.Size = new System.Drawing.Size(137, 35);
            this.lbl_Timer.TabIndex = 15;
            this.lbl_Timer.Text = "00:00:00";
            this.lbl_Timer.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pbx_Billiardtable
            // 
            this.pbx_Billiardtable.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pbx_Billiardtable.Image = global::TrafficLight.Properties.Resources.pool_table__1_;
            this.pbx_Billiardtable.Location = new System.Drawing.Point(19, 69);
            this.pbx_Billiardtable.Name = "pbx_Billiardtable";
            this.pbx_Billiardtable.Size = new System.Drawing.Size(157, 127);
            this.pbx_Billiardtable.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbx_Billiardtable.TabIndex = 14;
            this.pbx_Billiardtable.TabStop = false;
            // 
            // Billiardtable
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Black;
            this.Controls.Add(this.groupBox1);
            this.Name = "Billiardtable";
            this.Size = new System.Drawing.Size(300, 252);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbx_Billiardtable)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Timer TimerConst;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label lbl_Player;
        private System.Windows.Forms.Button btn_EndGame;
        private System.Windows.Forms.Button btn_StartOrStopGame;
        private System.Windows.Forms.Label lbl_Timer;
        private System.Windows.Forms.PictureBox pbx_Billiardtable;
    }
}
