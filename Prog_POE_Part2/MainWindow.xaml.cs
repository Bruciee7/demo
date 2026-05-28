```csharp
using System;
using System.Collections;
using System.Windows;

namespace demo
{
    /// <summary>
    /// Main interaction window for the Cybersecurity Awareness Chatbot.
    /// Handles chatbot setup, voice greeting, and user interaction logic.
    /// </summary>
    public partial class MainWindow : Window
    {
        // Stores chatbot replies and ignored words
        private ArrayList chatbotReplies = new ArrayList();
        private ArrayList ignoredWords = new ArrayList();

        // Object used to manage username functionality
        private user_name userManager = new user_name();

        // Variables used throughout the chatbot
        private string currentUsername = string.Empty;
        private string previousQuestion = string.Empty;

        // Tracks conversation flow or response count
        private int responseCounter = 0;

        /// <summary>
        /// Constructor for MainWindow
        /// Initializes components and chatbot features.
        /// </summary>
        public MainWindow()
        {
            InitializeComponent();

            // Load chatbot responses and ignored keywords
            respond chatbotSetup = new respond(chatbotReplies, ignoredWords);

            // Create and play the voice greeting
            voice_greeting greeting = new voice_greeting();
            greeting.greet();

            // Optional welcome message for GUI
            MessageBox.Show(
                "Welcome to the Cybersecurity Awareness Assistant!",
                "Cybersecurity Bot",
                MessageBoxButton.OK,
                MessageBoxImage.Information
            );
        }
    }
}
```
