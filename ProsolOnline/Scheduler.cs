using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Threading;
using System.Configuration;
using Prosol.Core.Interface;
using Prosol.Core;
using MongoDB.Driver;
using Prosol.Core.Model;
using MongoDB.Bson;
using MongoDB.Driver.Builders;
using System.Text.RegularExpressions;
using System.Net.Mail;
using System.Net;

namespace TestWeb
{
    public class Scheduler : IHttpModule
    {
        private static string _connectionString = ConfigurationManager.ConnectionStrings["prosolconnect"].ConnectionString;

        private static MongoServer _server = new MongoClient(_connectionString).GetServer();

        // private string _collectionName;

        private static MongoDatabase _db;

        protected static Timer timer;
        protected static object someAction;
        static Scheduler()
        {
            _db = _server.GetDatabase(MongoUrl.Create(_connectionString).DatabaseName);
            someAction = new object();
        }
        void IHttpModule.Init(HttpApplication application)
        {
            if (timer == null)
            {
                var timerCallback = new TimerCallback(ProcessSomething);
                // var startTime = 14400000;
                var startTime = 12;
                long timerInterval = Convert.ToInt64(ConfigurationSettings.AppSettings["SchedulerInterval"]); // 5 Minutes
                timer = new Timer(timerCallback, null, startTime, timerInterval);
            }
        }

