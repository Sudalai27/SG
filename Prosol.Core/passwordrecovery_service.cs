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

namespace Prosol.Core
{
    public partial class passwordrecovery_service : I_pwRecovery
    {
        private readonly IRepository<Prosol_Users> _pw_recovery;
        private readonly IRepository<Prosol_RandomPC> _pw_random;

        public passwordrecovery_service(IRepository<Prosol_Users> pw_recovery, IRepository<Prosol_RandomPC> pw_random)
        {
            this._pw_recovery = pw_recovery;
            this._pw_random = pw_random;
        }


        public IEnumerable<Prosol_Users> sendemail_forPR(string email)
        {
            var query = Query.EQ("EmailId", email);

            var Data = _pw_recovery.FindAll(query).ToList();
            if(Data.Count > 0)
            {
                var Qur = Query.And(Query.EQ("userid", Data[0].Userid), Query.EQ("Date", Convert.ToString(DateTime.Now.Date)));

                var D = _pw_random.FindAll(Qur).ToList();
                if(D.Count >= 5)
                {
                    Data[0].UserName = "Expire";
                    return Data;
                }
            }
            

            return Data;
        }

       public  bool updatepassword(string pw, string userid, int rndm)
        {
            //var query1 = Query.EQ("Userid", userid);

            //var Data = _pw_recovery.FindAll(query1).ToList();
            Random rrr = new Random();

            int num = rrr.Next(20000, 500000);


            var queryy = Query.And( Query.EQ("userid", userid) , Query.EQ("rndm",rndm));
            var Randoms = _pw_random.FindAll(queryy).ToList();
            
            if(Randoms.Count > 0)
            {
               bool bov = _pw_random.Delete(queryy);
            }
            else
            {
                return false;
            }


            if (userid != "undefined")
            {
                var Password = pw;

                var hasNumber = new Regex(@"[0-9]+");
                var hasUpperChar = new Regex(@"[A-Z]+");
                var hasMiniMaxChars = new Regex(@".{8,15}");
                var hasLowerChar = new Regex(@"[a-z]+");
                var hasSymbols = new Regex(@"[!@#$%^&*()_+=\[{\]};:<>|./?,-]");

                if (!hasLowerChar.IsMatch(Password))
                {
                    // ErrorMessage = "Password should contain At least one lower case letter";
                    return false;
                }
                else if (!hasUpperChar.IsMatch(Password))
                {
                    // ErrorMessage = "Password should contain At least one upper case letter";
                    return false;
                }
                else if (!hasMiniMaxChars.IsMatch(Password))
                {
                    //   ErrorMessage = "Password should not be less than or greater than 12 characters";
                    return false;
                }
                else if (!hasNumber.IsMatch(Password))
                {
                    //  ErrorMessage = "Password should contain At least one numeric value";
                    return false;
                }

                else if (!hasSymbols.IsMatch(Password))
                {
                    //  ErrorMessage = "Password should contain At least one special case characters";
                    return false;
                }
                else
                {
                    var query = Query.EQ("Userid", userid);
                    var mx = _pw_recovery.FindOne(query);
                    mx.Password = Password;
                    mx.Createdon = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
                    if (mx.oldpass.Length > 0)
                    {
                        var lst = mx.oldpass.ToList();
                        lst.Add(Password);
                        mx.oldpass = lst.ToArray();

                    }
                    else
                    {
                        mx.oldpass = new string[1] { Password };
                    }
                    var res = _pw_recovery.Add(mx);
                    return res;
                }
            }
            else
                return false;    
            
                
        }

        public bool saveRandom(string userid, int rndm)
        {
            var  i_r = new Prosol_RandomPC();
           // i_r._Id = ObjectId.GenerateNewId();
            i_r.userid = userid;
            i_r.rndm = rndm;
            i_r.Date = Convert.ToString(DateTime.Now.Date);
            bool res1 = _pw_random.Add(i_r);
            return res1;
        }
    }
}