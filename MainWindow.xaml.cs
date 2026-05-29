using System;
using System.Media;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace Prog_6221_part_2_poe
{
    public partial class MainWindow : Window
    {
        private string userName = "";
        private string currentTopic = "";
        private bool waitingForName = true;

        public MainWindow()
        {
            InitializeComponent();

            try
            {
                SoundPlayer sound = new SoundPlayer("Greeting.wav");
                sound.PlaySync();
            }
            catch
            {
                MessageBox.Show("Greeting.wav could not be found. Make sure it is added to the project.");
            }

            AddBotMessage("Hello! I am your Cybersecurity Awareness Bot.");
            AddBotMessage("Please enter your name before we continue.");
        }

        private void SendButton_Click(object sender, RoutedEventArgs e)
        {
            SendMessage();
        }

        private void UserInputTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                SendMessage();
            }
        }

        private void SendMessage()
        {
            string userInput = UserInputTextBox.Text.Trim();

            if (userInput == "")
            {
                return;
            }

            AddUserMessage(userInput);
            UserInputTextBox.Clear();

            if (waitingForName)
            {
                userName = userInput;
                waitingForName = false;

                AddBotMessage("Nice to meet you, " + userName + ". You can ask me about passwords, phishing, malware, scams, privacy, two-factor authentication, and safe browsing.");
                return;
            }

            string response = GetBotResponse(userInput.ToLower());
            AddBotMessage(response);
        }

        private string GetBotResponse(string input)
        {
            if (input.Contains("password"))
            {
                currentTopic = "password";
                return "A strong password should be long, unique, and difficult to guess. Use uppercase letters, lowercase letters, numbers, and symbols. Avoid using your name, birthday, or simple words.";
            }

            if (input.Contains("phishing"))
            {
                currentTopic = "phishing";
                return "Phishing is when criminals trick you into giving away personal information. They often use fake emails, SMS messages, links, or websites that look real.";
            }

            if (input.Contains("malware") || input.Contains("virus"))
            {
                currentTopic = "malware";
                return "Malware is harmful software that can damage your device, steal your data, or spy on your activity. Examples include viruses, spyware, ransomware, and trojans.";
            }

            if (input.Contains("privacy"))
            {
                currentTopic = "privacy";
                return "Online privacy means protecting your personal information. Avoid sharing your location, ID number, banking details, passwords, and private photos online.";
            }

            if (input.Contains("scam"))
            {
                currentTopic = "scam";
                return "A scam is a dishonest trick used to steal money or personal information. Be careful of fake prizes, fake jobs, fake investments, and urgent payment requests.";
            }

            if (input.Contains("safe browsing") || input.Contains("browser") || input.Contains("website"))
            {
                currentTopic = "safe browsing";
                return "Safe browsing means using the internet carefully. Check website links, avoid suspicious downloads, use secure HTTPS websites, and do not click unknown pop-ups.";
            }

            if (input.Contains("two-factor") || input.Contains("2fa") || input.Contains("mfa"))
            {
                currentTopic = "two-factor authentication";
                return "Two-factor authentication adds an extra security step after your password. For example, you may need a code from your phone before logging in.";
            }

            if (input.Contains("social engineering"))
            {
                currentTopic = "social engineering";
                return "Social engineering is when attackers manipulate people into giving away information or doing something unsafe. They may pretend to be a bank, school, company, or trusted person.";
            }

            if (input.Contains("why") || input.Contains("explain") || input.Contains("more") || input.Contains("how"))
            {
                return GetFollowUpResponse();
            }

            if (input.Contains("hello") || input.Contains("hi") || input.Contains("hey"))
            {
                return "Hello " + userName + ". Ask me anything about cybersecurity awareness.";
            }

            if (input.Contains("bye") || input.Contains("exit"))
            {
                return "Goodbye " + userName + ". Stay safe online.";
            }

            return "I am not sure about that yet, " + userName + ". Try asking about passwords, phishing, malware, scams, privacy, social engineering, two-factor authentication, or safe browsing.";
        }

        private string GetFollowUpResponse()
        {
            if (currentTopic == "password")
            {
                return "Passwords matter because they protect your personal accounts. If someone guesses your password, they may access your email, social media, school accounts, or banking apps.";
            }

            if (currentTopic == "phishing")
            {
                return "Phishing is dangerous because fake messages can look real. Always check the sender, spelling, links, and avoid entering personal details through suspicious links.";
            }

            if (currentTopic == "malware")
            {
                return "Malware can delete files, slow down your device, steal passwords, or lock your data until you pay money. This is why antivirus software and safe downloading are important.";
            }

            if (currentTopic == "privacy")
            {
                return "Privacy matters because criminals can use your personal information for identity theft, scams, fake accounts, or account recovery attacks.";
            }

            if (currentTopic == "scam")
            {
                return "Scams usually create pressure, fear, or excitement. The aim is to make you act quickly before you think carefully.";
            }

            if (currentTopic == "safe browsing")
            {
                return "Safe browsing protects you from fake websites, harmful downloads, and online tracking. Always check links before clicking.";
            }

            if (currentTopic == "two-factor authentication")
            {
                return "Two-factor authentication is useful because even if someone gets your password, they still need the second verification step to access your account.";
            }

            if (currentTopic == "social engineering")
            {
                return "Social engineering works because attackers target human trust instead of only attacking technology. Always verify requests before sharing information or clicking links.";
            }

            return "Please ask me about a cybersecurity topic first, then I can explain it further.";
        }

        private void AddUserMessage(string message)
        {
            string avatar = userName == "" ? "U" : userName.Substring(0, 1).ToUpper();
            AddMessage(avatar, message, true);
        }

        private void AddBotMessage(string message)
        {
            AddMessage("B", message, false);
        }

        private void AddMessage(string avatarText, string message, bool isUser)
        {
            StackPanel messageRow = new StackPanel();
            messageRow.Orientation = Orientation.Horizontal;
            messageRow.Margin = isUser ? new Thickness(60, 10, 0, 5) : new Thickness(0, 10, 60, 5);
            messageRow.HorizontalAlignment = isUser ? HorizontalAlignment.Right : HorizontalAlignment.Left;

            Border avatar = new Border();
            avatar.Width = 36;
            avatar.Height = 36;
            avatar.CornerRadius = new CornerRadius(18);
            avatar.Background = isUser ? new SolidColorBrush(Color.FromRgb(244, 197, 66)) : new SolidColorBrush(Color.FromRgb(0, 194, 255));
            avatar.Margin = isUser ? new Thickness(8, 0, 0, 0) : new Thickness(0, 0, 8, 0);

            TextBlock avatarTextBlock = new TextBlock();
            avatarTextBlock.Text = avatarText;
            avatarTextBlock.Foreground = Brushes.Black;
            avatarTextBlock.FontWeight = FontWeights.Bold;
            avatarTextBlock.FontSize = 16;
            avatarTextBlock.HorizontalAlignment = HorizontalAlignment.Center;
            avatarTextBlock.VerticalAlignment = VerticalAlignment.Center;

            avatar.Child = avatarTextBlock;

            Border bubble = new Border();
            bubble.Background = isUser ? new SolidColorBrush(Color.FromRgb(0, 194, 255)) : new SolidColorBrush(Color.FromRgb(42, 47, 53));
            bubble.CornerRadius = isUser ? new CornerRadius(18, 18, 4, 18) : new CornerRadius(18, 18, 18, 4);
            bubble.Padding = new Thickness(12, 8, 12, 8);
            bubble.MaxWidth = 260;

            TextBlock messageText = new TextBlock();
            messageText.Text = message;
            messageText.Foreground = isUser ? Brushes.Black : Brushes.White;
            messageText.FontSize = 14;
            messageText.TextWrapping = TextWrapping.Wrap;

            bubble.Child = messageText;

            if (isUser)
            {
                messageRow.Children.Add(bubble);
                messageRow.Children.Add(avatar);
            }
            else
            {
                messageRow.Children.Add(avatar);
                messageRow.Children.Add(bubble);
            }

            ChatPanel.Children.Add(messageRow);
            ChatScrollViewer.ScrollToEnd();
        }
    }
}