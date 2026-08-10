using HtmlAgilityPack;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.CodeAnalysis;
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
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;

namespace SkyserverCore.Controllers
{
    public class MoreToolsController : AuthController
    {
        Globals globals = new Globals();
        private static readonly HttpClient client = new HttpClient();

        private IConfiguration _configuration;
        private readonly ITreeviewControl _treeviewControl;
        private readonly string TreeViewDataKey = "TreeViewData";
        private readonly string TreeViewOpenNodes = "TreeViewOpenNodes";
        private readonly ResponseREST rs;
        private Utilities utils = new Utilities();
        private const string SIMBAD_BASE_URL = "http://simbad.u-strasbg.fr/simbad/sim-script?script=";

        public MoreToolsController(IConfiguration Configuration, ITreeviewControl treeViewControl, IHttpClientFactory httpClientFactory)
            : base(httpClientFactory)
        {
            _configuration = Configuration;
            _treeviewControl = treeViewControl;
            rs = new ResponseREST(httpClientFactory);
        }

        public IActionResult Index()
        {
            setAuth();
            return View();
        }

        [Route("[Controller]/[action]", Order = 1)]
        [Route("/en/tools/search/UserHistory.aspx", Order = 2)]
        public IActionResult UserHistory()
        {
            setAuth();

            ViewData["authURL"] = globals.AuthenticationURL_Login;
            ViewData["userHistoryUrl"] = globals.UserHistoryWS;
            ViewData["doShowAllHistory"] = globals.doShowAllHistory;
            ViewData["topRowsDefault"] = globals.topRowsDefault;

            return PartialView("UserHistory");
        }

        [Route("[Controller]/[action]", Order = 1)]
        [Route("/en/tools/scroll/scrollhome.aspx", Order = 2)]
        public async Task<IActionResult> scrollhome()
        {
            setAuth();
            ViewData["getCodecUrl"] = globals.WSGetCodecUrl;

            var scrollSkyRuns = new List<ScrollSkyRun>();

            var httpClient = _httpClientFactory.CreateClient();
            using (var response = await httpClient.GetAsync(new Uri(globals.WSMetadataUrl + "?format=json&query=runs2")))
            {
                var responseString = await response.Content.ReadAsStringAsync();
                var responseObject = JsonConvert.DeserializeObject<List<ScrollSkyTable>>(responseString);
                scrollSkyRuns = responseObject.First().Rows.ToList();
            }

            var runs = new ScrollSkyModel();

            foreach (var ssrun in scrollSkyRuns)
            {
                while (runs.ScrollSkyRow.Count <= ssrun.stripe)
                    runs.ScrollSkyRow.Add(new List<ScrollSkyCell>());
                runs.ScrollSkyRow[ssrun.stripe].Add(new ScrollSkyCell() { run = ssrun.run });
            }
            return PartialView("scrollhome", runs);
        }


        [Route("/en/help/browser/browser.aspx")]
        [Produces("text/html")]
        public virtual ContentResult browserRedirect()
        {
            return Content("<html><script>window.location.href=window.location.href.replace('#', '?').replace('/en/help/browser/browser.aspx', '/MoreTools/browser')</script></html>", "text/html");
        }


        [Route("[Controller]/[action]", Order = 1)]
        public async Task<IActionResult> browser(BrowserModel model)
        {
            setAuth();
            // this will parse the old history client-side parameter.
            if (model.history != null)
            {
                String[] parts = model.history.Split(" ");

                switch (parts[2].ToUpper())
                {
                    case "U":
                        model.table = parts[0] == "shortdescr" ? null : parts[1];
                        break;
                    case "V":
                        model.view = parts[0] == "shortdescr" ? null : parts[1];
                        break;
                    case "F":
                        model.function = parts[0] == "shortdescr" ? null : parts[1];
                        break;
                    case "P":
                        model.procedure = parts[0] == "shortdescr" ? null : parts[1];
                        break;
                    case "C":
                        model.constant = parts[0] == "shortdescr" ? null : parts[1];
                        break;
                    case "I":
                        model.index = parts[0] == "shortdescr" ? null : parts[1];
                        break;
                    case "E":
                        model.enums = parts[0] == "shortdescr" ? null : parts[1];
                        break;
                    default:
                        break;
                }
            }

            var treeViewData = await _treeviewControl.GetSchemaBrowserList();
            ViewData[TreeViewDataKey] = JsonConvert.SerializeObject(treeViewData);
            ViewData["SQLSearchWS"] = globals.SQLSearchWS;
            HttpContext.Session.SetString(TreeViewDataKey, JsonConvert.SerializeObject(treeViewData));
            return PartialView("browser", model);
        }

        [Route("[Controller]/[action]", Order = 1)]
        [Route("/en/tools/getimg/getimghome.aspx", Order = 2)]
        public IActionResult getimghome()
        {
            setAuth();
            return PartialView("getimghome");
        }

