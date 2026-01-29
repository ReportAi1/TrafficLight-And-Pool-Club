using System;
using System.Windows.Forms;

namespace TrafficLight
{
    public partial class urlTrafficLight : UserControl  // ✅ وراثة UserControl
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

        #region Component Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.lbl_TimeLight = new System.Windows.Forms.Label();
            this.TrafficLightTimer = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::TrafficLight.Properties.Resources.Red;
            this.pictureBox1.Location = new System.Drawing.Point(30, 2);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(100, 170);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // lbl_TimeLight
            // 
            this.lbl_TimeLight.AutoSize = true;
            this.lbl_TimeLight.Font = new System.Drawing.Font("Tahoma", 14F);
            this.lbl_TimeLight.ForeColor = System.Drawing.Color.Red;
            this.lbl_TimeLight.Location = new System.Drawing.Point(61, 175);
            this.lbl_TimeLight.Name = "lbl_TimeLight";
            this.lbl_TimeLight.Size = new System.Drawing.Size(28, 23);
            this.lbl_TimeLight.TabIndex = 1;
            this.lbl_TimeLight.Text = "??";
            // 
            // timer1
            // 
            this.TrafficLightTimer.Interval = 1000;
            this.TrafficLightTimer.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // urlTrafficLight
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.lbl_TimeLight);
            this.Controls.Add(this.pictureBox1);
            this.Name = "urlTrafficLight";
            this.Size = new System.Drawing.Size(151, 216);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label lbl_TimeLight;
        private Timer TrafficLightTimer;
    }
}
