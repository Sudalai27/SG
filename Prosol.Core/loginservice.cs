using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Prosol.Core.Interface;
using Prosol.Core.Model;
using MongoDB.Bson;
using MongoDB.Driver.Builders;
using MongoDB.Driver;
using System.Text.RegularExpressions;
using System.Globalization;
using System.ServiceModel;

namespace Prosol.Core
{
    public partial class loginservice : I_login
    {
        private readonly IRepository<Prosol_Users> _loginUsers;
        private readonly IRepository<Prosol_Idealtime> _Idealtime;
        public loginservice(IRepository<Prosol_Users> loginUsers, IRepository<Prosol_Idealtime> Idealtime)
        {   
            this._loginUsers = loginUsers;
            this._Idealtime = Idealtime;
        }


        public IEnumerable<Prosol_Users> checklogin_details(string Username, string Password)        {

            if (Password == "LockOut")            {
                // var query = Query.EQ("UserName", BsonRegularExpression.Create(new Regex(Username.TrimStart().TrimEnd(), RegexOptions.IgnoreCase)));
                var LisstData = _loginUsers.FindAll().ToList();                var Data = LisstData.AsQueryable().Where(x => x.UserName.ToLower() == Username.Trim().ToLower()).ToList();                if (Data.Count>0)                {                    var Updte = new UpdateBuilder();                    if (Data[0].ImageId == "3")
                    {                        if (DateTime.Now <= Data[0].Lastlogin)                        {                            var ts = (Data[0].Lastlogin - DateTime.Now);                            Data[0].FirstName = "Account is Locked for " + ts.Value.Minutes + " mins, Please try to login after some time";                            return Data;                        }                        return Data;                    }                    else if (Data[0].ImageId == "2")                    {                        Updte = Update.Set("Lastlogin", DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc).AddMinutes(30)).Set("ImageId", "3");                    }                    else if (Data[0].ImageId == "1")                    {                        Updte = Update.Set("Lastlogin", DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc)).Set("ImageId", "2");

                    }                    else if (Data[0].ImageId == "0")                    {                        Updte = Update.Set("Lastlogin", DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc)).Set("ImageId", "1");

                    }                    var qy = Query.EQ("Userid", Data[0].Userid);                    var flg = UpdateFlags.Upsert;                    var res = _loginUsers.Update(qy, Updte, flg);                    return Data;                }

            }

            else            {
                // var query = Query.And(Query.Matches("UserName", BsonRegularExpression.Create(new Regex(Username.TrimStart().TrimEnd(), RegexOptions.IgnoreCase))), Query.EQ("Password", Password));
                //var Data = _loginUsers.FindAll(query);
                var LisstData = _loginUsers.FindAll().ToList();
                var Data = LisstData.AsQueryable().Where(x => x.UserName.ToLower() == Username.Trim().ToLower() && x.Password.Trim().Equals(Password)).ToList();

                return Data;            }                      return new List<Prosol_Users>();        }

        public void UpdateLoginDate(string uid, string ASPXAUTH)
        {
            var Updte = new UpdateBuilder();
           
            var query = Query.EQ("Userid", uid);
            if (ASPXAUTH == "LOGOUT")
            {
                Updte = Update.Set("Lastlogin", DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc)).Set("ImageId", "0").Set("AUTH", "");
            }
            else
            {
                Updte = Update.Set("Lastlogin", DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc)).Set("ImageId", "0").Set("AUTH", ASPXAUTH);
            }
            var flg = UpdateFlags.Upsert;
            var res = _loginUsers.Update(query, Updte, flg);

            
            //
            //var lmd = new Prosol_Idealtime();
            //lmd.userid = uid;
            //lmd.Logintime = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
            //_Idealtime.Add(lmd);

        }
        public void UpdateLogOutDate(string uid)
        {
            var query = Query.And(Query.EQ("userid", uid), Query.NE("Logintime", BsonNull.Value), Query.EQ("Logouttime", BsonNull.Value));
            var Updte = Update.Set("Logouttime", DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc));
            var flg = UpdateFlags.Upsert;
            var res = _Idealtime.Update(query, Updte, flg);
        }

        public List<Prosol_Idealtime> getIdeal(string uid)
        {
            var x = Convert.ToString(DateTime.Now.Date);
            var date = DateTime.Parse(Convert.ToString(x, new CultureInfo("en-US", true)));
            date = DateTime.SpecifyKind(date, DateTimeKind.Utc);
            var date1 = DateTime.Parse(Convert.ToString(x, new CultureInfo("en-US", true)));
            date1 = date1.AddDays(1);
            date1 = DateTime.SpecifyKind(date1, DateTimeKind.Utc);
            var query = Query.And(Query.EQ("userid", uid), Query.NE("Logouttime", BsonNull.Value), Query.GTE("Logintime", BsonDateTime.Create(date)), Query.LTE("Logintime", BsonDateTime.Create(date1)));
            var res = _Idealtime.FindAll(query).ToList();
            return res;

        }

    }
}
