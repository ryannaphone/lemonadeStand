using lemonadeStand.Properties;
using Microsoft.VisualBasic.ApplicationServices;
using System.Diagnostics.Contracts;
using System.Diagnostics.Eventing.Reader;
using System.Media;
using System.Reflection.Metadata.Ecma335;

namespace lemonadeStand
{
    /*
     * TO-DO
     * Inventory Panel
     * Social Panel (Likes)
     * Add to apps panel
     * Update Music Player (Selection of unlocked songs)
     * Add Midtown Barry Chat scenes
     * Add Watson Chat scenes
     * 
     * 
     */
    public partial class lemonadeStand : Form
    {
        System.Media.SoundPlayer audioPlayer;

        public Boolean inProgress;

        public int cupIndex = 0;

        public double dollars = 0;
        public double pricePerCup = 0.25;
        public int cupsPerCup = 1;
        public double cupsPerSecond = 0;
        public int pourers = 0;
        public double pourerCost = 2.25;

        public Event[] events;
        public static int totalEvents = 10;



        public Event currentEvent;
        public Stage currentStage;
        public Option currentOption;
        public int eventIndex;
        public int stageIndex;
        public int optionIndex;

        public int currentBackgroundState = -1;
        public int currentChatState = -1;
        public int currentSongState = -1;
        public int lastBackgroundState = -1;
        public int lastChatState = -1;
        public int lastSongState = -1;

        public Boolean musicStopped = false;
        public Boolean soundEffects = true;

        public Boolean holdingProgram = false;
        public Boolean holdingMusic = false;
        public Boolean holdingApps = false;
        public Boolean holdingPhone = false;


        public Boolean hungUp = false;
        public int callbackCounter = 0;

        public String passPhrase;


        public lemonadeStand()
        {
            InitializeComponent();
        }

        private void WaveEngine_Load(object sender, EventArgs e)
        {
            secondTimer.Start();
            timer2.Start();
            secondTimer.Start();
            // phoneRinging();
            //programPanel.Hide();
            appsPanel.Hide();
            Cursor.Position = new Point(0, 0);

            secondTimer.Interval = 1000;
            //chatPanel.Show();
            //audioPlayer = new System.Media.SoundPlayer(@"C:\Users\Cloon\source\repos\lemonadeStand\lemonadeStand\Resources\tutorialBeat.wav");
            //audioPlayer.Play();
            events = generateEvents();
            // player = new Person("Norman", 0, new Event[0], new Item[0]);

        }

        public void startGame()
        {

        }

        public void startGame(Event e)
        {

        }

        static Event[] generateEvents()
        {
            Event[] events = new Event[totalEvents];
            events[0] = tutorial();

            return events;
        }
        static Event tutorial()
        {
            int tutorialStages = 100;
            Event tutorial = new Event();
            Stage[] stages = new Stage[tutorialStages];
            Option[][] options = new Option[tutorialStages][];


            options[0] = new Option[1];
            options[0][0] = new Option("Click here.", "Yes! Click me!", 1, 1, -1, -1, 1, 1);

            stages[0] = new Stage("'Hey! It's me! " +
                "\n I'm on your screen!" +
                "\n You must be here for... " +
                "\n *that Tutorial,* right? " +
                "\n Just click that button for me, " +
                "\n then we can get started.'", options[0], 0, 0, 0);

            tutorial = new Event("Tutorial", stages);

            return tutorial;

        }

        public void loadEvent(Event e)
        {
            currentStage = e.stages[0];
            currentEvent = e;
            eventIndex = 0;
            stageIndex = 0;

            this.Text = "lemonadeStand - " + e.text;
            loadStage(e.stages[0]);
        }

        public void loadEvent(Event e, int stageIndex)
        {
            loadStage(e.stages[stageIndex]);
        }

        public void loadStage(Stage s)
        {



            setScene(s.backgroundState, s.chatState, s.songState);
            //timer1.Start();
            showPanel(s.options.Length);

        }




        private void setIndexes(int buttonNum)
        {
            optionIndex = buttonNum;
            currentOption = currentStage.options[optionIndex];
            if (currentOption.resultEventT != -1 || currentOption.resultEventF != -1)
            {
                if (checkConditions(eventIndex, stageIndex, optionIndex))
                {
                    eventIndex = currentOption.resultEventT;
                }
                else
                {
                    eventIndex = currentOption.resultEventF;
                }
            }

            if (checkConditions(eventIndex, stageIndex, optionIndex))
            {
                stageIndex = currentOption.resultStageT;

            }
            else
            {
                stageIndex = currentOption.resultStageF;

            }



        }

