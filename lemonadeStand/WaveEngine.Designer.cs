using lemonadeStand.Properties;
using Microsoft.VisualBasic.ApplicationServices;

namespace lemonadeStand
{
    partial class lemonadeStand
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        public void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(lemonadeStand));
            backgroundImage = new PictureBox();
            musicPlayerPanel = new Panel();
            panel2 = new Panel();
            soundEffectsCheckBox = new CheckBox();
            label7 = new Label();
            moveMusicButton = new Button();
            closeMusicButton = new Button();
            label1 = new Label();
            musicControlPanel = new Panel();
            songLabel = new Label();
            nowPlayingLabel = new Label();
            stopMusicbutton = new Button();
            playMusicButton = new Button();
            secondTimer = new System.Windows.Forms.Timer(components);
            programPanel = new Panel();
            moveProgramButton = new Button();
            closeChatButton = new Button();
            label3 = new Label();
            gamePanel = new Panel();
            panel4 = new Panel();
            cupsPerSecondLabel = new Label();
            cupsPerSecondLabelStatic = new Label();
            panel3 = new Panel();
            pourersLabel = new Label();
            label2 = new Label();
            buyPourerButton = new Button();
            panel1 = new Panel();
            dollarLabel = new Label();
            pourButton = new Button();
            timer2 = new System.Windows.Forms.Timer(components);
            appsPanel = new Panel();
            label4 = new Label();
            appIconPanel = new Panel();
            label6 = new Label();
            label5 = new Label();
            musicPlayerButton = new Button();
            programButton = new Button();
            minimizeAppsButton = new Button();
            moveAppsButton = new Button();
            ((System.ComponentModel.ISupportInitialize)backgroundImage).BeginInit();
            musicPlayerPanel.SuspendLayout();
            panel2.SuspendLayout();
            musicControlPanel.SuspendLayout();
            programPanel.SuspendLayout();
            gamePanel.SuspendLayout();
            panel4.SuspendLayout();
            panel3.SuspendLayout();
            panel1.SuspendLayout();
            appsPanel.SuspendLayout();
            appIconPanel.SuspendLayout();
            SuspendLayout();
            // 
            // backgroundImage
            // 
            backgroundImage.BackgroundImage = (Image)resources.GetObject("backgroundImage.BackgroundImage");
            backgroundImage.BackgroundImageLayout = ImageLayout.Stretch;
            backgroundImage.Location = new Point(11, 12);
            backgroundImage.Name = "backgroundImage";
            backgroundImage.Size = new Size(2952, 1649);
            backgroundImage.SizeMode = PictureBoxSizeMode.CenterImage;
            backgroundImage.TabIndex = 8;
            backgroundImage.TabStop = false;
            backgroundImage.Click += backgroundImage_Click;
            // 
            // musicPlayerPanel
            // 
            musicPlayerPanel.BackColor = SystemColors.ControlLight;
            musicPlayerPanel.BorderStyle = BorderStyle.FixedSingle;
            musicPlayerPanel.Controls.Add(panel2);
            musicPlayerPanel.Controls.Add(moveMusicButton);
            musicPlayerPanel.Controls.Add(closeMusicButton);
            musicPlayerPanel.Controls.Add(label1);
            musicPlayerPanel.Controls.Add(musicControlPanel);
            musicPlayerPanel.Location = new Point(2160, 1295);
            musicPlayerPanel.Name = "musicPlayerPanel";
            musicPlayerPanel.Size = new Size(439, 344);
            musicPlayerPanel.TabIndex = 11;
            // 
            // panel2
            // 
            panel2.BackColor = Color.RosyBrown;
            panel2.BorderStyle = BorderStyle.FixedSingle;
            panel2.Controls.Add(soundEffectsCheckBox);
            panel2.Controls.Add(label7);
            panel2.Location = new Point(4, 233);
            panel2.Name = "panel2";
            panel2.Size = new Size(430, 104);
            panel2.TabIndex = 18;
            // 
            // soundEffectsCheckBox
            // 
            soundEffectsCheckBox.AutoSize = true;
            soundEffectsCheckBox.Checked = true;
            soundEffectsCheckBox.CheckState = CheckState.Checked;
            soundEffectsCheckBox.Location = new Point(12, 54);
            soundEffectsCheckBox.Name = "soundEffectsCheckBox";
            soundEffectsCheckBox.Size = new Size(162, 45);
            soundEffectsCheckBox.TabIndex = 4;
            soundEffectsCheckBox.Text = "Enabled";
            soundEffectsCheckBox.UseVisualStyleBackColor = true;
            soundEffectsCheckBox.CheckedChanged += soundEffectsCheckBox_CheckedChanged;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Sitka Banner", 8.099999F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label7.Location = new Point(3, 12);
            label7.Name = "label7";
            label7.Size = new Size(161, 39);
            label7.TabIndex = 3;
            label7.Text = "Sound Effects:";
            // 
            // moveMusicButton
            // 
            moveMusicButton.BackColor = SystemColors.ActiveCaption;
            moveMusicButton.Font = new Font("Segoe UI", 7F);
            moveMusicButton.Location = new Point(3, 2);
            moveMusicButton.Name = "moveMusicButton";
            moveMusicButton.Size = new Size(66, 42);
            moveMusicButton.TabIndex = 17;
            moveMusicButton.Text = "🖐︎";
            moveMusicButton.UseVisualStyleBackColor = false;
            moveMusicButton.Click += moveMusicButton_Click;
            moveMusicButton.MouseDown += moveMusicButton_MouseDown;
            moveMusicButton.MouseUp += moveMusicButton_MouseUp;
            // 
            // closeMusicButton
            // 
            closeMusicButton.BackColor = Color.LightCoral;
            closeMusicButton.Font = new Font("Broadway", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            closeMusicButton.Location = new Point(373, 0);
            closeMusicButton.Name = "closeMusicButton";
            closeMusicButton.Size = new Size(57, 41);
            closeMusicButton.TabIndex = 16;
            closeMusicButton.Text = "X";
            closeMusicButton.UseVisualStyleBackColor = false;
            closeMusicButton.Click += closeMusicButton_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Palatino Linotype", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(164, 3);
            label1.Name = "label1";
            label1.Size = new Size(101, 41);
            label1.TabIndex = 12;
            label1.Text = "Audio";
            // 
            // musicControlPanel
            // 
            musicControlPanel.BackColor = Color.LightCoral;
            musicControlPanel.BorderStyle = BorderStyle.FixedSingle;
            musicControlPanel.Controls.Add(songLabel);
            musicControlPanel.Controls.Add(nowPlayingLabel);
            musicControlPanel.Controls.Add(stopMusicbutton);
            musicControlPanel.Controls.Add(playMusicButton);
            musicControlPanel.Location = new Point(4, 47);
            musicControlPanel.Name = "musicControlPanel";
            musicControlPanel.Size = new Size(430, 184);
            musicControlPanel.TabIndex = 11;
            // 
            // songLabel
            // 
            songLabel.AutoSize = true;
            songLabel.Location = new Point(3, 59);
            songLabel.Name = "songLabel";
            songLabel.Size = new Size(39, 41);
            songLabel.TabIndex = 4;
            songLabel.Text = "...";
            // 
            // nowPlayingLabel
            // 
            nowPlayingLabel.AutoSize = true;
            nowPlayingLabel.Font = new Font("Sitka Banner", 8.099999F, FontStyle.Italic, GraphicsUnit.Point, 0);
            nowPlayingLabel.Location = new Point(3, 12);
            nowPlayingLabel.Name = "nowPlayingLabel";
            nowPlayingLabel.Size = new Size(155, 39);
            nowPlayingLabel.TabIndex = 3;
            nowPlayingLabel.Text = "Now playing:";
            // 
            // stopMusicbutton
            // 
            stopMusicbutton.Location = new Point(216, 115);
            stopMusicbutton.Name = "stopMusicbutton";
            stopMusicbutton.Size = new Size(194, 64);
            stopMusicbutton.TabIndex = 2;
            stopMusicbutton.Text = "Stop";
            stopMusicbutton.UseVisualStyleBackColor = true;
            stopMusicbutton.Click += stopMusicbutton_Click;
            // 
            // playMusicButton
            // 
            playMusicButton.Location = new Point(12, 115);
            playMusicButton.Name = "playMusicButton";
            playMusicButton.Size = new Size(198, 64);
            playMusicButton.TabIndex = 0;
            playMusicButton.Text = "Play";
            playMusicButton.UseVisualStyleBackColor = true;
            playMusicButton.Click += playMusicButton_Click;
            // 
            // secondTimer
            // 
            secondTimer.Interval = 1000;
            secondTimer.Tick += secondTimer_Tick;
            // 
            // programPanel
            // 
            programPanel.Anchor = AnchorStyles.None;
            programPanel.AutoSize = true;
            programPanel.BackColor = SystemColors.GradientInactiveCaption;
            programPanel.BorderStyle = BorderStyle.Fixed3D;
            programPanel.Controls.Add(moveProgramButton);
            programPanel.Controls.Add(closeChatButton);
            programPanel.Controls.Add(label3);
            programPanel.Controls.Add(gamePanel);
            programPanel.Location = new Point(597, 267);
            programPanel.Name = "programPanel";
            programPanel.Size = new Size(1534, 1073);
            programPanel.TabIndex = 12;
            programPanel.MouseMove += programPanel_MouseMove;
            // 
            // moveProgramButton
            // 
            moveProgramButton.BackColor = SystemColors.ActiveCaption;
            moveProgramButton.Font = new Font("Segoe UI", 7F);
            moveProgramButton.Location = new Point(3, 3);
            moveProgramButton.Name = "moveProgramButton";
            moveProgramButton.Size = new Size(66, 42);
            moveProgramButton.TabIndex = 16;
            moveProgramButton.Text = "🖐︎";
            moveProgramButton.UseVisualStyleBackColor = false;
            moveProgramButton.Click += moveProgramButton_Click;
            moveProgramButton.MouseDown += moveProgramButton_MouseDown;
            moveProgramButton.MouseMove += moveProgramButton_MouseMove;
            moveProgramButton.MouseUp += moveProgramButton_MouseUp;
            // 
            // closeChatButton
            // 
            closeChatButton.BackColor = Color.LightCoral;
            closeChatButton.Font = new Font("Broadway", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            closeChatButton.Location = new Point(1466, 3);
            closeChatButton.Name = "closeChatButton";
            closeChatButton.Size = new Size(61, 42);
            closeChatButton.TabIndex = 15;
            closeChatButton.Text = "X";
            closeChatButton.UseVisualStyleBackColor = false;
            closeChatButton.Click += closeChatButton_Click;
            // 
            // label3
            // 
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Univers Extended", 9.900001F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(592, 3);
            label3.Name = "label3";
            label3.Size = new Size(310, 42);
            label3.TabIndex = 14;
            label3.Text = "LEMONADE";
            label3.TextAlign = ContentAlignment.MiddleCenter;
            label3.Click += label3_Click;
            // 
            // gamePanel
            // 
            gamePanel.BackColor = Color.Transparent;
            gamePanel.BackgroundImage = (Image)resources.GetObject("gamePanel.BackgroundImage");
            gamePanel.BackgroundImageLayout = ImageLayout.None;
            gamePanel.BorderStyle = BorderStyle.FixedSingle;
            gamePanel.Controls.Add(panel4);
            gamePanel.Controls.Add(panel3);
            gamePanel.Controls.Add(panel1);
            gamePanel.Location = new Point(3, 46);
            gamePanel.Name = "gamePanel";
            gamePanel.Size = new Size(1524, 1020);
            gamePanel.TabIndex = 10;
            // 
            // panel4
            // 
            panel4.Controls.Add(cupsPerSecondLabel);
            panel4.Controls.Add(cupsPerSecondLabelStatic);
            panel4.Location = new Point(588, 553);
            panel4.Name = "panel4";
            panel4.Size = new Size(628, 210);
            panel4.TabIndex = 3;
            // 
            // cupsPerSecondLabel
            // 
            cupsPerSecondLabel.Font = new Font("Rockwell Condensed", 9.900001F, FontStyle.Bold, GraphicsUnit.Point, 0);
            cupsPerSecondLabel.Location = new Point(3, 127);
            cupsPerSecondLabel.Name = "cupsPerSecondLabel";
            cupsPerSecondLabel.Size = new Size(177, 51);
            cupsPerSecondLabel.TabIndex = 1;
            cupsPerSecondLabel.Text = "-9";
            cupsPerSecondLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // cupsPerSecondLabelStatic
            // 
            cupsPerSecondLabelStatic.AutoSize = true;
            cupsPerSecondLabelStatic.Font = new Font("Rockwell Condensed", 8.1F, FontStyle.Bold, GraphicsUnit.Point, 0);
            cupsPerSecondLabelStatic.Location = new Point(3, 89);
            cupsPerSecondLabelStatic.Name = "cupsPerSecondLabelStatic";
            cupsPerSecondLabelStatic.Size = new Size(177, 33);
            cupsPerSecondLabelStatic.TabIndex = 0;
            cupsPerSecondLabelStatic.Text = "Cups/Second :";
            // 
            // panel3
            // 
            panel3.Controls.Add(pourersLabel);
            panel3.Controls.Add(label2);
            panel3.Controls.Add(buyPourerButton);
            panel3.Location = new Point(588, 769);
            panel3.Name = "panel3";
            panel3.Size = new Size(628, 246);
            panel3.TabIndex = 2;
            // 
            // pourersLabel
            // 
            pourersLabel.Font = new Font("Rockwell Condensed", 9.900001F, FontStyle.Bold, GraphicsUnit.Point, 0);
            pourersLabel.Location = new Point(444, 21);
            pourersLabel.Name = "pourersLabel";
            pourersLabel.Size = new Size(177, 51);
            pourersLabel.TabIndex = 2;
            pourersLabel.Text = "-9";
            pourersLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Rockwell Condensed", 8.1F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(327, 29);
            label2.Name = "label2";
            label2.Size = new Size(117, 33);
            label2.TabIndex = 1;
            label2.Text = "Pourers :";
            // 
            // buyPourerButton
            // 
            buyPourerButton.Font = new Font("Univers 55", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            buyPourerButton.Location = new Point(3, 3);
            buyPourerButton.Name = "buyPourerButton";
            buyPourerButton.Size = new Size(318, 89);
            buyPourerButton.TabIndex = 0;
            buyPourerButton.Text = "Buy a Pourer";
            buyPourerButton.UseVisualStyleBackColor = true;
            buyPourerButton.Click += buyPourerButton_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.Transparent;
            panel1.Controls.Add(dollarLabel);
            panel1.Controls.Add(pourButton);
            panel1.Location = new Point(120, 553);
            panel1.Name = "panel1";
            panel1.Size = new Size(446, 462);
            panel1.TabIndex = 1;
            // 
            // dollarLabel
            // 
            dollarLabel.Font = new Font("Magneto", 20.1F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dollarLabel.Location = new Point(53, 18);
            dollarLabel.Name = "dollarLabel";
            dollarLabel.Size = new Size(343, 69);
            dollarLabel.TabIndex = 3;
            dollarLabel.Text = "$";
            dollarLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pourButton
            // 
            pourButton.BackColor = Color.Transparent;
            pourButton.BackgroundImage = (Image)resources.GetObject("pourButton.BackgroundImage");
            pourButton.BackgroundImageLayout = ImageLayout.Center;
            pourButton.Location = new Point(53, 90);
            pourButton.Name = "pourButton";
            pourButton.Size = new Size(343, 341);
            pourButton.TabIndex = 2;
            pourButton.UseVisualStyleBackColor = false;
            pourButton.Click += pourButton_Click;
            // 
            // timer2
            // 
            timer2.Interval = 25;
            timer2.Tick += timer2_Tick;
            // 
            // appsPanel
            // 
            appsPanel.Controls.Add(label4);
            appsPanel.Controls.Add(appIconPanel);
            appsPanel.Controls.Add(minimizeAppsButton);
            appsPanel.Controls.Add(moveAppsButton);
            appsPanel.Location = new Point(64, 1358);
            appsPanel.Name = "appsPanel";
            appsPanel.Size = new Size(500, 250);
            appsPanel.TabIndex = 13;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Palatino Linotype", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(204, 7);
            label4.Name = "label4";
            label4.Size = new Size(89, 41);
            label4.TabIndex = 20;
            label4.Text = "Apps";
            // 
            // appIconPanel
            // 
            appIconPanel.BackColor = SystemColors.GradientInactiveCaption;
            appIconPanel.BorderStyle = BorderStyle.FixedSingle;
            appIconPanel.Controls.Add(label6);
            appIconPanel.Controls.Add(label5);
            appIconPanel.Controls.Add(musicPlayerButton);
            appIconPanel.Controls.Add(programButton);
            appIconPanel.Location = new Point(3, 51);
            appIconPanel.Name = "appIconPanel";
            appIconPanel.Size = new Size(494, 196);
            appIconPanel.TabIndex = 19;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Palatino Linotype", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(320, 8);
            label6.Name = "label6";
            label6.Size = new Size(101, 41);
            label6.TabIndex = 22;
            label6.Text = "Audio";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Palatino Linotype", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(46, 5);
            label5.Name = "label5";
            label5.Size = new Size(161, 41);
            label5.TabIndex = 21;
            label5.Text = "Lemonade";
            // 
            // musicPlayerButton
            // 
            musicPlayerButton.BackColor = SystemColors.GradientActiveCaption;
            musicPlayerButton.Font = new Font("Univers 55", 30F, FontStyle.Bold, GraphicsUnit.Point, 0);
            musicPlayerButton.Location = new Point(250, 52);
            musicPlayerButton.Name = "musicPlayerButton";
            musicPlayerButton.Size = new Size(239, 142);
            musicPlayerButton.TabIndex = 2;
            musicPlayerButton.Text = "🔊";
            musicPlayerButton.UseVisualStyleBackColor = false;
            musicPlayerButton.Click += musicPlayerButton_Click;
            // 
            // programButton
            // 
            programButton.BackColor = SystemColors.GradientActiveCaption;
            programButton.Font = new Font("Univers 55", 30F, FontStyle.Bold, GraphicsUnit.Point, 0);
            programButton.ForeColor = Color.Khaki;
            programButton.Location = new Point(3, 49);
            programButton.Name = "programButton";
            programButton.Size = new Size(239, 142);
            programButton.TabIndex = 1;
            programButton.Text = "🍋";
            programButton.UseVisualStyleBackColor = false;
            programButton.Click += programButton_Click;
            // 
            // minimizeAppsButton
            // 
            minimizeAppsButton.BackColor = Color.DarkGray;
            minimizeAppsButton.Enabled = false;
            minimizeAppsButton.Font = new Font("Broadway", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            minimizeAppsButton.Location = new Point(436, 3);
            minimizeAppsButton.Name = "minimizeAppsButton";
            minimizeAppsButton.Size = new Size(61, 42);
            minimizeAppsButton.TabIndex = 18;
            minimizeAppsButton.Text = "X";
            minimizeAppsButton.UseVisualStyleBackColor = false;
            // 
            // moveAppsButton
            // 
            moveAppsButton.BackColor = SystemColors.ActiveCaption;
            moveAppsButton.Font = new Font("Segoe UI", 7F);
            moveAppsButton.Location = new Point(3, 3);
            moveAppsButton.Name = "moveAppsButton";
            moveAppsButton.Size = new Size(66, 42);
            moveAppsButton.TabIndex = 17;
            moveAppsButton.Text = "🖐︎";
            moveAppsButton.UseVisualStyleBackColor = false;
            moveAppsButton.MouseDown += moveAppsButton_MouseDown;
            moveAppsButton.MouseUp += moveAppsButton_MouseUp;
            // 
            // lemonadeStand
            // 
            AutoScaleDimensions = new SizeF(17F, 41F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(2969, 1669);
            Controls.Add(appsPanel);
            Controls.Add(musicPlayerPanel);
            Controls.Add(programPanel);
            Controls.Add(backgroundImage);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "lemonadeStand";
            Text = "lemonadeStand";
            Load += WaveEngine_Load;
            MouseMove += WaveEngine_MouseMove;
            ((System.ComponentModel.ISupportInitialize)backgroundImage).EndInit();
            musicPlayerPanel.ResumeLayout(false);
            musicPlayerPanel.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            musicControlPanel.ResumeLayout(false);
            musicControlPanel.PerformLayout();
            programPanel.ResumeLayout(false);
            gamePanel.ResumeLayout(false);
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel1.ResumeLayout(false);
            appsPanel.ResumeLayout(false);
            appsPanel.PerformLayout();
            appIconPanel.ResumeLayout(false);
            appIconPanel.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }





        #endregion
        private Button closeChatButton;
        private PictureBox backgroundImage;
        private Panel musicPlayerPanel;
        private Label label1;
        private Panel musicControlPanel;
        private Label songLabel;
        private Label nowPlayingLabel;
        private Button stopMusicbutton;
        private Button playMusicButton;
        private System.Windows.Forms.Timer secondTimer;
        private Panel programPanel;
        private Label label3;
        private Panel gamePanel;
        private Button closeMusicButton;
        private Button moveProgramButton;
        private System.Windows.Forms.Timer timer2;
        private Button moveMusicButton;
        private Panel appsPanel;
        private Panel appIconPanel;
        private Button minimizeAppsButton;
        private Button moveAppsButton;
        private Label label4;
        private Button musicPlayerButton;
        private Button programButton;
        private Label label6;
        private Label label5;
        private Panel panel1;
        private Panel panel2;
        private CheckBox soundEffectsCheckBox;
        private Label label7;
        private Button pourButton;
        private Label dollarLabel;
        private Panel panel4;
        private Label cupsPerSecondLabelStatic;
        private Panel panel3;
        private Label cupsPerSecondLabel;
        private Label pourersLabel;
        private Label label2;
        private Button buyPourerButton;
    }
}
