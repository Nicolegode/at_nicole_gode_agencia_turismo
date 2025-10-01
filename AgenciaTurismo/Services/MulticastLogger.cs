using System.Text;

namespace AgenciaTurismo.Services
{
    public static class MulticastLogger
    {
        private static readonly object _lockFile = new();
        private static readonly object _lockMem = new();
        
        public static readonly List<string> Memory = new();
        
        public static readonly Action<string> LogAction;
        
        static MulticastLogger()
        {
            LogAction = LogToConsole;
            LogAction += LogToFile;
            LogAction += LogToMemory;
        }
        
        public static void Log(string message) => LogAction(message);

        private static void LogToConsole(string msg)
        {
            Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {msg}");
        }

        private static void LogToFile(string msg)
        {
            try
            {
                var root = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "files");
                Directory.CreateDirectory(root);
                var file = Path.Combine(root, "logs.txt");
                var line = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {msg}{Environment.NewLine}";

                lock (_lockFile)
                {
                    File.AppendAllText(file, line, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
                }
            }
            catch
            {
                // ignore
            }
        }

        private static void LogToMemory(string msg)
        {
            var line = $"[{DateTime.Now:HH:mm:ss}] {msg}";
            lock (_lockMem)
            {
                Memory.Add(line);
                if (Memory.Count > 500) Memory.RemoveRange(0, Memory.Count - 500);
            }
        }
    }
}
