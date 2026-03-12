using System;
using System.Collections.Generic;
using System.Text;

namespace mainapplication
{
    internal class Userdefinedexception :Exception
    {
        public string Message { get; set; }
        public Userdefinedexception(String Message) {
            Message = Message;
        }
    }
}
