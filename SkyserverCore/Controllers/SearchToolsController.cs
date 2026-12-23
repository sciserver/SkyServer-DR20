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
using Microsoft.SqlServer.TransactSql.ScriptDom;
using System.IO;
using System.Text.Json;

namespace SkyserverCore.Controllers
{
    public class SearchToolsController : AuthController
    {
        Globals globals = new Globals();

        private IConfiguration _configuration;

        public SearchToolsController(IConfiguration Configuration, IHttpClientFactory httpClientFactory)
            : base(httpClientFactory)
        {
            _configuration = Configuration;
        }

        [Route("[Controller]", Order = 1)]
        [Route("[Controller]/[action]", Order = 2)]
        [Route("/en/tools/search/searchhome.aspx", Order = 3)]
        public IActionResult Index()
        {
            setAuth();
            return View();
        }

        [Route("[Controller]/[action]", Order = 2)]
        [Route("/en/tools/search/X_Results.aspx", Order = 3)]
        public IActionResult X_Results()
        {
            setAuth();
            ResponseREST rs = new ResponseREST(_httpClientFactory);
            rs.ProcessRequestREST(Request, Response);
            string content = rs.getResult();
            string contentType = rs.getContentType();
            return new ContentResult
            {
                ContentType = contentType,
                Content = content,
                // Pass on the web service's HTTP status code (e.g. 400/500) instead of always returning 200.
                StatusCode = rs.getStatusCode()
            };
        }

        [Route("[Controller]/[action]", Order = 1)]
        [Route("/en/tools/search/sql.aspx", Order = 2)]
        [HttpGet]
        public IActionResult sql(SQLModel sqlModel)
        {
            setAuth();
            if (string.IsNullOrEmpty(sqlModel.cmd))
            {
                sqlModel.cmd = "-- This query does a table JOIN between the imaging (PhotoObj) and spectra\n";
                sqlModel.cmd += "--(SpecObj) tables and includes the necessary columns in the SELECT to upload\n";
                sqlModel.cmd += "--the results to the SAS(Science Archive Server) for FITS file retrieval.\n";
                sqlModel.cmd += "SELECT TOP 10\n";
                sqlModel.cmd += "p.objid,p.ra,p.dec,p.u,p.g,p.r,p.i,p.z,\n";
                sqlModel.cmd += "p.run, p.rerun, p.camcol, p.field,\n";
                sqlModel.cmd += "s.specobjid, s.class, s.z as redshift,\n";
                sqlModel.cmd += "s.plate, s.mjd, s.fiberid\n";
                sqlModel.cmd += "FROM PhotoObj AS p\n";
                sqlModel.cmd += "JOIN SpecObj AS s ON s.bestobjid = p.objid\n";
                sqlModel.cmd += "WHERE \n";
                sqlModel.cmd += "  p.u BETWEEN 0 AND 19.6\n";
                sqlModel.cmd += "  AND g BETWEEN 0 AND 20";
            }
            return PartialView("sql", sqlModel);
        }

        [HttpPost]
        public IActionResult resetsql()
        {
            return RedirectToAction("sql");
        }

