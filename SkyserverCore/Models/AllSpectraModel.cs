namespace SkyserverCore.Models
{
    public class AllSpectraModel
    {
        public AllSpectraTable ObjectSpectra { get; set; }
        public AllSpectraTable FluxMatchedSpectra { get; set; }
        public AllSpectraTable SpallSpectra { get; set; }
    }

    public class AllSpectraTable
    {
        public string TableName { get; set; }
        public AllSpectraRun[] Rows { get; set; }
    }

    public class AllSpectraRun
    {
        public string specObjId { get; set; }
        public string plate { get; set; }
        public string MJD { get; set; }
        public string fiber { get; set; }
        public string ra { get; set; }
        public string dec { get; set; }
        public string specRa { get; set; }
        public string specDec { get; set; }
        public string sciencePrimary { get; set; }
        public string distanceArcMin { get; set; }

        public string @class { get; set; }
    }
}