namespace Testing
{
    internal class UIManagement
    {
        private static Control s_base;
        internal static BaseWindow window;

        /// <summary>
		/// Transitions from one screen to another.
		/// </summary>
		/// <param name="oldScreen">The screen being tranisitioned from.</param>
        /// <param name="newScreen">The screen being transitioned to.</param>
        internal static void Transition(Form oldScreen, Form newScreen)
        {
            s_base.Controls.Remove(oldScreen);
            ShowFormInContainerControl(newScreen);
        }

        /// <summary>
		/// Fixes a back button for a screen by adding a correctly sized arrow.
		/// </summary>
		/// <param name=backButton">The button being fixed.</param>
        internal static void BackButtonSetup(Button backButton)
        {
            string path = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory,
            "Images",
            "BackArrow.jpg");
            int square = backButton.Height - 4;
            Image resizedImage =
                new Bitmap(
                    Bitmap.FromFile(path),
                    new Size(square, square));

            backButton.Image = resizedImage;
            backButton.ImageAlign = ContentAlignment.MiddleLeft;
            backButton.TextAlign = ContentAlignment.MiddleRight;
        }

        /// <summary>
		/// Shows the new screen in the container.
		/// </summary>
		/// <param name="frm">The new screen.</param>
        public static void ShowFormInContainerControl(Form frm)
        {
            frm.TopLevel = false;
            frm.FormBorderStyle = FormBorderStyle.None;
            frm.Dock = DockStyle.Fill;
            frm.Visible = true;
            s_base.Controls.Add(frm);
        }

        /// <summary>
		/// Shows the new screen as a popup over the existing screen.
		/// </summary>
		/// <param name="frm">The popup screen.</param>
        public static void PopUp(Form frm)
        {
            frm.Show();
        }

        /// <summary>
		/// Sets the control in the base form.
		/// </summary>
		/// <param name="baseWindow">The control.</param>
        public static void SetBase(BaseWindow baseWindow)
        {
            window = baseWindow;
            s_base = baseWindow;
        }
    }
}
