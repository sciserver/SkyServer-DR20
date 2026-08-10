using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using SkyserverCore.Common;
using SkyserverCore.Models;
using SkyServerCore.Common;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using Microsoft.AspNetCore.WebUtilities;
using static System.Net.Mime.MediaTypeNames;
using System.Text.RegularExpressions;
using System.Buffers.Text;

namespace SkyserverCore.Controllers
{
    public class VisualToolsController : AuthController
    {
        Globals globals = new Globals();
        private static readonly HttpClient client = new HttpClient();

        private IConfiguration _configuration;

        public VisualToolsController(IConfiguration Configuration, IHttpClientFactory httpClientFactory)
            : base(httpClientFactory)
        {
            _configuration = Configuration;
        }

        [Route("[Controller]", Order = 1)]
        [Route("[Controller]/[action]", Order = 2)]
        [Route("/en/tools/chart/charthome.aspx", Order = 3)]
        public IActionResult Index(
            string id, string apid, string fieldId, string ra,
            string dec, string plateId, string mangaid, string run,
            string specId, string specObjId, string objId)
        {
            setAuth();

            SetMenuHrefs(
                id: id, apid: apid, fieldId: fieldId, ra: ra, dec: dec,
                plateId: plateId, mangaid: mangaid, run: run, spec: specId
            );

            return View();
        }

        [Route("/en/tools/chart/navi.aspx", Order = 1)]
        public RedirectResult naviRedirect()
        {
            return new RedirectResult(url: "~/VisualTools/navi" + Request.QueryString, permanent: true, preserveMethod: true);
        }

        [HttpGet]
        [Route("[Controller]/[action]", Order = 1)]
        public IActionResult navi(double? ra, double? dec, double? scale)
        {
            setAuth();
            //SetMenuHrefs();
            string queryString = Request.QueryString.Value;
            queryString += queryString.StartsWith("?") ? "" : "?";

            queryString += ra == null ? "&ra=" + globals.VisualRA : "";
            queryString += dec == null ? "&dec=" + globals.VisualDec : "";
            queryString += scale == null ? "&scale=" + globals.VisualScale : "";
            queryString += "&dr=" + globals.ReleaseNumber.ToString();
            queryString += "&embedded=true";
            ViewData["NavigateUrl"] = globals.NavigateUrl + queryString;
            //var dict = HttpUtility.ParseQueryString(Request.QueryString.Value);
            //var json = System.Text.Json.JsonSerializer.Serialize(dict.AllKeys.ToDictionary(k => k, k => dict[k]));
            return PartialView("navi");
        }

        [HttpGet]
        [Route("[Controller]/[action]", Order = 1)]
        public IActionResult navi2(double? ra, double? dec, double? scale)
        {
            setAuth();
            //SetMenuHrefs();
            string queryString = Request.QueryString.Value;
            queryString += queryString.StartsWith("?") ? "" : "?";

            queryString += ra == null ? "&ra=" + globals.VisualRA : "";
            queryString += dec == null ? "&dec=" + globals.VisualDec : "";
            queryString += scale == null ? "&scale=" + globals.VisualScale : "";
            queryString += "&dr=" + globals.ReleaseNumber.ToString();
            queryString += "&embedded=true";
            ViewData["NavigateUrl"] = globals.NavigateUrl + queryString;
            //var dict = HttpUtility.ParseQueryString(Request.QueryString.Value);
            //var json = System.Text.Json.JsonSerializer.Serialize(dict.AllKeys.ToDictionary(k => k, k => dict[k]));
            return PartialView("navi2");
        }

        [HttpGet]
        [Route("[Controller]/[action]", Order = 1)]
        public IActionResult navi1(double? ra, double? dec, double? scale, string opt, string name)
        {
            setAuth();
            SetMenuHrefs();
            ViewData["jpegUrl"] = globals.WSGetJpegUrl;
            ViewData["WSGetImage64"] = globals.WSGetImage64;
            ViewData["WSMetadataUrl"] = globals.WSMetadataUrl;
            ViewData["ExploreWS"] = globals.ExploreWS;
            ViewData["specImgUrl"] = globals.WSSpecImgUrl;
            ViewData["ra"] = ra ?? globals.VisualRA;
            ViewData["dec"] = dec ?? globals.VisualDec;
            ViewData["scale"] = scale ?? globals.VisualScale;
            ViewData["opt"] = opt;
            ViewData["Release"] = globals.Release;
            ViewData["name"] = name;
            ViewData["notebookUrl"] = $"{this.Url.Action("book", "VisualTools")}";
            ViewData["exploreBaseUrl"] = $"{this.Url.Action("obj", "VisualTools")}";
            ViewData["quickLookBaseUrl"] = $"{this.Url.Action("quickobj", "VisualTools")}";
            ViewData["NavigateUrl"] = $"{this.Url.Action("navi2", "VisualTools")}";



            string commonNameLookUpURL = "https://simbad.u-strasbg.fr/simbad/sim-script?script=";
            string script = "output console=off script=off\nformat object \"%D,%MAIN_ID,%COO(d;A,D),%DIST\"\nquery coo " + ViewData["ra"] + " " + ViewData["dec"] + " radius=0.5m";
            script = commonNameLookUpURL + Uri.EscapeUriString(script);
            ViewData["script"] = script;

            return PartialView("navi1");
        }

        [Route("[Controller]/explore/chartinfo", Order = 1)]
        [Route("/en/tools/chart/chartinfo.aspx", Order = 2)]
        [HttpGet]
        public IActionResult chartinfo(double? ra, double? dec, double? scale, int? height, int? width)
        {
            setAuth();
            SetMenuHrefs();
            ViewData["name"] = "chartinfo";
            ViewData["jpegUrl"] = globals.WSGetJpegUrl;
            ViewData["WSGetImage64"] = globals.WSGetImage64;
            ViewData["WSMetadataUrl"] = globals.WSMetadataUrl;
            ViewData["specImgUrl"] = globals.WSSpecImgUrl;
            ViewData["ra"] = ra ?? globals.VisualRA;
            ViewData["dec"] = dec ?? globals.VisualDec;
            ViewData["height"] = height ?? globals.VisualHeight;
            ViewData["width"] = width ?? globals.VisualWidth;
            ViewData["scale"] = scale ?? globals.VisualScale;
            ViewData["name"] = "navi";
            return PartialView("chartinfo");
        }