        [Route("[Controller]/[action]", Order = 1)]
        [Route("/en/tools/getimg/fields.aspx", Order = 2)]
        public async Task<IActionResult> fields()
        {
            setAuth();
            ViewData["getCodecUrl"] = globals.WSGetCodecUrl;

            var fields = new FieldsModel();

            using (var httpClient = _httpClientFactory.CreateClient())
            {
                using (var response = await httpClient.GetAsync(new Uri(globals.WSMetadataUrl + "?format=json&query=runs")))
                {
                    var responseString = await response.Content.ReadAsStringAsync();
                    var responseObject = JsonConvert.DeserializeObject<List<RunsTable>>(responseString);
                    fields.RunsTable = responseObject.First().Rows;
                }
            }

            fields.RunSelect = fields.RunsTable.Select(x => new SelectListItem(x.run, x.run)).ToArray();

            return PartialView("fields", fields);
        }

        [Route("[Controller]/[action]", Order = 1)]
        [Route("/en/tools/getimg/spectra.aspx", Order = 2)]
        public async Task<IActionResult> spectra()
        {
            setAuth();

            var spectra = new SpectraModel();

            using (var httpClient = _httpClientFactory.CreateClient())
            {
                using (var response = await httpClient.GetAsync(new Uri(globals.WSMetadataUrl + "?format=json&query=legacyPlates")))
                {
                    var responseString = await response.Content.ReadAsStringAsync();
                    var responseObject = JsonConvert.DeserializeObject<List<SpectraTable>>(responseString);
                    spectra.PlateSelect = responseObject.First().Rows.Select(x => new SelectListItem(x.plate + "/" + x.mjd, x.plateID)).ToArray();
                }
            }

            return PartialView("spectra", spectra);
        }


        [DisableRequestSizeLimit]
        [Route("[Controller]/[action]", Order = 1)]
        [Route("/en/tools/getimg/plate.aspx", Order = 2)]
        public async Task<IActionResult> plate()
        {
            setAuth();

            var plateModel = new PlateModel();
            plateModel.plateOptionsJson = "[" + await GetSurveyOptions() + "]";

            return PartialView("plate", plateModel);
        }

        public async Task<string> GetSurveyOptions()
        {
            var queryList = new string[] { "sdss", "segue", "boss", "eboss", "apogee", "manga" };
            var result = new List<string>();

            using (var httpClient = _httpClientFactory.CreateClient())
            {
                foreach (var query in queryList)
                {
                    using (var response = await httpClient.GetAsync(new Uri(globals.WSMetadataUrl + "?format=json&query=" + query + "platemjd")))
                    {
                        var responseString = await response.Content.ReadAsStringAsync();
                        var responseObject = JsonConvert.DeserializeObject<List<SurveyOptionsTable>>(responseString);
                        result.AddRange(
                            responseObject.First().Rows
                                .Select(x => $"{{\"label\":\"{x.plate}/{x.mjd}\",\"value\":\"{query.Replace("sdss", "sdss-i")}/{x.plateID}\"}}")
                        );
                    }
                }
            }
            return string.Join(',', result);
        }

        [HttpGet]
        [Route("[Controller]/[action]", Order = 1)]
        [Route("/en/tools/scroll/camcol.aspx", Order = 2)]
        public async Task<IActionResult> ViewCamcol(int R, int C, int Z)
        {
            setAuth();
            ViewData["CamcolR"] = R;
            ViewData["CamcolC"] = C;
            ViewData["CamcolZ"] = Z;

            int height = 1488;
            int stride = 1360;
            ViewData["FIELD_MIN"] = 200;
            ViewData["FIELD_MAX"] = 300;
            ViewData["stripe"] = 9;

            using (var httpClient = _httpClientFactory.CreateClient())
            {
                using (var response = await httpClient.GetAsync(@globals.WSMetadataUrl + "?query=stripeFromRun&run=" + R))
                {
                    var jsonStripeData = await response.Content.ReadAsStringAsync();
                    JArray jsonArray = JArray.Parse(jsonStripeData);
                    JArray dataArray = JArray.Parse(jsonArray[0]["Rows"].ToString());
                    var jobject = JObject.Parse(dataArray[0].ToString());
                    ViewData["stripe"] = jobject["stripe"].ToString();
                    ViewData["FIELD_MIN"] = jobject["startField"].ToString();
                    ViewData["FIELD_MAX"] = Convert.ToInt32(jobject["startField"]) + Convert.ToInt32(jobject["nFields"]) - 1;
                }
            }

            if (Z == 0) { }
            else if (Z == 12) { height /= 8; stride /= 8; }
            else if (Z == 25) { height /= 4; stride /= 4; }
            else if (Z == 50) { height /= 2; stride /= 2; }

            ViewData["CamcolHeight"] = height;
            ViewData["CamcolStride"] = stride;

            ViewData["PATH"] = Url.Action("FrameByRCFZ", "MoreTools");
            ViewData["CamcolPath"] = Url.Action("FrameByRCFZ", "MoreTools", new { R = R, C = C, Z = Z, F = ViewData["FIELD_MIN"] });
            return PartialView("ViewCamcol");
        }


