namespace Game.Logging
{

    public class Logger
    {
        private static readonly Logger _instance = new Logger();
        public static Logger Instance => _instance;

        private Logger() { }

        public void Log(string message, LogLevel level = LogLevel.Info)
        {
            var logEntry = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [{level}] {message}";
            // Hier kann das Logging erweitert werden (z.B. in Datei schreiben)
            Console.WriteLine(logEntry);
        }

        public void LogError(string message) => Log(message, LogLevel.Error);
        public void LogWarning(string message) => Log(message, LogLevel.Warning);
        public void LogInfo(string message) => Log(message, LogLevel.Info);
    }
}
