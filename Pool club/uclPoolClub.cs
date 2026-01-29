using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TrafficLight
{
    public partial class uclPoolClub : UserControl
    {
        public class EventArgsEndGame: EventArgs
        {
            public EventArgsEndGame(string timeConSumed, int totalSecond, float hourlyRate)
            {
                TimeConSumed = timeConSumed;
                TotalSecond = totalSecond;
                HourlyRate = hourlyRate;
                this.totalFess = (3600 / HourlyRate) * totalSecond;
            }
            public float totalFess { get; }
            public string TimeConSumed { get; }
            public int TotalSecond { get; }
            public float HourlyRate { get; }
        }

        private int _Hours = 0;
        private int _Minutes = 0;
        private int _Seconds = 0;
        private int _TotalSecond = 0;
        [Category("Table")]
        [Browsable(true)]
        [Description("Raised when the game ends")]
        public event EventHandler<EventArgsEndGame> GameEnded;

        public virtual void RiseEndGame(EventArgsEndGame e)
        {
            GameEnded?.Invoke(this, e);
        }
        public void RiseEndGame(string timeConSumed, int TotalSecond, float HoerlyRate)
        {
            RiseEndGame(new EventArgsEndGame( timeConSumed, TotalSecond, HoerlyRate));
        }



        public enum enGameMode
        {
            Start,
            Stop,
            End
        }
        private enGameMode _CurrentGameMode = enGameMode.Start; 
        public uclPoolClub()
        {
            InitializeComponent();
        }
        public Color Saj { get; set; }

        [Category("Pool Config"),
        DisplayName("Player Name"),
        DefaultValue("Player 1")]
        public string PlayerName
        {
            get => this.lbl_Player.Text;
            set => lbl_Player.Text = value;
        }
        [Category("Pool Config"),
        DisplayName("Table Title"),
        DefaultValue("Table1")]
        public string TableName
        {
            get => this.groupBox1.Text; set => this.groupBox1.Text = value;
        } 
        [Category("Pool Config"),
        DisplayName("Game Mode"),
        DefaultValue(enGameMode.Start)]
        enGameMode GameMode
        {
            get=>this._CurrentGameMode; set => this._CurrentGameMode = value;
        }

        [Category("Pool Config"),
        DisplayName("Hourly rate"),
        DefaultValue(10)]
        public float HourlyRate { get; set; } = 10;


        private string TimeLabel()
        {
            return $"{this._Hours:D2}:{_Minutes:D2}:{_Seconds:D2}";
        }

        private void RenderTime()
        {


            this._TotalSecond++;

            this._Hours = (_TotalSecond / 3600);
            this._Minutes = (_TotalSecond % 3600) / 60;
            this._Seconds = (_TotalSecond % 60);
            lbl_Timer.Text = TimeLabel();

        }

        private void TimerConst_Tick(object sender, EventArgs e)
        {
            RenderTime();
        }
        void ChaningMode()
        {
            if(this._CurrentGameMode == enGameMode.Start)
            {
                _CurrentGameMode = enGameMode.Stop;
                btn_StartOrStopGame.Text = "Stop";
                this.TimerConst.Start();
            }
            else if(_CurrentGameMode == enGameMode.Stop)
            {
                this.TimerConst.Stop();
                btn_StartOrStopGame.Text = "Start";
                _CurrentGameMode = enGameMode.Start;
            }
        }
     

        private void btn_EndGame_Click(object sender, EventArgs e)
        {
            this.RiseEndGame(lbl_Timer.Text = TimeLabel(), this._TotalSecond,this.HourlyRate);
            lbl_Timer.Text ="00:00:00";
            this.TimerConst.Stop();
            this._TotalSecond = 0;
            btn_StartOrStopGame.Text = "Start";
            _CurrentGameMode = enGameMode.Start;
        }

        private void btn_StartOrStopGame_Click_1(object sender, EventArgs e)
        {
            ChaningMode();
        }
    }
}
