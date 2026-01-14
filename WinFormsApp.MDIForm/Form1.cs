using System;
using System.Linq;
using System.Windows.Forms;

namespace WinFormsApp.MDIForm
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            // Ensure this form is an MDI container
            this.IsMdiContainer = true;
        }

        // Helper: open one instance of a given child form type
        private void OpenChild<T>() where T : Form, new()
        {
            // Try to find an existing child of the requested type
            var existing = this.MdiChildren.OfType<T>().FirstOrDefault();
            if (existing != null)
            {
                existing.Activate();
                return;
            }

            // Create, parent and show a new instance
            var child = new T();
            child.MdiParent = this;
            child.Show();
        }

        private void menuA_Click(object sender, EventArgs e)
        {
            OpenChild<FormA>();
        }

        private void MenuB_Click(object sender, EventArgs e)
        {
            OpenChild<FormB>();
        }

        private void menuC_Click(object sender, EventArgs e)
        {
            OpenChild<FormC>();
        }

        private void mnuMax_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
        }

        private void mnuMinimize_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void mnuExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void mnuNormal_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Normal;
        }

        private void mnuCloseall_Click(object sender, EventArgs e)
        {

            foreach (var child in this.MdiChildren)
            {
                child.Close();
            }
        }

        private void mnuClose_Click(object sender, EventArgs e)
        {
            (this.ActiveMdiChild)?.Close();
        }

        private void mnunumlist_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.Cascade);
        }

        private void mnuhorizontal_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileHorizontal);
        }

        private void mnuvertical_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileVertical);
        }
    }
}
