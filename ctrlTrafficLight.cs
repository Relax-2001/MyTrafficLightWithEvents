using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Properties = global::MyTrafficLightWithEvents.Properties;

namespace Course20_TrafficLightUserControl
{

    public class TrafficLightEventArgs : EventArgs
    {
        public ctrlTrafficLight.LightColor CurrentLight { get;}
        public int LightDuration { get; }

        public TrafficLightEventArgs(ctrlTrafficLight.LightColor currentLight, int lightDuration)
        {
            CurrentLight = currentLight;
            LightDuration = lightDuration;
        }
    }


    public partial class ctrlTrafficLight : UserControl
    {
        //The events for the traffic light changes
        public event EventHandler<TrafficLightEventArgs> RedLightOn;
        public event EventHandler<TrafficLightEventArgs> OrangeLightOn;
        public event EventHandler<TrafficLightEventArgs> GreenLightOn;

        //The methods to raise the events
        protected virtual void OnRedLightOn(int Duration)
        {
           RedLightOn?.Invoke(this, new TrafficLightEventArgs(LightColor.Red, Duration));
        }
        protected virtual void OnOrangeLightOn(int Duration)
        {
            OrangeLightOn?.Invoke(this, new TrafficLightEventArgs(LightColor.Orange, Duration));
        }
        protected virtual void OnGreenLightOn(int Duration)
        {
            GreenLightOn?.Invoke(this, new TrafficLightEventArgs(LightColor.Green, Duration));
        }

        //The static enum for the colors of the traffic light
        public enum LightColor
        {
            Red,
            Orange,
            Green
        }

        //The current color of the traffic light
        private LightColor _CurrentLight = LightColor.Red;

        //A flag to indicate if the light is going to green or red
        //If true then going to green
        //red -> orange -> green 
        //if false then going to red
        //green -> orange -> red
        private bool _IsGoingToGreen = true;

        private void _ChangeLight()
        {
            switch (_CurrentLight)
            {
                case LightColor.Red:
                    //If the current light is red, it can only go to orange
                    _IsGoingToGreen = true;
                    _CurrentLight = LightColor.Orange;
                    _CurrentDownTime = _OrangeTime;
                    _UpdateScreen();

                    OnOrangeLightOn(_OrangeTime);
                    break;

                case LightColor.Green:
                    //If the current light is green, it can only go to orange
                    _IsGoingToGreen = false;
                    _CurrentLight = LightColor.Orange;
                    _CurrentDownTime = _OrangeTime;
                    _UpdateScreen();

                    OnOrangeLightOn(_OrangeTime);  
                    break;

                case LightColor.Orange:
                    //If the current light is orange, it can go to either red or green
                    if (_IsGoingToGreen == true)
                    {
                        _CurrentLight = LightColor.Green;
                        _CurrentDownTime = _GreenTime;
                        _UpdateScreen();

                        OnGreenLightOn(_GreenTime);
                    }
                    else
                    {
                        _CurrentLight = LightColor.Red;
                        _CurrentDownTime = _RedTime;
                        _UpdateScreen();

                        OnRedLightOn(_RedTime);
                    }
                    break;
            }
        }

        //Update the screen to show the current light color
        private void _UpdateScreen()
        {
            switch (_CurrentLight)
            {
                case LightColor.Red:
                    pbTrafficLight.Image = Properties.Resources.Red;
                    lblCountDown.ForeColor = Color.Red;
                    lblCountDown.Text = _CurrentDownTime.ToString();
                    break;

                case LightColor.Orange:
                    pbTrafficLight.Image = Properties.Resources.Orange;
                    lblCountDown.ForeColor = Color.Orange;
                    lblCountDown.Text = _CurrentDownTime.ToString();
                    break;

                case LightColor.Green:
                    pbTrafficLight.Image = Properties.Resources.Green;
                    lblCountDown.ForeColor = Color.Green;
                    lblCountDown.Text = _CurrentDownTime.ToString();
                    break;

            }
        }

        private int _RedTime = 16;
        private int _GreenTime = 10;
        private int _OrangeTime = 3;

        private int _CurrentDownTime;

        public int RedTime { get => _RedTime; set => _RedTime = value; }
        public int GreenTime { get => _GreenTime; set => _GreenTime = value; }
        public int OrangeTime { get => _OrangeTime; set => _OrangeTime = value; }

      
        private void LightTimer_Tick(object sender, EventArgs e)
        {

            if (_CurrentDownTime > 0)
            {
                _CurrentDownTime--;
                lblCountDown.Text = _CurrentDownTime.ToString();
            }
            else
            {
                //Change the light
                _ChangeLight();
            }

        }

        private void _SetCurrentDownTimeByInitialColor(LightColor StartColor)
        {
            if (StartColor == LightColor.Red)
            {
                _CurrentDownTime = _RedTime;
            }
            else if (StartColor == LightColor.Orange)
            {
                _CurrentDownTime = _OrangeTime;
            }
            else if (StartColor == LightColor.Green)
            {
                _CurrentDownTime = _GreenTime;
            }
        }

        private void TriggerTheEventForCurrentLight()
        {
            switch (_CurrentLight)
            {
                case LightColor.Red:
                    OnRedLightOn(_RedTime);
                    break;
                case LightColor.Orange:
                    OnOrangeLightOn(_OrangeTime);
                    break;
                case LightColor.Green:
                    OnGreenLightOn(_GreenTime);
                    break;
            }
        }

        public void Start(LightColor StartColor = LightColor.Red)
        {
            
            _CurrentLight = StartColor;
            _SetCurrentDownTimeByInitialColor(StartColor);
            TriggerTheEventForCurrentLight();

            _UpdateScreen();
            LightTimer.Start();
        }

        public void Stop()
        {
            LightTimer.Stop();
        }

        public ctrlTrafficLight()
        {
            InitializeComponent();
        }

       
    }
}
