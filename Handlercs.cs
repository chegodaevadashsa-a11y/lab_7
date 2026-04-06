using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab_7
{
    public class ConsoleHandler : EventHandlerBase
    {
        public ConsoleHandler(IFormatStrategy strategy) : base(strategy) { }

        protected override void SendMessage(string message)
        {
            Console.WriteLine("[Console] " + message);
        }
    }

    public class FileHandler : EventHandlerBase
    {
        private string _path = "log.txt";

        public FileHandler(IFormatStrategy strategy) : base(strategy) { }

        protected override void SendMessage(string message)
        {
            File.AppendAllText(_path, message + Environment.NewLine);
        }

        protected override void LogResult()
        {
            Console.WriteLine("[File] Written to file");
        }
    }
}