        public PartialViewResult PrintChart(string ra, string dec, string scale, string width, string height, string opt)
        {
            setAuth();
            SetMenuHrefs();
            Utilities util = new Utilities();
            float raInt = 0;
            float decInt = 0;
            float newscale = 0;
            float arcminwidth = 0;
            float arcminheight = 0;
            try
            {
                raInt = float.Parse(ra);
            }
            catch (FormatException)
            {
                Console.WriteLine($"Unable to parse '{ra}'");
            }
            try
            {
                decInt = float.Parse(dec);
            }
            catch (FormatException)
            {
                Console.WriteLine($"Unable to parse '{dec}'");
            }
            try
            {
                newscale = float.Parse(scale);
            }
            catch (FormatException)
            {
                Console.WriteLine($"Unable to parse '{newscale}'");
            }
            try
            {
                arcminwidth = float.Parse(width);
            }
            catch (FormatException)
            {
                Console.WriteLine($"Unable to parse '{arcminwidth}'");
            }
            try
            {
                arcminheight = float.Parse(height);
            }
            catch (FormatException)
            {
                Console.WriteLine($"Unable to parse '{arcminheight}'");
            }
            ViewData["dataReleaseNumber"] = globals.ReleaseNumber;
            ViewData["imageJpegUrl"] = globals.WSGetJpegUrl;
            ViewData["ra"] = util.hmsN(raInt).ToString();
            ViewData["dec"] = util.dmsN(decInt).ToString();
            ViewData["scale"] = util.fmt(newscale, 6, 3).ToString();
            ViewData["width"] = util.fmt(arcminwidth, 6, 2).ToString();
            ViewData["height"] = util.fmt(arcminheight, 6, 2).ToString();
            ViewData["opt"] = opt;
            return PartialView("PrintChart");
        }

        [HttpGet]
        [Route("[Controller]/[action]", Order = 1)]
        [Route("/en/tools/chart/book.aspx", Order = 2)]
        public async Task<IActionResult> book(string add = "", string del = "", string format = "")
        {
            setAuth();
            ViewData["name"] = "book";

            string cookieKey = "sdssbook";
            String objects = Request.Cookies[cookieKey] ?? "";
            CookieOptions options = new CookieOptions();
            options.Expires = new DateTime(3000, 1, 1);
            if (String.IsNullOrEmpty(objects))
                Response.Cookies.Append(cookieKey, "", options);

            if (!String.IsNullOrEmpty(del))
            {
                objects = deleteObjectFromBook(objects, del);
            }

            if (!String.IsNullOrEmpty(add))
            {
                objects = addObjectsToBook(objects, add);
            }

            Response.Cookies.Append(cookieKey, objects, options);


            String url = globals.WSMetadataUrl + "?query=notebook";
            String query = "&format=json&objids=" + WebUtility.UrlEncode(objects);
            ObjectTable[] objectsTable;
            using (var httpClient = _httpClientFactory.CreateClient())
            {
                using (var response = await httpClient.GetAsync(new Uri(url + query)))
                {
                    var responseString = await response.Content.ReadAsStringAsync();
                    objectsTable = JsonConvert.DeserializeObject<ObjectTable[]>(responseString);
                }
            }

            var model = new Book();
            model.ObjectTable = objectsTable[0];
            String paste = "";
            for (int i = 0; i < model.ObjectTable.Rows.Length; i++)
            {
                var obj = model.ObjectTable.Rows[i];
                obj.isapogee = !Decimal.TryParse(obj.objid, out decimal id);
                string qstring = obj.isapogee ? $"apid={obj.specobjid}" : $"ra={obj.ra}&dec={obj.dec}";
                obj.exploreLink = $"{this.Url.Action("obj", "VisualTools")}?" + qstring;
                obj.navigateLink = $"{this.Url.Action("navi", "VisualTools")}?ra={obj.ra}&dec={obj.dec}";
                obj.deleteLink = $"{this.Url.Action("book", "VisualTools")}?del={WebUtility.UrlEncode(obj.objid)}";
                obj.imageLink = globals.WSGetJpegUrl + $"?ra={obj.ra}&dec={obj.dec}&scale=0.2&width=200&height=200";
                qstring = obj.isapogee ? "catalog=sdss_apogee&specid=" : "catalog=sdss&specid=";
                obj.specdashLink = String.IsNullOrEmpty(obj.specobjid) ? "" : globals.SpecdashUrlBase + "?" + qstring + obj.specobjid;
                paste += obj.objid + " " + obj.ra.Substring(0, 8) + " " + obj.dec.Substring(0, 7) + "\n";


            }
            model.ObjectTable.clearLink = $"{this.Url.Action("book", "VisualTools")}?del=*";
            model.ObjectTable.imgListLink = $"{this.Url.Action("list", "VisualTools")}?paste=" + WebUtility.UrlEncode(paste);
            model.ObjectTable.downloadLinkCSV = url + "&format=csv&objids=" + WebUtility.UrlEncode(objects);
            model.ObjectTable.downloadLinkXML = url + "&format=xml&objids=" + WebUtility.UrlEncode(objects);
            model.ObjectTable.downloadLinkJSON = url + "&format=json&objids=" + WebUtility.UrlEncode(objects);
            model.ObjectTable.date = DateTime.Now.ToString();

            return PartialView("book", model);
        }


        protected string addObjectsToBook(string b, string v)
        {
            if (String.IsNullOrEmpty(b))
                return v;
            List<string> l = b.Split(',').ToList();
            if (l.Contains(v))
                return b;
            else
                return b + "," + v;
        }


        protected string deleteObjectFromBook(string b, string v)
        {
            if (v == "*") return "";
            string[] a = b.Split(',');
            for (var i = 0; i < a.Length; i++)
            {
                if (a[i] == v)
                {
                    List<string> l = a.ToList();
                    l.RemoveAt(i);
                    a = l.ToArray();
                    break;
                }
            }
            var s = "";
            for (var i = 0; i < a.Length; i++)
            {
                s += a[i];
                if (i < a.Length - 1) s += ",";
            }
            return s;
        }


        [Route("/en/tools/quicklook/summary.aspx", Order = 1)]
        public RedirectResult quickLookRedirect()
        {
            return new RedirectResult(url: "~/VisualTools/quickobj" + Request.QueryString, permanent: true, preserveMethod: true);
        }



