using Microsoft.AspNetCore.Mvc;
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
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;

namespace SkyserverCore.Controllers
{
    public class AuthController : Controller
    {
        Globals globals = new Globals();
        protected readonly IHttpClientFactory _httpClientFactory;

        public AuthController() { }

        public AuthController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public void setAuth()
        {
            UserAccess user = Authentication.TryUserLogin(HttpContext);
            ViewBag.GenericModel = new GenericModel() { AuthenticationURL_Login = globals.AuthenticationURL_Login, AuthenticationURL_Logout = globals.AuthenticationURL_Logout };
            ViewData["authURL"] = globals.AuthenticationURL_Login;
            ViewData["doShowSignIn"] = globals.doShowSignIn;
            ViewData["helpdesk"] = globals.HelpDesk;
            string token = "";
            HttpContext.Request.Cookies.TryGetValue("Keystone", out token);
            ViewData["token"] = token;
        }
    }
}