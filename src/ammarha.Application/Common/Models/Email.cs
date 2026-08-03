using System;
using System.Collections.Generic;
using System.Text;

namespace ammarha.Application.Common.Models
{
    public class Email
    {
        public string To { get; set; }
        public string Subject { get; set; }
        public string Body { get; set; }
        public string HtmlBody { get; set; }
    }
}
