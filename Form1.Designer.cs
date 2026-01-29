namespace TrafficLight
{
    partial class Form1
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
            this.billiardtable1 = new TrafficLight.uclPoolClub();
            this.billiardtable6 = new TrafficLight.uclPoolClub();
            this.urlTrafficLight1 = new TrafficLight.urlTrafficLight();
            this.urlTrafficLight2 = new TrafficLight.urlTrafficLight();
            this.SuspendLayout();
            // 
            // billiardtable1
            // 
            this.billiardtable1.BackColor = System.Drawing.Color.Black;
            this.billiardtable1.HourlyRate = 10F;
            this.billiardtable1.Location = new System.Drawing.Point(479, 26);
            this.billiardtable1.Name = "billiardtable1";
            this.billiardtable1.PlayerName = "Player";
            this.billiardtable1.Saj = System.Drawing.Color.Empty;
            this.billiardtable1.Size = new System.Drawing.Size(300, 197);
            this.billiardtable1.TabIndex = 6;
            this.billiardtable1.TableName = "Table";
            this.billiardtable1.GameEnded += new System.EventHandler<TrafficLight.uclPoolClub.EventArgsEndGame>(this.GameEnded);
            // 
            // billiardtable6
            // 
            this.billiardtable6.BackColor = System.Drawing.Color.Black;
            this.billiardtable6.HourlyRate = 10F;
            this.billiardtable6.Location = new System.Drawing.Point(89, 26);
            this.billiardtable6.Name = "billiardtable6";
            this.billiardtable6.PlayerName = "Player";
            this.billiardtable6.Saj = System.Drawing.Color.Empty;
            this.billiardtable6.Size = new System.Drawing.Size(300, 197);
            this.billiardtable6.TabIndex = 5;
            this.billiardtable6.TableName = "Table";
            this.billiardtable6.GameEnded += new System.EventHandler<TrafficLight.uclPoolClub.EventArgsEndGame>(this.GameEnded);
            // 
            // urlTrafficLight1
            // 
            this.urlTrafficLight1.CurrentLight = TrafficLight.urlTrafficLight.enTrafficLight.Red;
            this.urlTrafficLight1.GreenTime = ((short)(3));
            this.urlTrafficLight1.Location = new System.Drawing.Point(144, 250);
            this.urlTrafficLight1.Name = "urlTrafficLight1";
            this.urlTrafficLight1.OrangeTime = ((short)(6));
            this.urlTrafficLight1.RedTime = ((short)(9));
            this.urlTrafficLight1.Size = new System.Drawing.Size(151, 216);
            this.urlTrafficLight1.TabIndex = 7;
            // 
            // urlTrafficLight2
            // 
            this.urlTrafficLight2.CurrentLight = TrafficLight.urlTrafficLight.enTrafficLight.Red;
            this.urlTrafficLight2.GreenTime = ((short)(3));
            this.urlTrafficLight2.Location = new System.Drawing.Point(492, 281);
            this.urlTrafficLight2.Name = "urlTrafficLight2";
            this.urlTrafficLight2.OrangeTime = ((short)(6));
            this.urlTrafficLight2.RedTime = ((short)(9));
            this.urlTrafficLight2.Size = new System.Drawing.Size(151, 216);
            this.urlTrafficLight2.TabIndex = 8;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Black;
            this.ClientSize = new System.Drawing.Size(933, 634);
            this.Controls.Add(this.urlTrafficLight2);
            this.Controls.Add(this.urlTrafficLight1);
            this.Controls.Add(this.billiardtable1);
            this.Controls.Add(this.billiardtable6);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private uclPoolClub billiardtable6;
        private uclPoolClub billiardtable1;
        private urlTrafficLight urlTrafficLight1;
        private urlTrafficLight urlTrafficLight2;
    }
}