        [Route("[Controller]/[action]", Order = 1)]
        public async Task<IActionResult> quickobj(string id = "", string apid = "", string ra = "", string dec = "",
            string mangaid = "", string sId = "", string objId = "", string objData = "", string spec = "", string specobjId = "",
            string plate = "", string mjd = "", string fiber = "", string run = "", string rerun = "", string camcol = "", string field = "")
        {
            setAuth();
            ViewData["name"] = "quickobj";

            var query = CreateQuery(id, apid, ra, dec, mangaid, sId, objId,
                objData, spec, specobjId, plate, mjd, fiber, run, rerun, camcol, field);

            query = "?query=LoadExplore&TaskName=Skyserver.QuickLook.Summary&" + query;

            List<QuickLookTable> quicklookTables;
            using (var httpClient = _httpClientFactory.CreateClient())
            {
                using (var response = await httpClient.GetAsync(new Uri(globals.ExploreWS + query)))
                {
                    var responseString = await response.Content.ReadAsStringAsync();
                    quicklookTables = JsonConvert.DeserializeObject<List<QuickLookTable>>(responseString);
                }
            }

            var model = new QuickObjModel();

            var objectInfo = quicklookTables.Where(x => x.TableName == "objectInfo").FirstOrDefault()?.Rows?.FirstOrDefault();
            if (objectInfo != null)
            {
                model.objId = objectInfo["objId"];
                model.specObjId = objectInfo["specObjId"];
                model.apid = objectInfo["apid"];
            }

            var quickLookMetaData = quicklookTables.Where(x => x.TableName == "QuickLookMetaData").FirstOrDefault()?.Rows?.FirstOrDefault();
            if (quickLookMetaData != null)
            {
                model.metaDataObjId = quickLookMetaData["objId"];
                model.metaDataSpecObjId = quickLookMetaData["specObjId"];
                model.ra = quickLookMetaData["ra"];
                model.dec = quickLookMetaData["dec"];

                model.mjd = quickLookMetaData["mjd"];
                model.plate = quickLookMetaData["plate"];
                model.plateId = quickLookMetaData["plateId"];
                model.fiberId = quickLookMetaData["fiberid"];
                model.fieldId = quickLookMetaData["fieldId"];

                model.run = quickLookMetaData["run"];
                model.rerun = quickLookMetaData["rerun"];
                model.camcol = quickLookMetaData["camcol"];
                model.field = quickLookMetaData["field"];

                model.u = quickLookMetaData["u"];
                model.g = quickLookMetaData["g"];
                model.r = quickLookMetaData["r"];
                model.i = quickLookMetaData["i"];
                model.z = quickLookMetaData["z"];
                model.err_u = quickLookMetaData["err_u"];
                model.err_g = quickLookMetaData["err_g"];
                model.err_r = quickLookMetaData["err_r"];
                model.err_i = quickLookMetaData["err_i"];
                model.err_z = quickLookMetaData["err_z"];
                model.otype = quickLookMetaData["otype"];
                model.spectralClass = quickLookMetaData["spectralClass"];
                model.flags = quickLookMetaData["flags"];
                model.redshift = quickLookMetaData["redshift"];
                model.run2d = quickLookMetaData["run2d"];
                model.name = Functions.SDSSname(model.ra, model.dec);
            }

            if (!string.IsNullOrEmpty(model.metaDataObjId))
                model.id = (long)Utilities.ParseId(model.metaDataObjId);

            if (!string.IsNullOrEmpty(model.metaDataSpecObjId))
                model.specId = Utilities.ParseSpecObjId(model.metaDataSpecObjId);

            model.spectrumLink = $"{globals.DasUrl}optical/spectrum/view?plateid={model.plate}&mjd={model.mjd}&fiberid={model.fiberId}&run2d={model.run2d}";
            model.csvLink = $"{globals.DasUrlBase}optical/spectrum/view/data/format=csv?plateid={model.plate}&mjd={model.mjd}&fiberid={model.fiberId}&reduction2d=v5_7_0";
            model.fitsLink = $"{globals.DasUrlBase}optical/spectrum/view/data/format=fits?plateid={model.plate}&mjd={model.mjd}&fiberid={model.fiberId}&reduction2d=v5_7_0";
            model.WSGetJpegUrl = globals.WSGetJpegUrl;
            model.flagsLink = $"{this.Url.Action("obj", "VisualTools")}?id={model.metaDataObjId}&spec={model.metaDataSpecObjId}";

            var badFlags = new List<string> {
                "NOPROFILE", "PEAKCENTER", "NOTCHECKED", "PSF_FLUX_INTERP", "SATURATED",
                "BAD_COUNTS_ERROR", "DEBLEND_NOPEAK", "INTERP_CENTER", "COSMIC_RAY"
            };
            if (model.otype == "STAR")
                badFlags.Add("EDGE");

            model.badPhotometry = false;
            if (model.flags == null || badFlags.Where(x => model.flags.Contains(x)).Any() || !model.flags.Contains("BINNED1"))
                model.badPhotometry = true;

            model.notebookLink = Url.Action("book", "VisualTools");
            model.saveToNotebookLink = $"{this.Url.Action("book", "VisualTools")}?add={model.objId}";
            SetMenuHrefs();
            ViewData["name"] = "quickobj";
            return PartialView("quickobj", model);
        }

        private string CreateQuery(string id = "", string apid = "", string ra = "", string dec = "",
            string mangaid = "", string sId = "", string objId = "", string objData = "", string spec = "", string specobjId = "",
            string plate = "", string mjd = "", string fiber = "", string run = "", string rerun = "", string camcol = "", string field = "", string sdssId = "")
        {
            var paramsDic = new Dictionary<string, string>() {
                { "id", id }, { "objId", objId }, { "sid", sId }, { "spec", spec },
                { "specobjId", specobjId }, { "apid", apid }, { "ra", ra }, { "dec", dec },
                { "plate", plate }, { "mjd", mjd }, { "fiber", fiber }, { "run", run },
                { "rerun", rerun }, { "camcol", camcol }, { "field", field },
                { "obj", objData }, { "mangaid", mangaid }, { "sdssId", sdssId}
            };

            var queryParams = string.Join('&',
                paramsDic.Where(x => !string.IsNullOrEmpty(x.Value))
                .Select(x => $"{x.Key}={x.Value}")
                .ToArray()
            );

            return string.IsNullOrEmpty(queryParams) ? "id=" + globals.ExploreDefault.ToString() : queryParams;
        }

        [Route("/en/tools/explore/summary.aspx", Order = 1)]
        public RedirectResult exploreRedirect()
        {
            return new RedirectResult(url: "~/VisualTools/explore/summary" + Request.QueryString, permanent: true, preserveMethod: true);
        }


