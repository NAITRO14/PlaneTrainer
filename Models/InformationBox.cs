using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlaneTrainer.Models
{
    internal class InformationBox : ModelBase
    {
        private string _sourceOfMessage;
        public string SourceOfMessage
        {
            get => _sourceOfMessage;
            set => SetProperty(ref _sourceOfMessage, value);
        }

        private string _message;
        public string Message
        {
            get => _message;
            set => SetProperty(ref _message, value);
        }
    }
}
