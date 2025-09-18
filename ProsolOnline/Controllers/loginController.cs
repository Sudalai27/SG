using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data;
using CaptchaMvc.HtmlHelpers;
using Prosol.Core.Interface;
using Prosol.Core.Model;
using System.Web.Security;
using System.Web.Routing;
using MongoDB.Driver.Builders;
using System.Configuration;
using MongoDB.Driver;
using System.Web.Caching;

namespace ProsolOnline.Controllers
{
    
    public class loginController : Controller
    {
        private readonly I_login _loginService;
        private readonly IUserAccess _Useraccessservice;
        public loginController(I_login loginService, IUserAccess usracservice)
        {
            _loginService = loginService;
            _Useraccessservice = usracservice;
        }
        // GET: login
        public ActionResult Index()
        {

            //string id = Convert.ToString(Session["userid"]);
            //if (id != "")
            //{
            //    _loginService.UpdateLogOutDate(id);
            //}

            //Request.Form.Clear();
            //Request.ServerVariables.Clear();
            Session["userid"] = null;
            //Session.Abandon();
            //Session.Clear();
            //Session.RemoveAll();
            //   System.Web.HttpContext.Current.Response.Cookies.Add(new HttpCookie("ASP.NET_SessionId", "LogIn"));
           // System.Web.Security.FormsAuthentication.SignOut();
            return View("Login");
        }
        public ActionResult NotFound()
        {
            return View();
        }
        public ActionResult Logout()
        {
            
            
            _loginService.UpdateLoginDate(Session["userid"].ToString(), "LOGOUT");
            FormsAuthentication.SignOut();

            ////try2:
            //HttpCookie oldCookie = new HttpCookie(".ASPXAUTH");
            //oldCookie.Expires = DateTime.Now.AddDays(-1);
            //Response.Cookies.Add(oldCookie);

            ////try3:
            //HttpCookie cookie = FormsAuthentication.GetAuthCookie("ASPXAUTH", false);
            //cookie.Expires = DateTime.Now.AddYears(-30);

            ////try4:
            //Response.Cookies.Clear();

            ////try5:
            //FormsAuthentication.SetAuthCookie(String.Empty, false);

            ////try6:
            //Response.Cookies[".ASPXAUTH"].Value = String.Empty;
            //Response.Cookies.Remove(".ASPXAUTH");
            //Request.Cookies.Remove(".ASPXAUTH");
            ////var x =  Request.Cookies[".ASPXAUTH"].Expires;
            //// Request.Cookies[".ASPXAUTH"].Expires = DateTime.Now.AddDays(-1d);
            //Request.Cookies.Add(new HttpCookie(".ASPXAUTH", ""));
            //Request.Cookies[".ASPXAUTH"].Value = "";
       
            ////string id = Convert.ToString(Session["userid"]);
            ////if (id != "")
            ////{
            ////    _loginService.UpdateLogOutDate(id);
            ////}

            ////Request.Form.Clear();
            ////Request.ServerVariables.Clear();
            Session["userid"] = null;
            Session.Abandon();
            Session.Clear();
            Session.RemoveAll();
            return View("Login");
        }

