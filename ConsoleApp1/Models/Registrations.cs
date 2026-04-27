using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1.Models
{
   public class Registrations
    {
        public int RegistrationsId { get; set; }

        public int EventId { get; set; }
        public int AttendeeId { get; set; }
        public DateTime RegistrationDate { get; set; }
        public string Note { get; set; }
    }
}