        [HttpPost]
        public async Task<JsonResult> GetPlate(string plateSelected, string surveySelected)
        {
            if (surveySelected != plateSelected?.Split("/")[0])
                return Json("<h5 class='text-danger'>This Plate does not belong to the selected Survey.</h5>");

            plateSelected = plateSelected.Split("/")[1];
            string queryRaDec, query;
            if (surveySelected == "apogee")
            {
                query = "?query=PlateAPOGEE&plateIdApogee=" + plateSelected;
                queryRaDec = "?query=apogeePlate&apogeeplateid=" + plateSelected;
            }
            else if (surveySelected == "manga")
            {
                query = "?query=PlateMANGA&plate=" + plateSelected;
                queryRaDec = "?query=mangaPlate&mangaplateid=" + plateSelected;
            }
            else
            {
                query = "?query=FiberList&plateId=" + plateSelected;
                queryRaDec = "?query=legacyPlate&plateID=" + plateSelected;
            }

            string responseString, responseStringRaDec;
            using (var httpClient = _httpClientFactory.CreateClient())
            {
                using (var response = await httpClient.GetAsync(new Uri(globals.ExploreWS + query + "&format=json")))
                {
                    responseString = await response.Content.ReadAsStringAsync();
                }
            }
            using (var httpClient = _httpClientFactory.CreateClient())
            {
                using (var response = await httpClient.GetAsync(new Uri(globals.WSMetadataUrl + queryRaDec + "&format=json")))
                {
                    responseStringRaDec = await response.Content.ReadAsStringAsync();
                }
            }

            PlateRaDec plateInfo = null;
            var doc = new HtmlDocument();
            var table = doc.CreateElement("table");
            table.Attributes.Add("id", "plateList");

            if (surveySelected == "apogee")
            {
                var apogee = JsonConvert.DeserializeObject<List<ApogeeSurveyTable>>(responseString);
                var apogeeRaDec = JsonConvert.DeserializeObject<List<ApogeeRaDecTable>>(responseStringRaDec);

                if (apogeeRaDec.First().Rows.Count() > 0)
                {
                    plateInfo = new PlateRaDec(apogeeRaDec.First().Rows.First());
                    var tr = doc.CreateElement("tr");
                    table.ChildNodes.Append(tr);

                    int i = 0;
                    foreach (var plateItem in apogee.First().Rows)
                    {
                        var td = doc.CreateElement("td");
                        var a = doc.CreateElement("a");
                        var imgA = doc.CreateElement("a");
                        var img = doc.CreateElement("img");

                        img.Attributes.Add("src", "../images/img_link.jpg");
                        img.Attributes.Add("style", "margin:1px;");

                        a.ChildNodes.Add(img);
                        a.InnerHtml += $"[{plateItem.fiberID:000}] {plateItem.apogee_id}";
                        a.Attributes.Add("href", Url.Action("obj", "VisualTools") + "?apid=" + plateItem.apstar_id);
                        a.Attributes.Add("target", "_blank");

                        td.ChildNodes.Append(imgA);
                        td.ChildNodes.Append(a);
                        tr.ChildNodes.Append(td);

                        if (++i % 4 == 0)
                        {
                            tr = doc.CreateElement("tr");
                            table.ChildNodes.Append(tr);
                        }
                    }
                }

            }
            else if (surveySelected == "manga")
            {
                var manga = JsonConvert.DeserializeObject<List<MangaSurveyTable>>(responseString);
                var mangaRaDec = JsonConvert.DeserializeObject<List<MangaRaDecTable>>(responseStringRaDec);

                if (mangaRaDec.First().Rows.Count() > 0)
                {
                    plateInfo = new PlateRaDec(mangaRaDec.First().Rows.First());
                    var tr = doc.CreateElement("tr");
                    table.ChildNodes.Append(tr);

                    int i = 0;
                    foreach (var plateItem in manga.First().Rows)
                    {
                        var td = doc.CreateElement("td");
                        var a = doc.CreateElement("a");
                        var imgA = doc.CreateElement("a");
                        var img = doc.CreateElement("img");

                        img.Attributes.Add("src", "../images/img_link.jpg");
                        img.Attributes.Add("style", "margin:1px;");

                        a.ChildNodes.Add(img);
                        a.InnerHtml += $"[{i + 1:000}] {plateItem.mangaid}";
                        a.Attributes.Add("href", Url.Action("obj", "VisualTools") + "?mangaid=" + plateItem.mangaid);
                        a.Attributes.Add("target", "_blank");

                        td.ChildNodes.Append(imgA);
                        td.ChildNodes.Append(a);
                        tr.ChildNodes.Append(td);

                        if (++i % 4 == 0)
                        {
                            tr = doc.CreateElement("tr");
                            table.ChildNodes.Append(tr);
                        }
                    }
                }

            }
            else
            {
                var plateResponse = JsonConvert.DeserializeObject<List<PlateSurveyTable>>(responseString);
                var plateRaDec = JsonConvert.DeserializeObject<List<PlateRaDecTable>>(responseStringRaDec);

                if (plateRaDec.First().Rows.Count() > 0)
                {
                    plateInfo = plateRaDec.First().Rows.First();

                    var tr = doc.CreateElement("tr");
                    table.ChildNodes.Append(tr);

                    int i = 0;
                    foreach (var plateItem in plateResponse.First().Rows)
                    {
                        var td = doc.CreateElement("td");
                        var a = doc.CreateElement("a");
                        var imgA = doc.CreateElement("a");
                        var img = doc.CreateElement("img");

                        img.Attributes.Add("src", "../images/img_link.jpg");
                        img.Attributes.Add("style", "margin:1px;");


                        imgA.Attributes.Add("href", Url.Action("obj", "VisualTools") + "?id=" + plateItem.bestobjid);

                        a.InnerHtml = $"[{plateItem.fiberId:000}] {plateItem.className} z={plateItem.Column2}";
                        a.Attributes.Add("href", Url.Action("SpecById", "MoreTools") + "?ID=" + plateItem.Column1);
                        a.Attributes.Add("target", "_blank");

                        imgA.ChildNodes.Add(img);
                        td.ChildNodes.Append(imgA);
                        td.ChildNodes.Append(a);
                        tr.ChildNodes.Append(td);

                        if (++i % 4 == 0)
                        {
                            tr = doc.CreateElement("tr");
                            table.ChildNodes.Append(tr);
                        }
                    }
                }
            }

            var htmlResponse = "";
            if (plateInfo != null)
            {
                String mjdInfo = surveySelected.Equals("manga") ? "Ended observing on MJD " : "Observed on MJD ";

                htmlResponse =
                    $"<h2>Plate {plateInfo.plate}</h2>" +
                    "<p class='plateinfo'>" + mjdInfo + $"{plateInfo.mjd}</p>" +
                    $"<p>Plate center: RA = {plateInfo.ra}, dec = {plateInfo.dec}</p>" +
                    "<h5><a target='_blank' href='" + Url.Action("navi", "VisualTools") + $"?ra={plateInfo.ra}&dec={plateInfo.dec}&scale=21.4&opt=Q" + "'>View in Navigate</a></h5>" +
                    table.OuterHtml;
            }

            return Json(htmlResponse);
        }