        [Route("[Controller]/explore/summary", Order = 1)]
        [Route("[Controller]/[action]", Order = 2)]
        public async Task<IActionResult> obj(string id = "", string apid = "", string ra = "", string dec = "",
            string mangaid = "", string sId = "", string objId = "", string objData = "", string spec = "", string specobjId = "",
            string plate = "", string mjd = "", string fiber = "", string run = "", string rerun = "", string camcol = "", string field = "", string sdssId = "")
        {
            setAuth();
            ViewData["name"] = "obj";

            var queryParams = CreateQuery(id, apid, ra, dec, mangaid, sId, objId,
                objData, spec, specobjId, plate, mjd, fiber, run, rerun, camcol, field, sdssId);

            var query = "?query=LoadExplore&format=json&" + queryParams;

            var errMsg = "";

            List<SummaryTable> summaryTableList;
            using (var httpClient = _httpClientFactory.CreateClient())
            {
                var uri = globals.ExploreWS + query;
                using (var response = await httpClient.GetAsync(new Uri(uri)))
                {
                    var responseString = await response.Content.ReadAsStringAsync();
                    summaryTableList = JsonConvert.DeserializeObject<List<SummaryTable>>(responseString);
                }
            }
            if (string.IsNullOrEmpty(summaryTableList[0].Rows[0].objId) && string.IsNullOrEmpty(summaryTableList[0].Rows[0].specObjId) && string.IsNullOrEmpty(summaryTableList[0].Rows[0].apid) && string.IsNullOrEmpty(summaryTableList[0].Rows[0].mangaid))
            {
                errMsg = "The object corresponding to the specified input does not exist in the database or does not have SDSS imaging. Please try another object.";
            }

            var navi = new naviModel(summaryTableList);

            navi.errMsg = errMsg;
            navi.flagsLink = globals.SdssUrl + "algorithms/photo_flags_recommend.php";
            navi.WSGetJpegUrl = globals.WSGetJpegUrl;
            navi.DasUrl = globals.DasUrl;
            navi.SdssUrlBase = globals.SdssUrlBase;
            navi.MangaUrlBase = globals.MangaUrlBase;
            navi.MarvinUrlBase = globals.MarvinUrlBase;

            string spectrumName2 = navi.spec_file != null ? navi.spec_file.Replace(".fits", ".png").Replace("spec", "spec-image") : "";
            var split = spectrumName2.Split("-");
            var part1 = split.Length >= 4 ? split[2] : "";
            var part2 = split.Length >= 4 ? split[3] : "";
            var part3 = part1 != "" ? part1.Split("_")[0] : "";
            navi.spectrumLink2 = globals.SasBaseUrl + $"spectro/boss/redux/{navi.run2d}/images/{part3}/{navi.run2d}/{part3}/{part1}/{part1}-{part2}/{spectrumName2}";
            ViewData["specLink"] = !String.IsNullOrEmpty(navi.objId) ? $"/{globals.Release}/en/get/SpecById.ashx?id={navi.specId}" : navi.spectrumLink2;


            if (!String.IsNullOrEmpty(navi.apogee_field_name))
                navi.apogeeSpecImage = globals.ApogeeFitsLink + navi.apred_vers + "/stars/" + navi.apogee_telescope + "/" + navi.apogee_field_name + "/plots/" + HttpUtility.UrlEncode(navi.apogee_id) + ".png";
            else
            {
                string pngFile = String.IsNullOrEmpty(navi.apogee_file) ? "" : navi.apogee_file.Replace("fits", "png");
                navi.apogeeSpecImage = globals.ApogeeFitsLink + navi.apred_vers + "/stars/" + navi.apogee_telescope + "/" + navi.apogee_healpixgrp + "/" + navi.apogee_healpix + "/plots/" + pngFile;
            }

            navi.spectrumLink = globals.ApogeeSpectrumLink + "/stars?location_id=" + navi.location_id + "&apogee_id=" + navi.apogee_id + "&action=search";
            navi.fitsLink = navi.apogee_sas_url;// globals.ApogeeFitsLink + "/stars/" + navi.apogee_telescope + "/" + navi.apogee_field_name + "/apStar-dr17-" + HttpUtility.UrlEncode(navi.apogee_id) + ".fits";

            string commonNameLookUpURL = "https://simbad.u-strasbg.fr/simbad/sim-script?script=";
            string script = "output console=off script=off\nformat object \"%D,%MAIN_ID,%COO(d;A,D),%DIST\"\nquery coo " + navi.ra + " " + navi.dec + " radius=0.5m";
            script = commonNameLookUpURL + Uri.EscapeUriString(script);
            navi.LookUpCommonName = script;

            navi.linkQuery = $"{this.Url.Action("Explore-DisplayResults", "VisualTools")}?name=wiseLinkCrossId&description=wise_allsky&id={navi.masterId}";

            SetMenuHrefs(navi.masterId, apid, navi.fieldId, navi.ra, navi.dec, navi.plateID, navi.mangaid, navi.run, navi.specId);
            navi.notebookLink = Url.Action("book", "VisualTools");
            String notebookid = string.IsNullOrEmpty(navi.objId) ? navi.apstar_id : navi.objId;
            navi.saveToNotebookLink = string.IsNullOrEmpty(notebookid) ? "" : $"{this.Url.Action("book", "VisualTools")}?add={WebUtility.UrlEncode(notebookid)}";
            ViewData["baseApogeeSpectrumLink"] = globals.ApogeeSpectrumLink;

            if (!String.IsNullOrEmpty(navi.ra) && !String.IsNullOrEmpty(navi.dec))
                ViewData["closeupLink"] = globals.NavigateUrl + "closeup?ra=" + navi.ra.ToString() + "&dec=" + navi.dec.ToString() + "&scale=100";
            if (!String.IsNullOrEmpty(navi.apogee_ra) && !String.IsNullOrEmpty(navi.apogee_dec))
                ViewData["apogee_closeupLink"] = globals.NavigateUrl + "closeup?ra=" + navi.apogee_ra.ToString() + "&dec=" + navi.apogee_dec.ToString() + "&scale=0.2";

            ViewData["zoraBaseUrl"] = globals.ZoraUrlBase;
            ViewData["specdashBaseUrl"] = globals.SpecdashUrlBase;
            ViewData["marvinUrlBase"] = globals.MarvinUrlBase;
            ViewData["dataRelease"] = "DR" + globals.ReleaseNumber;


            return PartialView("obj", navi);
        }


        [Route("/en/tools/chart/list.aspx", Order = 1)]
        [Route("/en/tools/chart/listinfo.aspx", Order = 2)]
        public RedirectResult imageListRedirect()
        {
            return new RedirectResult(url: "~/VisualTools/list" + Request.QueryString, permanent: true, preserveMethod: true);
        }


        [Route("[Controller]/[action]", Order = 1)]
        public async Task<IActionResult> list(string paste = "", string query = "")
        {
            setAuth();
            SetMenuHrefs();
            listModel model = new listModel();
            model.doShowImagesImmediately = false;
            model.jpegUrl = globals.WSGetJpegUrl;
            model.listUrl = Url.Action("list");

            model.errorMessage = "";
            if (!string.IsNullOrWhiteSpace(query))
            {
                try
                {
                    string url = globals.SQLSearchWS + "?format=json&cmd=" + query;
                    using (var httpClient = _httpClientFactory.CreateClient())
                    {
                        using (var response = await httpClient.GetAsync(url))
                        {

                            var jsonStripeData = await response.Content.ReadAsStringAsync();
                            JArray jsonArray = JArray.Parse(jsonStripeData);
                            JArray dataArray = JArray.Parse(jsonArray[0]["Rows"].ToString());
                            StringBuilder sb = new StringBuilder("");
                            JObject jobject;
                            for (int i = 0; i < dataArray.Count; i++)
                            {
                                jobject = JObject.Parse(dataArray[i].ToString());
                                if (i == 0)
                                {
                                    if (jobject.Count == 2)
                                        sb.Append("ra dec");
                                    else
                                        sb.Append("name ra dec");
                                    sb.Append("\n");
                                }
                                int j = 0;
                                foreach (JProperty property in jobject.Properties())
                                {
                                    sb.Append(property.Value);
                                    if (j < jobject.Count - 1)
                                        sb.Append(" ");
                                    else
                                        sb.Append("\n");
                                    j++;
                                }

                            }
                            model.paste = sb.ToString();
                        }
                    }
                }
                catch (Exception ex)
                {
                    model.errorMessage = "Error running query.";
                    model.paste = paste;
                }
                model.query = query;
            }
            else
            {
                model.query = "SELECT TOP 2 specobjid as name, ra, dec FROM SpecObj";
                if (String.IsNullOrEmpty(paste))
                {
                    model.paste =
                      "name           ra        dec  \n"
                    + "274-51913-230  159.815  -0.655\n"
                    + "275-51910-275  161.051   0.152\n"
                    + "275-51910-525  161.739   0.893\n"
                    + "276-51909-19   164.090  -0.889\n"
                    + "278-51900-39   168.470   0.004\n"

                    + "278-51900-112  168.092  -0.255\n"
                    + "278-51900-225  167.091  -0.216\n"
                    + "278-51900-430  167.114   0.249\n"
                    + "279-51984-456  168.956   0.860\n"
                    + "279-51984-520  169.472  -0.007\n"

                    + "281-51614-230 171.109  -0.427\n"
                    + "282-51658-167 173.898  -0.585\n"
                    + "285-51930-309 178.908  -0.771\n"
                    + "286-51999-359 180.271   0.114\n"
                    + "288-52000-173 184.837  -0.242\n"

                    + "349-51699-582 255.537  64.206\n"
                    + "353-51703-328 255.737  60.563\n"
                    + "353-51703-365 256.157  60.585\n"
                    + "355-51788-167 258.984  57.238\n"
                    + "355-51788-563 260.121  58.797\n"

                    + "358-51818-349 260.930  57.007\n"
                    + "387-51791-72    0.744  0.142\n"
                    + "389-51795-481   3.874  0.640\n"
                    + "390-51900-196   5.183 -0.440\n"
                    + "390-51900-464   5.432  0.296";
                }
                else
                {
                    model.paste = paste;
                    model.doShowImagesImmediately = true;
                }
            }
            return PartialView("list", model);
        }

