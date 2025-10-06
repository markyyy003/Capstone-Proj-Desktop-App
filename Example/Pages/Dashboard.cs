using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Example.Pages
{
    public partial class Dashboard : UserControl
    {
        public Dashboard()
        {
            InitializeComponent();
        }

        private void notifbtn_Click(object sender, EventArgs e)
        {
            // Show the notification panel
            panelNotif.Visible = !panelNotif.Visible;

            // Clear previous notifications (optional)
            notif.Items.Clear();

            // Add notifications
            notif.Items.Add("✅ New user registered: Juan Dela Cruz");
            notif.Items.Add("📦 Order #1234 has been shipped");
            notif.Items.Add("⚠️ Low stock alert: Product #45");
            notif.Items.Add("💳 Payment received from Maria Santos");
            notif.Items.Add("🛠️ System maintenance scheduled at 10PM");

            // Update the notification counter
            notifcounter.Text = notif.Items.Count.ToString();
        }

    }
}
