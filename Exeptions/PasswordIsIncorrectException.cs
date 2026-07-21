using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlaneTrainer.Exeptions
{
    internal class PasswordIsIncorrectException : Exception
    {
        public PasswordIsIncorrectException() { }
        public PasswordIsIncorrectException(string message) : base(message) { }
        public PasswordIsIncorrectException(string message, Exception innerException) : base(message, innerException) { }
    }
}