        public void setScene(int bState, int cState, int songIndex)
        {


            if (currentBackgroundState != bState) setBackgroundImage(bState);

            if (currentSongState != songIndex) setSong(songIndex);


        }

        private void setSong(int i)
        {
            if (i != lastSongState && !musicStopped)
            {
                switch (i)
                {
                    case -1:
                        songLabel.Text = "...";
                        audioPlayer.Stop();
                        currentSongState = -1;
                        break;
                    case 0:
                        audioPlayer = new System.Media.SoundPlayer(@"C:\Users\Cloon\source\repos\lemonadeStand\lemonadeStand\Resources\tutorialBeat.wav");
                        audioPlayer.Load();
                        audioPlayer.PlayLooping();
                        songLabel.Text = "tutorialBeat.wav - Watson";
                        currentSongState = 0;
                        break;
                    case 1:
                        audioPlayer = new System.Media.SoundPlayer(@"C:\Users\Cloon\source\repos\lemonadeStand\lemonadeStand\Resources\tutorialJaunt.wav");
                        audioPlayer.Load();
                        audioPlayer.PlayLooping();
                        songLabel.Text = "tutorialJaunt.wav - Watson";
                        currentSongState = 1;
                        break;
                    case 2:
                        audioPlayer = new System.Media.SoundPlayer(@"C:\Users\Cloon\source\repos\lemonadeStand\lemonadeStand\Resources\tutorialBarony.wav");
                        audioPlayer.Load();
                        audioPlayer.PlayLooping();
                        songLabel.Text = "tutorialBarony.wav - Watson";
                        currentSongState = 2;
                        break;
                    case 3:
                        audioPlayer = new System.Media.SoundPlayer(@"C:\Users\Cloon\source\repos\lemonadeStand\lemonadeStand\Resources\ringtoneBeat.wav");
                        audioPlayer.Load();
                        audioPlayer.PlayLooping();
                        songLabel.Text = "ringtoneBeat.wav - Watson";
                        currentSongState = 3;
                        break;
                }
                lastSongState = i;
            }
            else
            {

            }
        }





