using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab_7
{
    public abstract class EventHandlerBase
    {
        protected IFormatStrategy _strategy;

        protected EventHandlerBase(IFormatStrategy strategy)
        {
            _strategy = strategy;
        }

        public void SetStrategy(IFormatStrategy strategy)
        {
            _strategy = strategy;
        }

        // Шаблонный метод
        public void ProcessEvent(MetricEventArgs e)
        {
            string message = FormatMessage(e.EventType, e.Data);
            SendMessage(message);
            LogResult();
        }

        protected virtual string FormatMessage(string type, object data)
        {
            return _strategy.Format($"{type}: {data}", DateTime.Now);
        }

        protected abstract void SendMessage(string message);

        protected virtual void LogResult()
        {
            Console.WriteLine("[LOG] Event processed");
        }
    }
}