        public IActionResult listinfo()
        {
            setAuth();
            SetMenuHrefs();
            return PartialView("listinfo");
        }

        public PartialViewResult ShowNearest()
        {
            setAuth();
            SetMenuHrefs();
            ViewData["jpegUrl"] = globals.WSGetJpegUrl;
            ViewData["saveToNotebookLink"] = "";
            return PartialView("ShowNearest");
        }

        [ActionName("Explore-FitsImg")]
        [Route("[Controller]/explore/fitsimg", Order = 1)]
        [Route("en/tools/explore/fitsimg.aspx", Order = 2)]
        public async Task<IActionResult> FitsImg(string fieldId)
        {
            setAuth();
            ViewData["name"] = "Fits";
            String url = globals.ExploreWS + "?format=json&fieldId=" + fieldId + "&query=fitsimg&TaskName=Skyserver.Explore.FitsImg";
            List<String> hrefsCf = new List<String>();
            using (var httpClient = _httpClientFactory.CreateClient())
            {
                using (var response = await httpClient.GetAsync(url))
                {

                    var jsonStripeData = await response.Content.ReadAsStringAsync();
                    JArray jsonArray = JArray.Parse(jsonStripeData);
                    JArray dataArray = JArray.Parse(jsonArray[0]["Rows"].ToString());
                    JObject jobject = JObject.Parse(dataArray[0].ToString());
                    foreach (JProperty property in jobject.Properties())
                    {
                        hrefsCf.Add(property.Value.ToString());
                    }
                }
            }
            ViewData["DasUrl"] = globals.DasUrl;
            ViewData["Release"] = globals.Release;
            ViewData["hrefsCf"] = hrefsCf;
            return PartialView("Explore-FitsImg");
        }

        [ActionName("Explore-OtherObservations")]
        [Route("[Controller]/explore/matches", Order = 1)]
        [Route("en/tools/explore/matches.aspx", Order = 2)]
        public async Task<IActionResult> OtherObservations(
            string id, string apid, string fieldId,
            string ra, string dec, string plateId, string mangaid)
        {
            setAuth();
            SetMenuHrefs(id: id, apid: apid, fieldId: fieldId, ra: ra, dec: dec, plateId: plateId, mangaid: mangaid);
            ViewData["name"] = "OtherObservations";

            string query = "?id=" + id + "&query=Matches&TaskName=Skyserver.Explore.Matches";

            OtherObservationsTable[] otherObservationsTables;
            using (var httpClient = _httpClientFactory.CreateClient())
            {
                using (var response = await httpClient.GetAsync(new Uri(globals.ExploreWS + query)))
                {
                    var responseString = await response.Content.ReadAsStringAsync();
                    otherObservationsTables = JsonConvert.DeserializeObject<OtherObservationsTable[]>(responseString);
                }
            }
            var model = new OtherObservationsModel
            {
                OtherObservationsTable = new Dictionary<string, OtherObservationsRow[]>(
                    otherObservationsTables.Select(x => new KeyValuePair<string, OtherObservationsRow[]>(x.TableName, x.Rows)).ToArray()
                )
            };

            return PartialView("Explore-OtherObservations", model);
        }

        [ActionName("Explore-Neighbors")]
        [Route("[Controller]/explore/neighbors", Order = 1)]
        [Route("en/tools/explore/neighbors.aspx", Order = 2)]
        public async Task<IActionResult> Neighbors(
            string id, string apid, string fieldId,
            string ra, string dec, string plateId, string mangaid)
        {
            setAuth();
            SetMenuHrefs(id: id, apid: apid, fieldId: fieldId, ra: ra, dec: dec, plateId: plateId, mangaid: mangaid);
            ViewData["name"] = "Neighbors";

            var query = "?id=" + id + "&query=Neighbors&TaskName=Skyserver.Explore.Neighbors";

            NeighborTable[] neighborTables;
            using (var httpClient = _httpClientFactory.CreateClient())
            {
                using (var response = await httpClient.GetAsync(new Uri(globals.ExploreWS + query)))
                {
                    var responseString = await response.Content.ReadAsStringAsync();
                    neighborTables = JsonConvert.DeserializeObject<NeighborTable[]>(responseString);
                }
            }
            var model = new NeighborModel
            {
                NeighborTable = new Dictionary<string, NeighborRow[]>(
                    neighborTables.Select(x => new KeyValuePair<string, NeighborRow[]>(x.TableName, x.Rows)).ToArray()
                )
            };

            return PartialView("Explore-Neighbors", model);
        }

