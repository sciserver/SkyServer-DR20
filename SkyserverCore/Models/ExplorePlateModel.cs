using System.Collections.Generic;

namespace SkyserverCore.Models
{
    public class ExplorePlateModel
    {
        public ExplorePlateRun PlateData { get; set; }
        public List<PlateShow> PlateShows { get; set; }
    }

    public class PlateShow
    {
        public string specObjId { get; set; }
        public string fiberId { get; set; }
        public string name { get; set; }
        public string z { get; set; }
    }

    public class ExplorePlateTable
    {
        public string TableName { get; set; }
        public ExplorePlateRun[] Rows { get; set; }
    }

    public class ExplorePlateRun
    {
        public string specObjId { get; set; }
        public string fiberId { get; set; }
        public string name { get; set; }
        public string z { get; set; }
        public string plateID { get; set; }
        public string firstRelease { get; set; }
        public string plate { get; set; }
        public string mjd { get; set; }
        public string mjdList { get; set; }
        public string survey { get; set; }
        public string programName { get; set; }
        public string instrument { get; set; }
        public string chunk { get; set; }
        public string plateRun { get; set; }
        public string designComments { get; set; }
        public string plateQuality { get; set; }
        public string qualityComments { get; set; }
        public string plateSN2 { get; set; }
        public string deredSN2 { get; set; }
        public string ra { get; set; }
        public string dec { get; set; }
        public string run2d { get; set; }
        public string run1d { get; set; }
        public string runsspp { get; set; }
        public string tile { get; set; }
        public string designID { get; set; }
        public string locationID { get; set; }
        public string iopVersion { get; set; }
        public string camVersion { get; set; }
        public string taiHMS { get; set; }
        public string dateObs { get; set; }
        public string timeSys { get; set; }
        public string cx { get; set; }
        public string cy { get; set; }
        public string cz { get; set; }
        public string cartridgeID { get; set; }
        public string tai { get; set; }
        public string taiBegin { get; set; }
        public string taiEnd { get; set; }
        public string airmass { get; set; }
        public string mapMjd { get; set; }
        public string mapName { get; set; }
        public string plugFile { get; set; }
        public string expTime { get; set; }
        public string expTimeB1 { get; set; }
        public string expTimeB2 { get; set; }
        public string expTimeR1 { get; set; }
        public string expTimeR2 { get; set; }
        public string vers2d { get; set; }
        public string verscomb { get; set; }
        public string vers1d { get; set; }
        public string snturnoff { get; set; }
        public string nturnoff { get; set; }
        public string nExp { get; set; }
        public string nExpB1 { get; set; }
        public string nExpB2 { get; set; }
        public string nExpR1 { get; set; }
        public string nExpR2 { get; set; }
        public string sn1_g { get; set; }
        public string sn1_r { get; set; }
        public string sn1_i { get; set; }
        public string sn2_g { get; set; }
        public string sn2_r { get; set; }
        public string sn2_i { get; set; }
        public string dered_sn1_g { get; set; }
        public string dered_sn1_r { get; set; }
        public string dered_sn1_i { get; set; }
        public string dered_sn2_g { get; set; }
        public string dered_sn2_r { get; set; }
        public string dered_sn2_i { get; set; }
        public string helioRV { get; set; }
        public string gOffStd { get; set; }
        public string gRMSStd { get; set; }
        public string rOffStd { get; set; }
        public string rRMSStd { get; set; }
        public string iOffStd { get; set; }
        public string iRMSStd { get; set; }
        public string grOffStd { get; set; }
        public string grRMSStd { get; set; }
        public string riOffStd { get; set; }
        public string riRMSStd { get; set; }
        public string gOffGal { get; set; }
        public string gRMSGal { get; set; }
        public string rOffGal { get; set; }
        public string rRMSGal { get; set; }
        public string iOffGal { get; set; }
        public string iRMSGal { get; set; }
        public string grOffGal { get; set; }
        public string grRMSGal { get; set; }
        public string riOffGal { get; set; }
        public string riRMSGal { get; set; }
        public string nGuide { get; set; }
        public string seeing20 { get; set; }
        public string seeing50 { get; set; }
        public string seeing80 { get; set; }
        public string rmsoff20 { get; set; }
        public string rmsoff50 { get; set; }
        public string rmsoff80 { get; set; }
        public string airtemp { get; set; }
        public string sfd_used { get; set; }
        public string xSigma { get; set; }
        public string xSigMin { get; set; }
        public string xSigMax { get; set; }
        public string wSigma { get; set; }
        public string wSigMin { get; set; }
        public string wSigMax { get; set; }
        public string xChi2 { get; set; }
        public string xChi2Min { get; set; }
        public string xChi2Max { get; set; }
        public string skyChi2 { get; set; }
        public string skyChi2Min { get; set; }
        public string skyChi2Max { get; set; }
        public string fBadPix { get; set; }
        public string fBadPix1 { get; set; }
        public string fBadPix2 { get; set; }
        public string status2d { get; set; }
        public string statuscombine { get; set; }
        public string status1d { get; set; }
        public string nTotal { get; set; }
        public string nGalaxy { get; set; }
        public string nQSO { get; set; }
        public string nStar { get; set; }
        public string nSky { get; set; }
        public string nUnknown { get; set; }
        public string isBest { get; set; }
        public string isPrimary { get; set; }
        public string isTile { get; set; }
        public string ha { get; set; }
        public string mjdDesign { get; set; }
        public string theta { get; set; }
        public string fscanVersion { get; set; }
        public string fmapVersion { get; set; }
        public string fscanMode { get; set; }
        public string fscanSpeed { get; set; }
        public string htmID { get; set; }
        public string loadVersion { get; set; }
    }
}