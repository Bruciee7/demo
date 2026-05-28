```csharp id = "tsu2e8"
using System;
using System.IO;
using System.Media;
using System.Windows;

namespace demo
{
    /// <summary>
    /// Handles the chatbot voice greeting functionality.
    /// Plays a welcome audio message when the application starts.
    /// </summary>
    public class voice_greeting
    {
        /// <summary>
        /// Plays the greeting sound for the chatbot.
        /// </summary>
        public void greet()
        {
            try
            {
                // Automatically locate the greeting audio file
                string audioPath = Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    "greet.wav"
                );

                // Check if the audio file exists
                if (File.Exists(audioPath))
                {
                    // Create sound player object
                    SoundPlayer greetingPlayer =
                        new SoundPlayer(audioPath);

                    // Play greeting audio
                    greetingPlayer.Play();
                }
                else
                {
                    MessageBox.Show(
                        "Greeting audio file could not be found.",
                        "Audio Error",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "An error occurred while playing the greeting sound.\n\n"
                    + ex.Message,
                    "System Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error
                );
            }
        }
    }
}
```