        [ActionName("Explore-GalaxyZoo")]
        [Route("[Controller]/explore/galaxyzoo", Order = 1)]
        [Route("en/tools/explore/galaxyzoo.aspx", Order = 2)]
        public async Task<IActionResult> GalaxyZoo(
            string id, string apid, string fieldId,
            string ra, string dec, string plateId, string mangaid)
        {
            setAuth();
            var allId = SetMenuHrefs(id: id, apid: apid, fieldId: fieldId, ra: ra, dec: dec, plateId: plateId, mangaid: mangaid);
            ViewData["name"] = "GalaxyZoo";

            string query = "?id=" + id + "&query=GalaxyZoo&TaskName=Skyserver.Explore.Galaxyzoo";

            GalaxyZooTable[] GalaxyZooTables;
            using (var httpClient = _httpClientFactory.CreateClient())
            {
                using (var response = await httpClient.GetAsync(new Uri(globals.ExploreWS + query)))
                {
                    var responseString = await response.Content.ReadAsStringAsync();
                    GalaxyZooTables = JsonConvert.DeserializeObject<GalaxyZooTable[]>(responseString);
                }
            }
            var model = new GalaxyZooModel
            {
                GalaxyZooTables = new Dictionary<string, GalaxyZooRow[]>(
                    GalaxyZooTables.Select(x => new KeyValuePair<string, GalaxyZooRow[]>(x.TableName, x.Rows)).ToArray()
                ),
                zooSpec = $"{this.Url.Action("Explore-DisplayResults", "VisualTools")}?name=zooSpec&{allId}",
                zooNoSpec = $"{this.Url.Action("Explore-DisplayResults", "VisualTools")}?name=zooNoSpec&{allId}",
                zooConfidence = $"{this.Url.Action("Explore-DisplayResults", "VisualTools")}?name=zooConfidence&{allId}",
                zooMirrorBias = $"{this.Url.Action("Explore-DisplayResults", "VisualTools")}?name=zooMirrorBias&{allId}",
                zooMonochromeBias = $"{this.Url.Action("Explore-DisplayResults", "VisualTools")}?name=zooMonochromeBias&{allId}",
                zoo2MainSpecz = $"{this.Url.Action("Explore-DisplayResults", "VisualTools")}?name=zoo2MainSpecz&{allId}",
                zoo2MainPhotoz = $"{this.Url.Action("Explore-DisplayResults", "VisualTools")}?name=zoo2MainPhotoz&{allId}",
                zoo2Stripe82Normal = $"{this.Url.Action("Explore-DisplayResults", "VisualTools")}?name=zoo2Stripe82Normal&{allId}",
                zoo2Stripe82Coadd1 = $"{this.Url.Action("Explore-DisplayResults", "VisualTools")}?name=zoo2Stripe82Coadd1&{allId}",
                zoo2Stripe82Coadd2 = $"{this.Url.Action("Explore-DisplayResults", "VisualTools")}?name=zoo2Stripe82Coadd2&{allId}",

            };

            return PartialView("Explore-GalaxyZoo", model);
        }

        [ActionName("Explore-DisplayResults")]
        [Route("[Controller]/explore/displayresults", Order = 1)]
        [Route("en/tools/explore/displayresults.aspx", Order = 2)]
        public async Task<IActionResult> DisplayResults(
            string id, string spec, string apid, string fieldId,
            string ra, string dec, string plateId, string mangaid,
            string name, string description)
        {
            setAuth();
            string allId = SetMenuHrefs(id: id, apid: apid, fieldId: fieldId, ra: ra, dec: dec, plateId: plateId, mangaid: mangaid);
            apid = HttpUtility.UrlEncode(apid);

            string URIparams = "?id=" + id + "&spec=" + spec + "&apid=" + apid + "&fieldId=" + fieldId + "&query=" + name + "&TaskName=Skyserver.Explore.DisplayResults." + name;

            string pageName;
            if (name.EndsWith("Query"))
                pageName = name.Substring(0, name.Length - 5);
            else
                pageName = name;

            if (String.IsNullOrEmpty(description))
                description = pageName;

            var model = new DisplayResultsModel();
            using (var httpClient = _httpClientFactory.CreateClient())
            {
                using (var response = await httpClient.GetAsync(new Uri(globals.ExploreWS + URIparams)))
                {
                    var responseString = await response.Content.ReadAsStringAsync();
                    // Remove irrelevant parts of the json
                    responseString = responseString.Split('[', ']')[2];
                    if (!string.IsNullOrEmpty(responseString))
                    {
                        responseString = responseString.Remove(responseString.IndexOf('}')) + "}";
                        model.Table = JsonConvert.DeserializeObject<Dictionary<string, string>>(responseString);
                    }
                }
            }

            model.logoHref = $"{this.Url.Action("browser", "MoreTools")}?table={description}&{allId}";
            model.name = description;
            if (name == "SpecObjQuery")
                model.max_width = "200px";

            return PartialView("Explore-DisplayResults", model);
        }

        [ActionName("Explore-FitParameters")]
        [Route("[Controller]/explore/fitparameters", Order = 1)]
        [Route("en/tools/explore/parameters.aspx", Order = 2)]
        public async Task<IActionResult> FitParameters(
            string id, string spec, string apid, string fieldId,
            string ra, string dec, string plateId, string mangaid)
        {
            setAuth();
            SetMenuHrefs(
                id: id, apid: apid, fieldId: fieldId, ra: ra, dec: dec, plateId: plateId, mangaid: mangaid);

            var model = new FitParametersModel();
            try
            {
                if (!string.IsNullOrEmpty(spec))
                {
                    var specId = Utilities.ParseSpecObjId(spec);
                    string URIparams = "?spec=" + specId + "&query=SpecFitParameters&TaskName=Skyserver.Explore.Parameters";

                    model.Tables = new Dictionary<string, Dictionary<string, string>>();
                    using (var httpClient = _httpClientFactory.CreateClient())
                    {
                        using (var response = await httpClient.GetAsync(new Uri(globals.ExploreWS + URIparams)))
                        {
                            var responseString = await response.Content.ReadAsStringAsync();
                            var tables = responseString.Trim('[', ']').Split("},");
                            foreach (var table in tables)
                            {
                                var tableName = table.Remove(table.IndexOf('['));
                                tableName = tableName.Split('"', StringSplitOptions.RemoveEmptyEntries)[3];

                                var tableRows = table.Substring(table.IndexOf('[') + 1);
                                tableRows = tableRows.Remove(tableRows.LastIndexOf(']'));
                                var rows = JsonConvert.DeserializeObject<Dictionary<string, string>>(tableRows);

                                model.Tables.Add(tableName, rows);
                            }
                        }
                    }
                    //Session["SpecFitParameters"] = SpecFitParameters;
                }
            }
            catch
            {
                // Could not parse, so leave null
            }
            //getQueries();
            ViewData["Release"] = globals.Release.ToLower();
            return PartialView("Explore-FitParameters", model);
        }

        [Route("[Controller]/explore/allspectra", Order = 1)]
        [Route("en/tools/explore/allspec.aspx", Order = 2)]
        [ActionName("Explore-AllSpectra")]
        public async Task<IActionResult> AllSpectra(
            string id, string spec, string apid, string fieldId,
            string ra, string dec, string plateId, string mangaid)
        {
            setAuth();
            SetMenuHrefs(id: id, apid: apid, fieldId: fieldId, ra: ra, dec: dec, plateId: plateId, mangaid: mangaid);

            var query = "?id=" + id + "&sid=" + spec + "&query=AllSpec&TaskName=Skyserver.Explore.Allspec";

            AllSpectraTable[] allSpectraTables;
            using (var httpClient = _httpClientFactory.CreateClient())
            {
                using (var response = await httpClient.GetAsync(new Uri(globals.ExploreWS + query)))
                {
                    var responseString = await response.Content.ReadAsStringAsync();
                    allSpectraTables = JsonConvert.DeserializeObject<AllSpectraTable[]>(responseString);
                }
            }
            var model = new AllSpectraModel
            {
                ObjectSpectra = allSpectraTables.Where(x => x.TableName == "AllSpec1").FirstOrDefault(),
                FluxMatchedSpectra = allSpectraTables.Where(x => x.TableName == "AllSpec2").FirstOrDefault(),
                SpallSpectra = allSpectraTables.Where(x => x.TableName == "AllSpec3").FirstOrDefault(),
            };

            return PartialView("Explore-AllSpectra", model);
        }

