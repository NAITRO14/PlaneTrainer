using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace PlaneTrainer.Exeptions
{
    internal class IncorrectDataException : Exception
    {
        public IncorrectDataException() { }
        public IncorrectDataException(string message) : base(message) { }
        public IncorrectDataException(string message, Exception innerException) : base(message, innerException) { }
    }
}
