using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using SkyserverCore.Models;
using SkyServerCore.Common;

using Microsoft.Extensions.Configuration;
using System.Net.Http;
using SkyserverCore.Common;

namespace SkyserverCore.Controllers
{
    public class CrossMatchToolsController : AuthController
    {
        Globals globals = new Globals();

        private IConfiguration _configuration;

        public CrossMatchToolsController(IConfiguration Configuration, IHttpClientFactory httpClientFactory)
            : base(httpClientFactory)
        {
            _configuration = Configuration;
        }

        [Route("[Controller]", Order = 1)]
        [Route("[Controller]/[action]", Order = 2)]
        [Route("en/tools/crossid/crossidhome.aspx", Order = 3)]
        public IActionResult Index()
        {
            setAuth();
            return View();
        }
        
        [HttpGet]
        [Route("[Controller]/[action]", Order = 1)]
        [Route("en/tools/crossid/crossid.aspx", Order = 2)]
        public IActionResult ObjectCrossID()
        {
            setAuth();
            ObjectCrossIDModel objectCrossIDmodel = new ObjectCrossIDModel();
            ViewData["name"] = "ObjectCrossID";
            return PartialView("ObjectCrossID", objectCrossIDmodel);
        }


        [HttpPost]
        public ContentResult ObjectCrossID(ObjectCrossIDModel OCI)
        {
            ResponseREST rs = new ResponseREST(_httpClientFactory);
            rs.ProcessRequestREST(Request, Response);
            string content = rs.getResult();
            string contentType = rs.getContentType();
            return new ContentResult
            {
                ContentType = contentType,
                Content = content,
                StatusCode = rs.getStatusCode()
            };
        }

        [HttpGet]
        [Route("[Controller]/[action]", Order = 1)]
        [Route("en/tools/crossmatch/crossmatch.aspx", Order = 2)]
        public IActionResult CrossMatch()
        {
            setAuth();
            string sqlxmatchUrl = globals.SQLxMatchUrl;
            CrossMatchModel model = new CrossMatchModel() { AuthenticationURL_Login = globals.AuthenticationURL_Login, sqlxmatchUrl = sqlxmatchUrl };
            return View(model);
        }



    }
}