        [ActionName("Explore-FitsSpec")]
        [Route("[Controller]/explore/fitsspec", Order = 1)]
        [Route("en/tools/explore/fitsspec.aspx", Order = 2)]
        public async Task<ActionResult> FitsSpec(string id, string spec, string apid)
        {
            setAuth();
            SetMenuHrefs(id: id, apid: apid);

            String url = globals.ExploreWS + "?format=json&spec=" + spec + "&query=fitsspec&TaskName=Skyserver.Explore.FitsSpec";
            using (var httpClient = _httpClientFactory.CreateClient())
            {
                using (var response = await httpClient.GetAsync(url))
                {
                    var jsonStripeData = await response.Content.ReadAsStringAsync();
                    JArray jsonArray = JArray.Parse(jsonStripeData);
                    JArray dataArray = JArray.Parse(jsonArray[0]["Rows"].ToString());
                    var jobject = JObject.Parse(dataArray[0].ToString());
                    ViewData["FitsSpecURL"] = jobject["Column1"].ToString();
                }
            }
            ViewData["Release"] = globals.Release;
            return PartialView("Explore-FitsSpec");
        }

        [ActionName("Explore-Plate")]
        [Route("[Controller]/explore/plate", Order = 1)]
        [Route("en/tools/explore/plate.aspx", Order = 2)]
        public async Task<IActionResult> Plate(
            string id, string sId, string apid, string spec, string plateId)
        {
            setAuth();
            SetMenuHrefs(id: id, apid: apid, plateId: plateId);

            var plate = Utilities.ParseId(plateId);

            var query = "?plateId=" + plate.ToString() + "&query=Plate&TaskName=Skyserver.Explore.Plate";

            ExplorePlateTable[] plateTable;
            using (var httpClient = _httpClientFactory.CreateClient())
            {
                using (var response = await httpClient.GetAsync(new Uri(globals.ExploreWS + query)))
                {
                    var responseString = await response.Content.ReadAsStringAsync();
                    plateTable = JsonConvert.DeserializeObject<ExplorePlateTable[]>(responseString);
                }
            }

            var model = new ExplorePlateModel();
            model.PlateData = plateTable.Where(x => x.TableName == "Plate").Select(x => x.Rows).FirstOrDefault().FirstOrDefault();
            model.PlateShows = new List<PlateShow>();
            foreach (var plateShow in plateTable.Where(x => x.TableName == "PlateShow").FirstOrDefault().Rows)
            {
                model.PlateShows.Add(
                    new PlateShow
                    {
                        fiberId = plateShow.fiberId,
                        name = plateShow.name,
                        specObjId = plateShow.specObjId,
                        z = plateShow.z
                    }
                );
            }

            return PartialView("Explore-Plate", model);
        }

