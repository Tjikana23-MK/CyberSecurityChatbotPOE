using System;
using System.Collections.Generic;
using System.Linq;

namespace CyberSecurityChatbotPOE
{
    public class ActivityLogService
    {
        private List<string> logs = new List<string>();

        public void Add(string action)
        {
            logs.Add($"{DateTime.Now}: {action}");
        }

        public List<string> GetLastLogs()
        {
            return logs.TakeLast(10).ToList();
        }
    }
}