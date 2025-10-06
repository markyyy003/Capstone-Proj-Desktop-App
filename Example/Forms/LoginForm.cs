using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Example.Forms
{
    public partial class LoginForm : Form
    {
        private AppConfig config;

        public LoginForm()
        {
            InitializeComponent();
            SetupForm();
            LoadConfig();
        }

        private void SetupForm()
        {
            // Set form properties
            this.Text = "Enter PIN";
            this.StartPosition = FormStartPosition.CenterScreen;

            // Make sure the form is loaded before positioning
            this.Load += LoginForm_Load;

            // Configure status label for centered text
            statuslbl.AutoSize = false;
            statuslbl.TextAlign = ContentAlignment.MiddleCenter;
            statuslbl.Height = 40;
            statuslbl.Width = 200; // Even wider to ensure visibility
            statuslbl.BackColor = Color.LightYellow; // Make it more visible for testing
            statuslbl.Visible = false;
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            // Position the status label after the form is fully loaded
            CenterStatusLabel();
        }

        private void CenterStatusLabel()
        {
            // Position status label above the login button, centered horizontally
            int x = (this.ClientSize.Width - statuslbl.Width) / 2;
            int y = loginbtn.Bottom - 85; // 50 pixels above the login button

            statuslbl.Location = new Point(x, y);

            // Debug: Check if positioning is working
            Console.WriteLine($"Status Label Position: X={x}, Y={y}");
            Console.WriteLine($"Login Button Position: Top={loginbtn.Top}");
            Console.WriteLine($"Client Size: Width={this.ClientSize.Width}");
        }

        private void LoadConfig()
        {
            config = AppConfig.LoadConfig();
            // Debug: Check if config is loaded
            Console.WriteLine($"Config loaded. Password: {config.Password}");
        }

        private void loginbtn_Click(object sender, EventArgs e)
        {
            string enteredPin = passtb.Text.Trim();

            // Debug: Show what PIN was entered
            Console.WriteLine($"Entered PIN: '{enteredPin}'");
            Console.WriteLine($"Expected PIN: '{config.Password}'");

            if (string.IsNullOrEmpty(enteredPin))
            {
                ShowStatus("Please enter PIN", Color.Red);
                return;
            }

            // Simple PIN comparison
            if (enteredPin == config.Password)
            {
                ShowStatus("Login successful!", Color.Green);

                MessageBox.Show("Access granted!", "Success",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Open the main application form
                MainForm mainForm = new MainForm();

                // Subscribe to the FormClosed event BEFORE showing the main form
                //mainForm.FormClosed += MainForm_FormClosed;

                mainForm.Show();
                this.Hide(); // Hide the login form

                passtb.Text = "";
                statuslbl.Visible = false;
            }
            else
            {
                ShowStatus("Invalid PIN! Please try again.", Color.Red);
                Console.WriteLine("Invalid PIN entered - showing error message");
                passtb.Text = "";
                passtb.Focus();
            }
        }

        private void ShowStatus(string message, Color color)
        {
            statuslbl.Text = message;
            statuslbl.ForeColor = color;
            statuslbl.Visible = true;

            // Force the label to refresh
            statuslbl.Refresh();

            // Debug
            Console.WriteLine($"Showing status: {message}");
            Console.WriteLine($"Status label visible: {statuslbl.Visible}");
            Console.WriteLine($"Status label location: {statuslbl.Location}");
        }

        // Handle Enter key press in password textbox
        private void passtb_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                e.Handled = true;
                loginbtn_Click(sender, e);
            }
        }

        // Clear status label when user starts typing
        private void passtb_TextChanged(object sender, EventArgs e)
        {
            if (statuslbl.Visible)
            {
                statuslbl.Visible = false;
                Console.WriteLine("Hiding status label - user started typing");
            }
        }

        // Center the status label when form resizes
        private void LoginForm_Resize(object sender, EventArgs e)
        {
            CenterStatusLabel();
        }

        // Handle when the MainForm is closed - show login form again
        private void MainForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            this.Show(); // Show the login form again when MainForm is closed
            passtb.Focus(); // Focus on password field for convenience
        }
    }
}