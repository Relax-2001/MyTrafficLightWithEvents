using Course20_TrafficLightUserControl;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MyTrafficLightWithEvents
{
    public partial class Form1 : Form
    {
        //The notification popup form
        private Form _notificationPopup = null;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {


            //North Traffic Light
            ctrlTrafficLight1.Start(ctrlTrafficLight.LightColor.Green);
            //South Traffic Light
            ctrlTrafficLight2.Start(ctrlTrafficLight.LightColor.Green);

            //West Traffic Light
            ctrlTrafficLight3.Start();
            //East Traffic Light
            ctrlTrafficLight4.Start();
        }

        // a function to show notification message
        private void ShowNotification(string message)
        {
            // if there is an existing notification, close it first
            CloseNotification();

            // create a new notification popup form
            _notificationPopup = new Form();
            _notificationPopup.Size = new Size(250, 100);
            _notificationPopup.StartPosition = FormStartPosition.CenterScreen;
            _notificationPopup.FormBorderStyle = FormBorderStyle.FixedToolWindow; // standard border
            _notificationPopup.Text = "Traffic Alert";
            _notificationPopup.TopMost = true; // make sure it's on top

            Label lbl = new Label();
            lbl.Text = message;
            lbl.AutoSize = false;
            lbl.Dock = DockStyle.Fill;
            lbl.TextAlign = ContentAlignment.MiddleCenter;
            lbl.Font = new Font("Arial", 10, FontStyle.Bold);

            _notificationPopup.Controls.Add(lbl);

            // very important to call Show method
            // to make sure the code execution continues
            _notificationPopup.Show();
        }

        // a procedure to close the notification popup
        private void CloseNotification()
        {
            if (_notificationPopup != null)
            {
                _notificationPopup.Close();
                _notificationPopup = null;
            }
        }

        private void ctrlTrafficLight1_GreenLightOn(object sender, TrafficLightEventArgs e)
        {
            ShowNotification("North and South are GREEN 🟢");
        }

        private void ctrlTrafficLight1_OrangeLightOn(object sender, TrafficLightEventArgs e)
        {
            CloseNotification();
        }

        private void ctrlTrafficLight3_GreenLightOn(object sender, TrafficLightEventArgs e)
        {
            ShowNotification("East and West are GREEN 🟢");
        }

        private void ctrlTrafficLight3_OrangeLightOn(object sender, TrafficLightEventArgs e)
        {
            CloseNotification();
        }
    }
}