        [HttpPost]
        public JsonResult checklogin_details()
        {
            //if (this.IsCaptchaValid("Captcha is not valid"))
            //{
            var UserName = Request.Form["UserName"];
            var Password = Request.Form["Password"];
            var CAPTCHAA = Request.Form["Captcha"];

          //  if (CAPTCHAA == Session["cap"].ToString())
          //  {
                var Data = _loginService.checklogin_details(UserName, Password).ToList();
                if (Data.Count > 0)
                {
                    if (Data[0].Islive == "Active")
                    {
                        if (Data[0].ImageId == "3")
                        {
                            if (DateTime.Now <= Data[0].Lastlogin)
                            {
                                var ts = (Data[0].Lastlogin - DateTime.Now);
                                return Json(new { result = "Account is Locked for " + ts.Value.Minutes + " mins, Please try to login after some time" }, JsonRequestBehavior.AllowGet);
                            }
                        }
                        if (DateTime.Now < Convert.ToDateTime("01/01/2026"))
                        {
                            FormsAuthentication.SetAuthCookie(Data[0].UserName, false);
                         

                            Session["fullname"] = Data[0].FirstName + " " + Data[0].LastName;
                            Session["userid"] = Data[0].Userid;
                            Session["username"] = Data[0].UserName;
                            Session["islive"] = Data[0].Islive;
                            Session["Modules"] = Data[0].Modules;
                            List<TargetExn> roles = Data[0].Roles;
                            String[] Modules = Data[0].Modules;
                            if (Modules != null)
                            {
                                string Module = "";
                                foreach (string mdl in Modules)
                                {
                                    Module = Module + mdl + ",";
                                }
                                Session["Modules"] = Module;
                            }

                            string[] arr = new string[roles.Count];
                            if (roles.Count == 1)
                            {
                                Session["rolecat"] = roles[0].Name == "Cataloguer" ? "cataloguer" : "";
                            }
                            else
                            {
                                Session["rolecat"] = "";
                            }


                            if (Data[0].Lastlogin != Convert.ToDateTime("1/1/0001 12:00:00 AM"))
                            {
                                DateTime dateTime;
                                if (DateTime.TryParse(Data[0].Lastlogin.ToString(), System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.AssumeUniversal, out dateTime))
                                {
                                    Session["lastlogin"] = Convert.ToDateTime(Data[0].Lastlogin.ToString()).ToString("MMM dd yyyy hh:mm tt");

                                }
                            }


                            if (roles[0].Name == "SuperAdmin")
                            {
                                Session["access"] = "SuperAdmin";
                                Session["show"] = "true";
                            }
                            else
                            {
                                Session["show"] = "false";
                                string id = Convert.ToString(Session["userid"]);
                                var mx = _Useraccessservice.search(id).ToList();
                                string pages = "";
                                foreach (Prosol_Access mdl in mx)
                                {
                                    pages = pages + mdl.Pages + ",";
                                }
                                Session["access"] = pages;

                            }
                            //List<double> value = new List<double>();
                            //var x = _loginService.getIdeal(Data[0].Userid.ToString());
                            //foreach (Prosol_Idealtime y in x)
                            //{
                            //    double a = Convert.ToDateTime(y.Logouttime).Subtract(Convert.ToDateTime(y.Logintime)).TotalSeconds;
                            //    value.Add(a);
                            //}
                            //int total = value.Sum(a => Convert.ToInt32(a));
                            //TimeSpan timespan = TimeSpan.FromSeconds(total);
                            //int min = timespan.Minutes;
                            //Session["Idealtime"] = min + " Min";


                            return Json(new { result = "Active" }, JsonRequestBehavior.AllowGet);
                        }
                        else
                        {
                            return Json(new { result = "Expired" }, JsonRequestBehavior.AllowGet);
                        }
                    }
                    else return Json(new { result = "InActive" }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var x = _loginService.checklogin_details(UserName, "LockOut").ToList();
                    if (x.Count>0 && x[0].FirstName.Contains("Locked"))
                    {
                        return Json(new { result = x[0].FirstName }, JsonRequestBehavior.AllowGet);
                    }

                    return Json(new { result = "Invalid" }, JsonRequestBehavior.AllowGet);
                    //}
                }
          //  }
           // else
          //  {
             //   return Json(new { result = "Captcha" }, JsonRequestBehavior.AllowGet);
           // }

        }
        private static Random random = new Random();
        public string RandomString()
        {
            string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789abcdefghijklmnopqrstuvxyz";
            var cap = new string(Enumerable.Repeat(chars, 5)
              .Select(s => s[random.Next(s.Length)]).ToArray());
            Session["cap"] = cap;
            return cap;
        }
    }
    public class ThrottleAttribute : ActionFilterAttribute
    {
        private int _API_RATEQUOTA = 20;

        // per x minute value
        private int _API_TIMELIMIT = 1;

        private int _API_BLOCKDURATION = 1;

        private readonly object syncLock = new object();

