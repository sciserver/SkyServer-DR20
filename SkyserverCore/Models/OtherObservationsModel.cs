using Newtonsoft.Json;
using System.Collections.Generic;

namespace SkyserverCore.Models
{
    public class OtherObservationsTable
    {
        public string TableName { get; set; }
        public OtherObservationsRow[] Rows { get; set; }
    }

    public class OtherObservationsModel
    {
        public Dictionary<string, OtherObservationsRow[]> OtherObservationsTable;
    }

    public class OtherObservationsRow
    {

        public string id { get; set; }
        [JsonProperty(PropertyName = "IAU name")]
        public string IAUname { get; set; }
        public string thingid { get; set; }
        public string objid { get; set; }
        public string mode { get; set; }
        [JsonProperty(PropertyName = "mode description")]
        public string modedescription { get; set; }
        public string specObjId { get; set; }
        public string apid { get; set; }
    }
}