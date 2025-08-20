using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Depedency_Injection_Assignments
{
    public interface ILogger
    {
        void Log(string? message);
    }

    public class ConsoleLogger : ILogger
    {
        public void Log(string? message)
        {
            Console.WriteLine(message);
        }
    }

    public class FileLogger : ILogger
    {
        private readonly string _filePath;
        public FileLogger(string filePath)
        {
            _filePath = filePath;
        }
        public void Log(string? message)
        {
            if (message != null)
            {
                System.IO.File.AppendAllText(_filePath, message + Environment.NewLine);
            }
        }
    }

    public class UserService : ILogger
    {
        private readonly ILogger _logger;

        public UserService(ILogger logger)
        {
            _logger = logger;
        }

        public void Log(string? message)
        {
            _logger.Log(message);
        }
    }
}
