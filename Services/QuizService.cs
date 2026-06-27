using System.Collections.Generic;

namespace CyberSecurityChatbotPOE
{
    public class QuizService
    {
        public int Score = 0;

        public List<QuizQuestion> Questions = new List<QuizQuestion>()
        {
            new QuizQuestion
            {
                Question = "What is phishing?",
                OptionA = "A scam email attack",
                OptionB = "A firewall tool",
                OptionC = "A password manager",
                OptionD = "A browser",
                Correct = "A"
            },

            new QuizQuestion
            {
                Question = "Strong passwords include?",
                OptionA = "Your name",
                OptionB = "Numbers & symbols",
                OptionC = "Birth date",
                OptionD = "Simple words",
                Correct = "B"
            },

            new QuizQuestion
            {
                Question = "What should you do with suspicious emails?",
                OptionA = "Click links",
                OptionB = "Ignore/report them",
                OptionC = "Reply",
                OptionD = "Share",
                Correct = "B"
            },

            new QuizQuestion
            {
                Question = "What is two-factor authentication?",
                OptionA = "One password only",
                OptionB = "Extra security step",
                OptionC = "A virus",
                OptionD = "A hacker tool",
                Correct = "B"
            }
        };
    }
}