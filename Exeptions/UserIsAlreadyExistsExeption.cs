using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlaneTrainer.Exeptions
{
    internal class UserIsAlreadyExistsExeption : Exception
    {
        public UserIsAlreadyExistsExeption() { }
        public UserIsAlreadyExistsExeption(string message) : base(message) { }
        public UserIsAlreadyExistsExeption(string message, Exception innerException) : base(message, innerException) { }
    }
}