        public override void OnActionExecuting(ActionExecutingContext actionContext)
        {
            // Extract access_token or id or ip address to uniquely identify an API call
            var access_token = HttpContext.Current.Request.Cookies[".ASPXAUTH"].Value;

            if (access_token != null)
            {

                string throttleBaseKey = GetThrottleBaseKey(access_token);
                string throttleCounterKey = GetThrottleCounterKey(access_token);

                lock (syncLock)
                {
                    //add a listner for new api request count
                    if (HttpRuntime.Cache[throttleBaseKey] == null)
                    {
                        // add api unique key.. this cache will get expire after _API_TIMELIMIT
                        HttpRuntime.Cache.Add(throttleBaseKey,
                            DateTime.UtcNow,
                            null,
                            DateTime.Now.AddMinutes(_API_TIMELIMIT),
                            Cache.NoSlidingExpiration,
                            CacheItemPriority.High,
                            null);

                        // add count as value for that api.. this cache will get expire after _API_TIMELIMIT
                        HttpRuntime.Cache.Add(throttleCounterKey,
                           1,
                           null,
                           DateTime.Now.AddMinutes(_API_TIMELIMIT),
                           Cache.NoSlidingExpiration,
                           CacheItemPriority.High,
                           null);
                    }
                    else
                    {
                        //listener exists for api request count
                        var current_requests = (int)HttpRuntime.Cache[throttleCounterKey];

                        if (current_requests < _API_RATEQUOTA)
                        {
                            // increase api count
                           HttpRuntime.Cache.Insert(throttleCounterKey,
                           current_requests + 1,
                           null,
                           DateTime.Now.AddMinutes(_API_TIMELIMIT),
                           Cache.NoSlidingExpiration,
                           CacheItemPriority.High,
                           null);
                        }

                        //hit rate limit, wait for another 5 minutes (_API_BLOCKDURATION)
                        else
                        {
                            HttpRuntime.Cache.Insert(throttleBaseKey,
                           DateTime.UtcNow,
                           null,
                           DateTime.Now.AddMinutes(_API_BLOCKDURATION),
                           Cache.NoSlidingExpiration,
                           CacheItemPriority.High,
                           null);

                            HttpRuntime.Cache.Insert(throttleCounterKey,
                          current_requests + 1,
                          null,
                          DateTime.Now.AddMinutes(_API_BLOCKDURATION),
                          Cache.NoSlidingExpiration,
                          CacheItemPriority.High,
                          null);

                            Forbidden(actionContext);
                        }
                    }
                }
            }
            else
            {
                BadRequest(actionContext);
            }

            base.OnActionExecuting(actionContext);
        }

        private string GetThrottleBaseKey(string app_id)
        {
            return Identifier.THROTTLE_BASE_IDENTIFIER + app_id;
        }

        private string GetThrottleCounterKey(string app_id)
        {
            return Identifier.THROTTLE_COUNTER_IDENTIFIER + app_id;
        }

        private void BadRequest(ActionExecutingContext actionContext)
        {
            actionContext.Result = new RedirectToRouteResult(new
                                    RouteValueDictionary(new { controller = "Login", action = "LOGOUT", area = "" }));
        }

        private void Forbidden(ActionExecutingContext actionContext)
        {
            actionContext.Result = new RedirectToRouteResult(new
                                   RouteValueDictionary(new { controller = "Login", action = "LOGOUT", area = "" }));
           
        }

    }

    public static class Identifier
    {
        public static readonly string THROTTLE_BASE_IDENTIFIER = "LA_THROTTLE_BASE_";
        public static readonly string THROTTLE_COUNTER_IDENTIFIER = "LA_THROTTLE_COUNT_";
    }

    public class AuthorizationPrivilegeFilter : ActionFilterAttribute
    {

        private static string _connectionString = ConfigurationManager.ConnectionStrings["ProsolConnect"].ConnectionString;

        private static MongoServer _server = new MongoClient(_connectionString).GetServer();
        // private string _collectionName;
        private MongoDatabase _db;
        public AuthorizationPrivilegeFilter()
        {
            _db = _server.GetDatabase(MongoUrl.Create(_connectionString).DatabaseName);

        }
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {


            if (HttpContext.Current.Request.Cookies[".ASPXAUTH"] != null)
            {
                var ASPXAUTH = HttpContext.Current.Request.Cookies[".ASPXAUTH"].Value;
                var query = Query.EQ("AUTH", ASPXAUTH);
                var sts = _db.GetCollection<Prosol.Core.Model.Prosol_Users>("Prosol_Users").FindOne(query);
                if (sts == null)
                {
                    filterContext.Result = new RedirectToRouteResult(new
                                   RouteValueDictionary(new { controller = "Login", action = "LOGOUT", area = "" }));
                }
            }
            base.OnActionExecuting(filterContext);
        }

        //}
    }

}