        private void setBackgroundImage(int i)
        {
            switch (i)
            {
                case -1:
                    backgroundImage.Hide();
                    currentBackgroundState = -1;
                    break;

                case 0:
                    backgroundImage.Image = Image.FromFile(@"C:\Users\Cloon\source\repos\lemonadeStand\lemonadeStand\Resources\IMG_5983.jpg");
                    backgroundImage.Show();
                    //backgroundImage.SizeMode = PictureBoxSizeMode.StretchImage;
                    backgroundImage.SizeMode = PictureBoxSizeMode.CenterImage;
                    //backgroundImage.SizeMode = PictureBoxSizeMode.AutoSize;
                    //backgroundImage.SizeMode = PictureBoxSizeMode.Zoom;
                    //backgroundImage.SizeMode = PictureBoxSizeMode.Normal;
                    currentBackgroundState = 0;
                    break;
                case 1:
                    backgroundImage.Image = Image.FromFile(@"C:\Users\Cloon\source\repos\lemonadeStand\lemonadeStand\Resources\20180624_101947.jpg");
                    backgroundImage.Show();
                    //backgroundImage.SizeMode = PictureBoxSizeMode.StretchImage;
                    backgroundImage.SizeMode = PictureBoxSizeMode.CenterImage;
                    //backgroundImage.SizeMode = PictureBoxSizeMode.AutoSize;
                    //backgroundImage.SizeMode = PictureBoxSizeMode.Zoom;
                    //backgroundImage.SizeMode = PictureBoxSizeMode.Normal;
                    currentBackgroundState = 1;
                    break;

                case 2:
                    backgroundImage.Image = Image.FromFile(@"C:\Users\Cloon\source\repos\lemonadeStand\lemonadeStand\Resources\20180712_104046.jpg");
                    backgroundImage.Show();
                    backgroundImage.SizeMode = PictureBoxSizeMode.StretchImage;
                    //backgroundImage.SizeMode = PictureBoxSizeMode.CenterImage;
                    //backgroundImage.SizeMode = PictureBoxSizeMode.AutoSize;
                    //backgroundImage.SizeMode = PictureBoxSizeMode.Zoom;
                    //backgroundImage.SizeMode = PictureBoxSizeMode.Normal;
                    currentBackgroundState = 2;
                    break;

                case 3:
                    backgroundImage.Image = Image.FromFile(@"C:\Users\Cloon\source\repos\lemonadeStand\lemonadeStand\Resources\IMG_6447.jpg");
                    backgroundImage.Show();
                    //backgroundImage.SizeMode = PictureBoxSizeMode.StretchImage;
                    backgroundImage.SizeMode = PictureBoxSizeMode.CenterImage;
                    //backgroundImage.SizeMode = PictureBoxSizeMode.AutoSize;
                    //backgroundImage.SizeMode = PictureBoxSizeMode.Zoom;
                    //backgroundImage.SizeMode = PictureBoxSizeMode.Normal;
                    currentBackgroundState = 3;
                    break;

                case 4:
                    backgroundImage.Image = Image.FromFile(@"C:\Users\Cloon\source\repos\lemonadeStand\lemonadeStand\Resources\IMG_2046.jpg");
                    backgroundImage.Show();
                    //backgroundImage.SizeMode = PictureBoxSizeMode.StretchImage;
                    backgroundImage.SizeMode = PictureBoxSizeMode.CenterImage;
                    //backgroundImage.SizeMode = PictureBoxSizeMode.AutoSize;
                    //backgroundImage.SizeMode = PictureBoxSizeMode.Zoom;
                    //backgroundImage.SizeMode = PictureBoxSizeMode.Normal;
                    currentBackgroundState = 4;
                    break;

                case 5:
                    backgroundImage.Image = Image.FromFile(@"C:\Users\Cloon\source\repos\lemonadeStand\lemonadeStand\Resources\IMG_6306.jpg");
                    backgroundImage.Show();
                    //backgroundImage.SizeMode = PictureBoxSizeMode.StretchImage;
                    backgroundImage.SizeMode = PictureBoxSizeMode.CenterImage;
                    //backgroundImage.SizeMode = PictureBoxSizeMode.AutoSize;
                    //backgroundImage.SizeMode = PictureBoxSizeMode.Zoom;
                    //backgroundImage.SizeMode = PictureBoxSizeMode.Normal;
                    currentBackgroundState = 5;
                    break;

            }
        }

        private void optionSelected(int optionIndex)
        {
            triggerEffects(eventIndex, stageIndex, optionIndex);
            setIndexes(optionIndex);
            loadEvent(events[eventIndex], stageIndex);

        }

        private Boolean checkConditions(int eIndex, int sIndex, int oIndex)
        {
            switch (eIndex)
            {
                case 0:
                    switch (sIndex)
                    {

                    }
                    break;
            }
            return true;
        }

        private void triggerEffects(int eIndex, int sIndex, int oIndex)
        {
            switch (eIndex)
            {
                case 0:
                    switch (sIndex)
                    {
                        case 0:
                            switch (oIndex)
                            {
                                case 0:

                                    break;
                            }
                            break;

                        case 2:
                            switch (oIndex)
                            {
                                case 0:
                                    //addItemToInventory(player, new Package("Tutorial", (float)10.0, baron));
                                    //removeItemFromInventory(player, new Package("Tutorial", (float)10.0, baron));
                                    break;
                            }
                            break;

                        case 3:
                            switch (oIndex)
                            {
                                case 0:
                                    //removeItemFromInventory(player, new Package("Tutorial", (float)10.0, baron));
                                    //removeItemFromInventory(player, new Package("Tutorial", (float)10.0, baron));
                                    break;
                            }
                            break;
                        case 10:
                            switch (oIndex)
                            {
                                case 0:
                                    //addItemToInventory(player, new Package("Tutorial", (float)10.0, baron));

                                    break;
                            }
                            break;

                    }
                    break;



            }
        }





        private void updateInventoryBox(Item[] i)
        {
            //inventoryBox.Items.Clear();
            for (int index = 0; index < i.Length; index++)
            {
                if (i[index] is Package)
                {
                    //inventoryBox.Items.Add(i[index].name + " Package : " + i[index].quantity);
                }
                else
                {
                    //inventoryBox.Items.Add(i[index].name + " : " + i[index].quantity);
                }

            }
        }