        protected void ProcessSomething(object state)
        {
            lock (someAction)
            {
                try
                {
                    var day = DateTime.Today.DayOfWeek;


                    if ((DateTime.Now.Hour >= 13 && DateTime.Now.Hour <= 14) || (DateTime.Now.Hour >= 22 && DateTime.Now.Hour <= 23))
                    {
                        catalogOneTimeLog();
                        QCOneTimeLog();
                    }
                    else
                    {
                        catalogLog();
                        QCLog();
                    }
                }
                catch (Exception e)
                {

                }
            }


        }
        protected void catalogLog()
        {
            DateTime Cur_dte = DateTime.SpecifyKind(DateTime.Today, DateTimeKind.Utc);


            var users = _db.GetCollection<Prosol_Users>("Prosol_Users");
            var Data = _db.GetCollection<Prosol_Datamaster>("Prosol_Datamaster");
            var Log = _db.GetCollection<Prosol_Performence>("Prosol_Performence");
            var qrry = Query.And(Query.EQ("Roles.Name", "Cataloguer"), Query.EQ("Islive", "Active"));
            var resLst = users.Find(qrry).ToList();
            foreach (var ucde in resLst)
            {
                var day = DateTime.Today.DayOfWeek;

                // Previous
                var sort = SortBy.Descending("CreatedOn");
                // var qry = Query.And(Query.EQ("UserId", ucde.Userid), Query.And(Query.GTE("CreatedOn", BsonDateTime.Create(Pre_dte)), Query.LT("CreatedOn", BsonDateTime.Create(Cur_dte))));
                var qry = Query.And(Query.EQ("UserId", ucde.Userid), Query.EQ("Role", "Catalogue"));
                var Log_Lst = Log.Find(qry).SetSortOrder(sort).ToList();
                if (Log_Lst.Count > 0)
                {
                    DateTime Str_dte = DateTime.SpecifyKind(DateTime.Today, DateTimeKind.Utc);
                    var Data_qry = Query.And(Query.EQ("Catalogue.UserId", ucde.Userid), Query.And(Query.GTE("Catalogue.UpdatedOn", BsonDateTime.Create(Str_dte)), Query.LT("Catalogue.UpdatedOn", BsonDateTime.Create(Cur_dte.AddDays(1)))));


                    var Lst = Data.Find(Data_qry).ToList();
                    if (Lst.Count > 0)
                    {
                        var mdl = new Prosol_Performence();


                        mdl.CreatedOn = Cur_dte;
                        mdl.UserId = ucde.Userid;
                        mdl.UserName = ucde.UserName;
                        mdl.Role = "Catalogue";
                        mdl.UpdatedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
                        mdl.Target = ucde.Target != null ? Convert.ToInt16(ucde.Target) : 0;
                        var availQry = Query.And( Query.EQ("Catalogue.UserId", ucde.Userid), Query.Or(Query.EQ("ItemStatus", 0), Query.EQ("ItemStatus", 1)));
                        var avLst = Data.Find(availQry).ToList();
                        if (avLst.Count > 0)
                        {
                            //var availLst = (from i in Lst where (i.ItemStatus == 2 || i.ItemStatus == 3) select i).ToList();
                            mdl.Avail = avLst.Count;
                        }
                        //completed
                        var completedLst = (from i in Lst where i.ItemStatus >= 2 && i.Reworkcat != "rev" select i).ToList();
                        mdl.Completed = completedLst.Count;

                        //rework
                        var Rework_qry = Query.And( Query.EQ("Catalogue.UserId", ucde.Userid), Query.EQ("Reworkcat", "rev"), Query.And(Query.GTE("RejectedBy.UpdatedOn", BsonDateTime.Create(Cur_dte)), Query.LT("RejectedBy.UpdatedOn", BsonDateTime.Create(Cur_dte.AddDays(1)))));
                        var Rework_Lst = Data.Find(Rework_qry).ToList();
                        if (Lst.Count > 0)
                        {
                            mdl.Rework = Rework_Lst.Count;
                        }
                        else mdl.Rework = 0;
                        // var reworkLst = (from i in Lst where i.ItemStatus == 0 && i.Reworkcat == "rev" select i).ToList();
                        //  mdl.Rework = reworkLst.Count;


                        //pending

                        mdl.Pending = !string.IsNullOrEmpty(ucde.Target) ? mdl.Completed >= Convert.ToInt16(ucde.Target) ? 0 : Convert.ToInt16(ucde.Target) - mdl.Completed : 0;

                        var p1 = (from i in Lst where i.ItemStatus == -1 select i).ToList();
                        mdl.CLF = p1.Count;

                        qry = Query.And(Query.EQ("Role", "Catalogue"), Query.EQ("UserId", ucde.Userid), Query.And(Query.GTE("CreatedOn", BsonDateTime.Create(Cur_dte)), Query.LT("CreatedOn", BsonDateTime.Create(Cur_dte.AddDays(1)))));
                        Log_Lst = Log.Find(qry).SetSortOrder(sort).ToList();
                        if (Log_Lst.Count > 0)
                        {
                            mdl._id = Log_Lst[0]._id;
                            Log.Save(mdl);
                        }
                        else Log.Insert(mdl);
                    }
                }
                else
                {
                    DateTime Str_dte = DateTime.SpecifyKind(DateTime.Today, DateTimeKind.Utc);
                    var Data_qry = Query.And(Query.EQ("Catalogue.UserId", ucde.Userid), Query.And(Query.GTE("Catalogue.UpdatedOn", BsonDateTime.Create(Cur_dte)), Query.LT("Catalogue.UpdatedOn", BsonDateTime.Create(Cur_dte.AddDays(1)))));


                    var Lst = Data.Find(Data_qry).ToList();
                    if (Lst.Count > 0)
                    {
                        var mdl = new Prosol_Performence();

                        mdl.CreatedOn = Cur_dte;
                        mdl.UserId = ucde.Userid;
                        mdl.UserName = ucde.UserName;
                        mdl.Role = "Catalogue";
                        mdl.UpdatedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
                        mdl.Target = ucde.Target != null ? Convert.ToInt16(ucde.Target) : 0;
                        // Avail
                        var availQry = Query.And( Query.EQ("Catalogue.UserId", ucde.Userid), Query.Or(Query.EQ("ItemStatus", 0), Query.EQ("ItemStatus", 1)));
                        var avLst = Data.Find(availQry).ToList();
                        if (avLst.Count > 0)
                        {
                            //var availLst = (from i in Lst where (i.ItemStatus == 2 || i.ItemStatus == 3) select i).ToList();
                            mdl.Avail = avLst.Count;
                        }

                        //completed
                        var completedLst = (from i in Lst where i.ItemStatus >= 2 && i.Reworkcat != "rev" select i).ToList();
                        mdl.Completed = completedLst.Count;

                        //rework
                        var Rework_qry = Query.And(Query.EQ("Catalogue.UserId", ucde.Userid), Query.EQ("Reworkcat", "rev"), Query.And(Query.GTE("RejectedBy.UpdatedOn", BsonDateTime.Create(Cur_dte)), Query.LT("RejectedBy.UpdatedOn", BsonDateTime.Create(Cur_dte.AddDays(1)))));
                        var Rework_Lst = Data.Find(Rework_qry).ToList();
                        if (Lst.Count > 0)
                        {
                            mdl.Rework = Rework_Lst.Count;
                        }
                        else mdl.Rework = 0;
                        //  var reworkLst = (from i in Lst where i.ItemStatus == 0 && i.Reworkcat == "rev" select i).ToList();
                        // mdl.Rework = reworkLst.Count;
                        //pending

                        mdl.Pending = !string.IsNullOrEmpty(ucde.Target) ? (mdl.Completed >= Convert.ToInt16(ucde.Target)) ? 0 : Convert.ToInt16(ucde.Target) - (mdl.Completed) : 0;

                        var p1 = (from i in Lst where i.ItemStatus == -1 select i).ToList();
                        mdl.CLF = p1.Count;
                        qry = Query.And(Query.EQ("Role", "Catalogue"), Query.EQ("UserId", ucde.Userid), Query.And(Query.GTE("CreatedOn", BsonDateTime.Create(Cur_dte)), Query.LT("CreatedOn", BsonDateTime.Create(Cur_dte.AddDays(1)))));
                        Log_Lst = Log.Find(qry).SetSortOrder(sort).ToList();
                        if (Log_Lst.Count > 0)
                        {
                            mdl._id = Log_Lst[0]._id;
                            Log.Save(mdl);
                        }
                        else Log.Insert(mdl);

                    }


                }
            }
        }
        protected void QCLog()
        {
            DateTime Cur_dte = DateTime.SpecifyKind(DateTime.Today, DateTimeKind.Utc);


            var users = _db.GetCollection<Prosol_Users>("Prosol_Users");
            var Data = _db.GetCollection<Prosol_Datamaster>("Prosol_Datamaster");
            var Log = _db.GetCollection<Prosol_Performence>("Prosol_Performence");
            var qrry = Query.And(Query.EQ("Roles.Name", "Reviewer"), Query.EQ("Islive", "Active"));
            var resLst = users.Find(qrry).ToList();
            foreach (var ucde in resLst)
            {

                var day = DateTime.Today.DayOfWeek;

                // Previous
                var sort = SortBy.Descending("CreatedOn");
                var qry = Query.And(Query.EQ("UserId", ucde.Userid), Query.EQ("Role", "QC"));
                var Log_Lst = Log.Find(qry).SetSortOrder(sort).ToList();
                if (Log_Lst.Count > 0)
                {
                    DateTime Str_dte = DateTime.SpecifyKind(DateTime.Today, DateTimeKind.Utc);
                    var Data_qry = Query.And( Query.EQ("Review.UserId", ucde.Userid), Query.And(Query.GTE("Review.UpdatedOn", BsonDateTime.Create(Cur_dte)), Query.LT("Review.UpdatedOn", BsonDateTime.Create(Cur_dte.AddDays(1)))));


                    var Lst = Data.Find(Data_qry).ToList();
                    if (Lst.Count > 0)
                    {
                        var mdl = new Prosol_Performence();

                        mdl.CreatedOn = Cur_dte;
                        mdl.UserId = ucde.Userid;
                        mdl.UserName = ucde.UserName;
                        mdl.Role = "QC";
                        mdl.UpdatedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
                        mdl.Target = ucde.Target != null ? Convert.ToInt16(ucde.Target) : 0;

                        //avail
                        var availQry = Query.And( Query.EQ("Review.UserId", ucde.Userid), Query.Or(Query.EQ("ItemStatus", 2), Query.EQ("ItemStatus", 3)));
                        var avLst = Data.Find(availQry).ToList();
                        if (avLst.Count > 0)
                        {
                            //var availLst = (from i in Lst where (i.ItemStatus == 2 || i.ItemStatus == 3) select i).ToList();
                            mdl.Avail = avLst.Count;
                        }
                        //completed
                        var completedLst = (from i in Lst where i.ItemStatus >= 4 select i).ToList();
                        mdl.Completed = completedLst.Count;

                        //rework
                        mdl.Rework = 0;

                        DateTime dte = Log_Lst[0].CreatedOn;
                        //pending

                        mdl.Pending = !string.IsNullOrEmpty(ucde.Target) ? mdl.Completed >= Convert.ToInt16(ucde.Target) ? 0 : Convert.ToInt16(ucde.Target) - mdl.Completed : 0;

                        var p1 = (from i in Lst where i.ItemStatus == -1 select i).ToList();
                        mdl.CLF = p1.Count;

                        qry = Query.And(Query.EQ("Role", "QC"), Query.EQ("UserId", ucde.Userid), Query.And(Query.GTE("CreatedOn", BsonDateTime.Create(Cur_dte)), Query.LT("CreatedOn", BsonDateTime.Create(Cur_dte.AddDays(1)))));
                        Log_Lst = Log.Find(qry).SetSortOrder(sort).ToList();
                        if (Log_Lst.Count > 0)
                        {
                            mdl._id = Log_Lst[0]._id;
                            Log.Save(mdl);
                        }
                        else Log.Insert(mdl);
                    }
                    else
                    {
                        var mdl = new Prosol_Performence();

                        mdl.CreatedOn = Cur_dte;
                        mdl.UserId = ucde.Userid;
                        mdl.UserName = ucde.UserName;
                        mdl.Role = "QC";
                        mdl.UpdatedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
                        mdl.Target = ucde.Target != null ? Convert.ToInt16(ucde.Target) : 0;

                        //avail
                        var availQry = Query.And(Query.EQ("Review.UserId", ucde.Userid), Query.Or(Query.EQ("ItemStatus", 2), Query.EQ("ItemStatus", 3)));
                        var avLst = Data.Find(availQry).ToList();
                        if (avLst.Count > 0)
                        {
                            //var availLst = (from i in Lst where (i.ItemStatus == 2 || i.ItemStatus == 3) select i).ToList();
                            mdl.Avail = avLst.Count;
                        }
                        mdl.Completed = 0;
                        mdl.Rework = 0;
                        DateTime dte = Log_Lst[0].CreatedOn;
                        mdl.Pending = 0;
                        mdl.CLF = 0;

                        qry = Query.And(Query.EQ("Role", "QC"), Query.EQ("UserId", ucde.Userid), Query.And(Query.GTE("CreatedOn", BsonDateTime.Create(Cur_dte)), Query.LT("CreatedOn", BsonDateTime.Create(Cur_dte.AddDays(1)))));
                        Log_Lst = Log.Find(qry).SetSortOrder(sort).ToList();
                        if (Log_Lst.Count > 0)
                        {
                            mdl._id = Log_Lst[0]._id;
                            Log.Save(mdl);
                        }
                        else Log.Insert(mdl);
                    }
                }
                else
                {
                    DateTime Str_dte = DateTime.SpecifyKind(DateTime.Today, DateTimeKind.Utc);
                    var Data_qry = Query.And( Query.EQ("Review.UserId", ucde.Userid), Query.And(Query.GTE("Review.UpdatedOn", BsonDateTime.Create(Cur_dte)), Query.LT("Review.UpdatedOn", BsonDateTime.Create(Cur_dte.AddDays(1)))));

                    var Lst = Data.Find(Data_qry).ToList();
                    if (Lst.Count > 0)
                    {
                        var mdl = new Prosol_Performence();

                        mdl.CreatedOn = Cur_dte;
                        mdl.UserId = ucde.Userid;
                        mdl.UserName = ucde.UserName;
                        mdl.Role = "QC";
                        mdl.UpdatedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
                        mdl.Target = ucde.Target != null ? Convert.ToInt16(ucde.Target) : 0;

                        var availQry = Query.And( Query.EQ("Review.UserId", ucde.Userid), Query.Or(Query.EQ("ItemStatus", 2), Query.EQ("ItemStatus", 3)));
                        var avLst = Data.Find(availQry).ToList();
                        if (avLst.Count > 0)
                        {
                            //var availLst = (from i in Lst where (i.ItemStatus == 2 || i.ItemStatus == 3) select i).ToList();
                            mdl.Avail = avLst.Count;
                        }
                        //completed
                        var completedLst = (from i in Lst where i.ItemStatus >= 4 select i).ToList();
                        mdl.Completed = completedLst.Count;

                        //rework
                        mdl.Rework = 0;

                        //pending

                        mdl.Pending = !string.IsNullOrEmpty(ucde.Target) ? (mdl.Completed >= Convert.ToInt16(ucde.Target)) ? 0 : Convert.ToInt16(ucde.Target) - (mdl.Completed) : 0;

                        var p1 = (from i in Lst where i.ItemStatus == -1 select i).ToList();
                        mdl.CLF = p1.Count;

                        qry = Query.And(Query.EQ("Role", "QC"), Query.EQ("UserId", ucde.Userid), Query.And(Query.GTE("CreatedOn", BsonDateTime.Create(Cur_dte)), Query.LT("CreatedOn", BsonDateTime.Create(Cur_dte.AddDays(1)))));
                        Log_Lst = Log.Find(qry).SetSortOrder(sort).ToList();
                        if (Log_Lst.Count > 0)
                        {
                            mdl._id = Log_Lst[0]._id;
                            Log.Save(mdl);
                        }
                        else Log.Insert(mdl);

                    }




                }
            }
        }


