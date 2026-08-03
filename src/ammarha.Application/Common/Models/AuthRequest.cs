using System;
using System.Collections.Generic;
using System.Text;

namespace ammarha.Application.Common.Models
{
    public record AuthRequest
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }
}