        private Item[] shrinkInventory(Item[] i, int index)
        {
            Item[] shrunk = new Item[i.Length - 1];

            for (int i2 = 0; i2 < index; i2++)
            {
                shrunk[i2] = i[i2];
            }

            for (int i2 = index; i2 < i.Length - 1; i2++)
            {
                shrunk[i2] = i[i2 + 1];
            }

            return shrunk;
        }

        private Item[] expandInventory(Item[] i)
        {
            Item[] expanded = new Item[i.Length + 1];

            for (int i2 = 0; i2 < i.Length; i2++)
            {
                expanded[i2] = i[i2];
            }

            return expanded;
        }

        private int findItem(Item[] items, Item i)
        {
            int index = -1;

            for (int i2 = 0; i2 < items.Length; i2++)
            {
                if (items[i2].name.Equals(i.name)) return i2;
            }

            return index;
        }



        public void showPanel(int num)
        {
            switch (num)
            {
                case 1:
                    Console.WriteLine("One Option.");

                    break;

                case 2:
                    Console.WriteLine("Two Options.");

                    break;

                case 3:
                    Console.WriteLine("Three Options.");

                    break;

                case 4:
                    Console.WriteLine("Four Options.");

                    break;
            }
        }



        private void ONEoptionOne_Click(object sender, EventArgs e)
        {
            optionSelected(0);
        }



        private void TWOoption2_Click(object sender, EventArgs e)
        {
            optionSelected(1);
        }

        private void TWOoption1_Click(object sender, EventArgs e)
        {
            optionSelected(0);
        }




        private void THREEoption2_Click(object sender, EventArgs e)
        {
            optionSelected(1);
        }

        private void stopMusicbutton_Click(object sender, EventArgs e)
        {
            if (musicStopped)
            {

            }
            else
            {
                setSong(-1);
                musicStopped = true;

            }
        }

        private void playMusicButton_Click(object sender, EventArgs e)
        {
            if (musicStopped)
            {
                musicStopped = false;
                if (currentStage != null)
                {
                    setSong(currentStage.songState);
                }
                else
                {
                    setSong(3);
                }

            }
            else
            {

            }
        }

        private void secondTimer_Tick(object sender, EventArgs e)
        {
            pourPerSecond();
        }



        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void closeChatButton_Click(object sender, EventArgs e)
        {
            programPanel.Hide();
            appsPanel.Show();
        }

        private void closeMusicButton_Click(object sender, EventArgs e)
        {
            musicPlayerPanel.Hide();
            if (musicStopped)
            {

            }
            else
            {
                setSong(-1);
                musicStopped = true;

            }

            appsPanel.Show();
        }

        private void moveProgramButton_Click(object sender, EventArgs e)
        {

        }
        private void moveProgramButton_MouseMove(object sender, MouseEventArgs e)
        {

        }

        private void moveProgramButton_MouseDown(object sender, MouseEventArgs e)
        {

            holdingProgram = true;

        }

        private void moveProgramButton_MouseUp(object sender, EventArgs e)
        {
            holdingProgram = false;
        }

