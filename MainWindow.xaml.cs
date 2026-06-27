using System;
using System.Collections.Generic;
using System.Media;
using System.Windows;

namespace CyberSecurityChatbotPOE
{
    public partial class MainWindow : Window
    {
        // SERVICES
        NLPService nlp = new NLPService();
        QuizService quiz = new QuizService();
        ActivityLogService log = new ActivityLogService();
        MemoryService memory = new MemoryService();

        // SYSTEM STATE
        bool quizMode = false;
        int currentQuestion = 0;

        List<string> tasks = new List<string>();

        public MainWindow()
        {
            InitializeComponent();

            PlayVoiceGreeting();

            ChatBox.Items.Add("Bot: Welcome to Cybersecurity Awareness Bot!");
            ChatBox.Items.Add("Bot: Ask me anything about online safety.");
        }

        //  VOICE
        private void PlayVoiceGreeting()
        {
            try
            {
                SoundPlayer player = new SoundPlayer("C:\\Users\\Student\\OneDrive - ADvTECH Ltd\\Desktop\\Poe Prog Part 3\\CyberSecurityChatbotPOE\\assets\\greeting.wav");
                player.Play();
            }
            catch
            {
                ChatBox.Items.Add("Bot: (Voice unavailable)");
            }
        }

        //  CHAT MODE
        private void Send_Click(object sender, RoutedEventArgs e)
        {
            if (quizMode)
            {
                ChatBox.Items.Add("Bot: Please exit quiz mode first.");
                return;
            }

            string input = UserInput.Text;

            if (string.IsNullOrWhiteSpace(input))
            {
                ChatBox.Items.Add("Bot: Please enter a message.");
                return;
            }

            ChatBox.Items.Add("You: " + input);

            // MEMORY
            if (input.ToLower().Contains("my name is"))
            {
                memory.Name = input.Replace("my name is", "").Trim();
                ChatBox.Items.Add("Bot: Nice to meet you " + memory.Name);
                log.Add("Name set: " + memory.Name);
                UserInput.Clear();
                return;
            }

            // NLP RESPONSE
            string response = nlp.GetResponse(input);
            string sentiment = nlp.DetectSentiment(input);

            if (sentiment != null)
                response = sentiment + " " + response;

            ChatBox.Items.Add("Bot: " + response);

            log.Add("Chat: " + input);

            UserInput.Clear();
        }

        //  ENTER QUIZ MODE
        private void Quiz_Click(object sender, RoutedEventArgs e)
        {
            quizMode = true;

            ChatBox.Visibility = Visibility.Collapsed;
            QuizPanel.Visibility = Visibility.Visible;

            currentQuestion = 0;
            quiz.Score = 0;

            LoadQuestion();
        }

        //  LOAD QUIZ QUESTION
        private void LoadQuestion()
        {
            if (currentQuestion < quiz.Questions.Count)
            {
                var q = quiz.Questions[currentQuestion];

                QuizQuestionText.Text = q.Question;

                OptionA.Content = "A) " + q.OptionA;
                OptionB.Content = "B) " + q.OptionB;
                OptionC.Content = "C) " + q.OptionC;
                OptionD.Content = "D) " + q.OptionD;

                QuizResult.Text = "";
            }
            else
            {
                QuizQuestionText.Text = "Quiz Completed!";
                QuizResult.Text = "Final Score: " + quiz.Score;

                log.Add("Quiz completed with score: " + quiz.Score);

                ReturnToChat();
            }
        }

        //  SUBMIT ANSWER
        private void SubmitAnswer_Click(object sender, RoutedEventArgs e)
        {
            var q = quiz.Questions[currentQuestion];

            string selected = "";

            if (OptionA.IsChecked == true) selected = "A";
            else if (OptionB.IsChecked == true) selected = "B";
            else if (OptionC.IsChecked == true) selected = "C";
            else if (OptionD.IsChecked == true) selected = "D";

            if (selected == "")
            {
                QuizResult.Text = "Please select an answer!";
                return;
            }

            if (selected == q.Correct)
            {
                quiz.Score++;
                QuizResult.Text = "✅ Correct!";
            }
            else
            {
                QuizResult.Text = "❌ Wrong! Correct answer: " + q.Correct;
            }

            log.Add($"Quiz Q{currentQuestion + 1}: {selected}");

            currentQuestion++;
            LoadQuestion();
        }

        // 🔙 RETURN TO CHAT MODE
        private void ReturnToChat()
        {
            quizMode = false;

            ChatBox.Visibility = Visibility.Visible;
            QuizPanel.Visibility = Visibility.Collapsed;
        }

        //  TASKS
        private void Task_Click(object sender, RoutedEventArgs e)
        {
            if (quizMode)
                return;

            string task = UserInput.Text;

            if (string.IsNullOrWhiteSpace(task))
            {
                ChatBox.Items.Add("Bot: Please enter a task.");
                return;
            }

            tasks.Add(task);
            ChatBox.Items.Add("Task added: " + task);

            log.Add("Task: " + task);

            UserInput.Clear();
        }

        //  LOG DISPLAY
        private void Log_Click(object sender, RoutedEventArgs e)
        {
            ChatBox.Items.Add("=== ACTIVITY LOG ===");

            foreach (var item in log.GetLastLogs())
            {
                ChatBox.Items.Add(item);
            }
        }
    }
}