        [Route("[Controller]/[action]", Order = 1)]
        [Route("/en/tools/search/sql.aspx", Order = 2)]
        [ActionName("sql")]
        [HttpPost]
        public IActionResult sqlPost(SQLModel sql)
        {
            setAuth();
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

        [HttpPost]
        public IActionResult checkQuery(SQLModel sql)
        {
            setAuth();
            //Incorrect syntax

            var result = IsSQLQueryValid(sql.cmd);
            if (result)
            {
                ResponseREST rs = new ResponseREST(_httpClientFactory);
                rs.ProcessRequestREST(Request, Response);
                if (rs.getResult().Contains("Incorrect syntax"))
                {
                    result = false;
                }
            }

            if (result)
                sql.queryResults = "<h4>Results</h4><html><head><title>SDSS error message</title></head><body bgcolor=white><H3 BGCOLOR=pink><font color=green>Correct syntax</pre></h3></BODY></HTML>";
            else
                sql.queryResults = "<h4>Results</h4><html><head><title>SDSS error message</title></head><body bgcolor=white><H3 BGCOLOR=pink><font color=red>Incorrect syntax</pre></h3></BODY></HTML>";

            return PartialView("sql", sql);
        }

        public bool IsSQLQueryValid(string sql)
        {
            if (string.IsNullOrEmpty(sql)) return false;
            List<string> errors = new List<string>();
            TSql140Parser parser = new TSql140Parser(false);
            TSqlFragment fragment;
            IList<ParseError> parseErrors;

            using (TextReader reader = new StringReader(sql))
            {
                fragment = parser.Parse(reader, out parseErrors);
                if (parseErrors != null && parseErrors.Count > 0)
                {
                    errors = parseErrors.Select(e => e.Message).ToList();
                    return false;
                }
            }
            return true;
        }

       
        [HttpPost]
        public IActionResult ezsearch(SQLModel sql)
        {
            setAuth();
            ResponseREST rs = new ResponseREST(_httpClientFactory);
            rs.ProcessRequestREST(Request, Response);
            sql.queryResults = rs.getResult();
            var view = PartialView("QueryResult", sql);
            view.StatusCode = rs.getStatusCode();
            return view;
        }

        [Route("[Controller]/[action]", Order = 1)]
        [Route("/en/tools/search/form/searchform.aspx", Order = 2)]
        public IActionResult ezsearch()
        {
            setAuth();

            SQLModel predefinedQuery = new SQLModel();
            predefinedQuery.cmd = "";
            return PartialView("ezsearch", predefinedQuery);
        }

        [HttpPost]
        public IActionResult checkezsearchQuery(SQLModel sql)
        {
            setAuth();
            ResponseREST rs = new ResponseREST(_httpClientFactory);
            rs.ProcessRequestREST(Request, Response, true);
            sql.queryResults = rs.getResult();

            var view = PartialView("QueryResult", sql);
            view.StatusCode = rs.getStatusCode();
            return view;
        }

        [HttpGet]
        [Route("[Controller]/[action]", Order = 1)]
        [Route("/en/tools/search/rect.aspx", Order = 2)]
        public IActionResult rect()
        {
            setAuth();
            RectModel predefinedValues = new RectModel();
            predefinedValues.min_ra = "258.2";
            predefinedValues.max_ra = "258.3";
            predefinedValues.min_dec = "64";
            predefinedValues.max_dec = "64.1";
            predefinedValues.max_u = 20;
            predefinedValues.max_g = 20;
            predefinedValues.max_r = 20;
            predefinedValues.max_i = 20;
            predefinedValues.max_z = 20;
            predefinedValues.max_j = 20;
            predefinedValues.max_h = 20;
            predefinedValues.max_k = 20;
            predefinedValues.limit = "10";
            return PartialView("rect", predefinedValues);
        }

        [HttpPost]
        public ContentResult rect(RectModel rectangularSearch)
        {
            setAuth();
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
        [Route("/en/tools/search/radial.aspx", Order = 2)]
        public IActionResult radial()
        {
            setAuth();
            RadialModel predefinedValues = new RadialModel();
            predefinedValues.ra = "258.25";
            predefinedValues.dec = "64.05";
            predefinedValues.radius = "3";
            predefinedValues.max_u = 20;
            predefinedValues.max_g = 20;
            predefinedValues.max_r = 20;
            predefinedValues.max_i = 20;
            predefinedValues.max_z = 20;
            predefinedValues.max_j = 20;
            predefinedValues.max_h = 20;
            predefinedValues.max_k = 20;
            predefinedValues.limit = "10";
            return PartialView("radial", predefinedValues);
        }

        [HttpPost]
        public ContentResult radial(RadialModel radialSearch)
        {
            setAuth();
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
        [Route("/en/tools/search/IQS.aspx", Order = 2)]
        public IActionResult IQS()
        {
            setAuth();
            IQSModel predefinedValues = new IQSModel();
            predefinedValues.radecTextarea = "ra,dec,sep \n 256.443154,58.0255,1.0 \n 29.94136,0.08930,1.0";
            predefinedValues.raMin = "10";
            predefinedValues.decMin = "0.20";
            predefinedValues.raMax = "10.2";
            predefinedValues.decMax = "0.22";
            predefinedValues.ra = "10";
            predefinedValues.dec = "0.2";
            predefinedValues.radius = "5.0";
            predefinedValues.proximityradius = "1.0";
            predefinedValues.limit = "50";
            return PartialView("IQS", predefinedValues);
        }

        [HttpPost]
        public ContentResult IQS(IQSModel IQS)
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
        [Route("/en/tools/search/SQS.aspx", Order = 2)]
        public IActionResult SQS()
        {
            setAuth();
            SQSModel predefinedValues = new SQSModel();
            predefinedValues.limit = "50";
            predefinedValues.raMin = "10";
            predefinedValues.raMax = "10.2";
            predefinedValues.ra = "10";
            predefinedValues.decMin = "0.20";
            predefinedValues.decMax = "0.22";
            predefinedValues.dec = "0.2";
            predefinedValues.radius = "5.0";
            predefinedValues.radiusDefault = "1.0";
            predefinedValues.radecTextarea = "ra,dec,sep \n 256.443154,58.0255,1.0 \n 29.94136,0.08930,1.0";
            ViewData["WSMetadataUrl"] = globals.WSMetadataUrl;
            ViewData["SQLSearchWS"] = globals.SQLSearchWS;
            return PartialView("SQS", predefinedValues);
        }

        [HttpPost]
        public ContentResult SQS(SQSModel SQS)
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
        [Route("/en/tools/search/IRQS.aspx", Order = 2)]
        public IActionResult IRQS()
        {
            setAuth();
            IRQS predefinedValues = new IRQS();
            predefinedValues.ra = "197.61445";
            predefinedValues.dec = "18.43816";
            predefinedValues.radius = "5.0";
            predefinedValues.Lcenter = "330.6607";
            predefinedValues.Bcenter = "80.2696";
            predefinedValues.lbRadius = "5.0";
            predefinedValues.limit = "50";
            return PartialView("IRQS", predefinedValues);
        }
        [HttpPost]
        public ContentResult IRQS(IRQS IRQS)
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

    }
}