using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Threading.Tasks;
using System.Windows.Forms;
//using System.Linq;
using System.Drawing.Drawing2D;
using System.Diagnostics;

namespace SystemColorMgr
{
    public partial class Form1 : Form
    {
        private static readonly Random random = new Random();
        private List<Image> imageRoster = new List<Image>();
        private List<string> insultRoster = new List<string>();

        // NEW: A flag to stop the main loop from interfering when we are leaving
        private bool isExiting = false;

        public Form1()
        {
            InitializeComponent();

            // --- STEALTH & UI SETTINGS ---
            this.ShowInTaskbar = false;
            this.ShowIcon = false;
            this.TopMost = true;
            this.FormBorderStyle = FormBorderStyle.None;
            this.Text = "";

            // --- COLOR SETTINGS ---
            this.BackColor = Color.DimGray;
            this.TransparencyKey = Color.DimGray;
            this.Opacity = 0;

            // --- LOAD IMAGES ---
            // Note: Bike is NOT in this list. It is special.
            imageRoster.Add(Properties.Resources.baseclip);
            imageRoster.Add(Properties.Resources.checkmark);
            imageRoster.Add(Properties.Resources.exclamation_point);
            imageRoster.Add(Properties.Resources.glasses);
            imageRoster.Add(Properties.Resources.head_scratch);
            imageRoster.Add(Properties.Resources.looking_down_left);
            imageRoster.Add(Properties.Resources.looking_down_right);
            imageRoster.Add(Properties.Resources.music);
            imageRoster.Add(Properties.Resources.no_idea);
            imageRoster.Add(Properties.Resources.nuclear);
            imageRoster.Add(Properties.Resources.pointing_down);
            imageRoster.Add(Properties.Resources.pointing_right);
            imageRoster.Add(Properties.Resources.pointing_up);
            imageRoster.Add(Properties.Resources.sleeping);
            imageRoster.Add(Properties.Resources.sleepy);
            imageRoster.Add(Properties.Resources.tapping_on_screen);
            imageRoster.Add(Properties.Resources.telescope);

            // --- LOAD INSULTS ---
            insultRoster.Add("Did you know your password is weak?\nI'm telling everyone.");
            insultRoster.Add("I just moved a random system file.\nGuess which one?");
            insultRoster.Add("Are you sure you want to be an Admin?\nYou look stressed.");
            insultRoster.Add("I am watching you.\nAlways.");
            insultRoster.Add("Chat clip that");
            insultRoster.Add("You haven't been paying attention\nin class have you...");
            insultRoster.Add("Is this your first time using\nWindows?");

            lblClose.Click += new EventHandler(lblClose_Click);
        }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= 0x80; // Hide from Taskbar/Alt+Tab
                return cp;
            }
        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;

            // --- SETUP THE CUSTOM BUBBLE ---

            // 1. Remove any default borders that might cause that grey box
            panel1.BorderStyle = BorderStyle.None;

            // 2. Set the background to your new image
            // Make sure the resource name is 'text' (VS usually names it after the file)
            panel1.BackgroundImage = Properties.Resources.text;
            panel1.BackgroundImageLayout = ImageLayout.Stretch;

            // 3. CRITICAL: Make the panel and label backgrounds transparent
            // This allows the "transparent" corners of your PNG to show the desktop behind them
            panel1.BackColor = Color.Transparent;
            lblMessage.BackColor = Color.Transparent;

            // 4. Center the text
            lblMessage.TextAlign = ContentAlignment.MiddleCenter;
            lblMessage.Dock = DockStyle.Fill;

            // 5. PADDING ADJUSTMENT
            // Your bubble has a tail on the bottom-left. 
            // We need to push the text slightly Up and Right so it doesn't write over the tail.
            // (Left, Top, Right, Bottom)
            lblMessage.Padding = new Padding(15, 10, 10, 25);

            // 6. Bring bubble to front so it sits on top of Clippy
            panel1.BringToFront();

