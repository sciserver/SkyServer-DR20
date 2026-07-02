using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace SkyserverCore.Models
{
    public class PlateModel
    {
        public string surveySelected;
        public string plateSelected;
        public string plateOptionsJson;
    }

    public class SurveyOptionsTable
    {
        public string TableName { get; set; }
        public SurveyOption[] Rows { get; set; }
    }
    public class SurveyOption
    {
        public string plateID { get; set; }
        public string plate { get; set; }
        public string mjd { get; set; }
    }

    public class PlateSurveyTable
    {
        public string TableName { get; set; }
        public PlateSurvey[] Rows { get; set; }
    }
    public class PlateSurvey
    {
        public string Column1 { get; set; }
        public int fiberId { get; set; }
        [JsonProperty("class")]
        public string className { get; set; }
        public string Column2 { get; set; }
        public string bestobjid { get; set; }
    }

    public class MangaSurveyTable
    {
        public string TableName { get; set; }
        public MangaSurvey[] Rows { get; set; }
    }
    public class MangaSurvey
    {
        public string mangaid { get; set; }
    }

    public class MangaRaDecTable
    {
        public string TableName { get; set; }
        public RaDec[] Rows { get; set; }
    }

    public class MangaPlateRaDecTable
    {
        public string TableName { get; set; }
        public MangaPlateRaDec[] Rows { get; set; }
    }
    public class MangaPlateRaDec
    {
        public MangaPlateRaDec() { }

        public MangaPlateRaDec(RaDec mangaRaDec)
        {
            plate = mangaRaDec.plate;
            mjd = mangaRaDec.mjd;
            ra = mangaRaDec.racen;
            dec = mangaRaDec.deccen;
        }

        public string plate { get; set; }
        public string mjd { get; set; }
        public string ra { get; set; }
        public string dec { get; set; }
    }


    public class ApogeeSurveyTable
    {
        public string TableName { get; set; }
        public ApogeeSurvey[] Rows { get; set; }
    }
    public class ApogeeSurvey
    {
        public string apstar_id { get; set; }
        public int fiberID { get; set; }
        public string apogee_id { get; set; }
    }

    public class ApogeeRaDecTable
    {
        public string TableName { get; set; }
        public RaDec[] Rows { get; set; }
    }
    public class RaDec
    {
        public string plate { get; set; }
        public string mjd { get; set; }
        public string racen { get; set; }
        public string deccen { get; set; }
    }

    public class PlateRaDecTable
    {
        public string TableName { get; set; }
        public PlateRaDec[] Rows { get; set; }
    }
    public class PlateRaDec
    {
        public PlateRaDec() { }

        public PlateRaDec(RaDec apogeeRaDec)
        {
            plate = apogeeRaDec.plate;
            mjd = apogeeRaDec.mjd;
            ra = apogeeRaDec.racen;
            dec = apogeeRaDec.deccen;
        }

        public string plate { get; set; }
        public string mjd { get; set; }
        public string ra { get; set; }
        public string dec { get; set; }
    }
}