        private void WaveEngine_MouseMove(object sender, MouseEventArgs e)
        {
            //programPanel.Hide();
            if (holdingProgram)
            {
                //programPanel.Hide();
                //programPanel.Location = e.Location;
            }
        }
        private void programPanel_MouseMove(object sender, MouseEventArgs e)
        {
            //programPanel.Hide();
            if (holdingProgram)
            {
                //programPanel.Hide();
                //programPanel.Location = e.Location;
            }
        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            //programPanel.Hide();

            if (hungUp)
            {
                callbackCounter++;
                if (callbackCounter > new Random().NextInt64(25, 2000))
                {
                    hungUp = false;
                    phoneRinging();
                    callbackCounter = 0;
                }
            }
            if (holdingProgram)
            {
                int xOffset = -50;
                int yOffset = -90;
                //programPanel.Hide();
                //programPanel.Location = lemonadeStand.MousePosition;
                int x = lemonadeStand.MousePosition.X - this.Left + xOffset;
                int y = lemonadeStand.MousePosition.Y - this.Top + yOffset;
                if (x < 15) x = 15;
                if (y < 15) y = 15;
                if (x > this.Width - programPanel.Width + xOffset) x = this.Width - programPanel.Width + xOffset;
                if (y > this.Height - programPanel.Height + yOffset - 15) y = this.Height - programPanel.Height + yOffset - 15;
                programPanel.Location = new Point(x, y);

            }

            if (holdingMusic)
            {
                int xOffset = -50;
                int yOffset = -90;
                //programPanel.Hide();
                //programPanel.Location = lemonadeStand.MousePosition;
                int x = lemonadeStand.MousePosition.X - this.Left + xOffset;
                int y = lemonadeStand.MousePosition.Y - this.Top + yOffset;
                if (x < 15) x = 15;
                if (y < 15) y = 15;
                if (x > this.Width - musicPlayerPanel.Width + xOffset) x = this.Width - musicPlayerPanel.Width + xOffset;
                if (y > this.Height - musicPlayerPanel.Height + yOffset - 15) y = this.Height - musicPlayerPanel.Height + yOffset - 15;
                musicPlayerPanel.Location = new Point(x, y);

            }

            if (holdingApps)
            {
                int xOffset = -50;
                int yOffset = -90;
                //programPanel.Hide();
                //programPanel.Location = lemonadeStand.MousePosition;
                int x = lemonadeStand.MousePosition.X - this.Left + xOffset;
                int y = lemonadeStand.MousePosition.Y - this.Top + yOffset;
                if (x < 15) x = 15;
                if (y < 15) y = 15;
                if (x > this.Width - appsPanel.Width + xOffset) x = this.Width - appsPanel.Width + xOffset;
                if (y > this.Height - appsPanel.Height + yOffset - 15) y = this.Height - appsPanel.Height + yOffset - 15;
                appsPanel.Location = new Point(x, y);

            }

            if (holdingPhone)
            {
                int xOffset = -50;
                int yOffset = -90;
                //programPanel.Hide();
                //programPanel.Location = lemonadeStand.MousePosition;
                int x = lemonadeStand.MousePosition.X - this.Left + xOffset;
                int y = lemonadeStand.MousePosition.Y - this.Top + yOffset;
                if (x < 15) x = 15;
                if (y < 15) y = 15;
                // if (x > this.Width - phoneRingingPanel.Width + xOffset) x = this.Width - phoneRingingPanel.Width + xOffset;
                //if (y > this.Height - phoneRingingPanel.Height + yOffset - 15) y = this.Height - phoneRingingPanel.Height + yOffset - 15;
                //phoneRingingPanel.Location = new Point(x, y);

            }

            dollarLabel.Text = "$" + dollars;
            cupsPerSecondLabel.Text = cupsPerSecond.ToString();
            pourersLabel.Text = pourers.ToString();
        }

        private void moveMusicButton_Click(object sender, EventArgs e)
        {

        }

        private void moveMusicButton_MouseDown(object sender, MouseEventArgs e)
        {

            holdingMusic = true;

        }

        private void moveMusicButton_MouseUp(object sender, EventArgs e)
        {
            holdingMusic = false;
        }

        private void musicPlayerPanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void programButton_Click(object sender, EventArgs e)
        {
            programPanel.Show();
        }

        private void musicPlayerButton_Click(object sender, EventArgs e)
        {
            musicPlayerPanel.Show();
        }

        private void moveAppsButton_MouseDown(object sender, MouseEventArgs e)
        {

            holdingApps = true;

        }

        private void moveAppsButton_MouseUp(object sender, EventArgs e)
        {
            holdingApps = false;
        }

        private void acceptCallButton_Click(object sender, EventArgs e)
        {
            loadEvent(events[0]);
            programPanel.Show();
            //phoneRingingPanel.Hide();
        }

        private void declineCallButton_Click(object sender, EventArgs e)
        {
            // phoneRingingPanel.Hide();
            setSong(-1);
            hungUp = true;

        }

        void phoneRinging()
        {
            //phoneRingingPanel.Show();
            currentSongState = 3;
            hungUp = false;
            musicStopped = false;
            setSong(3);
        }

        private void movePhoneButton_Click(object sender, EventArgs e)
        {

        }

        private void movePhoneButton_MouseUp(object sender, EventArgs e)
        {
            holdingPhone = false;
        }

        private void movePhoneButton_MouseDown(object sender, EventArgs e)
        {
            holdingPhone = true;
        }

