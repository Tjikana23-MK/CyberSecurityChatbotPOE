namespace CyberSecurityChatbotPOE
{
    public class NLPService
    {
        public string GetResponse(string input)
        {
            input = input.ToLower();

            if (input.Contains("password"))
                return "Use strong passwords with numbers and symbols.";

            if (input.Contains("phishing"))
                return "Never click suspicious links.";

            if (input.Contains("privacy"))
                return "Always review privacy settings.";

            if (input.Contains("scam"))
                return "Scams try to trick you urgently.";

            return "Ask me about passwords, phishing, or privacy.";
        }

        public string DetectSentiment(string input)
        {
            input = input.ToLower();

            if (input.Contains("worried"))
                return "It's okay to feel worried.";

            if (input.Contains("frustrated"))
                return "I understand.";

            if (input.Contains("curious"))
                return "Great curiosity!";

            return null;
        }
    }
}