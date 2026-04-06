using lab_7;


var monitor = new EventMonitor();

// Создаём обработчики
var consoleHandler = new ConsoleHandler(new TextFormatStrategy());
var fileHandler = new FileHandler(new JsonFormatStrategy());

// Подписка (Observer)
monitor.OnMetricExceeded += consoleHandler.ProcessEvent;
monitor.OnMetricExceeded += fileHandler.ProcessEvent;

// Проверка метрик
monitor.CheckMetric("CPU", 85, 70);
monitor.CheckMetric("RAM", 60, 80);
monitor.CheckMetric("Network", 120, 100);

Console.WriteLine("\n--- Смена стратегии ---\n");

// Меняем стратегию во время выполнения (Strategy)
consoleHandler.SetStrategy(new HtmlFormatStrategy());

monitor.CheckMetric("CPU", 95, 70);

