using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab_7
{
    public interface IFormatStrategy
    {
        string Format(string message, DateTime timestamp);
    }

    public class TextFormatStrategy : IFormatStrategy
    {
        public string Format(string message, DateTime time)
            => $"[{time:HH:mm:ss}] {message}";
    }

    public class JsonFormatStrategy : IFormatStrategy
    {
        public string Format(string message, DateTime time)
            => $"{{\"time\":\"{time:O}\",\"msg\":\"{message}\"}}";
    }

    public class HtmlFormatStrategy : IFormatStrategy
    {
        public string Format(string message, DateTime time)
            => $"<p><b>{time}</b>: {message}</p>";
    }
}
