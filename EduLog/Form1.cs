using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace EduLog
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            RoundPanelCorners(panel1, 30);
            RoundPanelCorners(panelUsername, 20);
            RoundPanelCorners(panelPassword, 20);
            RoundButtonCorners(btnLogin, 20);

            lblUsernameTitle.Text = "Username / Email";
            lblUsernameTitle.ForeColor = Color.Gainsboro;
            lblUsernameTitle.AutoSize = true;

            txtUsername.Text = "";
            txtUsername.ForeColor = Color.White;

            cmbRole.SelectedIndex = 0;

            ApplyPerfectCenterLayout();
        }

        private void ApplyPerfectCenterLayout()
        {
            int marginLeft = 60;
            int panelWidth = 390;
            int panelHeight = 570;

            panel1.Width = panelWidth;
            panel1.Height = panelHeight;
            panel1.Left = marginLeft;

            // Center vertically with minimum margins on both top AND bottom
            int minMargin = 20;
            int availableHeight = this.ClientSize.Height;

            if (availableHeight >= panelHeight + (minMargin * 2))
            {
                // Enough space - center with equal margins
                panel1.Top = (availableHeight - panelHeight) / 2;
            }
            else
            {
                // Not enough space - maintain minimum margins
                panel1.Top = minMargin;

                // If panel would extend beyond bottom, adjust height to maintain bottom margin
                if (panel1.Top + panelHeight > availableHeight - minMargin)
                {
                    panel1.Height = availableHeight - (minMargin * 2);
                }
            }

            RoundPanelCorners(panel1, 30);

            // LOGIN label
            label1.Left = (panel1.Width - label1.Width) / 2;
            label1.Top = 52;

            // USERNAME panel/box
            panelUsername.Width = panel1.Width - 60;
            panelUsername.Left = (panel1.Width - panelUsername.Width) / 2;
            panelUsername.Top = label1.Bottom + 30;
            panelUsername.Height = 72;

            RoundPanelCorners(panelUsername, 20);

            // Align iconUser and txtUsername
            iconUser.Left = 7;
            iconUser.Top = 34;
            iconUser.Width = 24;
            iconUser.Height = 24;

            txtUsername.Left = 37;
            txtUsername.Top = 34;
            txtUsername.Width = panelUsername.Width - 54;
            txtUsername.Height = 24;

            lblUsernameTitle.Left = txtUsername.Left;
            lblUsernameTitle.Top = 13;

            // PASSWORD panel/box
            panelPassword.Width = panelUsername.Width;
            panelPassword.Left = panelUsername.Left;
            panelPassword.Top = panelUsername.Bottom + 24;
            panelPassword.Height = 72;

            RoundPanelCorners(panelPassword, 20);

            // Align iconpass and textPassword
            iconpass.Left = 7;
            iconpass.Top = 34;
            iconpass.Width = 24;
            iconpass.Height = 24;

            textPassword.Left = 37;
            textPassword.Top = 34;
            textPassword.Width = txtUsername.Width;
            textPassword.Height = 24;

            lblpass.Left = textPassword.Left;
            lblpass.Top = 13;

            // SELECT ROLE label/combobox
            lblRole.Left = panelPassword.Left + 6;
            lblRole.Top = panelPassword.Bottom + 28;

            cmbRole.Width = panelPassword.Width - 12;
            cmbRole.Left = panelPassword.Left + 6;
            cmbRole.Top = lblRole.Bottom + 12;
            cmbRole.Height = 40;
            cmbRole.DropDownStyle = ComboBoxStyle.DropDownList;

            // Reset ComboBox region to remove rounded corners
            cmbRole.Region = null;
            cmbRole.FlatStyle = FlatStyle.Standard;

            // LOGIN BUTTON - moved down more (increased from 40 to 50)
            btnLogin.Width = panelPassword.Width;
            btnLogin.Left = panelPassword.Left;
            btnLogin.Top = cmbRole.Bottom + 50; // Increased from 40 to 50
            btnLogin.Height = 48;
            btnLogin.BackColor = Color.Gold;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Font = new Font("Segoe UI", 12, FontStyle.Bold);

            // Apply rounded corners to button
            RoundButtonCorners(btnLogin, 20);

            // Ensure all controls fit within the panel when form is small
            if (panel1.Height < panelHeight)
            {
                ScaleControlsToFit();
            }

            Invalidate();
        }

        private void ScaleControlsToFit()
        {
            // Calculate scale factor based on available height
            float scaleFactor = (float)panel1.Height / 570f;

            // Apply scaling to main elements
            int baseTop = 52;
            label1.Top = (int)(baseTop * scaleFactor);

            panelUsername.Top = label1.Bottom + (int)(30 * scaleFactor);
            panelUsername.Height = (int)(72 * scaleFactor);

            panelPassword.Top = panelUsername.Bottom + (int)(24 * scaleFactor);
            panelPassword.Height = (int)(72 * scaleFactor);

            lblRole.Top = panelPassword.Bottom + (int)(28 * scaleFactor);
            cmbRole.Top = lblRole.Bottom + (int)(12 * scaleFactor);
            cmbRole.Height = (int)(40 * scaleFactor);
            btnLogin.Top = cmbRole.Bottom + (int)(50 * scaleFactor); // Increased spacing
            btnLogin.Height = (int)(48 * scaleFactor);

            // Re-apply rounded corners after scaling
            RoundButtonCorners(btnLogin, 20);

            // Scale font sizes if needed
            if (scaleFactor < 0.9f)
            {
                float newFontSize = 12f * scaleFactor;
                if (newFontSize < 8f) newFontSize = 8f;

                btnLogin.Font = new Font("Segoe UI", newFontSize, FontStyle.Bold);
                cmbRole.Font = new Font("Segoe UI", newFontSize);
            }
        }

        private void Form1_Resize(object sender, EventArgs e)
        {
            ApplyPerfectCenterLayout();
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            DrawPanelShadow(e, panel1);

            using (Pen borderPen = new Pen(Color.FromArgb(70, Color.White), 2))
            using (GraphicsPath path = RoundedRect(panel1.Bounds, 30))
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                e.Graphics.DrawPath(borderPen, path);
            }
        }

        private void RoundPanelCorners(Panel panel, int radius)
        {
            if (panel.Width == 0 || panel.Height == 0)
                return;
            panel.Region = new Region(RoundedRect(new Rectangle(0, 0, panel.Width, panel.Height), radius));
        }

        private void RoundButtonCorners(Button button, int radius)
        {
            if (button.Width == 0 || button.Height == 0)
                return;

            // Create rounded region for the button
            button.Region = new Region(RoundedRect(new Rectangle(0, 0, button.Width, button.Height), radius));

            // Ensure flat style for better appearance
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
        }

        private GraphicsPath RoundedRect(Rectangle bounds, int radius)
        {
            int dia = radius * 2;
            GraphicsPath path = new GraphicsPath();

            // Ensure radius doesn't exceed half the width or height
            if (radius > bounds.Width / 2) radius = bounds.Width / 2;
            if (radius > bounds.Height / 2) radius = bounds.Height / 2;

            dia = radius * 2;

            path.AddArc(bounds.Left, bounds.Top, dia, dia, 180, 90);
            path.AddArc(bounds.Right - dia, bounds.Top, dia, dia, 270, 90);
            path.AddArc(bounds.Right - dia, bounds.Bottom - dia, dia, dia, 0, 90);
            path.AddArc(bounds.Left, bounds.Bottom - dia, dia, dia, 90, 90);
            path.CloseFigure();
            return path;
        }

        private void DrawPanelShadow(PaintEventArgs e, Panel panel)
        {
            using (GraphicsPath shadowPath = new GraphicsPath())
            {
                int shadowSize = 15;
                Rectangle shadowRect = new Rectangle(panel.Left + shadowSize, panel.Top + shadowSize, panel.Width, panel.Height);
                shadowPath.AddRectangle(shadowRect);

                using (PathGradientBrush brush = new PathGradientBrush(shadowPath))
                {
                    brush.CenterColor = Color.FromArgb(50, 0, 0, 0);
                    brush.SurroundColors = new Color[] { Color.Transparent };
                    e.Graphics.FillPath(brush, shadowPath);
                }
            }
        }

        private void txtUsername_Enter(object sender, EventArgs e)
        {
            if (txtUsername.Text == "Username / Email")
            {
                txtUsername.Text = "";
                txtUsername.ForeColor = Color.White;
            }
        }

        private void txtUsername_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                txtUsername.Text = "";
                txtUsername.ForeColor = Color.Gainsboro;
            }
        }

        private void panelPassword_Paint(object sender, PaintEventArgs e) { }
        private void textPassword_TextChanged(object sender, EventArgs e) { }
        private void lblpass_Click(object sender, EventArgs e) { }
        private void iconpass_Click(object sender, EventArgs e) { }
    }
}