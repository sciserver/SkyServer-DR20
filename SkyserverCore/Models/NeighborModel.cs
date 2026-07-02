using Newtonsoft.Json;
using System.Collections.Generic;

namespace SkyserverCore.Models
{
    public class NeighborTable
    {
        public string TableName { get; set; }
        public NeighborRow[] Rows { get; set; }
    }

    public class NeighborModel
    {
        public Dictionary<string, NeighborRow[]> NeighborTable;
    }

    public class NeighborRow
    {
        public long id { get; set; }

        
        [JsonProperty(PropertyName = "IAU name")]
        public string IAUname { get; set; }
        public int thingid { get; set; }

        public object objId { get; set; }
        public string ra { get; set; }
        public string dec { get; set; }
        [JsonProperty(PropertyName = "distance (arcmin)")]
        public string distancearcmin { get; set; }
        public string type { get; set; }
        public int mode { get; set; }
        [JsonProperty(PropertyName = "(mode description)")]
        public string modedescription { get; set; }
    }
}