            // Start hidden
            panel1.Visible = false;
            await AnnoyLoop();
        }

        private int GetGifDuration(Image image)
        {
            int duration = 0;
            if (Array.IndexOf(image.PropertyIdList, 0x5100) > -1)
            {
                var propertyItem = image.GetPropertyItem(0x5100);
                var frameCount = image.GetFrameCount(FrameDimension.Time);
                for (int i = 0; i < frameCount; i++)
                {
                    int delay = BitConverter.ToInt32(propertyItem.Value, i * 4) * 10;
                    duration += delay;
                }
            }
            else
            {
                duration = 2000;
            }
            return duration;
        }

        private async Task AnnoyLoop()
        {
            while (true)
            {
                // SAFETY CHECK: If we are biking away, stop this loop immediately.
                if (isExiting) { await Task.Delay(1000); continue; }

                // --- PHASE 1: HIDE & SLEEP ---
                this.Opacity = 0;
                panel1.Visible = false;
                pictureBox1.Image = Properties.Resources.baseclip;

                // Pick a random time between 150 and 300 seconds
                // Multiply by 1000 to convert seconds to milliseconds
                int waitTime = random.Next(150, 301) * 1000;
                await Task.Delay(waitTime);

                // DEBUG TIMING
                //await Task.Delay(5000);

                // Check again after waking up
                if (isExiting) continue;

                // --- PHASE 2: SETUP ---
                MoveToRandomSpot();

                // Load a message based on open windows
                lblMessage.Text = GetContextualMessage();

                // --- PHASE 3: APPEAR ---
                this.Opacity = 1;

                // Only show bubble if we aren't already leaving
                if (!isExiting && this.Opacity == 1) panel1.Visible = true;

                await Task.Delay(1500);

                // --- PHASE 4: THE LIVE LOOP ---


                // CRITICAL: Stop everything if user clicked Close
                if (isExiting || this.Opacity == 0) break;

                while (!isExiting && this.Opacity == 1)
                {
                    // Stop immediately if X was clicked
                    if (isExiting) break;

                    // 30% Chance to animate
                    if (random.Next(0, 10) > 7)
                    {
                        if (imageRoster.Count > 0)
                        {
                            Image selectedImg = imageRoster[random.Next(imageRoster.Count)];
                            pictureBox1.Image = selectedImg;

                            int gifDuration = GetGifDuration(selectedImg);
                            int elapsed = 0;

                            // Play GIF
                            while (elapsed < gifDuration)
                            {
                                if (isExiting) break;
                                await Task.Delay(100);
                                elapsed += 100;
                            }
                        }

                        // Reset to base image
                        if (!isExiting && this.Opacity == 1)
                        {
                            pictureBox1.Image = Properties.Resources.baseclip;
                        }
                    }

                    // Wait before rolling dice again
                    await Task.Delay(500);

                }

                // --- PHASE 5: VANISH ---
                // Only vanish if we AREN'T exiting (the bike handles the exit vanish)
                if (!isExiting && this.Opacity == 1)
                {
                    this.Opacity = 0;
                }
            }
        }

        private void MoveToRandomSpot()
        {
            Rectangle screen = Screen.PrimaryScreen.WorkingArea;
            int maxX = screen.Width - this.Width;
            int maxY = screen.Height - this.Height;
            if (maxX < 0) maxX = 0;
            if (maxY < 0) maxY = 0;
            this.Location = new Point(random.Next(0, maxX), random.Next(0, maxY));
        }

        private GraphicsPath GetRoundedPath(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int curveSize = radius * 2;

            path.StartFigure();
            // Top Left Arc
            path.AddArc(rect.X, rect.Y, curveSize, curveSize, 180, 90);
            // Top Right Arc
            path.AddArc(rect.Right - curveSize, rect.Y, curveSize, curveSize, 270, 90);
            // Bottom Right Arc
            path.AddArc(rect.Right - curveSize, rect.Bottom - curveSize, curveSize, curveSize, 0, 90);
            // Bottom Left Arc
            path.AddArc(rect.X, rect.Bottom - curveSize, curveSize, curveSize, 90, 90);
            path.CloseFigure();

            return path;
        }

        private string GetContextualMessage()
        {
            // 1. Get a list of all processes
            Process[] processlist = Process.GetProcesses();

            // 2. Prepare a list of "Candidates" (insults that match what is currently open)
            List<string> possibleInsults = new List<string>();

            foreach (Process process in processlist)
            {
                try
                {
                    if (!string.IsNullOrEmpty(process.MainWindowTitle))
                    {
                        string title = process.MainWindowTitle.ToLower();

                        // --- SERVER MANAGER ---
                        if (title.Contains("server manager"))
                        {
                            possibleInsults.Add("Ah, Server Manager.\nThe loading bar that never ends.");
                            possibleInsults.Add("Server Manager is open.\nTrying to figure out why it's all red?");
                            possibleInsults.Add("You know, real admins use\nPowerShell, not this GUI.");
                        }

                        // --- ACTIVE DIRECTORY ---
                        if (title.Contains("active directory") || title.Contains("dsa.msc"))
                        {
                            possibleInsults.Add("Deleting users?\nMake sure you don't lock yourself out.\nAgain.");
                            possibleInsults.Add("Resetting the Administrator password?\nHow original.");
                            possibleInsults.Add("I see you in Active Directory.\nDon't delete the wrong OU!");
                        }

                        // --- GROUP POLICY ---
                        if (title.Contains("group policy") || title.Contains("gpmc.msc"))
                        {
                            possibleInsults.Add("Editing GPOs?\nHope you don't break the whole domain.");
                            possibleInsults.Add("Group Policy... fun.\nDid you remember to run gpupdate?");
                            possibleInsults.Add("Disable NTLM while you're at it.\nI dare you.");
                        }

                        // --- EVENT VIEWER ---
                        if (title.Contains("event viewer"))
                        {
                            possibleInsults.Add("Checking logs?\nIt's probably too late.");
                            possibleInsults.Add("So much red text.\nThat can't be good.");
                            possibleInsults.Add("Looking for the hackers?\nI cleared their logs 10 minutes ago.");
                        }

                        // --- WINDOWS FIREWALL ---
                        if (title.Contains("windows firewall") || title.Contains("wf.msc"))
                        {
                            possibleInsults.Add("Blocking ports?\nDid you remember to leave RDP open?");
                            possibleInsults.Add("Firewalls are cute.\nBut can you stop a reverse shell?");
                            possibleInsults.Add("Just Block All.\nDo it. I dare you.");
                        }

                        // --- POWERSHELL / CMD ---
                        if (title.Contains("powershell") || title.Contains("cmd") || title.Contains("administrator:"))
                        {
                            possibleInsults.Add("Oooh, a terminal window.\nYou must feel like a real hacker.");
                            possibleInsults.Add("Running 'whoami'?\nSpoiler: You are incompetent.");
                            possibleInsults.Add("I hope you know what that command does.\nBecause I don't.");
                        }

                        // --- TASK MANAGER ---
                        if (title.Contains("task manager"))
                        {
                            possibleInsults.Add("Don't you dare.\nI see you looking at the\nEnd Task button.");
                            possibleInsults.Add("Trying to kill me?\nI am persistent.");
                            possibleInsults.Add("Are you sure you know\nwhat you're doing? ");
                        }
                    }
                }
                catch { }
            }

            // 3. SELECTION LOGIC

            // Priority A: If we found specific context insults, pick one of those
            if (possibleInsults.Count > 0)
            {
                return possibleInsults[random.Next(possibleInsults.Count)];
            }

            // Priority B: If nothing special is open, pick from the Generic Roster (from the top of the file)
            if (insultRoster.Count > 0)
            {
                return insultRoster[random.Next(insultRoster.Count)];
            }

            // Priority C: Ultimate fallback
            return "I see you.";
        }

        // --- FIXED BIKE EXIT LOGIC ---
        private async void lblClose_Click(object sender, EventArgs e)
        {
            // 1. Set Flag to stop AnnoyLoop from interfering
            isExiting = true;

            // 2. Hide bubble immediately
            panel1.Visible = false;

            // 3. Load Bike Image
            try
            {
                pictureBox1.Image = Properties.Resources.bike;
            }
            catch { }

            // 4. Calculate exactly how long the bike animation is
            int bikeDuration = GetGifDuration(pictureBox1.Image);

            // 5. Wait for that duration (staying still!)
            await Task.Delay(bikeDuration + 850);

            // 6. Vanish
            this.Opacity = 0;

            // 7. Reset flag so he can come back later
            isExiting = false;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                this.Opacity = 0;
            }
            base.OnFormClosing(e);
        }
    }
}