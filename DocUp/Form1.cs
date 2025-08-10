using SFML.Graphics;

namespace DocUp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var window = new SimpleWindow();
            window.Run();

            int i;
            i = 0;
            i = 1;
        }

        internal class SimpleWindow
        {
            public void Run()
            {
                var mode = new SFML.Window.VideoMode(800, 600);
                var window = new SFML.Graphics.RenderWindow(mode, "SFML works!");
                window.SetFramerateLimit(60);
                window.Closed += OnClosed;
                window.KeyPressed += Window_KeyPressed;

                var circle = new SFML.Graphics.CircleShape(100f)
                {
                    FillColor = SFML.Graphics.Color.Blue
                };

                // Start the game loop
                while (window.IsOpen)
                {
                    // Process events
                    window.DispatchEvents();
                    window.Draw(circle);

                    // Finally, display the rendered frame on screen
                    window.Display();
                }
            }


            /// <summary>
            /// Function called when the window is closed
            /// </summary>
            private static void OnClosed(object? sender, EventArgs e)
            {
                if (sender == null) return;

                var window = (RenderWindow)sender;
                window.Close();
            }

            /// <summary>
            /// Function called when a key is pressed
            /// </summary>
            private void Window_KeyPressed(object? sender, SFML.Window.KeyEventArgs e)
            {
                if (sender == null) return;

                var window = (SFML.Window.Window)sender;
                if (e.Code == SFML.Window.Keyboard.Key.Escape)
                {
                    window.Close();
                }
            }
        }
    }
}
