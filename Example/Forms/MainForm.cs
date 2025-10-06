using Example.Pages;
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
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void exitbtn_Click(object sender, EventArgs e)
        {
            // Show confirmation dialog before exiting
            DialogResult result = MessageBox.Show(
                "Are you sure you want to exit?",
                "Exit Application",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void minbtn_Click(object sender, EventArgs e)
        {
            // Minimize the window to taskbar without confirmation
            this.WindowState = FormWindowState.Minimized;
        }

        private void dashbtn_Click(object sender, EventArgs e)
        {
            // Clear the panel first
            showpanel.Controls.Clear();

            // Create and configure the Dashboard control
            Dashboard dashboardControl = new Dashboard();
            dashboardControl.Dock = DockStyle.Fill;

            // Add the Dashboard to the panel and show it
            showpanel.Controls.Add(dashboardControl);
            dashboardControl.Show();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            // Load Dashboard as default page when form loads
            dashbtn_Click(null, null);

            // Optional: Highlight the dashboard button to show it's active
            //dashbtn.BackColor = Color.LightBlue;
        }

        private void logoutbtn_Click(object sender, EventArgs e)
        {
            // Show confirmation dialog before logging out
            DialogResult result = MessageBox.Show(
                "Are you sure you want to logout?",
                "Logout Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // Show the login form
                LoginForm loginForm = new LoginForm();
                loginForm.Show();

                // Close the current main form
                this.Close();
            }
        }
    }
}