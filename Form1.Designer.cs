namespace MyTrafficLightWithEvents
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
            this.ctrlTrafficLight4 = new Course20_TrafficLightUserControl.ctrlTrafficLight();
            this.ctrlTrafficLight3 = new Course20_TrafficLightUserControl.ctrlTrafficLight();
            this.ctrlTrafficLight2 = new Course20_TrafficLightUserControl.ctrlTrafficLight();
            this.ctrlTrafficLight1 = new Course20_TrafficLightUserControl.ctrlTrafficLight();
            this.SuspendLayout();
            // 
            // ctrlTrafficLight4
            // 
            this.ctrlTrafficLight4.GreenTime = 10;
            this.ctrlTrafficLight4.Location = new System.Drawing.Point(906, 241);
            this.ctrlTrafficLight4.Name = "ctrlTrafficLight4";
            this.ctrlTrafficLight4.OrangeTime = 3;
            this.ctrlTrafficLight4.RedTime = 16;
            this.ctrlTrafficLight4.Size = new System.Drawing.Size(150, 204);
            this.ctrlTrafficLight4.TabIndex = 3;
            // 
            // ctrlTrafficLight3
            // 
            this.ctrlTrafficLight3.GreenTime = 10;
            this.ctrlTrafficLight3.Location = new System.Drawing.Point(257, 241);
            this.ctrlTrafficLight3.Name = "ctrlTrafficLight3";
            this.ctrlTrafficLight3.OrangeTime = 3;
            this.ctrlTrafficLight3.RedTime = 16;
            this.ctrlTrafficLight3.Size = new System.Drawing.Size(150, 204);
            this.ctrlTrafficLight3.TabIndex = 2;
            this.ctrlTrafficLight3.OrangeLightOn += new System.EventHandler<Course20_TrafficLightUserControl.TrafficLightEventArgs>(this.ctrlTrafficLight3_OrangeLightOn);
            this.ctrlTrafficLight3.GreenLightOn += new System.EventHandler<Course20_TrafficLightUserControl.TrafficLightEventArgs>(this.ctrlTrafficLight3_GreenLightOn);
            // 
            // ctrlTrafficLight2
            // 
            this.ctrlTrafficLight2.GreenTime = 10;
            this.ctrlTrafficLight2.Location = new System.Drawing.Point(593, 472);
            this.ctrlTrafficLight2.Name = "ctrlTrafficLight2";
            this.ctrlTrafficLight2.OrangeTime = 3;
            this.ctrlTrafficLight2.RedTime = 16;
            this.ctrlTrafficLight2.Size = new System.Drawing.Size(150, 204);
            this.ctrlTrafficLight2.TabIndex = 1;
            // 
            // ctrlTrafficLight1
            // 
            this.ctrlTrafficLight1.GreenTime = 10;
            this.ctrlTrafficLight1.Location = new System.Drawing.Point(593, 12);
            this.ctrlTrafficLight1.Name = "ctrlTrafficLight1";
            this.ctrlTrafficLight1.OrangeTime = 3;
            this.ctrlTrafficLight1.RedTime = 16;
            this.ctrlTrafficLight1.Size = new System.Drawing.Size(150, 204);
            this.ctrlTrafficLight1.TabIndex = 0;
            this.ctrlTrafficLight1.OrangeLightOn += new System.EventHandler<Course20_TrafficLightUserControl.TrafficLightEventArgs>(this.ctrlTrafficLight1_OrangeLightOn);
            this.ctrlTrafficLight1.GreenLightOn += new System.EventHandler<Course20_TrafficLightUserControl.TrafficLightEventArgs>(this.ctrlTrafficLight1_GreenLightOn);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::MyTrafficLightWithEvents.Properties.Resources.Road;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1344, 749);
            this.Controls.Add(this.ctrlTrafficLight4);
            this.Controls.Add(this.ctrlTrafficLight3);
            this.Controls.Add(this.ctrlTrafficLight2);
            this.Controls.Add(this.ctrlTrafficLight1);
            this.Name = "Form1";
            this.Text = "Traffic Lights";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);

        }

        #endregion
        private Course20_TrafficLightUserControl.ctrlTrafficLight ctrlTrafficLight2;
        private Course20_TrafficLightUserControl.ctrlTrafficLight ctrlTrafficLight1;
        private Course20_TrafficLightUserControl.ctrlTrafficLight ctrlTrafficLight3;
        private Course20_TrafficLightUserControl.ctrlTrafficLight ctrlTrafficLight4;
    }
}