        protected void catalogOneTimeLog()
        {
            //  DateTime Cur_dte = DateTime.SpecifyKind(DateTime.Today, DateTimeKind.Utc);


            var users = _db.GetCollection<Prosol_Users>("Prosol_Users");
            var Data = _db.GetCollection<Prosol_Datamaster>("Prosol_Datamaster");
            var Log = _db.GetCollection<Prosol_Performence>("Prosol_Performence");
            var qrry = Query.And(Query.EQ("Roles.Name", "Cataloguer"), Query.EQ("Islive", "Active"));
            var resLst = users.Find(qrry).ToList();
            foreach (var ucde in resLst)
            {

                DateTime dte = DateTime.SpecifyKind(Convert.ToDateTime("11/22/2021"), DateTimeKind.Utc);
                DateTime Cur_dte = DateTime.SpecifyKind(DateTime.Today, DateTimeKind.Utc);
                var Data_qry = Query.And( Query.GTE("ItemStatus", 2), Query.EQ("Catalogue.UserId", ucde.Userid), Query.And(Query.GTE("Catalogue.UpdatedOn", BsonDateTime.Create(dte)), Query.LT("Catalogue.UpdatedOn", BsonDateTime.Create(Cur_dte.AddDays(1)))));
                var Lst = Data.Find(Data_qry).ToList();
                if (Lst.Count > 0)
                {

                    for (; dte <= DateTime.SpecifyKind(DateTime.Today, DateTimeKind.Utc); dte = dte.AddDays(1))
                    {
                        var completedLst = Lst.Where(x => (x.Catalogue.UpdatedOn >= dte && x.Catalogue.UpdatedOn < dte.AddDays(1))).ToList();

                        if (completedLst.Count > 0)
                        {

                            var qry = Query.And(Query.EQ("Role", "Catalogue"), Query.EQ("UserId", ucde.Userid), Query.And(Query.GTE("CreatedOn", BsonDateTime.Create(dte)), Query.LT("CreatedOn", BsonDateTime.Create(dte.AddDays(1)))));
                            var Log_Lst = Log.Find(qry).ToList();
                            if (Log_Lst.Count > 0)
                            {
                                Log_Lst[0].UserId = ucde.Userid;
                                Log_Lst[0].UserName = ucde.UserName;
                                Log_Lst[0].Role = "Catalogue";
                                Log_Lst[0].UpdatedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
                                Log_Lst[0].Completed = completedLst.Count;
                                Log_Lst[0].Pending = !string.IsNullOrEmpty(ucde.Target) ? Log_Lst[0].Completed >= Convert.ToInt16(ucde.Target) ? 0 : Convert.ToInt16(ucde.Target) - Log_Lst[0].Completed : 0;
                                Log.Save(Log_Lst[0]);
                            }
                            else
                            {
                                var obj = new Prosol_Performence();
                                obj.UserId = ucde.Userid;
                                obj.UserName = ucde.UserName;
                                obj.Role = "Catalogue";
                                obj.CreatedOn = dte;
                                obj.UpdatedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
                                obj.Completed = completedLst.Count;
                                obj.Pending = !string.IsNullOrEmpty(ucde.Target) ? completedLst.Count >= Convert.ToInt16(ucde.Target) ? 0 : Convert.ToInt16(ucde.Target) - completedLst.Count : 0;
                                Log.Insert(obj);
                            }
                            //    
                        }

                    }
                }

            }
        }
        protected void QCOneTimeLog()
        {
            //  DateTime Cur_dte = DateTime.SpecifyKind(DateTime.Today, DateTimeKind.Utc);


            var users = _db.GetCollection<Prosol_Users>("Prosol_Users");
            var Data = _db.GetCollection<Prosol_Datamaster>("Prosol_Datamaster");
            var Log = _db.GetCollection<Prosol_Performence>("Prosol_Performence");
            var qrry = Query.And(Query.EQ("Roles.Name", "Reviewer"), Query.EQ("Islive", "Active"));
            var resLst = users.Find(qrry).ToList();
            foreach (var ucde in resLst)
            {

                DateTime dte = DateTime.SpecifyKind(Convert.ToDateTime("11/22/2021"), DateTimeKind.Utc);
                DateTime Cur_dte = DateTime.SpecifyKind(DateTime.Today, DateTimeKind.Utc);
                var Data_qry = Query.And(Query.GTE("ItemStatus", 4), Query.EQ("Review.UserId", ucde.Userid), Query.And(Query.GTE("Review.UpdatedOn", BsonDateTime.Create(dte)), Query.LT("Review.UpdatedOn", BsonDateTime.Create(Cur_dte.AddDays(1)))));
                var Lst = Data.Find(Data_qry).ToList();
                if (Lst.Count > 0)
                {

                    for (; dte <= DateTime.SpecifyKind(DateTime.Today, DateTimeKind.Utc); dte = dte.AddDays(1))
                    {
                        var completedLst = Lst.Where(x => (x.Review.UpdatedOn >= dte && x.Review.UpdatedOn < dte.AddDays(1))).ToList();

                        if (completedLst.Count > 0)
                        {
                            //completed
                            var qry = Query.And(Query.EQ("Role", "QC"), Query.EQ("UserId", ucde.Userid), Query.And(Query.GTE("CreatedOn", BsonDateTime.Create(dte)), Query.LT("CreatedOn", BsonDateTime.Create(dte.AddDays(1)))));
                            var Log_Lst = Log.Find(qry).ToList();
                            if (Log_Lst.Count > 0)
                            {
                                Log_Lst[0].Completed = completedLst.Count;
                                Log_Lst[0].Pending = !string.IsNullOrEmpty(ucde.Target) ? Log_Lst[0].Completed >= Convert.ToInt16(ucde.Target) ? 0 : Convert.ToInt16(ucde.Target) - Log_Lst[0].Completed : 0;
                                Log_Lst[0].UserId = ucde.Userid;
                                Log_Lst[0].UserName = ucde.UserName;
                                Log_Lst[0].Role = "QC";
                                Log_Lst[0].UpdatedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
                                Log.Save(Log_Lst[0]);
                            }
                            else
                            {
                                var obj = new Prosol_Performence();
                                obj.UserId = ucde.Userid;
                                obj.UserName = ucde.UserName;
                                obj.Role = "QC";
                                obj.CreatedOn = dte;
                                obj.UpdatedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
                                obj.Completed = completedLst.Count;
                                obj.Pending = !string.IsNullOrEmpty(ucde.Target) ? completedLst.Count >= Convert.ToInt16(ucde.Target) ? 0 : Convert.ToInt16(ucde.Target) - completedLst.Count : 0;
                                Log.Insert(obj);
                            }
                            //   else Log.Insert(mdl);
                        }

                    }
                }

            }
        }
        public void Dispose() { }

    }
    public class UserList
    {
        public string Name { set; get; }
        public int Completed { set; get; }
        public int TotalTarget { set; get; }
        public string Category { set; get; }
        public string Role { set; get; }
        public string Email { set; get; }

    }
}