        public string SetMenuHrefs(
            string id = null, string apid = null, string fieldId = null,
            string ra = null, string dec = null, string plateId = null, string mangaid = null,
            string run = null, string spec = null)
        {
            var hrefs = new HRefs();

            string allId = "id=" + id + "&spec=" + spec + "&apid=" + apid + "&fieldId=" + fieldId + "&ra=" + ra + "&dec=" + dec + "&plateId=" + plateId + "&mangaid=" + mangaid;

            // id is the decimal representation; objId is the hex representation.
            hrefs.Summary = $"{this.Url.Action("obj", "VisualTools")}?{allId}";

            hrefs.PhotoObj = $"{this.Url.Action("Explore-DisplayResults", "VisualTools")}?name=PhotoObjQuery&{allId}";
            hrefs.PhotoTag = $"{this.Url.Action("Explore-DisplayResults", "VisualTools")}?name=PhotoTagQuery&{allId}";
            hrefs.Field = $"{this.Url.Action("Explore-DisplayResults", "VisualTools")}?name=FieldQuery&{allId}";
            hrefs.Frame = $"{this.Url.Action("Explore-DisplayResults", "VisualTools")}?name=FrameQuery&{allId}";

            if (globals.ReleaseNumber >= 8)
            {
                hrefs.Galaxyzoo = $"{this.Url.Action("Explore-GalaxyZoo", "VisualTools")}?{allId}";
            }

            if (globals.ReleaseNumber > 4)
            {
                hrefs.PhotoZ = $"{this.Url.Action("Explore-DisplayResults", "VisualTools")}?name=PhotoZ&{allId}";
            }

            hrefs.Matches = $"{this.Url.Action("Explore-OtherObservations", "VisualTools")}?{allId}";
            hrefs.Neighbors = $"{this.Url.Action("Explore-Neighbors", "VisualTools")}?{allId}";
            hrefs.Chart = $"{this.Url.Action("chartinfo", "VisualTools")}?ra={ra}&dev={dec}&scale=0.4&height-512&width=512";
            //hrefs.Navigate = "javascript:gotonavi(" + ra + "," + dec + ");";
            //hrefs.SaveBook = "javascript:saveBook(\"" + objId + "\");check.show();";
            //hrefs.SaveBook = "javascript:document.getElementById(\"check2\").style.display=\"inline\";saveBook(\"" + objId + "\");";
            //hrefs.ShowBook = "javascript:showNotes();";

            hrefs.FITS = $"{this.Url.Action("Explore-FitsImg", "VisualTools")}?{allId}";

            hrefs.NED = "http://nedwww.ipac.caltech.edu/cgi-bin/nph-objsearch?search_type=Near+Position+Search"
                      + "&in_csys=Equatorial&in_equinox=J2000.0&obj_sort=Distance+to+search+center"
                      + "&lon=" + (!string.IsNullOrEmpty(ra) ? (Math.Round(double.Parse(ra), 7).ToString() + "d") : "")
                      + "&lat=" + (!string.IsNullOrEmpty(dec) ? (Math.Round(double.Parse(dec), 7).ToString() + "d") : "") + "&radius=1.0";

            string hmsRA;
            hmsRA = Functions.hmsPad(double.Parse(ra ?? "0")).Replace(" ", "+");

            string dmsDec;
            dmsDec = Functions.dmsPad(double.Parse(dec ?? "0"));
            if (double.Parse(dec ?? "0") >= 0)
                dmsDec = dmsDec.Replace("+", "%2B");

            dmsDec = dmsDec.Replace(" ", "+");

            hrefs.SIMBAD = "https://simbad.u-strasbg.fr/simbad/sim-coo?Coord=" + hmsRA + "+" + dmsDec + "&NbIdent=1"
                                + "&Radius=1.0&Radius.unit=arcmin&CooFrame=FK5&CooEpoch=2000&CooEqui=2000"
                                + "&output.max=all&o.catall=on&output.mesdisp=N&Bibyear1=1983&Bibyear2=2005"
                                + "&Frame1=FK5&Frame2=FK4&Frame3=G&Equi1=2000.0&Equi2=1950.0&Equi3=2000.0"
                                + "&Epoch1=2000.0&Epoch2=1950.0&Epoch3=2000.0";

            hrefs.ADS = "http://adsabs.harvard.edu/cgi-bin/nph-abs_connect?db_key=AST&sim_query=YES&aut_xct=NO&aut_logic=OR"
                                    + "&obj_logic=OR&author=&object=" + hmsRA + "+" + dmsDec + "&start_mon=&start_year=&end_mon="
                                    + "&end_year=&ttl_logic=OR&title=&txt_logic=OR&text=&nr_to_return=100&start_nr=1"
                                    + "&start_entry_day=&start_entry_mon=&start_entry_year=&min_score=&jou_pick=ALL"
                                    + "&ref_stems=&data_and=ALL&group_and=ALL&sort=SCORE&aut_syn=YES&ttl_syn=YES"
                                    + "&txt_syn=YES&aut_wt=1.0&obj_wt=1.0&ttl_wt=0.3&txt_wt=3.0&aut_wgt=YES&obj_wgt=YES"
                                    + "&ttl_wgt=YES&txt_wgt=YES&ttl_sco=YES&txt_sco=YES&version=1";

            //hrefs.Print = "framePrint();";
            hrefs.AllSpec = $"{this.Url.Action("Explore-AllSpectra", "VisualTools")}?{allId}";

            if (spec != null)
            {
                if (String.IsNullOrEmpty(id))
                    hrefs.SpecObj = $"{this.Url.Action("Explore-DisplayResults", "VisualTools")}?name=Spall&{allId}";
                else
                    hrefs.SpecObj = $"{this.Url.Action("Explore-DisplayResults", "VisualTools")}?name=SpecObjQuery&{allId}";
                hrefs.sppLines = $"{this.Url.Action("Explore-DisplayResults", "VisualTools")}?name=sppLinesQuery&{allId}";
                hrefs.sppParams = $"{this.Url.Action("Explore-DisplayResults", "VisualTools")}?name=sppParamsQuery&{allId}";
                hrefs.galSpecLine = $"{this.Url.Action("Explore-DisplayResults", "VisualTools")}?name=galSpecLineQuery&{allId}";
                hrefs.galSpecIndx = $"{this.Url.Action("Explore-DisplayResults", "VisualTools")}?name=galSpecIndxQuery&{allId}";
                hrefs.galSpecInfo = $"{this.Url.Action("Explore-DisplayResults", "VisualTools")}?name=galSpecInfoQuery&{allId}";

                hrefs.Plate = $"{this.Url.Action("Explore-Plate", "VisualTools")}?&name=Plate&{allId}";

                //hrefs.Spectrum = "../../get/SpecById.ashx?ID=" + specId;

                hrefs.SpecFITS = $"{this.Url.Action("Explore-FitsSpec", "VisualTools")}?{allId}";

                if (globals.ReleaseNumber >= 8)
                {
                    hrefs.theParameters = $"{this.Url.Action("Explore-FitParameters", "VisualTools")}?{allId}";
                    hrefs.stellarMassStarformingPort = $"{this.Url.Action("Explore-DisplayResults", "VisualTools")}?name=stellarMassStarformingPortQuery&{allId}";
                    hrefs.stellarMassPassivePort = $"{this.Url.Action("Explore-DisplayResults", "VisualTools")}?name=stellarMassPassivePortQuery&{allId}";
                    hrefs.emissionLinesPort = $"{this.Url.Action("Explore-DisplayResults", "VisualTools")}?name=emissionLinesPortQuery&{allId}";
                    hrefs.stellarMassPCAWiscBC03 = $"{this.Url.Action("Explore-DisplayResults", "VisualTools")}?name=stellarMassPCAWiscBC03Query&{allId}";
                    hrefs.stellarMassPCAWiscM11 = $"{this.Url.Action("Explore-DisplayResults", "VisualTools")}?name=stellarMassPCAWiscM11Query&{allId}";
                }
                if (globals.ReleaseNumber >= 10)
                {
                    hrefs.stellarMassFSPSGranEarlyDust = $"{this.Url.Action("Explore-DisplayResults", "VisualTools")}?name=stellarMassFSPSGranEarlyDust&{allId}";
                    hrefs.stellarMassFSPSGranEarlyNoDust = $"{this.Url.Action("Explore-DisplayResults", "VisualTools")}?name=stellarMassFSPSGranEarlyNoDust&{allId}";
                    hrefs.stellarMassFSPSGranWideDust = $"{this.Url.Action("Explore-DisplayResults", "VisualTools")}?name=stellarMassFSPSGranWideDust&{allId}";
                    hrefs.stellarMassFSPSGranWideNoDust = $"{this.Url.Action("Explore-DisplayResults", "VisualTools")}?name=stellarMassFSPSGranWideNoDust&{allId}";
                }
            }
            if (apid != null && !String.IsNullOrEmpty(apid))
            {
                hrefs.apogeeStar = $"{this.Url.Action("Explore-DisplayResults", "VisualTools")}?name=apogeeStar&{allId}";
                hrefs.aspcapStar = $"{this.Url.Action("Explore-DisplayResults", "VisualTools")}?name=aspcapStar&{allId}";
            }

            ViewBag.hrefs = hrefs;
            return allId;
        }
        public class HRefs
        {
            public String PhotoZ = "none.htm";
            public String PhotozRF = "none.htm";
            public String Sid = "none.htm";
            public String Summary = "none.htm";

            public String PhotoObj = "none.htm";
            public String PhotoTag = "none.htm";
            public String Matches = "none.htm";
            public String Field = "none.htm";
            public String Frame = "none.htm";
            public String Neighbors = "none.htm";
            public String Chart = "none.htm";
            public String Navigate = "none.htm";
            public String FITS = "none.htm";
            public String Galaxyzoo = "none.htm";
            public String SpecObj = "none.htm";
            public String AllSpec = "none.htm";
            public String sppLines = "none.htm";
            public String galSpecLine = "none.htm";
            public String galSpecIndx = "none.htm";
            public String galSpecInfo = "none.htm";
            public String emissionLinesPort = "none.htm";

            public String theParameters = "none.htm";
            public String sppParams = "none.htm";
            public String stellarMassStarformingPort = "none.htm";
            public String stellarMassPassivePort = "none.htm";
            public String stellarMassPCAWiscBC03 = "none.htm";
            public String stellarMassPCAWiscM11 = "none.htm";
            public String stellarMassFSPSGranEarlyDust = "none.htm";
            public String stellarMassFSPSGranEarlyNoDust = "none.htm";
            public String stellarMassFSPSGranWideDust = "none.htm";
            public String stellarMassFSPSGranWideNoDust = "none.htm";

            public String apogeeStar = "none.htm";
            public String apogeeVisit = "none.htm";
            public String apogeePlate = "none.htm";
            public String aspcapStar = "none.htm";

            public String Spectrum = "none.htm";
            public String Plate = "none.htm";
            public String SpecFITS = "none.htm";
            public String NED = "none.htm";
            public String SIMBAD = "none.htm";
            public String ADS = "none.htm";
            public String ShowBook = "none.htm";
            public String SaveBook = "none.htm";
            public String Print = "none.htm";
        }

    }
}