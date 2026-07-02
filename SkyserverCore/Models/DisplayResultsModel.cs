using System.Collections.Generic;

namespace SkyserverCore.Models
{
    public class DisplayResultsModel
    {
        public string name { get; set; }
        public string logoHref { get; set; }
        public Dictionary<string, string> Table { get; set; }
        public string max_width { get; set; } = "auto";
    }
}