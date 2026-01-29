using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using TrafficLight.Properties;

namespace TrafficLight
{
    public partial class urlTrafficLight : UserControl
    {
        public enum enTrafficLight{Red,Orange,Green}

        public event EventHandler<EventArgsTrafficReadLight> OnLight;

        public class EventArgsTrafficReadLight : EventArgs
        {
            public EventArgsTrafficReadLight(enTrafficLight currentLight, short currentTime)
            {
                CurrentLight = currentLight;
                CurrentTime = currentTime;
            }

            public enTrafficLight CurrentLight { get; set; }
            public short CurrentTime { get; set; }

        }

        public urlTrafficLight()
        {
            InitializeComponent();
        }

        public virtual void RiseHandlerLight(enTrafficLight currentLight , short CurrentTime)
        {
            OnLight?.Invoke(this, new EventArgsTrafficReadLight(currentLight, CurrentTime));
        }
        private enTrafficLight _enTrafficColor = enTrafficLight.Red;

       


        [Category("Traffic Information")]
        public enTrafficLight CurrentLight
        {
            get => _enTrafficColor;

            set
            {
                _enTrafficColor = value; // مهم: تحديث المتغير الداخلي
                SetImage(value);

            }
        }
        void SetImage(enTrafficLight light)
        {
            this.lbl_TimeLight.Text = "0";
            switch (light)
            {
                case enTrafficLight.Red:

                    this.Currenttime = this.RedTime;
                    this.lbl_TimeLight.ForeColor = Color.Red;
                    pictureBox1.Image = Resources.Red;
                    break;
                case enTrafficLight.Green:
                    this.Currenttime = this.GreenTime;
                    this.lbl_TimeLight.ForeColor = Color.Green;
                    pictureBox1.Image = Resources.Green;
                    break;
                case enTrafficLight.Orange:
                    this.Currenttime = this.OrangeTime;
                    this.lbl_TimeLight.ForeColor = Color.Orange;
                    pictureBox1.Image = Resources.Orange;
                    break;
            }

        }

        [Category("Traffic Information")]
        public short RedTime
        {
            get; set;
        } = 9;

        [Category("Traffic Information")]
        public short GreenTime
        {
            get; set;
        } = 3;

        [Category("Traffic Information")]
        public short OrangeTime
        {
            get; set;
        } = 6;
        public short Currenttime = 0;


        private enTrafficLight GetNextLight()
        {
            return (this.CurrentLight == enTrafficLight.Red) ? enTrafficLight.Orange : (this.CurrentLight == enTrafficLight.Orange) ? enTrafficLight.Green : enTrafficLight.Red;
        }

        public void reStart(enTrafficLight light)
        {

        }

        private void Transaction()
        {
            this.Currenttime--;
            this.lbl_TimeLight.Text = this.Currenttime.ToString();
            if (Currenttime > 0)
            {
                this.lbl_TimeLight.Text = this.Currenttime.ToString();
            }
            else
            {
                this.CurrentLight = GetNextLight();
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {

            Transaction();
        }

        public void Start()
        {
            this.lbl_TimeLight.Text = this.Currenttime.ToString();
            this.TrafficLightTimer.Start();
        }
    }
}
