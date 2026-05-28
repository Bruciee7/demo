```csharp id = "y5qz8n"
using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;

namespace demo
{
    /// <summary>
    /// Handles username storage, validation,
    /// user memory, and chatbot message display.
    /// </summary>
    public class user_name
    {
        // File used to store usernames
        private readonly string fileName = "user_names.txt";


        /// <summary>
        /// Submits and validates a username.
        /// Stores new usernames and welcomes returning users.
        /// </summary>
        public string submit_name(TextBox usernameInput, ListView chats)
        {
            try
            {
                // Automatically create file if it does not exist
                if (!File.Exists(fileName))
                {
                    File.WriteAllText(fileName, "");
                }

                // Clean username input
                string username = usernameInput.Text.Trim();

                // Validation check
                if (string.IsNullOrWhiteSpace(username))
                {
                    DisplayMessage(
                        "ChatBot",
                        "Please enter a valid username before continuing.",
                        chats
                    );

                    return string.Empty;
                }

                // Check if user already exists
                bool userExists = CheckUsername(username);

                if (!userExists)
                {
                    // Save new username
                    File.AppendAllText(fileName, username + Environment.NewLine);

                    DisplayMessage(
                        "ChatBot",
                        $"Hello {username}, welcome to the AI Cybersecurity Assistant!",
                        chats
                    );
                }
                else
                {
                    // Welcome returning user
                    DisplayMessage(
                        "ChatBot",
                        $"Welcome back {username}! How can I assist you today?",
                        chats
                    );
                }

                return username;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "An error occurred while processing the username.\n\n" + ex.Message,
                    "System Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error
                );

                return string.Empty;
            }
        }


        /// <summary>
        /// Checks if a username already exists in the file.
        /// </summary>
        private bool CheckUsername(string username)
        {
            try
            {
                string[] savedNames = File.ReadAllLines(fileName);

                foreach (string existingName in savedNames)
                {
                    if (existingName.Equals(username,
                        StringComparison.OrdinalIgnoreCase))
                    {
                        return true;
                    }
                }

                return false;
            }
            catch
            {
                return false;
            }
        }


        /// <summary>
        /// Displays formatted chatbot or user messages
        /// inside the chat window.
        /// </summary>
        public void DisplayMessage(string sender,
                                   string message,
                                   ListView chats)
        {
            // Chat message container
            Border messageBorder = new Border
            {
                Margin = new Thickness(5),
                Padding = new Thickness(10),
                CornerRadius = new CornerRadius(8),
                BorderThickness = new Thickness(1)
            };

            // Different styles for chatbot and user
            bool isBot = sender.ToLower().Contains("chatbot");

            if (isBot)
            {
                // Cybersecurity bot style
                messageBorder.Background =
                    new SolidColorBrush(Color.FromRgb(30, 41, 59));

                messageBorder.BorderBrush =
                    new SolidColorBrush(Color.FromRgb(56, 189, 248));
            }
            else
            {
                // User style
                messageBorder.Background =
                    new SolidColorBrush(Color.FromRgb(34, 197, 94));

                messageBorder.BorderBrush =
                    new SolidColorBrush(Color.FromRgb(22, 163, 74));
            }

            // Message text block
            TextBlock messageText = new TextBlock
            {
                TextWrapping = TextWrapping.Wrap,
                FontSize = 14,
                Foreground = Brushes.White
            };

            // Sender name formatting
            messageText.Inlines.Add(new Run
            {
                Text = sender + ": ",
                FontWeight = FontWeights.Bold,
                Foreground = Brushes.LightBlue
            });

            // Actual message
            messageText.Inlines.Add(new Run
            {
                Text = message,
                Foreground = Brushes.White
            });

            // Add text inside border
            messageBorder.Child = messageText;

            // Add message to chat display
            chats.Items.Add(messageBorder);

            // Auto-scroll to newest message
            chats.ScrollIntoView(chats.Items[chats.Items.Count - 1]);
        }
    }
}
```
