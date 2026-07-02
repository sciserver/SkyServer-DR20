using System;
using System.Collections.Generic;
using System.Linq;
using SkyServerCore.Common;
using System.Net;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace SkyserverCore.Models
{

    public class ApogeeVisit
    {
        public string visit_id { get; set; }
        public string plate { get; set; }
        public string mjd { get; set; }
        public string fiberid { get; set; }
        public string dateobs { get; set; }
        public string vrel { get; set; }
    }

    public class MangaObservation
    {
        public bool showManga { get; set; } = false;
        public string plateIFU { get; set; }
        public string mangaid { get; set; }
        public string objra { get; set; }
        public string objdec { get; set; }
        public string ifura { get; set; }
        public string ifudec { get; set; }
        public string drp3qual { get; set; }
        public string bluesn2 { get; set; }
        public string redsn2 { get; set; }
        public string mjdmax { get; set; }
        public string mngtarg1 { get; set; }
        public string mngtarg2 { get; set; }
        public string mngtarg3 { get; set; }
        public string htmID { get; set; }
        public string ifudsgn { get; set; }
        public string versdrp3 { get; set; }
        public string mangaPlate { get; set; }
        public string srvymode { get; set; }
        public string MangaUrlBase { get; set; }
        public string MarvinUrlBase { get; set; }
    }

    public class MastarData
    {
        public string input_logg { get; set; }
        public string input_teff { get; set; }
        public string input_fe_h { get; set; }
        public string input_alpha_m { get; set; }
        public string input_source { get; set; }
        public string psfmag_1 { get; set; }
        public string psfmag_2 { get; set; }
        public string psfmag_3 { get; set; }
        public string psfmag_4 { get; set; }
        public string psfmag_5 { get; set; }
        public string photocat { get; set; }
        public string cat_epoch { get; set; }
        public string mngtarg2 { get; set; }
        public string minmjd { get; set; }
        public string maxmjd { get; set; }
        public string mangaid { get; set; }
        public string objra { get; set; }
        public string objdec { get; set; }
        public string catalogra { get; set; }
        public string catalogdec { get; set; }
        public string nvisits { get; set; }
        public string nplates { get; set; }
        public string nexp_visit { get; set; }
        public string mjd { get; set; }
        public string mjdqual { get; set; }
        public string ifudesign { get; set; }
        public string plate { get; set; }
        public string heliov { get; set; }
        public string verr { get; set; }
        public string v_errcode { get; set; }
    }

    public class AllSpecRow
    {
        public string sdss_id { get; set; }
        public string specobjid { get; set; }
        public string apogee_id { get; set; }
        public string apstar_id { get; set; }
        public string mangaid { get; set; }
        public string ra { get; set; }
        public string dec { get; set; }
        public string sas_url { get; set; }
        public string cas_url { get; set; }
        public string catalogid { get; set; }
        public string visit_id { get; set; }
        public string sdss_phase { get; set; }
        public string survey { get; set; }
        public string programname { get; set; }
        public string observatory { get; set; }
        public string instrument { get; set; }
        public string coadd { get; set; }
        public string ifudsgn { get; set; }
        public string fiberid { get; set; }
        public string plate { get; set; }
        public string fps_field { get; set; }
        public string mjd { get; set; }
        public string version { get; set; }
        public string specdashUrl { get; set; }
        public string has_mwmStar { get; set; }
    }

    public class naviModel
    {
        public Globals globals = new Globals();
        public string notebookLink { get; set; }
        public string saveToNotebookLink { get; set; }
        public bool showSpec { get; set; }
        public bool showPhoto { get; set; }
        public string errMsg { get; set; }
        public string ra { get; set; }
        public string dec { get; set; }
        public string obj { get; set; }
        public string objId { get; set; }
        public string apid { get; set; }
        public string specId { get; set; }
        public string specObjId { get; set; }
        public string field { get; set; }
        public string otype { get; set; }
        public string run { get; set; }
        public string rerun { get; set; }
        public string camcol { get; set; }
        public string masterId { get; set; }
        public string LookUpCommonName { get; set; }

        // Imaging attributes

        public string flagsLink { get; set; }
        public string flag { get; set; }
        public string fieldId { get; set; }
        public string objid { get; set; }
        public string clean { get; set; }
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
        public string mode { get; set; }
        public string mjdNum { get; set; }
        public string mjdDate { get; set; }
        public string otherObs { get; set; }
        public string parentId { get; set; }
        public string nchild { get; set; }
        public string extinction_r { get; set; }
        public string petrorad_r { get; set; }
        public string photoZ_KD { get; set; }
        public string galaxyZoo_Morph { get; set; }
        public string WSGetJpegUrl { get; set; }
        public string OtherObsText { get; set; }

        // CrossID attributes

        public bool isUSNO { get; set; } = false;
        public string usno { get; set; }
        public string properMotion { get; set; }
        public string angle { get; set; }
        public bool isFIRST { get; set; } = false;
        public string first { get; set; }
        public string peakflux { get; set; }
        public string major { get; set; }
        public string minor { get; set; }
        public bool isROSAT { get; set; } = false;
        public string rosat { get; set; }
        public string cps { get; set; }
        public string hr1 { get; set; }
        public string hr2 { get; set; }
        public string ext { get; set; }
        public bool isRC3 { get; set; } = false;
        public string rc3 { get; set; }
        public string hubletype { get; set; }
        public string magnitude { get; set; }
        public string hydrogenIndex { get; set; }
        public string linkQuery { get; set; }
        public bool isWISE { get; set; } = false;
        public string wise { get; set; }
        public string wmag1 { get; set; }
        public string wmag2 { get; set; }
        public string wmag3 { get; set; }
        public string wmag4 { get; set; }
        public string wiselink { get; set; }
        public bool is2MASS { get; set; } = false;
        public string twomass { get; set; }
        public string j { get; set; }
        public string h { get; set; }
        public string k { get; set; }
        public string phQual { get; set; }

        // Optical Spectrum attributes

        public string DasUrl { get; set; }
        public string SdssUrlBase { get; set; }
        public string plate { get; set; }
        public string plateID { get; set; }
        public string mjd { get; set; }
        public string fiberid { get; set; }
        public string instrument { get; set; }
        public string objclass { get; set; }
        public string redshift_z { get; set; }
        public string redshift_err { get; set; }
        public string redshift_flags { get; set; }
        public string survey { get; set; }
        public string programname { get; set; }
        public string primary { get; set; }
        public string otherspec { get; set; }
        public string sourcetype { get; set; }
        public string veldisp { get; set; }
        public string veldisp_err { get; set; }
        public string targeting_flags { get; set; }
        public string run2d { get; set; }
        public string healpix_dir { get; set; }
        public string spectrumLink2 { get; set; }
        public string spec_file { get; set; }
        public string spec_field { get; set; }
        public string spec_ra { get; set; }
        public string spec_dec { get; set; }
        public string spec_sdss_id { get; set; }


        // manga attributes

        public bool showManga { get; set; } = false;
        public string plateIFU { get; set; }
        public string mangaid { get; set; }
        public string objra { get; set; }
        public string objdec { get; set; }
        public string ifura { get; set; }
        public string ifudec { get; set; }
        public string drp3qual { get; set; }
        public string bluesn2 { get; set; }
        public string redsn2 { get; set; }
        public string mjdmax { get; set; }
        public string mngtarg1 { get; set; }
        public string mngtarg2 { get; set; }
        public string mngtarg3 { get; set; }
        public string htmID { get; set; }
        public string ifudsgn { get; set; }
        public string versdrp3 { get; set; }
        public string mangaPlate { get; set; }
        public string srvymode { get; set; }
        public string MangaUrlBase { get; set; }
        public string MarvinUrlBase { get; set; }

        // ---- Apogee ----

        public bool showApogee { get; set; } = false;
        public string apstar_id { get; set; }
        public string apogee_id { get; set; }
        public string apogee_field_name { get; set; }
        public string apogee_telescope { get; set; }
        public string glon { get; set; }
        public string glat { get; set; }
        public string apogee_ra { get; set; }
        public string apogee_dec { get; set; }
        public string location_id { get; set; }
        public string vhelio_avg { get; set; }
        public string vscatter { get; set; }
        public string teff { get; set; }
        public string teff_err { get; set; }
        public string logg { get; set; }
        public string logg_err { get; set; }
        public string param_m_h { get; set; }
        public string param_m_h_err { get; set; }
        public string param_alpha_m { get; set; }
        public string param_alpha_m_err { get; set; }
        public string ap_j { get; set; }
        public string ap_h { get; set; }
        public string ap_k { get; set; }
        public string ap_j_err { get; set; }
        public string ap_h_err { get; set; }
        public string ap_k_err { get; set; }
        public string mag_4_5 { get; set; }
        public string mag_4_5_err { get; set; }
        public string src_4_5 { get; set; }
        public string apogeeTarget1N { get; set; }
        public string apogeeTarget2N { get; set; }
        public string apogeeStarFlagN { get; set; }
        public string apogeeAspcapFlagN { get; set; }
        public string apogee_specdash_link { get; set; }
        public string apogee_file { get; set; }
        public string apogee_sas_url { get; set; }
        public string apred_vers { get; set; }
        public string apogee_healpixgrp { get; set; }
        public string apogee_healpix { get; set; }
        public string apogee_sdss_id { get; set; }


        // ---- Manga ----

        public List<MangaObservation> mangaObservations { get; set; }
        public List<ApogeeVisit> visits { get; set; }
        public string apred_version { get; set; }
        public string apogeeSpecImage { get; set; }
        public string spectrumLink { get; set; }
        public string fitsLink { get; set; }

        // ---- Mastar ----

        public bool showMastar { get; set; } = false;
        public List<MastarData> mastars { get; set; }

        // ---- AllSpec ----

        public bool showAllSpec { get; set; } = false;
        public List<AllSpecRow> allSpecList { get; set; }




        public Dictionary<string, string> columnUnit { get; set; }

        public naviModel() { }
        public naviModel(List<SummaryTable> summaryTableList)
        {
            var objectInfo = summaryTableList.Where(x => x.TableName == "objectInfo").FirstOrDefault().Rows.FirstOrDefault();
            objId = objectInfo.objId;
            specObjId = objectInfo.specObjId;
            apid = objectInfo.apid;
            //id = objectInfo.id;
            specId = objectInfo.specId;
            ra = objectInfo.ra;
            dec = objectInfo.dec;

            var MetaData = summaryTableList.Where(x => x.TableName == "MetaData").FirstOrDefault().Rows.FirstOrDefault();
            if (MetaData != null)
            {
                ra = MetaData.ra;
                dec = MetaData.dec;
                specObjId = MetaData.specObjId;
                obj = MetaData.obj;
                field = MetaData.field;
                otype = MetaData.otype;
                run = MetaData.run;
                rerun = MetaData.rerun;
                camcol = MetaData.camcol;
                masterId = MetaData.objid;
            }

            if (!string.IsNullOrEmpty(objectInfo.specObjId))
                showSpec = true;
            if (!string.IsNullOrEmpty(objId))
                showPhoto = true;


            var QuickLookMetaData = summaryTableList.Where(x => x.TableName == "QuickLookMetaData").FirstOrDefault().Rows.FirstOrDefault();
            if (QuickLookMetaData != null)
                plateID = QuickLookMetaData.plateID;

            // ---- Imaging ----

            var imagingData = summaryTableList.Where(x => x.TableName == "ImagingData").FirstOrDefault().Rows.FirstOrDefault();
            if (imagingData != null)
            {
                flag = imagingData.flags;
                fieldId = imagingData.fieldId;
                objid = imagingData.objid;
                clean = imagingData.clean;
                u = String.Format("{0:0.000}", imagingData.u);
                g = String.Format("{0:0.000}", imagingData.g);
                r = String.Format("{0:0.000}", imagingData.r);
                i = String.Format("{0:0.000}", imagingData.i);
                z = String.Format("{0:0.000}", imagingData.z);
                err_u = String.Format("{0:0.000}", imagingData.err_u);
                err_g = String.Format("{0:0.000}", imagingData.err_g);
                err_r = String.Format("{0:0.000}", imagingData.err_r);
                err_i = String.Format("{0:0.000}", imagingData.err_i);
                err_z = String.Format("{0:0.000}", imagingData.err_z);
                mode = imagingData.mode;
                mjdNum = (imagingData.mjdNum == null) ? "0" : imagingData.mjdNum;
                mjdDate = Functions.ConvertFromJulian(mjdNum).ToString("MM/dd/yyyy");
                otherObs = imagingData.Otherobservations;
                parentId = imagingData.parentID;
                nchild = imagingData.nChild;
                extinction_r = imagingData.extinction_r;
                petrorad_r = imagingData.petrorad_r;
                photoZ_KD = imagingData.photoZ_KD;
                galaxyZoo_Morph = imagingData.GalaxyZoo_Morph;
            }

            var imagingDataUnits = summaryTableList.Where(x => x.TableName == "ImagingDataUnits").FirstOrDefault().Rows.ToList();
            columnUnit = new Dictionary<string, string>();
            imagingDataUnits.ForEach(x => columnUnit.Add(x.name, x.unit));

            bool wasObservedWithMastar = false,
                wasObservedWithManga = false,
                wasObservedWithApogee = false;
            if (summaryTableList.Where(x => x.TableName == "MangaData").FirstOrDefault().Rows.Any())
            {
                if (summaryTableList.Where(x => x.TableName == "MangaData").FirstOrDefault().Rows.FirstOrDefault()?.srvymode == "APOGEE lead")
                    wasObservedWithMastar = true;
                else
                    wasObservedWithManga = true;
            }

            if (summaryTableList.Where(x => x.TableName == "ApogeeData").FirstOrDefault().Rows.Any())
                wasObservedWithApogee = true;

            if (wasObservedWithMastar || wasObservedWithManga || wasObservedWithApogee)
                OtherObsText = "This object was also observed in";

            if (wasObservedWithManga)
                OtherObsText += " <a href=\"#manga\" style=\"color:blue\">MaNGA</a>,";
            if (wasObservedWithApogee)
                OtherObsText += " <a href=\"#irspec\" style=\"color:blue\">APOGEE</a>,";
            if (wasObservedWithMastar)
                OtherObsText += " <a href=\"#manga\" style=\"color:blue\">MaStar</a>,";

            if (wasObservedWithMastar || wasObservedWithManga || wasObservedWithApogee)
                OtherObsText = OtherObsText.TrimEnd(',');

            // ---- CrossID ----

            var crossId_USNO = summaryTableList.Where(x => x.TableName == "CrossId_USNO").FirstOrDefault().Rows.FirstOrDefault();
            if (crossId_USNO != null)
            {
                isUSNO = true;
                usno = crossId_USNO.Catalog;
                properMotion = crossId_USNO.Propermotionmasyr;
                angle = crossId_USNO.PMangledegE;
            }

            var crossId_FIRST = summaryTableList.Where(x => x.TableName == "CrossId_FIRST").FirstOrDefault().Rows.FirstOrDefault();
            if (crossId_FIRST != null)
            {
                isFIRST = true;
                first = crossId_FIRST.Catalog;
                peakflux = crossId_FIRST.PeakfluxmJy;
                major = crossId_FIRST.Majoraxisarcsec;
                minor = crossId_FIRST.Minoraxisarcsec;
            }

            var crossId_ROSAT = summaryTableList.Where(x => x.TableName == "CrossId_ROSAT").FirstOrDefault().Rows.FirstOrDefault();
            if (crossId_ROSAT != null)
            {
                isROSAT = true;
                rosat = "";
                cps = "";
                hr1 = "";
                hr2 = "";
                ext = "";
            }

            var crossId_RC3 = summaryTableList.Where(x => x.TableName == "CrossId_RC3").FirstOrDefault().Rows.FirstOrDefault();
            if (crossId_RC3 != null)
            {
                isRC3 = true;
                rc3 = "";
                hubletype = "";
                magnitude = "";
                hydrogenIndex = "";
            }

            var crossId_WISE = summaryTableList.Where(x => x.TableName == "CrossId_WISE").FirstOrDefault().Rows.FirstOrDefault();
            if (crossId_WISE != null)
            {
                isWISE = true;
                wise = crossId_WISE.Catalog;
                wmag1 = crossId_WISE.w1mag;
                wmag2 = crossId_WISE.w2mag;
                wmag3 = crossId_WISE.w3mag;
                wmag4 = crossId_WISE.w4mag;
                wiselink = crossId_WISE.FullWISEdata;
            }

            var crossId_TWOMASS = summaryTableList.Where(x => x.TableName == "CrossId_TWOMASS").FirstOrDefault().Rows.FirstOrDefault();
            if (crossId_TWOMASS != null)
            {
                is2MASS = true;
                twomass = crossId_TWOMASS.Catalog;
                j = crossId_TWOMASS.J;
                h = crossId_TWOMASS.H;
                k = crossId_TWOMASS.K_s;
                phQual = crossId_TWOMASS.phQual;
            }

            // ---- Spectral ----

            var spectralData = summaryTableList.Where(x => x.TableName == "SpectralData").FirstOrDefault().Rows.FirstOrDefault();
            if (spectralData != null)
            {
                plate = spectralData.plate;
                mjd = spectralData.mjd;
                fiberid = spectralData.fiberid;
                instrument = spectralData.instrument;
                objclass = spectralData.objclass;
                redshift_z = spectralData.redshift_z;
                redshift_err = spectralData.redshift_err;
                redshift_flags = spectralData.redshift_flags;
                survey = spectralData.survey;
                programname = spectralData.programname;
                primary = spectralData.primary;
                otherspec = spectralData.otherspec;
                sourcetype = spectralData.sourcetype;
                veldisp = spectralData.veldisp;
                veldisp_err = spectralData.veldisp_err;
                targeting_flags = spectralData.targeting_flags;
                run2d = spectralData.run2d;
                plateID = spectralData.plateID;
                healpix_dir = spectralData.healpix_dir;
                spec_file = spectralData.spec_file;
                spec_field = spectralData.spec_field;
                spec_ra = spectralData.spec_ra;
                spec_dec = spectralData.spec_dec;
                spec_sdss_id = spectralData.spec_sdss_id;

            }

            // ---- Manga ----
            var mangaData = summaryTableList.Where(x => x.TableName == "MangaData").FirstOrDefault().Rows.FirstOrDefault();
            if (mangaData != null)
            {
                showManga = true;
                plateIFU = mangaData.plateIFU;
                mangaid = mangaData.mangaid;
                objra = mangaData.objra;
                objdec = mangaData.objdec;
                ifura = mangaData.ifura;
                ifudec = mangaData.ifudec;
                drp3qual = mangaData.drp3qual;
                bluesn2 = mangaData.bluesn2;
                redsn2 = mangaData.redsn2;
                mjdmax = mangaData.mjdmax;
                mngtarg1 = mangaData.mngtarg1;
                mngtarg2 = mangaData.mngtarg2;
                mngtarg3 = mangaData.mngtarg3;
                htmID = mangaData.htmID;
                ifudsgn = mangaData.ifudsgn;
                versdrp3 = mangaData.versdrp3;
                srvymode = mangaData.srvymode;
                mangaPlate = mangaData.plate;
            }

            var mangaVisits = summaryTableList.Where(x => x.TableName == "MangaData").FirstOrDefault().Rows;
            mangaObservations = new List<MangaObservation>();
            foreach (var mangaVisit in mangaVisits)
            {
                var v = new MangaObservation();
                v.showManga = true;
                v.plateIFU = mangaVisit.plateIFU;
                v.mangaid = mangaVisit.mangaid;
                v.objra = mangaVisit.objra;
                v.objdec = mangaVisit.objdec;
                v.ifura = mangaVisit.ifura;
                v.ifudec = mangaVisit.ifudec;
                v.drp3qual = mangaVisit.drp3qual;
                v.bluesn2 = mangaVisit.bluesn2;
                v.redsn2 = mangaVisit.redsn2;
                v.mjdmax = mangaVisit.mjdmax;
                v.mngtarg1 = mangaVisit.mngtarg1;
                v.mngtarg2 = mangaVisit.mngtarg2;
                v.mngtarg3 = mangaVisit.mngtarg3;
                v.htmID = mangaVisit.htmID;
                v.ifudsgn = mangaVisit.ifudsgn;
                v.versdrp3 = mangaVisit.versdrp3;
                v.srvymode = mangaVisit.srvymode;
                v.mangaPlate = mangaVisit.plate;
                mangaObservations.Add(v);
            }

            // ---- Apogee ----
            var apogeeData = summaryTableList.Where(x => x.TableName == "ApogeeData").FirstOrDefault().Rows.FirstOrDefault();
            if (apogeeData != null)
            {
                showApogee = true;
                apstar_id = apogeeData.apstar_id;
                apogee_id = apogeeData.apogee_id;
                apogee_field_name = apogeeData.field_name;
                apogee_telescope = string.IsNullOrEmpty(apogeeData.apstar_id) ? apogeeData.apogee_telescope : apogeeData.apstar_id.Split(".")[1];
                apogee_ra = apogeeData.ra;
                apogee_dec = apogeeData.dec;
                glon = apogeeData.glon;
                glat = apogeeData.glat;
                location_id = apogeeData.location_id;
                vhelio_avg = apogeeData.vhelio_avg;
                vscatter = apogeeData.vscatter;
                teff = apogeeData.teff;
                teff_err = apogeeData.teff_err;
                logg = apogeeData.logg;
                logg_err = apogeeData.logg_err;
                param_m_h = apogeeData.param_m_h;
                param_m_h_err = apogeeData.param_m_h_err;
                param_alpha_m = apogeeData.param_alpha_m;
                param_alpha_m_err = apogeeData.param_alpha_m_err;
                ap_j = apogeeData.j;
                ap_h = apogeeData.h;
                ap_k = apogeeData.k;
                ap_h_err = apogeeData.h_err;
                ap_j_err = apogeeData.j_err;
                ap_k_err = apogeeData.k_err;
                mag_4_5 = apogeeData.mag_4_5;
                mag_4_5_err = apogeeData.mag_4_5_err;
                src_4_5 = apogeeData.src_4_5;
                apogeeTarget1N = apogeeData.apogeeTarget1N;
                apogeeTarget2N = apogeeData.apogeeTarget2N;
                apogeeStarFlagN = apogeeData.apogeeStarFlagN;
                apogeeAspcapFlagN = apogeeData.apogeeAspcapFlagN;
                apogee_specdash_link = String.IsNullOrEmpty(apogee_id) ? "" :  globals.SpecdashUrlBase + "?catalog=sdss_apogee&specid=" + WebUtility.UrlEncode(apogee_id);
                apogee_sas_url = apogeeData.apogee_sas_url;
                apred_vers = apogeeData.apred_vers;
                apogee_healpixgrp = apogeeData.apogee_healpixgrp;
                apogee_healpix = apogeeData.apogee_healpix;
                apogee_file = apogeeData.apogee_file;
                apogee_sdss_id = apogeeData.apogee_sdss_id;

                if (string.IsNullOrEmpty(ra))
                    ra = apogeeData.ra;
                if (string.IsNullOrEmpty(dec))
                    dec = apogeeData.dec;
            }

            var apogeeVisits = summaryTableList.Where(x => x.TableName == "ApogeeVisits").FirstOrDefault().Rows;
            visits = new List<ApogeeVisit>();
            foreach (var apogeeVisit in apogeeVisits)
            {
                var v = new ApogeeVisit();
                v.visit_id = apogeeVisit.visit_id;
                v.plate = apogeeVisit.plate;
                v.mjd = apogeeVisit.mjd;
                v.fiberid = apogeeVisit.fiberid;
                v.dateobs = apogeeVisit.dateobs;
                v.vrel = apogeeVisit.vrel;
                visits.Add(v);
                apred_version = apogeeVisit.apred_version;
            }

            var mastarData = summaryTableList.Where(x => x.TableName == "MastarData").FirstOrDefault().Rows;
            mastars = new List<MastarData>();
            foreach (var masterD in mastarData)
            {
                showMastar = true;
                var mastar = new MastarData();
                mastar.input_logg = masterD.input_logg;
                mastar.input_teff = masterD.input_teff;
                mastar.input_fe_h = masterD.input_fe_h;
                mastar.input_alpha_m = masterD.input_alpha_m;
                mastar.input_source = masterD.input_source;
                mastar.psfmag_1 = masterD.psfmag_1;
                mastar.psfmag_2 = masterD.psfmag_2;
                mastar.psfmag_3 = masterD.psfmag_3;
                mastar.psfmag_4 = masterD.psfmag_4;
                mastar.psfmag_5 = masterD.psfmag_5;
                mastar.photocat = masterD.photocat;
                mastar.cat_epoch = masterD.epoch;
                mastar.mngtarg2 = masterD.mngtarg2;
                mastar.minmjd = masterD.minmjd;
                mastar.maxmjd = masterD.maxmjd;
                mastar.mangaid = masterD.mangaid;
                mastar.objra = masterD.ra;
                mastar.objdec = masterD.dec;
                mastar.nvisits = masterD.nvisits;
                mastar.nplates = masterD.nplates;
                mastar.nexp_visit = masterD.nexp_visit;
                mastar.mjd = masterD.mjd;
                mastar.mjdqual = masterD.mjdqual;
                mastar.ifudesign = masterD.ifudesign;
                mastar.plate = masterD.plate;
                mastar.heliov = masterD.heliov;
                mastar.verr = masterD.verr;
                mastar.v_errcode = masterD.v_errcode;
                mastars.Add(mastar);
            }

            var allSpecDat = summaryTableList.Where(x => x.TableName == "AllSpecData");
            if (allSpecDat != null)
            {
                var allSpecDataFirstOrDefault = allSpecDat.FirstOrDefault();
                if (allSpecDataFirstOrDefault != null)
                {
                    var allSpecData = allSpecDataFirstOrDefault.Rows;
                    allSpecList = new List<AllSpecRow>();
                    foreach (var allSpecRow in allSpecData)
                    {
                        showAllSpec = true;
                        var allSpec = new AllSpecRow();
                        allSpec.sdss_id = allSpecRow.allspec_sdss_id;
                        allSpec.specobjid = allSpecRow.allspec_specobjid;
                        allSpec.apogee_id = allSpecRow.allspec_apogee_id;
                        allSpec.apstar_id = allSpecRow.allspec_apstar_id;
                        allSpec.mangaid = allSpecRow.allspec_mangaid;
                        allSpec.visit_id = allSpecRow.allspec_visit_id;
                        allSpec.ra = allSpecRow.allspec_ra;
                        allSpec.dec = allSpecRow.allspec_dec;
                        allSpec.sas_url = allSpecRow.allspec_sas_url;
                        allSpec.cas_url = allSpecRow.allspec_cas_url;
                        allSpec.catalogid = allSpecRow.allspec_catalogid;
                        allSpec.sdss_phase = allSpecRow.allspec_sdss_phase;
                        allSpec.survey = allSpecRow.allspec_survey;
                        allSpec.programname = allSpecRow.allspec_programname;
                        allSpec.observatory = allSpecRow.allspec_observatory;
                        allSpec.instrument = allSpecRow.allspec_instrument;
                        allSpec.coadd = allSpecRow.allspec_coadd;
                        allSpec.ifudsgn = allSpecRow.allspec_ifudsgn;
                        allSpec.fiberid = allSpecRow.allspec_fiberid;
                        allSpec.plate = allSpecRow.allspec_plate;
                        allSpec.fps_field = allSpecRow.allspec_fps_field;
                        allSpec.mjd = allSpecRow.allspec_mjd;
                        allSpec.version = allSpecRow.allspec_version;
                        allSpec.has_mwmStar = allSpecRow.has_mwmStar;

                        if (!String.IsNullOrEmpty(allSpec.specobjid))
                        {
                            allSpec.specdashUrl = globals.SpecdashUrlBase + "?catalog=sdss&specid=" + allSpec.specobjid;
                        }
                        else if (!String.IsNullOrEmpty(allSpec.visit_id))
                        {
                            allSpec.specdashUrl = globals.SpecdashUrlBase + "?catalog=sdss_apogee&specid=" + WebUtility.UrlEncode(allSpec.visit_id);
                        }
                        else if (!String.IsNullOrEmpty(allSpec.apogee_id))
                        {
                            allSpec.specdashUrl = globals.SpecdashUrlBase + "?catalog=sdss_apogee&specid=" + WebUtility.UrlEncode(allSpec.apogee_id);
                        }
                        else if (!String.IsNullOrEmpty(allSpec.mangaid))
                        {
                            allSpec.specdashUrl = globals.MarvinUrlBase + "galaxy/" + allSpec.mangaid;
                        }
                        
                        allSpecList.Add(allSpec);
                    }
                }

            }




        }
    }
}