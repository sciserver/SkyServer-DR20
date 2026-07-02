using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SkyserverCore.Models
{
    public class Book
    {
        public ObjectTable ObjectTable { get; set; }
    }

    public class ObjectTable
    {
        public string TableName { get; set; }
        public ObjectTableRow[] Rows { get; set; }
        public String clearLink { get; set; }
        public String imgListLink { get; set; }
        public String downloadLinkCSV { get; set; }
        public String downloadLinkJSON { get; set; }
        public String downloadLinkXML { get; set; }
        public String date { get; set; }
    }

    public class ObjectTableRow
    {
        public string objid { get; set; }
        public string specobjid { get; set; }
        public string type { get; set; }
        public string ra { get; set; } 
        public string dec{ get; set; }
        public string u { get; set; }
        public string g { get; set; }
        public string r { get; set; }
        public string i { get; set; }
        public string z { get; set; }
        public string redshift { get; set; }
        public string exploreLink { get; set; }
        public string navigateLink { get; set; }
        public string deleteLink { get; set; }
        public string imageLink { get; set; }
        public string specdashLink { get; set; }
        public bool isapogee { get; set; }
    }
}

