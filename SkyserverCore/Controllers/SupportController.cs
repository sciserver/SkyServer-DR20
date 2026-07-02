using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

using System.Diagnostics;
using Microsoft.AspNetCore.Http;
using SkyserverCore.Models;
using SkyServerCore.Common;

using Microsoft.Extensions.Configuration;
using System.Net.Http;
using SkyserverCore.Common;
using MailKit.Net.Smtp;
using MimeKit;
using Microsoft.AspNetCore;
using System.IO;
using Microsoft.AspNetCore.Hosting;
using Newtonsoft.Json;

namespace SkyserverCore.Controllers
{
    public class SupportController : AuthController
    {
        Globals globals = new Globals();
        private static readonly HttpClient client = new HttpClient();

        private IConfiguration _configuration;
        private IHostingEnvironment _environment;

        public SupportController(IConfiguration Configuration, IHostingEnvironment _environment)
        {
            _configuration = Configuration;
            this._environment = _environment;
        }

        [Route("[Controller]", Order = 1)]
        [Route("[Controller]/[action]", Order = 2)]
        [Route("/en/help/docs/docshome.aspx", Order = 3)]
        public IActionResult Index()
        {
            setAuth();
            return View();
        }

        [DisableRequestSizeLimit]
        [Route("[Controller]/[action]", Order = 1)]
        public async Task<IActionResult> contact(ContactModel contactModel)
        {
            setAuth();
            System.Random random = new System.Random();
            contactModel.key = random.Next(1000).ToString();
            return PartialView("Contact", contactModel);
        }

        public IActionResult placeshome()
        {
            setAuth();
            return View();
        }

        [Route("[Controller]/[action]", Order = 1)]
        [Route("/en/help/docs/realquery.aspx", Order = 2)]
        public IActionResult realquery(String query = "")
        {
            setAuth();
            var rootPath = this._environment.WebRootPath; //get the root path
            var fullPath = Path.Combine(rootPath, "files/sampleQueries.json"); //combine the root path with that of our json file inside mydata directory
            var jsonData = System.IO.File.ReadAllText(fullPath); //read all the content inside the file
            Dictionary<String, Dictionary<String, Dictionary<String, String>>> queryDict = JsonConvert.DeserializeObject<Dictionary<String, Dictionary<String, Dictionary<String, String>>>>(jsonData);
            List<string> querySections = new List<string>(queryDict.Keys);
            ViewData["jsonData"] = JsonConvert.SerializeObject(queryDict, Formatting.None);
            ViewData["queryDict"] = queryDict;
            ViewData["whichQuery"] = query;
            return View();
        }

        [Route("[Controller]/[action]", Order = 1)]
        [Route("/en/help/docs/sql_help.aspx", Order = 2)]
        public IActionResult sql_help()
        {
            setAuth();
            //globals.
            ViewData["DataReleaseNumber"] = globals.ReleaseNumber;
            ViewData["DatabaseName"] = "BestDR" + ViewData["DataReleaseNumber"];
            return View("sql_help");
        }

        [Route("[Controller]/[action]", Order = 1)]
        [Route("/en/help/docs/docshome.aspx", Order = 2)]
        public IActionResult intro()
        {
            setAuth();
            return View();
        }

        public IActionResult SiteSearch()
        {
            setAuth();
            return View();
        }

        public IActionResult Sitemap()
        {
            setAuth();
            return View();
        }

        public IActionResult Styles()
        {
            setAuth();
            return View();
        }

        public IActionResult Search()
        {
            setAuth();
            ViewData["Message"] = "Your site search page.";
            return View();
        }

        [Route("[Controller]/docs/introcution")]
        public IActionResult GettingStarted()
        {
            setAuth();
            return View();
        }

        public IActionResult Searchhowtohome()
        {
            setAuth();
            return View();
        }

        public IActionResult Introduction()
        {
            setAuth();
            return View();
        }

        public IActionResult Simplequery()
        {
            setAuth();
            return View();
        }

        [Route("[Controller]/practice1")]
        public IActionResult WriteQueries()
        {
            setAuth();
            return View();
        }

        public IActionResult Commonsearch()
        {
            setAuth();
            return View();
        }

        [Route("[Controller]/query2")]
        public IActionResult SDSSQueriesExample()
        {
            setAuth();
            return View();
        }

        [Route("[Controller]/practice2")]
        public IActionResult SDSSQueriesPractice()
        {
            setAuth();
            return View();
        }

        [Route("[Controller]/query3")]
        public IActionResult JoiningTables()
        {
            setAuth();
            return View();
        }

        [Route("[Controller]/practice3")]
        public IActionResult JoinPractice()
        {
            setAuth();
            return View();
        }

        [Route("[Controller]/aggfunctions")]
        public IActionResult AggregateFunc()
        {
            setAuth();
            return View();
        }

        public IActionResult GroupBy()
        {
            setAuth();
            return View();
        }

        public IActionResult OrderBy()
        {
            setAuth();
            return View();
        }

        [Route("[Controller]/practice4")]
        public IActionResult PracticeGroupQuery()
        {
            setAuth();
            return View();
        }

        public IActionResult Views()
        {
            setAuth();
            return View();
        }

        public IActionResult Functions()
        {
            setAuth();
            return View();
        }

        [Route("[Controller]/practice5")]
        public IActionResult PracFunctions()
        {
            setAuth();
            return View();
        }

        public IActionResult Conclusion()
        {
            setAuth();
            return View();
        }

        public IActionResult Limits()
        {
            setAuth();
            return View();
        }

        [Route("[Controller]/[action]", Order = 1)]
        [Route("/en/help/cooking/advice.aspx", Order = 2)]
        public IActionResult Advice()
        {
            setAuth();
            return View();
        }

        public IActionResult TableDesc()
        {
            setAuth();
            return View();
        }

        public IActionResult Browser()
        {
            setAuth();
            return View();
        }

        [Route("[Controller]/[action]", Order = 1)]
        [Route("en/help/docs/api.aspx", Order = 2)]
        public IActionResult Api()
        {
            setAuth();
            ViewData["siteBaseUrl"] = $"{Request.Scheme}://{Request.Host}{Request.PathBase}";
            ViewData["WSBaseUrl"] = globals.SkyserverRESTservice.TrimEnd('/');
            return View();
        }
    }
}