using System.Collections.Generic;

namespace SkyserverCore.Models
{
    public class QuickObjModel
    {
        public string name { get; set; }
        public string objId { get; set; }
        public string specObjId { get; set; }
        public string apid { get; set; }
        public string metaDataObjId { get; set; }
        public string metaDataSpecObjId { get; set; }
        public string ra { get; set; }
        public string dec { get; set; }
        public string mjd { get; set; }
        public string plate { get; set; }
        public string plateId { get; set; }
        public string fiberId { get; set; }
        public string fieldId { get; set; }
        public string run { get; set; }
        public string rerun { get; set; }
        public string camcol { get; set; }
        public string field { get; set; }
        public string u { get; set; }
        public string g { get; set; }
        public string r { get; set; }
        public string i { get; set; }
        public string z { get; set; }
        public string err_u { get; set; }
        public string err_g { get; set; }
        public string err_r { get; set; }
        public string err_i { get; set; }
        public string err_z { get; set; }
        public string otype { get; set; }
        public string spectralClass { get; set; }
        public string flags { get; set; }
        public string redshift { get; set; }
        public string run2d { get; set; }
        public long? id { get; set; }
        public decimal? specId { get; set; }
        public string spectrumLink { get; set; }
        public string csvLink { get; set; }
        public string fitsLink { get; set; }
        public string WSGetJpegUrl { get; set; }
        public bool badPhotometry { get; set; }
        public string flagsLink { get; set; }
        public string notebookLink { get; set; }
        public string saveToNotebookLink { get; set; }
    }
    public class QuickLookTable
    {
        public string TableName { get; set; }
        public Dictionary<string, string>[] Rows { get; set; }
    }
}