        [Route("[Controller]/[action]", Order = 1)]
        [Route("/en/get/FrameByRCFZ.ashx", Order = 2)]
        public RedirectResult FrameByRCFZ(string R, string C, string F, string Z)
        {
            int run = int.Parse(R);
            int col = int.Parse(C);
            int fld = int.Parse(F);
            int zz = int.Parse(Z);
            string url = @globals.WSGetCodecUrl + "/?R=" + run.ToString() + "&C=" + col.ToString() + "&F=" + fld.ToString() + "&Z=" + zz.ToString() + "&TaskName=Skyserver.FrameByRCFZ";
            return Redirect(url);
        }

        [Route("[Controller]/[action]", Order = 1)]
        [Route("/en/get/FrameById.ashx", Order = 2)]
        public async Task<IActionResult> FrameById(string id = "", string zoom = "0")
        {
            try
            {
                string url = @globals.ExploreWS + "/?fieldId=" + id + "&zoom=" + zoom + "&query=FrameById&TaskName=Skyserver.FrameById&format=json";
                using (var httpClient = _httpClientFactory.CreateClient())
                {
                    using (var res = await httpClient.GetAsync(url))
                    {
                        String jsonData = await res.Content.ReadAsStringAsync();
                        JArray jsonArray = JArray.Parse(jsonData);
                        JArray dataArray = JArray.Parse(jsonArray[0]["Rows"].ToString());
                        var jobject = JObject.Parse(dataArray[0].ToString());
                        String run = jobject["run"].ToString();
                        String col = jobject["camCol"].ToString();
                        String fld = jobject["field"].ToString();
                        String zz = jobject["zoom"].ToString();
                        string url2 = @globals.WSGetCodecUrl + "/?R=" + run.ToString() + "&C=" + col.ToString() + "&F=" + fld.ToString() + "&Z=" + zz.ToString() + "&TaskName=Skyserver.FrameById";
                        return Redirect(url2);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("No frame found: " + ex.ToString());
            }
            ;
        }

        [Route("[Controller]/[action]", Order = 1)]
        [Route("/en/get/SpecById.ashx", Order = 2)]
        public async Task<IActionResult> SpecById(decimal id, string plate, string mjd, string fiber, string run, string fileName)
        {

            if (globals.ReleaseNumber >= 18 && fileName != null)
            {
                string url = globals.SasBaseUrl + $"spectro/boss/redux/images/{run}/{plate}/{mjd}/{fileName}";
                byte[] image = null;
                try
                {
                    using (var httpClient = _httpClientFactory.CreateClient())
                    {
                        using (var res = await httpClient.GetAsync(url))
                        {
                            String hexString = await res.Content.ReadAsStringAsync();
                            image = utils.getByteArrayFromHexString(hexString);
                        }
                    }
                }
                catch (Exception ex) { }
                ;
                return File(image, "image/jpeg");
            }
            else
            {
                string url = @globals.ExploreWS + "/?spec=" + id.ToString() + "&query=SpecById&TaskName=Skyserver.SpecById&format=json";
                byte[] image = null;
                try
                {
                    using (var httpClient = _httpClientFactory.CreateClient())
                    {
                        using (var res = await httpClient.GetAsync(url))
                        {
                            String jsonData = await res.Content.ReadAsStringAsync();
                            JArray jsonArray = JArray.Parse(jsonData);
                            JArray dataArray = JArray.Parse(jsonArray[0]["Rows"].ToString());
                            var jobject = JObject.Parse(dataArray[0].ToString());
                            String hexString = jobject["img"].ToString();
                            image = utils.getByteArrayFromHexString(hexString);
                        }
                    }
                }
                catch (Exception ex) { }
                ;
                return File(image, "image/jpeg");
            }
        }

        [Route("[Controller]/[action]", Order = 1)]
        [Route("/en/get/SpecByPF.ashx", Order = 2)]
        public async Task<IActionResult> SpecByPF(String P, short F)
        {
            string url = @globals.ExploreWS + "/?plateId=" + P.ToString() + "&fiber=" + F.ToString() + "&query=SpecByPF&TaskName=Skyserver.SpecByPF&format=json";
            byte[] image = null;
            try
            {
                using (var httpClient = _httpClientFactory.CreateClient())
                {
                    using (var res = await httpClient.GetAsync(url))
                    {
                        String jsonData = await res.Content.ReadAsStringAsync();
                        JArray jsonArray = JArray.Parse(jsonData);
                        JArray dataArray = JArray.Parse(jsonArray[0]["Rows"].ToString());
                        var jobject = JObject.Parse(dataArray[0].ToString());
                        String hexString = jobject["img"].ToString();
                        image = utils.getByteArrayFromHexString(hexString);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("No spectrum found or error when retrieving spectrum.");
            }
            ;
            return File(image, "image/jpeg");
        }

        [Route("[Controller]/[action]", Order = 1)]
        [Route("/en/tools/Resolver.ashx", Order = 2)]
        public ActionResult<string> Resolver(String name, String ra, String dec, String radius)
        {
            String res = "";
            try
            {
                if (name != null && (ra == null && dec == null))
                {
                    res = resolveName(name);
                }
                else if (name == null && (ra != null && dec != null))
                {
                    if (radius == null)
                        radius = "0.5m";
                    res = resolveCoords(ra, dec, radius);
                }
                else
                {
                    res = "Error: Incorrect request parameters.";
                }
            }
            catch (Exception e)
            {
                res = "Error: " + e.Message;
            }
            ;
            return res;
        }

        private string resolveName(string name)
        {
            string result = "";
            string script = "output console=off script=off\nformat object \"%D,%MAIN_ID,%COO(d;A,D)\"\n" + name;
            string URL = SIMBAD_BASE_URL + HttpUtility.UrlEncode(script);
            using (WebClient client = new WebClient())
            using (Stream data = client.OpenRead(URL))
            using (StreamReader reader = new StreamReader(data))
            {
                string s = reader.ReadToEnd();
                if (!s.StartsWith("1,"))
                {
                    throw new Exception("Nothing found.");
                }
                string[] parts = s.Split(new char[] { ',', '\n' }, StringSplitOptions.RemoveEmptyEntries);
                double ra = 0.0;
                if (double.TryParse(parts[2], out ra))
                {

                    result += "Name: " + parts[1] + "\n";
                    result += "RA: " + parts[2] + "\n";
                    result += "Dec: " + parts[3] + "\n";
                    return result;
                }
                else
                {
                    throw new Exception("Name found, but coordinates are undefined.");
                }
            }
        }

        private string resolveCoords(string ra, string dec, string radius)
        {
            string result = "";
            string script = "output console=off script=off\nformat object \"%D,%MAIN_ID,%COO(d;A,D),%DIST\"\nquery coo " + ra + " " + dec + " radius=" + radius;
            using (WebClient client = new WebClient())
            using (Stream data = client.OpenRead(SIMBAD_BASE_URL + HttpUtility.UrlEncode(script)))
            using (StreamReader reader = new StreamReader(data))
            {


                string s = reader.ReadToEnd();
                if (!s.StartsWith("1,"))
                {
                    throw new Exception("Nothing found.");
                }
                string[] parts = s.Split(new char[] { ',', '\n' }, StringSplitOptions.RemoveEmptyEntries);

                result += "Name: " + parts[1] + "\n";
                result += "RA: " + parts[2] + "\n";
                result += "Dec: " + parts[3] + "\n";
                result += "Distance: " + parts[4] + "\n";
                return result;
            }
        }




        #region Treeview methods

        // Generation tree by client (browser jstree) query 
        public JsonResult GetNodesJsTree(string id)
        {
            GetPaths();

            var treeViewObject = JsonConvert.DeserializeObject(HttpContext.Session.GetString(TreeViewDataKey));
            var treeViewData = (List<TreeViewData>)treeViewObject;

            (from d in treeViewData join o in TreeViewPathProvider.Instance().openedNodes on d.id equals o select d).ToList().ForEach(x => x.opened = true);

            var result = new List<TreeViewContainer>();

            result = (from d in treeViewData
                      where d.parent == id
                      select (new TreeViewContainer()
                      {
                          text = d.text,
                          id = d.id,
                          parent = null,
                          state = new { d.opened },
                          opened = d.opened,
                          a_attr = new { href = "/" + d.id, }
                      }).AddChildrens(treeViewData, 0)).ToList();

            return Json(result);
        }
        private void GetPaths()
        {
            // getting string with opened nodes fron Session
            if (!HttpContext.Session.Keys.Contains(TreeViewOpenNodes))
            {
                HttpContext.Session.SetString(TreeViewOpenNodes, "");
            }
            // save string in TreeViewPathProvider, and making string array with id`s of opened nodes
            TreeViewPathProvider.Instance().OpenNodesString = HttpContext.Session.GetString(TreeViewOpenNodes);
        }
        private void SavePaths()
        {
            HttpContext.Session.SetString(TreeViewOpenNodes, TreeViewPathProvider.Instance().OpenNodesString);
        }
        public void CloseNode(string id)
        {
            // handle event of closing tree node
            TreeViewPathProvider.Instance().DelNode(id);
            SavePaths();
        }
        public void OpenNode(string id)
        {
            var treeViewData = JsonConvert.DeserializeObject<List<TreeViewData>>(HttpContext.Session.GetString(TreeViewDataKey));

            string parid = treeViewData.Where(d => d.id == id).Single().parent;
            TreeViewPathProvider.Instance().AddNode(parid, id);
            SavePaths();
        }

        [HttpPost]
        [Route("[Controller]/[action]", Order = 1)]
        public async Task<IActionResult> Node(string parentId, string id, string description)
        {
            var apiCalls = new SortedDictionary<CallType, ApiCall>();
            var htmlResponse = new StringBuilder();
            bool createFirstColumnLink = false;

            apiCalls[CallType.table] = new ApiCall("html");
            if ((parentId == "Constants" && id == "DataConstants") || parentId == "DataConstants")
                apiCalls[CallType.table2] = new ApiCall("html");

            if (parentId == "#")
            {
                createFirstColumnLink = true;
                apiCalls[CallType.table].queryString = $"?query=shortTable";
                htmlResponse.Append($"<h2>{id}</h2>");

                switch (id)
                {
                    case "Tables":
                    default:
                        apiCalls[CallType.table].queryString += "&type=U";
                        break;
                    case "Views":
                        apiCalls[CallType.table].queryString += "&type=V";
                        break;
                    case "Functions":
                        apiCalls[CallType.table].queryString += "&type=F";
                        break;
                    case "Procedures":
                        apiCalls[CallType.table].queryString += "&type=P";
                        break;
                    case "Constants":
                        apiCalls[CallType.table].queryString = "?query=constantslist";
                        break;
                    case "Indices":
                        apiCalls[CallType.table].queryString = "?query=allindexes";
                        break;
                }
            }
            else
            {
                htmlResponse.Append($"<h2><font class='font-size-small'>{parentId}</font>{id}</h2>");
                htmlResponse.Append($"<div style='font-size:14pt'>{description}</div>");

                switch (parentId)
                {
                    case "Tables":
                        //apiCalls[CallType.table].format = "json";
                        apiCalls[CallType.table].queryString = $"?query=columnsfortable&name={id}";
                        apiCalls[CallType.info2] = new ApiCall("json", $"?query=descriptionFromDBObjects&name={id}");
                        apiCalls[CallType.info3] = new ApiCall("json", $"?query=textFromDBObjects&name={id}");
                        break;
                    case "Views":
                        apiCalls[CallType.info1] = new ApiCall("json", $"?query=parent&name={id}");
                        apiCalls[CallType.info2] = new ApiCall("json", $"?query=descriptionFromDBObjects&name={id}");
                        apiCalls[CallType.info3] = new ApiCall("json", $"?query=textFromDBObjects&name={id}");
                        apiCalls[CallType.table].queryString = $"?query=columnsfortable&name={id}";
                        break;
                    case "Functions":
                        apiCalls[CallType.info1] = new ApiCall("json", $"?query=functionparameters&name={id}");
                        apiCalls[CallType.table].queryString = $"?query=function&name={id}";
                        break;
                    case "Procedures":
                        apiCalls[CallType.info1] = new ApiCall("json", $"?query=procedureparameters&name={id}");
                        apiCalls[CallType.table].queryString = $"?query=function&name={id}";
                        break;
                    case "Constants":
                        if (id == "DataConstants")
                        {
                            apiCalls[CallType.table].queryString = $"?query=constantsFields";
                            apiCalls[CallType.info2] = new ApiCall("json", $"?query=descriptionFromDBObjects&name={id}");
                            apiCalls[CallType.table2].queryString = $"?query=constants&name={id}";
                            createFirstColumnLink = true;
                        }
                        else
                        {
                            apiCalls[CallType.info2] = new ApiCall("json", $"?query=descriptionFromDBObjects&name={id}");
                            htmlResponse.Clear().Append($"<h2><font class='font-size-small'>Table</font>{id}</h2>");
                            apiCalls[CallType.table].queryString = $"?query=constants&name={id}";
                        }
                        break;
                    case "Indices":
                        htmlResponse.Clear().Append($"<h2><font class='font-size-small'>Indices for table</font>{id}</h2>");
                        apiCalls[CallType.table].queryString = $"?query=indexesfortable&name={id}";
                        apiCalls[CallType.info2] = new ApiCall("json", $"?query=descriptionFromDBObjects&name={id}");
                        apiCalls[CallType.info3] = new ApiCall("json", $"?query=textFromDBObjects&name={id}");
                        break;
                    case "DataConstants":
                        htmlResponse.Clear().Append($"<h2><font class='font-size-small'>Enumerated values</font>{id}</h2>");
                        apiCalls[CallType.info2] = new ApiCall("json", $"?query=descriptionFromDBObjects&name={id}");
                        apiCalls[CallType.table].queryString = $"?query=access&name={id}";
                        apiCalls[CallType.table2].queryString = $"?query=enum&name={id}";
                        createFirstColumnLink = true;
                        break;
                    default:
                        apiCalls[CallType.table].queryString = $"?query=dbcomponents";
                        break;
                }
            }

            foreach (var apiCall in apiCalls)
            {
                var requestUri = new Uri(globals.WSMetadataUrl + apiCall.Value.queryString + $"&format={apiCall.Value.format}");

                using (var httpClient = _httpClientFactory.CreateClient())
                {
                    using (var response = await httpClient.GetAsync(requestUri))
                    {
                        apiCall.Value.response = await response.Content.ReadAsStringAsync();
                    }
                }

                if (apiCall.Value.format == "html")
                {
                    var doc = new HtmlDocument();

                    doc.LoadHtml(apiCall.Value.response);

                    foreach (var element in doc.DocumentNode.SelectNodes("//@bgcolor"))
                        element.Attributes.Remove(element.Attributes["bgcolor"]);

                    if (createFirstColumnLink)
                    {
                        if (apiCall.Key == CallType.table)
                        {
                            foreach (var tr in doc.DocumentNode.SelectNodes("//table/tr[position()>1]") ?? new HtmlNodeCollection(null))
                            {
                                var td1 = tr.SelectSingleNode("td[1]");
                                var td2 = tr.SelectSingleNode("td[2]");

                                var anchor = td1.CloneNode("a", true);
                                anchor.Attributes.RemoveAll();
                                anchor.Attributes.Add("href", "#");
                                if (parentId == "DataConstants")
                                {
                                    anchor.Attributes.Add("onclick", $"open_node('{td1.InnerText.Trim()}', 'Functions', '')");
                                }
                                else if (parentId == "constant" && id == "DataConstants")
                                {
                                    anchor.Attributes.Add("onclick", $"open_node('{td1.InnerText.Trim()}', 'Constants', '')");
                                }
                                else
                                {
                                    anchor.Attributes.Add("onclick", $"open_node('{td1.InnerText.Trim()}', '{id}', '{td2.InnerText.Trim()}')");
                                }
                                td1.ChildNodes.Clear();
                                td1.PrependChild(anchor);
                            }
                        }

                    }
                    else if (parentId == "Tables")
                    {
                        List<int> validColumnIndexes = new List<int>();
                        int index = 1;
                        foreach (var td in doc.DocumentNode.SelectNodes("//table/tr[1]/td"))
                        {
                            if (td.InnerText == "column_name" || td.InnerText == "datatype" || td.InnerText == "size" || td.InnerText == "description" || td.InnerText == "unit" || td.InnerText == "ucd")
                            {
                                validColumnIndexes.Add(index);
                            }

                            index++;
                        }


                        foreach (var tr in doc.DocumentNode.SelectNodes("//table/tr") ?? new HtmlNodeCollection(null))
                        {
                            index = 1;
                            if (!string.IsNullOrEmpty(tr.InnerHtml))
                            {

                                foreach (var td in tr.SelectNodes("td"))
                                {
                                    if (!validColumnIndexes.Contains(index))
                                    {
                                        td.Remove();
                                    }

                                    index++;
                                }
                            }
                        }
                    }
                    if (parentId == "Constants" && apiCall.Key == CallType.table2)
                    {
                        htmlResponse.Append("<h4>Data values</h4>");
                    }
                    if (parentId == "DataConstants" && apiCall.Key == CallType.table2)
                    {
                        htmlResponse.Append($"<h4>{id} Data values</h4>");
                    }

                    htmlResponse.Append(doc.DocumentNode.OuterHtml);
                }
                else
                {
                    switch (parentId)
                    {
                        case "Functions":

                            var functionParametersJson = JsonConvert.DeserializeObject<List<FunctionProcedureTable>>(apiCall.Value.response);
                            var functionParameter = functionParametersJson.First().Rows.FirstOrDefault();

                            htmlResponse.Append($"<p class='schema-description'>{functionParameter?.description}</p>");
                            htmlResponse.Append($"<p class='schema-text'>{functionParameter?.text}</p>");

                            htmlResponse.Append("<h4>Input and output parameters</h4>");
                            break;
                        case "Procedures":

                            var procedureParametersJson = JsonConvert.DeserializeObject<List<FunctionProcedureTable>>(apiCall.Value.response);
                            var procedureParameter = procedureParametersJson.First().Rows.FirstOrDefault();

                            htmlResponse.Append($"<p class='schema-description'>{procedureParameter?.description}</p>");
                            htmlResponse.Append($"<p class='schema-text'>{procedureParameter?.text}</p>");

                            htmlResponse.Append("<h4>Input and output parameters</h4>");
                            break;
                        case "Constants":
                            if (id == "DataConstants")
                            {
                                if (apiCall.Key == CallType.info2)
                                {
                                    var viewJson = JsonConvert.DeserializeObject<List<ViewTable>>(apiCall.Value.response);

                                    htmlResponse.Append($"<p class='schema-text'>{viewJson.First().Rows.FirstOrDefault()?.description}</p>");
                                }
                                htmlResponse.Append("<h4>Enumerated fields</h4>");
                            }
                            else
                            {
                                if (apiCall.Key == CallType.info2)
                                {
                                    var viewJson = JsonConvert.DeserializeObject<List<ViewTable>>(apiCall.Value.response);

                                    htmlResponse.Append($"<p class='schema-text'>{viewJson.First().Rows.FirstOrDefault()?.description}</p>");
                                }
                                htmlResponse.Append("<h4>Data values</h4>");
                            }
                            break;
                        case "Views":

                            if (apiCall.Key == CallType.info1)
                            {
                                var viewJson = JsonConvert.DeserializeObject<List<ViewTable>>(apiCall.Value.response);
                                htmlResponse.Append($"<h3><font class='font-size-small'>Derived from</font>{viewJson.First().Rows.FirstOrDefault()?.parent}</h3>");
                            }
                            if (apiCall.Key == CallType.info2)
                            {
                                var viewJson = JsonConvert.DeserializeObject<List<ViewTable>>(apiCall.Value.response);

                                htmlResponse.Append($"<p class='schema-text'>{viewJson.First().Rows.FirstOrDefault()?.description}</p>");
                                //htmlResponse.Append("<h4>Input and output parameters</h4>");
                            }
                            if (apiCall.Key == CallType.info3)
                            {
                                var viewJson = JsonConvert.DeserializeObject<List<ViewTable>>(apiCall.Value.response);

                                htmlResponse.Append($"<p class='schema-text'>{viewJson.First().Rows.FirstOrDefault()?.text}</p>");
                                htmlResponse.Append("<h4>Input and output parameters</h4>");
                            }
                            break;
                        case "Tables":
                            if (apiCall.Key == CallType.info2)
                            {
                                var viewJson = JsonConvert.DeserializeObject<List<ViewTable>>(apiCall.Value.response);

                                htmlResponse.Append($"<p class='schema-text'>{viewJson.First().Rows.FirstOrDefault()?.description}</p>");
                            }
                            if (apiCall.Key == CallType.info3)
                            {
                                var viewJson = JsonConvert.DeserializeObject<List<ViewTable>>(apiCall.Value.response);

                                htmlResponse.Append($"<p class='schema-text'>{viewJson.First().Rows.FirstOrDefault()?.text}</p>");
                                htmlResponse.Append("<h4>Input and output parameters</h4>");
                            }
                            break;
                        case "Indices":
                            //htmlResponse.Clear().Append($"<h2><font class='font-size-small'>Indices for table</font>{id}</h2>");
                            if (apiCall.Key == CallType.info2)
                            {
                                var viewJson = JsonConvert.DeserializeObject<List<ViewTable>>(apiCall.Value.response);
                                htmlResponse.Append($"<p class='schema-text'>{viewJson.First().Rows.FirstOrDefault()?.description}</p>");
                            }
                            if (apiCall.Key == CallType.info3)
                            {
                                var viewJson = JsonConvert.DeserializeObject<List<ViewTable>>(apiCall.Value.response);
                                htmlResponse.Append($"<p class='schema-text'>{viewJson.First().Rows.FirstOrDefault()?.text}</p>");
                            }
                            break;
                        case "DataConstants":
                            if (apiCall.Key == CallType.info2)
                            {
                                var viewJson = JsonConvert.DeserializeObject<List<ViewTable>>(apiCall.Value.response);

                                htmlResponse.Append($"<p class='schema-text'>{viewJson.First().Rows.FirstOrDefault()?.description}</p>");
                            }
                            htmlResponse.Append("<h4>Access functions</h4>");
                            break;
                        default:
                            htmlResponse.Append(apiCall.Value.response);
                            break;
                    }
                }
            }
            return Json(htmlResponse.ToString());
        }

        class ApiCall
        {
            public ApiCall() { }
            public ApiCall(string _format)
            {
                format = _format;
            }
            public ApiCall(string _format, string _queryString)
            {
                format = _format;
                queryString = _queryString;
            }

            public string queryString { get; set; }
            public string response { get; set; }
            public string format { get; set; }
        }

        public enum CallType
        {
            info1 = 0,
            info2 = 1,
            info3 = 2,
            table = 3,
            table2 = 4,

        }

        /// <summary>
        /// Handling string of Data of opened nodes
        /// </summary>
        public class TreeViewPathProvider
        {
            private string openNodesString = string.Empty;
            private Regex rg = new Regex(@"<{1}(?<node>[^/>]+)>{1}", RegexOptions.Compiled);
            public string[] openedNodes { get; set; }

            private static TreeViewPathProvider tvpp;
            private TreeViewPathProvider()
            { }
            public static TreeViewPathProvider Instance()
            {
                if (tvpp == null) tvpp = new TreeViewPathProvider();
                return tvpp;
            }

            public string OpenNodesString
            {
                get { return openNodesString; }
                set
                {
                    openNodesString = value;
                    // making array of id`s of opened nodes
                    openedNodes = (from m in rg.Matches(OpenNodesString) select m.Groups["node"].Value).ToArray();
                }
            }
            public TreeViewPathProvider AddNode(string parentId, string id)
            {
                // # -- virtual node of forest
                if (parentId == "#") // 
                {
                    OpenNodesString = $"<{id}></{id}>";
                }
                else
                {
                    // insert id of new jpening node
                    int start = OpenNodesString.IndexOf($"<{parentId}>") + $"<{parentId}>".Length;
                    OpenNodesString = OpenNodesString.Insert(start, $"<{id}></{id}>");
                }
                return this;
            }
            public TreeViewPathProvider DelNode(string id)
            {
                // Delen node with all him content
                Regex rgr = new Regex($@"<{id}>.*</{id}>");
                OpenNodesString = rgr.Replace(OpenNodesString, "");
                return this;
            }
        }

        #endregion

    }
}