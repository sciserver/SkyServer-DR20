using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace SkyserverCore.Models
{
    public class ContactModel
    {
        public bool isStudentProject { get; set; }
        public string username { get; set; }
        public string sciserveruser { get; set; }
        public string email { get; set; }
        public string url { get; set; }
        public string key { get; set; }
        public string copiedkey { get; set; }
        public string subject { get; set; }
        public string message { get; set; }
        public string confirmationText { get; set; }
        public bool wasEmailSent { get; set; }
    }
}