        private void closePhoneButton_Click(object sender, EventArgs e)
        {
            //phoneRingingPanel.Hide();
            setSong(-1);
            hungUp = true;

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void pourButton_Click(object sender, EventArgs e)
        {
            clickPour();
        }

        public void clickPour()
        {
            cupIndex++;
            if (cupIndex == 7)
            {
                cupIndex = 0;
                Random random = new Random();
                switch (random.NextInt64(1, 3))
                {
                    case 1:
                        audioPlayer = new System.Media.SoundPlayer(@"C:\Users\Cloon\source\repos\lemonadeStand\lemonadeStand\Resources\pourFinish1.wav");
                        audioPlayer.Load();
                        if (soundEffects) audioPlayer.Play();
                        break;
                    case 2:
                        audioPlayer = new System.Media.SoundPlayer(@"C:\Users\Cloon\source\repos\lemonadeStand\lemonadeStand\Resources\pourFinish2.wav");
                        audioPlayer.Load();
                        if (soundEffects) audioPlayer.Play();
                        break;
                }
                dollars += sellCups(cupsPerCup); // add the dollars we gain from selling cups
            }
            else
            {
                Random random = new Random();
                switch (random.NextInt64(1, 5))
                {
                    case 1:
                        audioPlayer = new System.Media.SoundPlayer(@"C:\Users\Cloon\source\repos\lemonadeStand\lemonadeStand\Resources\pour1.wav");
                        audioPlayer.Load();
                        if (soundEffects) audioPlayer.Play();
                        break;
                    case 2:
                        audioPlayer = new System.Media.SoundPlayer(@"C:\Users\Cloon\source\repos\lemonadeStand\lemonadeStand\Resources\pour2.wav");
                        audioPlayer.Load();
                        if (soundEffects) audioPlayer.Play();
                        break;
                    case 3:
                        audioPlayer = new System.Media.SoundPlayer(@"C:\Users\Cloon\source\repos\lemonadeStand\lemonadeStand\Resources\pour3.wav");
                        audioPlayer.Load();
                        if (soundEffects) audioPlayer.Play();
                        break;
                    case 4:
                        audioPlayer = new System.Media.SoundPlayer(@"C:\Users\Cloon\source\repos\lemonadeStand\lemonadeStand\Resources\pour3.wav");
                        audioPlayer.Load();
                        if (soundEffects) audioPlayer.Play();
                        break;
                }


            }
            pourButtonImage(cupIndex);
        }

        public void pourButtonImage(int index)
        {
            switch (index)
            {
                case 0:
                    pourButton.Image = Image.FromFile(@"C:\Users\Cloon\source\repos\lemonadeStand\lemonadeStand\Resources\LemonadeIcon0.png");
                    break;
                case 1:
                    pourButton.Image = Image.FromFile(@"C:\Users\Cloon\source\repos\lemonadeStand\lemonadeStand\Resources\Lemonade Icon 1.png");
                    break;
                case 2:
                    pourButton.Image = Image.FromFile(@"C:\Users\Cloon\source\repos\lemonadeStand\lemonadeStand\Resources\Lemonade Icon 2.png");
                    break;

                case 3:
                    pourButton.Image = Image.FromFile(@"C:\Users\Cloon\source\repos\lemonadeStand\lemonadeStand\Resources\Lemonade Icon 3.png");
                    break;

                case 4:
                    pourButton.Image = Image.FromFile(@"C:\Users\Cloon\source\repos\lemonadeStand\lemonadeStand\Resources\Lemonade Icon 4.png");
                    break;

                case 5:
                    pourButton.Image = Image.FromFile(@"C:\Users\Cloon\source\repos\lemonadeStand\lemonadeStand\Resources\Lemonade Icon 5.png");
                    break;

                case 6:
                    pourButton.Image = Image.FromFile(@"C:\Users\Cloon\source\repos\lemonadeStand\lemonadeStand\Resources\Lemonade Icon 6.png");
                    break;
            }
        }

        private void backgroundImage_Click(object sender, EventArgs e)
        {

        }

        private void soundEffectsCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            soundEffects = soundEffectsCheckBox.Checked;
        }

        public double sellCups(int i)
        {
            if (i == 1) return pricePerCup;
            return sellCups(i - 1);
        }

        private void buyPourerButton_Click(object sender, EventArgs e)
        {
            if (dollars >= pourerCost)
            {
                dollars = dollars - pourerCost;
                pourers++;
                buyPourerButton.Text = "You bought a pourer for $" + pourerCost;
                pourerCost = pourerCost * 1.25;
                
            } else
            {
                buyPourerButton.Text = "You can't afford a pourer for $" + pourerCost;
            }
        }

        private void pourPerSecond()
        {
            for (int i = 0; i < pourers; i++)
            {
                clickPour();
            }
        }
    }
}
