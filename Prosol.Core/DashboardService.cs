using MongoDB.Bson;
using MongoDB.Driver.Builders;
using Prosol.Core.Interface;
using Prosol.Core.Model;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prosol.Core
{
    public class DashboardService : IDashboard
    {
        private readonly IRepository<Prosol_Vendor> _VendorRepository;
        private readonly IRepository<Prosol_Datamaster> _DatamasterRepository;
        private readonly IRepository<Prosol_NounModifiers> _nounModifierRepository;
        private readonly IRepository<Prosol_Users> _usersRepository;
        private readonly IRepository<Prosol_ERPInfo> _erpRepository;
        private readonly IRepository<Prosol_Plants> _PlanttRepository;
        private readonly IRepository<Prosol_Request> _ItemRequestRepository;
        private readonly IRepository<Prosol_Performence> _PerformenceRepository;
        private readonly IRepository<Prosol_BatchInfo> _BatchinfoRepository;
        public DashboardService(IRepository<Prosol_Vendor> vendorRepository,
            IRepository<Prosol_Datamaster> datamasterRepository,
            IRepository<Prosol_NounModifiers> nounModifierRepository,
            IRepository<Prosol_Users> usersRepository,
            IRepository<Prosol_ERPInfo> erpRepository,
            IRepository<Prosol_Plants> PlantRepository,
                IRepository<Prosol_Performence> PerformenceRepository,
            IRepository<Prosol_Request> itemRequestRepository,
            IRepository<Prosol_BatchInfo> BatchinfoRepository)
        {

            this._VendorRepository = vendorRepository;
            this._DatamasterRepository = datamasterRepository;
            this._nounModifierRepository = nounModifierRepository;
            this._usersRepository = usersRepository;
            this._erpRepository = erpRepository;
            this._PlanttRepository = PlantRepository;
            this._PerformenceRepository = PerformenceRepository;
            this._ItemRequestRepository = itemRequestRepository;
            this._BatchinfoRepository = BatchinfoRepository;

        }
        public List<Prosol_Dashboard> BindTotalItem(string[] plants)
        {
            List<Prosol_Dashboard> LstDash = new List<Prosol_Dashboard>();

            if (plants == null)
            {
                var PltQry = Query.EQ("Islive", true);
                var plantLst = _PlanttRepository.FindAll(PltQry).ToList();
                plants = new string[plantLst.Count];
                int i = 0;
                foreach (Prosol_Plants mdl in plantLst)
                {
                    plants[i] = mdl.Plantcode;
                    i++;
                }

            }
            foreach (string pnt in plants)
            {
                Prosol_Dashboard mdl = new Prosol_Dashboard();
                string[] flds = { "Itemcode", "Plant", "Plant_" };
                var fields = Fields.Include(flds).Exclude("_id");
                var query = Query.EQ("Plant", pnt);
                var plantList = _erpRepository.FindAll(fields, query).ToList();


                string[] flds1 = { "Itemcode", "UpdatedOn" };
                var fields1 = Fields.Include(flds1).Exclude("_id");

                //total release
                // var query1 = Query.And(Query.Or(Query.EQ("Duplicates", ""), Query.EQ("Duplicates",BsonNull.Value)), Query.EQ("ItemStatus", 6));
                var query1 = Query.EQ("ItemStatus", 6);

                var dataList = _DatamasterRepository.FindAll(fields1, query1);

                var TotCreated = (from data in dataList join plant in plantList on data.Itemcode equals plant.Itemcode select data).ToList();
                if (TotCreated.Count > 0)
                {
                    mdl.DataList = TotCreated;
                    mdl.TotCreated = TotCreated.Count;
                }
                //total duplicate
                var query2 = Query.And(Query.And(Query.NE("Duplicates", ""), Query.NE("Duplicates", BsonNull.Value)), Query.EQ("ItemStatus", 6));

                var dataList1 = _DatamasterRepository.FindAll(fields1, query2);

                var totduplicate = (from data in dataList1 join plant in plantList on data.Itemcode equals plant.Itemcode select data).ToList();
                if (totduplicate.Count > 0)
                {
                    mdl.TotDuplicate = totduplicate.Count;
                }
                mdl.PlantCode = pnt;
                var PltQry = Query.EQ("Plantcode", pnt);
                var plantName = _PlanttRepository.FindOne(PltQry);
                mdl.PlantName = plantName.Plantname;

                //total catalogue
                var query3 = Query.And(Query.GTE("ItemStatus", 0), Query.LT("ItemStatus", 2));
                var dataList2 = _DatamasterRepository.FindAll(fields1, query3);
                var totCatalogue = (from data in dataList2 join plant in plantList on data.Itemcode equals plant.Itemcode select data).ToList();
                if (totCatalogue.Count > 0)
                {
                    mdl.TotCatalogue = totCatalogue.Count;
                }

                //total Review
                var query4 = Query.And(Query.GTE("ItemStatus", 2), Query.LT("ItemStatus", 4));
                var dataList3 = _DatamasterRepository.FindAll(fields1, query4);
                var totReview = (from data in dataList3 join plant in plantList on data.Itemcode equals plant.Itemcode select data).ToList();
                if (totReview.Count > 0)
                {
                    mdl.TotReview = totReview.Count;
                }

                //total release
                var query5 = Query.And(Query.GTE("ItemStatus", 4), Query.LT("ItemStatus", 6));
                var dataList4 = _DatamasterRepository.FindAll(fields1, query5);
                var TotRelease = (from data in dataList4 join plant in plantList on data.Itemcode equals plant.Itemcode select data).ToList();
                if (TotRelease.Count > 0)
                {
                    mdl.TotRelease = TotRelease.Count;
                }


                ////total R code
                //var Rcode = Query.EQ("Maincode", "R");

                //var RcodeList = _DatamasterRepository.FindAll(fields1, Rcode);
                //var TotRequest = (from data in RcodeList join plant in plantList on data.Itemcode equals plant.Itemcode select data).ToList();
                //if (TotRequest.Count > 0)
                //{
                //    mdl.TotRequest = TotRequest.Count;
                //}
                ////total D code
                //var Dcode = Query.EQ("Maincode", "D");

                //var DcodeList = _DatamasterRepository.FindAll(fields1, Dcode);
                //var TotApprove = (from data in DcodeList join plant in plantList on data.Itemcode equals plant.Itemcode select data).ToList();
                //if (TotApprove.Count > 0)
                //{
                //    mdl.TotApprove = TotApprove.Count;
                //}
                ////total Deactivated codes

                //var query8 = Query.EQ("ItemStatus", -1);

                //var dataList7 = _DatamasterRepository.FindAll(fields1, query8);
                //var TotReject = (from data in dataList7 join plant in plantList on data.Itemcode equals plant.Itemcode select data).ToList();
                //if (TotReject.Count > 0)
                //{
                //    mdl.TotReject = TotReject.Count;
                //}



                LstDash.Add(mdl);
            }
            //total vendor
            string[] fld = { "Code", "UpdatedOn" };
            var feids = Fields.Include(fld).Exclude("_id");
            var query9 = Query.EQ("Enabled", true);
            var dataList8 = _VendorRepository.FindAll(feids, query9).ToList();
            if (dataList8.Count > 0)
            {
                LstDash[0].TotVendors = dataList8.Count;
                LstDash[0].VendorDataList = dataList8;
            }

            //total noun modifier
            string[] ffdld = { "Noun", "Modifier", "UpdatedOn" };
            var fedids = Fields.Include(ffdld).Exclude("_id");
            var dataList9 = _nounModifierRepository.FindAll(fedids).ToList();
            if (dataList9.Count > 0)
            {
                LstDash[0].TotNounModifiers = dataList9.Count;
                LstDash[0].NMDataList = dataList9;
            }
            return LstDash;
        }
        public List<Prosol_Dashboard> BindReleaser(string[] plants, List<TargetExn> UserRole, string userId)
        {
            List<Prosol_Dashboard> LstDash = new List<Prosol_Dashboard>();
            int flg = 0;
            
            foreach (TargetExn dl in UserRole)
            {
                if (dl.Name == "Releaser")
                {
                    flg = 1;

                }

            }
            if (flg == 1)
            {
               
                    Prosol_Dashboard mdl = new Prosol_Dashboard();
                    string[] flds = { "Itemcode", "Plant", "Plant_" };
                    var fields = Fields.Include(flds).Exclude("_id");

                    var usrLst = new List<Prosol_Users>();
                    if (UserRole[0].Name == "SuperAdmin")
                    {
                        var UsrQry = Query.EQ("Roles.Name", "Releaser");
                        usrLst = _usersRepository.FindAll(UsrQry).ToList();
                    }
                    else
                    {
                        var UsrQry = Query.And(Query.EQ("Roles.Name", "Releaser"), Query.EQ("Userid", userId));
                        usrLst = _usersRepository.FindAll(UsrQry).ToList();

                    }

                    // var UsrQry = Query.And(Query.In("Plantcode", new BsonArray(plants)), Query.EQ("Roles.Name", "Releaser"));
                    // var usrLst = _usersRepository.FindAll(UsrQry).ToList();


                    string[] flds1 = { "Itemcode", "UpdatedOn", "Release", "Review", "Catalogue", "ItemStatus", "Rework" };
                    var fields1 = Fields.Include(flds1).Exclude("_id");

                    //  var query1 = Query.Or(Query.EQ("Duplicates", ""), Query.EQ("Duplicates", BsonNull.Value));
                    var dataList = _DatamasterRepository.FindAll(fields1).ToList();
                    List<Prosol_showDetail> resLst = new List<Prosol_showDetail>();

                    foreach (Prosol_Users usr in usrLst)
                    {
                        Prosol_showDetail shwmdl = new Prosol_showDetail();
                        shwmdl.Username = usr.UserName;

                        var TotCreated = (from data in dataList where data.Release != null && data.Release.UserId == usr.Userid select data).ToList();
                        if (TotCreated.Count > 0)
                        {
                            var p = (from i in TotCreated where i.ItemStatus >= 4 && i.ItemStatus < 6 select i).ToList();
                            shwmdl.Pending = p.Count;

                            var c = (from i in TotCreated where i.ItemStatus == 6 select i).ToList();
                            shwmdl.Completed = c.Count;

                            // var r = (from i in TotCreated where i.ItemStatus >= 4 && i.ItemStatus < 6 && i.Rework != null select i).ToList();
                            shwmdl.Rework = 0;

                            resLst.Add(shwmdl);

                            mdl.showdetail = resLst;

                        LstDash.Add(mdl);
                    }

                    }

                   
                
            }
            return LstDash;

        }
        public List<Prosol_Dashboard> BindReview(string[] plants, List<TargetExn> UserRole, string userId)
        {
            List<Prosol_Dashboard> LstDash = new List<Prosol_Dashboard>();
            int flg = 0;
            if (plants == null)
            {
                var PltQry = Query.EQ("Islive", true);
                var plantLst = _PlanttRepository.FindAll(PltQry).ToList();
                plants = new string[plantLst.Count];
                int i = 0;
                foreach (Prosol_Plants mdl in plantLst)
                {
                    plants[i] = mdl.Plantcode;
                    i++;
                }
                flg = 1;
            }
            foreach (TargetExn dl in UserRole)
            {
                if (dl.Name == "Reviewer")
                {
                    flg = 1;

                }

            }
            if (flg == 1)
            {
                foreach (string pnt in plants)
                {
                    Prosol_Dashboard mdl = new Prosol_Dashboard();
                    string[] flds = { "Itemcode", "Plant", "Plant_" };
                    var fields = Fields.Include(flds).Exclude("_id");
                    var query = Query.EQ("Plant", pnt);
                    var plantList = _erpRepository.FindAll(fields, query).ToList();

                    mdl.PlantCode = pnt;
                    var PltQry = Query.EQ("Plantcode", pnt);
                    var plntName = _PlanttRepository.FindOne(PltQry);
                    mdl.PlantName = plntName.Plantname;


                    var usrLst = new List<Prosol_Users>();
                    if (UserRole[0].Name == "SuperAdmin")
                    {
                        var UsrQry = Query.And(Query.In("Plantcode", new BsonArray(plants)), Query.EQ("Roles.Name", "Reviewer"));
                        usrLst = _usersRepository.FindAll(UsrQry).ToList();
                    }
                    else
                    {
                        var UsrQry = Query.And(Query.In("Plantcode", new BsonArray(plants)), Query.EQ("Roles.Name", "Reviewer"), Query.EQ("Userid", userId));
                        usrLst = _usersRepository.FindAll(UsrQry).ToList();

                    }

                    // var UsrQry = Query.And(Query.In("Plantcode", new BsonArray(plants)), Query.EQ("Roles.Name", "Reviewer"));
                    //var usrLst = _usersRepository.FindAll(UsrQry).ToList();


                    string[] flds1 = { "Itemcode", "UpdatedOn", "Release", "Review", "Catalogue", "ItemStatus", "Rework" };
                    var fields1 = Fields.Include(flds1).Exclude("_id");

                    //var query1 = Query.EQ("Duplicates", "");
                    var dataList = _DatamasterRepository.FindAll(fields1).ToList();
                    List<Prosol_showDetail> resLst = new List<Prosol_showDetail>();

                    foreach (Prosol_Users usr in usrLst)
                    {
                        Prosol_showDetail shwmdl = new Prosol_showDetail();
                        shwmdl.Username = usr.UserName;

                        var TotCreated = (from data in dataList join plant in plantList on data.Itemcode equals plant.Itemcode where data.Review != null && data.Review.UserId == usr.Userid select data).ToList();
                        if (TotCreated.Count > 0)
                        {
                            var p = (from i in TotCreated where i.ItemStatus >= 2 && i.ItemStatus < 4 && i.Rework == null select i).ToList();
                            shwmdl.Pending = p.Count;

                            var c = (from i in TotCreated where i.ItemStatus >= 4 select i).ToList();
                            shwmdl.Completed = c.Count;

                            var r = (from i in TotCreated where i.ItemStatus >= 2 && i.ItemStatus < 4 && i.Rework != null select i).ToList();
                            shwmdl.Rework = r.Count;

                            resLst.Add(shwmdl);

                            mdl.showdetail = resLst;


                        }

                    }

                    LstDash.Add(mdl);
                }
            }
            return LstDash;

        }
        public List<Prosol_Dashboard> BindCatalogue(string[] plants, List<TargetExn> UserRole, string userId)
        {
            List<Prosol_Dashboard> LstDash = new List<Prosol_Dashboard>();
            int flg = 0;
            if (plants == null && UserRole[0].Name == "SuperAdmin")
            {
                var PltQry = Query.EQ("Islive", true);
                var plantLst = _PlanttRepository.FindAll(PltQry).ToList();
                plants = new string[plantLst.Count];
                int i = 0;
                foreach (Prosol_Plants mdl in plantLst)
                {
                    plants[i] = mdl.Plantcode;
                    i++;
                }
                flg = 1;
            }
            foreach (TargetExn dl in UserRole)
            {
                if (dl.Name == "Cataloguer")
                {
                    flg = 1;

                }

            }
            if (flg == 1)
            {
                foreach (string pnt in plants)
                {
                    Prosol_Dashboard mdl = new Prosol_Dashboard();
                    string[] flds = { "Itemcode", "Plant", "Plant_" };
                    var fields = Fields.Include(flds).Exclude("_id");
                    var query = Query.EQ("Plant", pnt);
                    var plantList = _erpRepository.FindAll(fields, query).ToList();

                    mdl.PlantCode = pnt;
                    var PltQry = Query.EQ("Plantcode", pnt);
                    var plntName = _PlanttRepository.FindOne(PltQry);
                    mdl.PlantName = plntName.Plantname;

                    var usrLst = new List<Prosol_Users>();
                    if (UserRole[0].Name == "SuperAdmin")
                    {
                        var UsrQry = Query.And(Query.In("Plantcode", new BsonArray(plants)), Query.EQ("Roles.Name", "Cataloguer"));
                        usrLst = _usersRepository.FindAll(UsrQry).ToList();
                    }
                    else
                    {
                        var UsrQry = Query.And(Query.In("Plantcode", new BsonArray(plants)), Query.EQ("Roles.Name", "Cataloguer"), Query.EQ("Userid", userId));
                        usrLst = _usersRepository.FindAll(UsrQry).ToList();

                    }




                    string[] flds1 = { "Itemcode", "UpdatedOn", "Release", "Review", "Catalogue", "ItemStatus", "Rework", "Reworkcat" };
                    var fields1 = Fields.Include(flds1).Exclude("_id");

                    // var query1 = Query.Or(Query.EQ("Duplicates", ""), Query.EQ("Duplicates", BsonNull.Value));
                    var dataList = _DatamasterRepository.FindAll(fields1).ToList();
                    List<Prosol_showDetail> resLst = new List<Prosol_showDetail>();

                    foreach (Prosol_Users usr in usrLst)
                    {
                        Prosol_showDetail shwmdl = new Prosol_showDetail();
                        shwmdl.Username = usr.UserName;

                        var TotCreated = (from data in dataList join plant in plantList on data.Itemcode equals plant.Itemcode where data.Catalogue != null && data.Catalogue.UserId == usr.Userid select data).ToList();
                        if (TotCreated.Count > 0)
                        {
                            var p = (from i in TotCreated where i.ItemStatus >= 0 && i.ItemStatus < 2 && i.Reworkcat == null select i).ToList();
                            shwmdl.Pending = p.Count;

                            var c = (from i in TotCreated where i.ItemStatus >= 2 select i).ToList();
                            shwmdl.Completed = c.Count;

                            var r = (from i in TotCreated where i.ItemStatus >= 0 && i.ItemStatus < 2 && i.Reworkcat != null select i).ToList();
                            shwmdl.Rework = r.Count;

                            resLst.Add(shwmdl);

                            mdl.showdetail = resLst;


                        }

                    }

                    LstDash.Add(mdl);
                }
            }
            return LstDash;

        }
        //public List<Prosol_Dashboard> BindApprove(string[] plants, List<TargetExn> UserRole, string userId)
        //{

        //    List<Prosol_Dashboard> LstDash = new List<Prosol_Dashboard>();
        //    int flg = 0;
        //    if (plants == null && UserRole[0].Name == "SuperAdmin")
        //    {
        //        var PltQry = Query.EQ("Islive", true);
        //        var plantLst = _PlanttRepository.FindAll(PltQry).ToList();
        //        plants = new string[plantLst.Count];
        //        int i = 0;
        //        foreach (Prosol_Plants mdl in plantLst)
        //        {
        //            plants[i] = mdl.Plantcode;
        //            i++;
        //        }
        //        flg = 1;
        //    }
        //    foreach (TargetExn dl in UserRole)
        //    {
        //        if (dl.Name == "Approver")
        //        {
        //            flg = 1;

        //        }

        //    }
        //    if (flg == 1)
        //    {
        //        foreach (string pnt in plants)
        //        {
        //            Prosol_Dashboard mdl = new Prosol_Dashboard();
        //            string[] flds = { "Itemcode", "Plant", "Plant_" };
        //            var fields = Fields.Include(flds).Exclude("_id");
        //            var query = Query.EQ("Plant", pnt);
        //            var plantList = _erpRepository.FindAll(fields, query).ToList();

        //            mdl.PlantCode = pnt;
        //            var PltQry = Query.EQ("Plantcode", pnt);
        //            var plntName = _PlanttRepository.FindOne(PltQry);
        //            mdl.PlantName = plntName.Plantname;
        //            var usrLst = new List<Prosol_Users>();
        //            if (UserRole[0].Name == "SuperAdmin")
        //            {
        //                var UsrQry = Query.And(Query.In("Plantcode", new BsonArray(plants)), Query.EQ("Roles.Name", "Approver"));
        //                usrLst = _usersRepository.FindAll(UsrQry).ToList();
        //            }
        //            else
        //            {
        //                var UsrQry = Query.And(Query.In("Plantcode", new BsonArray(plants)), Query.EQ("Roles.Name", "Approver"), Query.EQ("Userid", userId));
        //                usrLst = _usersRepository.FindAll(UsrQry).ToList();

        //            }
        //            string[] flds1 = { "itemId", "plant", "requester", "approver", "itemStatus", "cataloguer" };
        //            var fields1 = Fields.Include(flds1).Exclude("_id");

        //            var query1 = Query.NE("itemStatus", "deleted");
        //            var dataList = _ItemRequestRepository.FindAll(fields1).ToList();
        //            List<Prosol_showDetail> resLst = new List<Prosol_showDetail>();

        //            foreach (Prosol_Users usr in usrLst)
        //            {
        //                Prosol_showDetail shwmdl = new Prosol_showDetail();
        //                shwmdl.Username = usr.UserName;

        //                var TotCreated = (from data in dataList where data.approver != null && data.approver == usr.Userid && data.plant == pnt select data).ToList();
        //                if (TotCreated.Count > 0)
        //                {
        //                    var p = (from i in TotCreated where i.itemStatus == "pending" select i).ToList();
        //                    shwmdl.Pending = p.Count;

        //                    var c = (from i in TotCreated where i.itemStatus == "approved" select i).ToList();
        //                    shwmdl.Completed = c.Count;

        //                    var r = (from i in TotCreated where i.itemStatus == "rejected" select i).ToList();
        //                    shwmdl.Rework = r.Count;

        //                    resLst.Add(shwmdl);

        //                    mdl.showdetail = resLst;


        //                }

        //            }

        //            LstDash.Add(mdl);
        //        }
        //    }
        //    return LstDash;

        //}
        //public List<Prosol_Dashboard> BindRequest(string[] plants, List<TargetExn> UserRole, string userId)
        //{
        //    List<Prosol_Dashboard> LstDash = new List<Prosol_Dashboard>();

        //    int flg = 0;
        //    if (plants == null && UserRole[0].Name == "SuperAdmin")
        //    {
        //        var PltQry = Query.EQ("Islive", true);
        //        var plantLst = _PlanttRepository.FindAll(PltQry).ToList();
        //        plants = new string[plantLst.Count];
        //        int i = 0;
        //        foreach (Prosol_Plants mdl in plantLst)
        //        {
        //            plants[i] = mdl.Plantcode;
        //            i++;
        //        }
        //        flg = 1;
        //    }
        //    foreach (TargetExn dl in UserRole)
        //    {
        //        if (dl.Name == "Requester")
        //            flg = 1;

        //    }
        //    if (flg == 1)
        //    {
        //        foreach (string pnt in plants)
        //        {
        //            Prosol_Dashboard mdl = new Prosol_Dashboard();
        //            string[] flds = { "Itemcode", "Plant", "Plant_" };
        //            var fields = Fields.Include(flds).Exclude("_id");
        //            var query = Query.EQ("Plant", pnt);
        //            var plantList = _erpRepository.FindAll(fields, query).ToList();

        //            mdl.PlantCode = pnt;
        //            var PltQry = Query.EQ("Plantcode", pnt);
        //            var plntName = _PlanttRepository.FindOne(PltQry);
        //            mdl.PlantName = plntName.Plantname;


        //            var usrLst = new List<Prosol_Users>();
        //            if (UserRole[0].Name == "SuperAdmin")
        //            {
        //                var UsrQry = Query.And(Query.In("Plantcode", new BsonArray(plants)), Query.EQ("Roles.Name", "Requester"));
        //                usrLst = _usersRepository.FindAll(UsrQry).ToList();
        //            }
        //            else
        //            {
        //                var UsrQry = Query.And(Query.In("Plantcode", new BsonArray(plants)), Query.EQ("Roles.Name", "Requester"), Query.EQ("Userid", userId));
        //                usrLst = _usersRepository.FindAll(UsrQry).ToList();

        //            }

        //            // var UsrQry = Query.And(Query.In("Plantcode", new BsonArray(plants)), Query.EQ("Roles.Name", "Requester"));
        //            // var usrLst = _usersRepository.FindAll(UsrQry).ToList();


        //            string[] flds1 = { "itemId", "plant", "requester", "approver", "itemStatus", "cataloguer" };
        //            var fields1 = Fields.Include(flds1).Exclude("_id");

        //            var query1 = Query.NE("itemStatus", "deleted");
        //            var dataList = _ItemRequestRepository.FindAll(fields1).ToList();
        //            List<Prosol_showDetail> resLst = new List<Prosol_showDetail>();

        //            foreach (Prosol_Users usr in usrLst)
        //            {
        //                Prosol_showDetail shwmdl = new Prosol_showDetail();
        //                shwmdl.Username = usr.UserName;

        //                var TotCreated = (from data in dataList where data.requester != null && data.requester == usr.Userid && data.plant == pnt select data).ToList();
        //                if (TotCreated.Count > 0)
        //                {
        //                    var p = (from i in TotCreated where i.itemStatus == "pending" select i).ToList();
        //                    shwmdl.Pending = p.Count;

        //                    var c = (from i in TotCreated where i.itemStatus == "approved" select i).ToList();
        //                    shwmdl.Completed = c.Count;

        //                    var r = (from i in TotCreated where i.itemStatus == "rejected" select i).ToList();
        //                    shwmdl.Rework = r.Count;

        //                    resLst.Add(shwmdl);

        //                    mdl.showdetail = resLst;


        //                }

        //            }

        //            LstDash.Add(mdl);
        //        }
        //    }
        //    return LstDash;

        //}



        //target
        public List<Prosol_Dashboard> bindReviewTarget(string[] plants, string userId)
        {
            List<Prosol_Dashboard> LstDash = new List<Prosol_Dashboard>();
               Prosol_Dashboard mdl = new Prosol_Dashboard();
                string[] flds = { "Itemcode", "Plant", "Plant_" };
                var fields = Fields.Include(flds).Exclude("_id");
                var UsrQry =  Query.EQ("Roles.Name", "Reviewer");
                var usrLst = _usersRepository.FindAll(UsrQry).ToList();
                var proUserList = new List<Prosol_Users>();
                foreach (Prosol_Users pro in usrLst)
                {
                    foreach (TargetExn xtn in pro.Roles)
                    {
                        if (xtn.Name == "Reviewer" && xtn.TargetId == userId)
                        {
                            proUserList.Add(pro);
                        }
                    }
                }

                string[] flds1 = { "Itemcode", "UpdatedOn", "Release", "Review", "Catalogue", "ItemStatus", "Rework" };
                var fields1 = Fields.Include(flds1).Exclude("_id");

                // var query1 = Query.Or(Query.EQ("Duplicates", ""), Query.EQ("Duplicates", BsonNull.Value));
                var dataList = _DatamasterRepository.FindAll(fields1).ToList();
                List<Prosol_showDetail> resLst = new List<Prosol_showDetail>();

                foreach (Prosol_Users usr in proUserList)
                {
                    Prosol_showDetail shwmdl = new Prosol_showDetail();
                    shwmdl.Username = usr.UserName;

                    var TotCreated = (from data in dataList where data.Review != null && data.Review.UserId == usr.Userid select data).ToList();
                    if (TotCreated.Count > 0)
                    {
                        var p = (from i in TotCreated where i.ItemStatus >= 2 && i.ItemStatus < 4 && i.Rework == null select i).ToList();
                        shwmdl.Pending = p.Count;

                        var c = (from i in TotCreated where i.ItemStatus >= 4 select i).ToList();
                        shwmdl.Completed = c.Count;

                        var r = (from i in TotCreated where i.ItemStatus >= 2 && i.ItemStatus < 4 && i.Rework != null select i).ToList();
                        shwmdl.Rework = r.Count;

                        resLst.Add(shwmdl);

                        mdl.showdetail = resLst;

                    LstDash.Add(mdl);
                }
                
                }

               

            

            return LstDash;
        }
        public List<Prosol_Dashboard> bindCatalogueTarget(string[] plants, string userId)
        {
            List<Prosol_Dashboard> LstDash = new List<Prosol_Dashboard>();
            foreach (string pnt in plants)
            {
                Prosol_Dashboard mdl = new Prosol_Dashboard();
                string[] flds = { "Itemcode", "Plant", "Plant_" };
                var fields = Fields.Include(flds).Exclude("_id");
                var query = Query.EQ("Plant", pnt);
                var plantList = _erpRepository.FindAll(fields, query).ToList();

                mdl.PlantCode = pnt;
                var PltQry = Query.EQ("Plantcode", pnt);
                var plntName = _PlanttRepository.FindOne(PltQry);
                mdl.PlantName = plntName.Plantname;

                var UsrQry = Query.And(Query.In("Plantcode", new BsonArray(plants)), Query.EQ("Roles.Name", "Cataloguer"));
                var usrLst = _usersRepository.FindAll(UsrQry).ToList();
                var proUserList = new List<Prosol_Users>();
                foreach (Prosol_Users pro in usrLst)
                {
                    foreach (TargetExn xtn in pro.Roles)
                    {
                        if (xtn.Name == "Cataloguer" && xtn.TargetId == userId)
                        {
                            proUserList.Add(pro);
                        }
                    }
                }
                string[] flds1 = { "Itemcode", "UpdatedOn", "Release", "Review", "Catalogue", "ItemStatus", "Rework", "Reworkcat" };
                var fields1 = Fields.Include(flds1).Exclude("_id");

                //  var query1 = Query.Or(Query.EQ("Duplicates", ""), Query.EQ("Duplicates", BsonNull.Value));
                var dataList = _DatamasterRepository.FindAll(fields1).ToList();
                List<Prosol_showDetail> resLst = new List<Prosol_showDetail>();

                foreach (Prosol_Users usr in proUserList)
                {
                    Prosol_showDetail shwmdl = new Prosol_showDetail();
                    shwmdl.Username = usr.UserName;

                    var TotCreated = (from data in dataList join plant in plantList on data.Itemcode equals plant.Itemcode where data.Catalogue != null && data.Catalogue.UserId == usr.Userid select data).ToList();
                    if (TotCreated.Count > 0)
                    {
                        var p = (from i in TotCreated where i.ItemStatus >= 0 && i.ItemStatus < 2 && i.Reworkcat == null select i).ToList();
                        shwmdl.Pending = p.Count;

                        var c = (from i in TotCreated where i.ItemStatus >= 2 select i).ToList();
                        shwmdl.Completed = c.Count;

                        var r = (from i in TotCreated where i.ItemStatus >= 0 && i.ItemStatus < 2 && i.Reworkcat != null select i).ToList();
                        shwmdl.Rework = r.Count;

                        resLst.Add(shwmdl);

                        mdl.showdetail = resLst;


                    }

                }

                LstDash.Add(mdl);

            }

            return LstDash;
        }
        //public List<Prosol_Dashboard> bindApproveTarget(string[] plants, string userId)
        //{
        //    List<Prosol_Dashboard> LstDash = new List<Prosol_Dashboard>();
        //    foreach (string pnt in plants)
        //    {
        //        Prosol_Dashboard mdl = new Prosol_Dashboard();
        //        string[] flds = { "Itemcode", "Plant", "Plant_" };
        //        var fields = Fields.Include(flds).Exclude("_id");
        //        var query = Query.EQ("Plant", pnt);
        //        var plantList = _erpRepository.FindAll(fields, query).ToList();

        //        mdl.PlantCode = pnt;
        //        var PltQry = Query.EQ("Plantcode", pnt);
        //        var plntName = _PlanttRepository.FindOne(PltQry);
        //        mdl.PlantName = plntName.Plantname;

        //       // var UsrQry = Query.And(Query.In("Plantcode", new BsonArray(plants)), Query.EQ("Roles.Name", "Approver"), Query.EQ("Roles.TargetId", userId));
        //       // var usrLst = _usersRepository.FindAll(UsrQry).ToList();

        //        var UsrQry = Query.And(Query.In("Plantcode", new BsonArray(plants)), Query.EQ("Roles.Name", "Approver"));
        //        var usrLst = _usersRepository.FindAll(UsrQry).ToList();
        //        var proUserList = new List<Prosol_Users>();
        //        foreach (Prosol_Users pro in usrLst)
        //        {
        //            foreach (TargetExn xtn in pro.Roles)
        //            {
        //                if (xtn.Name == "Approver" && xtn.TargetId == userId)
        //                {
        //                    proUserList.Add(pro);
        //                }
        //            }
        //        }


        //        string[] flds1 = { "itemId", "plant", "requester", "approver", "itemStatus", "cataloguer" };
        //        var fields1 = Fields.Include(flds1).Exclude("_id");

        //        var query1 = Query.NE("itemStatus", "deleted");
        //        var dataList = _ItemRequestRepository.FindAll(fields1).ToList();
        //        List<Prosol_showDetail> resLst = new List<Prosol_showDetail>();

        //        foreach (Prosol_Users usr in proUserList)
        //        {
        //            Prosol_showDetail shwmdl = new Prosol_showDetail();
        //            shwmdl.Username = usr.UserName;

        //            var TotCreated = (from data in dataList where data.approver != null && data.approver == usr.Userid && data.plant == pnt select data).ToList();
        //            if (TotCreated.Count > 0)
        //            {
        //                var p = (from i in TotCreated where i.itemStatus == "pending" select i).ToList();
        //                shwmdl.Pending = p.Count;

        //                var c = (from i in TotCreated where i.itemStatus == "approved" select i).ToList();
        //                shwmdl.Completed = c.Count;

        //                var r = (from i in TotCreated where i.itemStatus == "rejected" select i).ToList();
        //                shwmdl.Rework = r.Count;

        //                resLst.Add(shwmdl);

        //                mdl.showdetail = resLst;


        //            }

        //        }

        //        LstDash.Add(mdl);

        //    }

        //    return LstDash;
        //}
        //public List<Prosol_Dashboard> bindRequestTarget(string[] plants, string userId)
        //{
        //    List<Prosol_Dashboard> LstDash = new List<Prosol_Dashboard>();
        //    foreach (string pnt in plants)
        //    {
        //        Prosol_Dashboard mdl = new Prosol_Dashboard();
        //        string[] flds = { "Itemcode", "Plant", "Plant_" };
        //        var fields = Fields.Include(flds).Exclude("_id");
        //        var query = Query.EQ("Plant", pnt);
        //        var plantList = _erpRepository.FindAll(fields, query).ToList();

        //        mdl.PlantCode = pnt;
        //        var PltQry = Query.EQ("Plantcode", pnt);
        //        var plntName = _PlanttRepository.FindOne(PltQry);
        //        mdl.PlantName = plntName.Plantname;

        //        // var UsrQry = Query.And(Query.In("Plantcode", new BsonArray(plants)), Query.EQ("Roles.Name", "Requester"), Query.EQ("Roles.TargetId", userId));
        //        //  var usrLst = _usersRepository.FindAll(UsrQry).ToList();
        //        var UsrQry = Query.And(Query.In("Plantcode", new BsonArray(plants)), Query.EQ("Roles.Name", "Requester"));
        //        var usrLst = _usersRepository.FindAll(UsrQry).ToList();
        //        var proUserList = new List<Prosol_Users>();
        //        foreach (Prosol_Users pro in usrLst)
        //        {
        //            foreach (TargetExn xtn in pro.Roles)
        //            {
        //                if (xtn.Name == "Requester" && xtn.TargetId == userId)
        //                {
        //                    proUserList.Add(pro);
        //                }
        //            }
        //        }

        //        string[] flds1 = { "itemId", "plant", "requester", "approver", "itemStatus", "cataloguer" };
        //        var fields1 = Fields.Include(flds1).Exclude("_id");

        //        var query1 = Query.NE("itemStatus", "deleted");
        //        var dataList = _ItemRequestRepository.FindAll(fields1).ToList();
        //        List<Prosol_showDetail> resLst = new List<Prosol_showDetail>();

        //        foreach (Prosol_Users usr in proUserList)
        //        {
        //            Prosol_showDetail shwmdl = new Prosol_showDetail();
        //            shwmdl.Username = usr.UserName;

        //            var TotCreated = (from data in dataList where data.approver != null && data.requester == usr.Userid && data.plant == pnt select data).ToList();
        //            if (TotCreated.Count > 0)
        //            {
        //                var p = (from i in TotCreated where i.itemStatus == "pending" select i).ToList();
        //                shwmdl.Pending = p.Count;

        //                var c = (from i in TotCreated where i.itemStatus == "approved" select i).ToList();
        //                shwmdl.Completed = c.Count;

        //                var r = (from i in TotCreated where i.itemStatus == "rejected" select i).ToList();
        //                shwmdl.Rework = r.Count;

        //                resLst.Add(shwmdl);

        //                mdl.showdetail = resLst;


        //            }

        //        }

        //        LstDash.Add(mdl);

        //    }

        //    return LstDash;
        //}

        // Item History
        public List<Prosol_ActionHistory> BindItemHistory(string[] plants)
        {
            List<Prosol_ActionHistory> LstDash = new List<Prosol_ActionHistory>();

            if (plants == null)
            {
                var PltQry = Query.EQ("Islive", true);
                var plantLst = _PlanttRepository.FindAll(PltQry).ToList();
                plants = new string[plantLst.Count];
                int i = 0;
                foreach (Prosol_Plants mdl in plantLst)
                {
                    plants[i] = mdl.Plantcode;
                    i++;
                }

            }
            foreach (string pnt in plants)
            {
                Prosol_ActionHistory mdl = new Prosol_ActionHistory();
                string[] flds = { "Itemcode", "Plant", "Plant_" };
                var fields = Fields.Include(flds).Exclude("_id");
                var query = Query.EQ("Plant", pnt);
                var plantList = _erpRepository.FindAll(fields, query).ToList();

                var PltQry = Query.EQ("Plantcode", pnt);
                var plantName = _PlanttRepository.FindOne(PltQry);
                mdl.Plant = plantName.Plantname;

                string[] flds1 = { "Itemcode", "UpdatedOn", "Catalogue", "Review", "Release", "ItemStatus" };
                var fields1 = Fields.Include(flds1).Exclude("_id");


                var date = DateTime.SpecifyKind(DateTime.Now.AddDays(-60), DateTimeKind.Utc);

                // date = DateTime.Parse(date, new CultureInfo("en-US", true));
                // date = DateTime.SpecifyKind(date, DateTimeKind.Utc);

                //total catalogue
                //var QryAll =  Query.LT("UpdatedOn", BsonDateTime.Create(DateTime.SpecifyKind(DateTime.Now.AddDays(-60), DateTimeKind.Utc)));
                // var query3 = Query.LT("ItemStatus", 2);
                var dataList2 = _DatamasterRepository.FindAll(fields1);
                var totCatalogue = (from data in dataList2 join plant in plantList on data.Itemcode equals plant.Itemcode where data.Catalogue != null && data.Catalogue.UpdatedOn >= date && data.ItemStatus > 1 select data).ToList();
                if (totCatalogue.Count > 0)
                {
                    foreach (Prosol_Datamaster pdm in totCatalogue)
                    {
                        mdl = new Prosol_ActionHistory();
                      //  mdl.Datetime = DateTime.Parse(pdm.Catalogue.UpdatedOn.ToString());
                        //  mdl.Datetime = DateTime.Parse(pdm.Catalogue.UpdatedOn.ToString(), new CultureInfo("en-US", true));
                       // mdl.ActionPerformed = "Item code : " + pdm.Itemcode + " , has been catalogued by " + pdm.Catalogue.Name;
                        LstDash.Add(mdl);
                    }

                }

                //total Review
                // var query4 = Query.And(Query.GTE("ItemStatus", 2), Query.LT("ItemStatus", 4));
                var dataList3 = _DatamasterRepository.FindAll(fields1);
                var totReview = (from data in dataList3 join plant in plantList on data.Itemcode equals plant.Itemcode where data.Review != null && data.Review.UpdatedOn >= date && data.ItemStatus > 3 select data).ToList();
                if (totReview.Count > 0)
                {
                    foreach (Prosol_Datamaster pdm in totReview)
                    {
                        mdl = new Prosol_ActionHistory();
                      //  mdl.Datetime = DateTime.Parse(pdm.Review.UpdatedOn.ToString());
                       // mdl.ActionPerformed = "Item code : " + pdm.Itemcode + " , has been reviewed by " + pdm.Review.Name;
                        LstDash.Add(mdl);
                    }
                }

                //total release
                // var query5 = Query.And(Query.GTE("ItemStatus", 4), Query.LT("ItemStatus", 6));
                var dataList4 = _DatamasterRepository.FindAll(fields1);
                var TotRelease = (from data in dataList4 join plant in plantList on data.Itemcode equals plant.Itemcode where data.Release != null && data.Release.UpdatedOn >= date && data.ItemStatus == 6 select data).ToList();
                if (TotRelease.Count > 0)
                {
                    foreach (Prosol_Datamaster pdm in TotRelease)
                    {
                        mdl = new Prosol_ActionHistory();
                      //  mdl.Datetime = DateTime.Parse(pdm.Release.UpdatedOn.ToString());
                      //  mdl.ActionPerformed = "Item code : " + pdm.Itemcode + " , has been released by " + pdm.Release.Name;
                        LstDash.Add(mdl);
                    }
                }


                //total request pending

                var usrLst = _usersRepository.FindAll().ToList();

                // string[] fds = { "itemId", "Plant","requestedOn", };
                // var filds = Fields.Include(fds).Exclude("_id");

                var query6 = Query.EQ("plant", pnt);
                var dataList5 = _ItemRequestRepository.FindAll(query6).ToList();
                if (dataList5.Count > 0)
                {
                    foreach (Prosol_Request pdm in dataList5)
                    {
                        mdl = new Prosol_ActionHistory();
                        var uName = (from usr in usrLst where usr.Userid == pdm.requester select new { Name = usr.UserName }).ToList();

                     //   mdl.Datetime = DateTime.Parse(pdm.requestedOn.ToString());
                       // mdl.ActionPerformed = "Item code : " + pdm.itemId + " , has been requested by " + uName[0].Name;
                        LstDash.Add(mdl);
                    }
                }

                //total request approved
                var query7 = Query.And(Query.EQ("itemStatus", "approved"), Query.EQ("plant", pnt));
                var dataList6 = _ItemRequestRepository.FindAll(query7).ToList();
                if (dataList6.Count > 0)
                {
                    foreach (Prosol_Request pdm in dataList6)
                    {
                        mdl = new Prosol_ActionHistory();
                        var uName = (from usr in usrLst where usr.Userid == pdm.approver select new { Name = usr.UserName }).ToList();

                     //   mdl.Datetime = DateTime.Parse(pdm.approvedOn.ToString());
                     //   mdl.ActionPerformed = "Item code : " + pdm.itemId + " , has been approved by " + uName[0].Name;
                        LstDash.Add(mdl);
                    }
                }
                //total request rejected
                var query8 = Query.And(Query.EQ("itemStatus", "rejected"), Query.EQ("plant", pnt));
                var dataList7 = _ItemRequestRepository.FindAll(query8).ToList();
                if (dataList7.Count > 0)
                {
                    foreach (Prosol_Request pdm in dataList7)
                    {
                        mdl = new Prosol_ActionHistory();
                        var uName = (from usr in usrLst where usr.Userid == pdm.requester select new { Name = usr.UserName }).ToList();

                     //   mdl.Datetime = DateTime.Parse(pdm.requestedOn.ToString());
                     //   mdl.ActionPerformed = "Item code : " + pdm.itemId + " , has been rejected by " + uName[0].Name;
                        LstDash.Add(mdl);
                    }
                }


            }
            //  if (LstDash.Count > 0)
            var newLst = LstDash.ToList();
            return newLst;
        }



        ////ItemHistoryGO
        //wrote by saikat chowdhury 07/01/2019


        public List<Prosol_Request> BindRequest(DateTime dte, DateTime dte1, string Uid)
        {
            dte = DateTime.SpecifyKind(dte, DateTimeKind.Utc);
            dte1 = DateTime.SpecifyKind(dte1, DateTimeKind.Utc);
            var QreAll = Query.And(Query.Or(Query.EQ("Requester", Uid), Query.EQ("approver", Uid)), Query.GTE("requestedOn", BsonDateTime.Create(dte)), Query.LT("requestedOn", BsonDateTime.Create(dte1.AddDays(1))));
            var dataList = _ItemRequestRepository.FindAll(QreAll).ToList();
            return dataList;
        }
        public List<Prosol_Request> BindItemtime(string Requestid)
        {
            var Qre =Query.EQ("requestId", Requestid);
            var dataList = _ItemRequestRepository.FindAll(Qre).ToList();
            var list = new List<Prosol_Request>();
            foreach(Prosol_Request t in dataList)
            {
                var n = new Prosol_Request();
                var Qrey = Query.EQ("Itemcode", t.itemId);
                var DN = _DatamasterRepository.FindOne(Qrey);
                n.itemId = t.itemId;
                n.requestedOn = t.requestedOn;
                n.approvedOn = t.approvedOn;
                if(DN != null)
                {
                    n.subGroup = Convert.ToString(DN.Catalogue.UpdatedOn) != null ? Convert.ToString(DN.Catalogue.UpdatedOn) : "-";
                    n.group = DN.Review != null && Convert.ToString(DN.Review.UpdatedOn) != null ? Convert.ToString(DN.Review.UpdatedOn) : "-";
                    n.Manufacturer = DN.Release != null && Convert.ToString(DN.Release.UpdatedOn) != null ? Convert.ToString(DN.Release.UpdatedOn) : "-";
                    
                }
                list.Add(n);
            }
           


            return list;
        }

        public List<Prosol_ActionHistory> BindItemHistory2(DateTime dte, DateTime dte1,string role)
        {
           
           
            List<Prosol_ActionHistory> LstDash = new List<Prosol_ActionHistory>();
            dte = DateTime.SpecifyKind(dte, DateTimeKind.Utc);
            dte1 = DateTime.SpecifyKind(dte1, DateTimeKind.Utc);
            for (; dte <= dte1; dte = dte.AddDays(1))
            {
                if (role == "cat")
                {
                  //  catalogLog();
                    int cunt = 0;
                    var QryAll = Query.And(Query.GTE("Catalogue.UpdatedOn", BsonDateTime.Create(dte)), Query.LT("Catalogue.UpdatedOn", BsonDateTime.Create(dte.AddDays(1))));
                    var dataList = _DatamasterRepository.FindAll(QryAll).ToList();
                    if (dataList.Count > 0)
                    {
                        var mdl = new Prosol_ActionHistory();
                        mdl.CreatedOn = DateTime.Parse(dte.ToString());

                        var p = (from i in dataList where i.ItemStatus > 1 select i).ToList();
                        mdl.Completed = p.Count;

                        var p1 = (from i in dataList where i.ItemStatus == -1 select i).ToList();
                        mdl.Clarification = p1.Count;

                        var p2 = (from i in dataList where i.ItemStatus < 2 && i.ItemStatus != -1 select i).ToList();
                        mdl.Pending = p2.Count;



                        mdl.total = dataList.Count;


                        LstDash.Add(mdl);
                    }
                  
                   

                }else
                {
                   // QCLog();
                    int cunt = 0;
                    var QryAll = Query.And(Query.GTE("Review.UpdatedOn", BsonDateTime.Create(dte)), Query.LT("Review.UpdatedOn", BsonDateTime.Create(dte.AddDays(1))));
                    var dataList = _DatamasterRepository.FindAll(QryAll).ToList();
                    if (dataList.Count > 0)
                    {
                        var mdl = new Prosol_ActionHistory();
                        mdl.CreatedOn = DateTime.Parse(dte.ToString());
                        var p = (from i in dataList where i.ItemStatus > 3 select i).ToList();
                        mdl.Completed = p.Count;

                        // var p1 = (from i in dataList where i.ItemStatus == -1 select i).ToList();
                        mdl.Clarification = 0;

                        var p2 = (from i in dataList where i.ItemStatus == 2 select i).ToList();
                        mdl.Pending = p2.Count;
                        mdl.total = dataList.Count;


                        LstDash.Add(mdl);
                    }
                }

            }

            //////LstDash = LstDash.OrderBy(x => x.CreatedOn);
            return LstDash;
        }

        public List<list_details> BindOverAll(DateTime dte, DateTime dte1)
        {
            dte = DateTime.SpecifyKind(dte, DateTimeKind.Utc);
            dte1 = DateTime.SpecifyKind(dte1, DateTimeKind.Utc);

            var qry_f_cat_req = Query.And(Query.NE("Catalogue", BsonNull.Value), Query.GTE("Catalogue.UpdatedOn", BsonDateTime.Create(dte)), Query.LT("Catalogue.UpdatedOn", BsonDateTime.Create(dte1.AddDays(1))));
            var catcount1 = _DatamasterRepository.FindAll(qry_f_cat_req).ToList();

            var cat_tot = from r in catcount1
                          where (r.Catalogue != null || (r.RejectedBy != null && r.RejectedBy.UserId == r.Catalogue.UserId))
                          group r by r.Catalogue.Name into g
                          select new
                          {
                              Name = g.Key,
                              Req = g.Count(),
                              Completed = (from a in g where a.ItemStatus > 1 select a).Count(),
                              Pending = (from a in g where a.ItemStatus < 2 && a.ItemStatus != -1 select a).Count()
                              //  Clarification = (from a in g where a.RejectedBy != null && a.RejectedBy.UserId != a.Catalogue.UserId select a).Count()

                          };

            List<list_details> ld = new List<list_details>();
            var user_res = _usersRepository.FindAll();
            foreach (var ur in user_res)
            {

                if (cat_tot.Any(cus => cus.Name == ur.UserName))
                {
                    if (cat_tot.Any(cus => cus.Name == ur.UserName))
                    {
                        list_details ld1 = new list_details();
                        // if (ur.UserName != "Clarification")
                        // {
                        ld1.name = ur.UserName;
                        ld1.cat_comp = cat_tot.Where(x => x.Name == ur.UserName).SingleOrDefault().Completed;
                        ld1.cat_pen = cat_tot.Where(x => x.Name == ur.UserName).SingleOrDefault().Pending;
                        ld1.cat_req = cat_tot.Where(x => x.Name == ur.UserName).SingleOrDefault().Req;
                        var s = ((Convert.ToDecimal(ld1.cat_comp) / Convert.ToDecimal(ld1.cat_req)) * 100);
                        ld1.cat_clf = Convert.ToInt16(Math.Round(s));
                        ld.Add(ld1);
                        //}
                    }

                }

            }



            return ld;

        }

        public List<list_details> BindOverAllQC(DateTime dte, DateTime dte1)
        {
            dte = DateTime.SpecifyKind(dte, DateTimeKind.Utc);
            dte1 = DateTime.SpecifyKind(dte1, DateTimeKind.Utc);

            var qry_f_cat_req = Query.And(Query.NE("Review", BsonNull.Value), Query.GTE("Review.UpdatedOn", BsonDateTime.Create(dte)), Query.LT("Review.UpdatedOn", BsonDateTime.Create(dte1.AddDays(1))));
            var catcount1 = _DatamasterRepository.FindAll(qry_f_cat_req).ToList();

          
            var Rev_tot = from r in catcount1
                          where (r.Review != null || (r.RejectedBy != null && r.RejectedBy.UserId == r.Review.UserId))
                          group r by r.Review.Name into g
                          select new
                          {
                              RevName = g.Key,
                              RevReq = g.Count(),
                              RevCompleted = (from a in g where a.ItemStatus > 3 select a).Count(),
                              RevPending = (from a in g where (a.ItemStatus == 2 || a.ItemStatus == 3) && a.ItemStatus != -1 select a).Count()
                              //  Clarification = (from a in g where a.RejectedBy != null && a.RejectedBy.UserId != a.Catalogue.UserId select a).Count()

                          };
            List<list_details> ld = new List<list_details>();
            var user_res = _usersRepository.FindAll();
            foreach (var ur in user_res)
            {

              
                if (Rev_tot.Any(cus => cus.RevName == ur.UserName))
                {
                    if (Rev_tot.Any(cus => cus.RevName == ur.UserName))
                    {
                        list_details ld1 = new list_details();
                        ld1.Revname = ur.UserName;
                        ld1.Rev_comp = Rev_tot.Where(x => x.RevName == ur.UserName).SingleOrDefault().RevCompleted;
                        ld1.Rev_pen = Rev_tot.Where(x => x.RevName == ur.UserName).SingleOrDefault().RevPending;
                        ld1.Rev_req = Rev_tot.Where(x => x.RevName == ur.UserName).SingleOrDefault().RevReq;
                        var y = ((Convert.ToDecimal(ld1.Rev_comp) / Convert.ToDecimal(ld1.Rev_req)) * 100);
                        ld1.Rev_clf = Convert.ToInt16(Math.Round(y));
                        ld.Add(ld1);
                    }

                }
            }



            return ld;

        }

        public list_details Bindoverallinfo()
        {
            var x = new list_details();

            var req = Query.EQ("Role", "QC");
            var ListQCComp = _PerformenceRepository.FindAll(req).ToList();
            int qccount = 0;
            foreach(var sob in ListQCComp)
            {
                qccount = qccount + sob.Completed;
            }
            //QC info
            x.Rev_req = 122000;
            x.Rev_comp = qccount;      
            x.Rev_pen = x.Rev_req - x.Rev_comp;
            var s = ((Convert.ToDecimal(x.Rev_comp) / Convert.ToDecimal(x.Rev_req)) * 100);
            x.Rev_clf = Convert.ToInt16(Math.Round(s));
            //Cat info

            req = Query.EQ("Role", "Catalogue");
            var ListcatComp = _PerformenceRepository.FindAll(req).ToList();
            int catcount = 0;
            foreach (var sob in ListcatComp)
            {
                catcount = catcount + sob.Completed;
            }
            x.cat_comp = catcount;
            x.cat_pen = x.Rev_req - x.cat_comp;

            var c = ((Convert.ToDecimal(x.cat_comp) / Convert.ToDecimal(x.Rev_req)) * 100);
            x.cat_clf = Convert.ToInt16(Math.Round(c));

            //tool info
            var sort = SortBy.Descending("UpdatedOn");
            var dt= DateTime.SpecifyKind(DateTime.Today, DateTimeKind.Utc);
           // var updateDate = Query.EQ("CreatedOn", BsonDateTime.Create(dt));
            var showDate = _PerformenceRepository.FindAll(sort).ToList(); ;
            x.name = showDate[0].UpdatedOn.ToString("dd-MMM hh:mm tt");
            return x;
           

        }
        public List<Showpro> BindPerform()
        {
            var Lst = new List<Showpro>();
            var DelLst = new List<Showpro>();
            var batchlist = _BatchinfoRepository.FindAll().ToList();
            foreach(var b in batchlist)
            {
                var DL = new Showpro();
                var x = b.BarchId.LastIndexOf("_");
                DL.date =Convert.ToDateTime(b.BarchId.Substring(x + 1,2)+"/"+ b.BarchId.Substring(x + 3,2)+"/"+ b.BarchId.Substring(x + 5,4)).ToString("MM/dd/yy");
                DL.completed = b.Delivered;
                DelLst.Add(DL);
            }
            var planList = new List<Showpro>();
            var planobj = new Showpro();
            planobj.date = "09/12/2022";
            planobj.completed = 3000;
            planList.Add(planobj);
            planobj = new Showpro();
            planobj.date = "09/23/2022";
            planobj.completed = 4000;
            planList.Add(planobj);
            planobj = new Showpro();
            planobj.date = "10/14/2022";
            planobj.completed = 8000;
            planList.Add(planobj);
            planobj = new Showpro();
            planobj.date = "10/31/2022";
            planobj.completed = 6000;
            planList.Add(planobj);
            planobj = new Showpro();
            planobj.date = "11/14/2022";
            planobj.completed = 6000;
            planList.Add(planobj);
            planobj = new Showpro();
            planobj.date = "11/28/2022";
            planobj.completed = 6000;
            planList.Add(planobj);
            planobj = new Showpro();
            planobj.date = "12/12/2022";
            planobj.completed = 7000;
            planobj = new Showpro();
            planobj.date = "12/31/2022";
            planobj.completed = 10000;   



            var req = Query.EQ("Role", "QC");
            var ListQCComp = _PerformenceRepository.FindAll(req).ToList();
            DateTime dt=new DateTime();
            int count = 0,actual=0,surplus=0;
            DateTime dte = Convert.ToDateTime("10/01/2022");
            DateTime edte = Convert.ToDateTime("01/31/2023");
            // foreach (var dte in ListQCComp.Select(x=>x.CreatedOn).Distinct().ToList())
            for (; dte <= DateTime.Today; dte= dte.AddDays(1))
            {
                var showobj = new Showpro();

                foreach (var ob in ListQCComp.Where(y => y.CreatedOn == dte))
                {
                    count = count + ob.Completed;

                }

               
                showobj.completed = count;
                var res = DelLst.Where(x => Convert.ToDateTime(x.date) == dte).ToList();
                if (res.Count > 0)
                {
                    surplus = surplus + res[0].completed;
                   
                }

                showobj.surplus = surplus;

                //  var act = planList.Where(x => Convert.ToDateTime(x.date) == dte).ToList();
                //var act = planList.Where(x => Convert.ToDateTime(x.date) == dte).ToList();
                //if (act.Count > 0)
                //{

                //    actual = actual + act[0].completed;


                //}
                if (dte.DayOfWeek.ToString() == "Monday")
                {

                    actual = actual + 5000;


                }

                showobj.date = dte.ToString("MM/dd/yy");
                showobj.Actual = actual;

                Lst.Add(showobj);


            }
            return Lst;

        }
        public List<Prosol_ActionHistory> BindItemHistory3(DateTime dte, DateTime dte1, string role)
        {


            List<Prosol_ActionHistory> LstDash = new List<Prosol_ActionHistory>();
            dte = DateTime.SpecifyKind(dte, DateTimeKind.Utc);
            dte1 = DateTime.SpecifyKind(dte1, DateTimeKind.Utc);
            for (; dte <= dte1; dte = dte.AddDays(1))
            {
                if (role == "cat")
                {
                   
                    int cunt = 0;
                    var QryAll = Query.And(Query.EQ("Role", "Catalogue"),Query.GTE("CreatedOn", BsonDateTime.Create(dte)), Query.LT("CreatedOn", BsonDateTime.Create(dte.AddDays(1))));
                    var dataList = _PerformenceRepository.FindAll(QryAll).ToList();
                    if (dataList.Count > 0)
                    {

                        var mdl = new Prosol_ActionHistory();
                        mdl.CreatedOn = DateTime.Parse(dte.ToString());
                        foreach (var obj in dataList)
                        {
                          
                            mdl.Completed = mdl.Completed +obj.Completed;

                           
                            mdl.Clarification = mdl.Clarification  +obj.Rework;

                          
                        



                            mdl.total = mdl.total + obj.Target;


                           
                        }
                        mdl.Pending = mdl.Pending + (mdl.total > mdl.Completed ? mdl.total - mdl.Completed : 0);
                        LstDash.Add(mdl);
                    }



                }
                else
                {
                  
                    int cunt = 0;
                    var QryAll = Query.And(Query.EQ("Role", "QC"), Query.GTE("CreatedOn", BsonDateTime.Create(dte)), Query.LT("CreatedOn", BsonDateTime.Create(dte.AddDays(1))));
                    var dataList = _PerformenceRepository.FindAll(QryAll).ToList();
                    if (dataList.Count > 0)
                    {
                        var mdl = new Prosol_ActionHistory();
                        mdl.CreatedOn = DateTime.Parse(dte.ToString());
                        foreach (var obj in dataList)
                        {

                            mdl.Completed = mdl.Completed + obj.Completed;


                            mdl.Clarification = mdl.Clarification  +obj.Rework;


                          //  mdl.Pending = mdl.Pending + (obj.Target > mdl.Completed ? obj.Target - mdl.Completed : 0);



                            mdl.total = mdl.total + obj.Target;



                        }
                      //  mdl.Pending = mdl.Pending + (mdl.total > mdl.Completed ? mdl.total - mdl.Completed : 0);
                        LstDash.Add(mdl);
                    }
                }

            }

          
            return LstDash;
        }

        public List<list_details> BindOverAllcat(DateTime dte, DateTime dte1)
        {
            dte = DateTime.SpecifyKind(dte, DateTimeKind.Utc);
            dte1 = DateTime.SpecifyKind(dte1, DateTimeKind.Utc);

            List<list_details> ld = new List<list_details>();
            var user_res = _usersRepository.FindAll();
            foreach (var ur in user_res)
            {
                var qry_f_cat_req = Query.And(Query.EQ("UserName", ur.UserName), Query.EQ("Role", "Catalogue"), Query.GTE("CreatedOn", BsonDateTime.Create(dte)), Query.LT("CreatedOn", BsonDateTime.Create(dte1.AddDays(1))));
                var cat_tot = _PerformenceRepository.FindAll(qry_f_cat_req).ToList();

               
                if (cat_tot != null && cat_tot.Count > 0)
                {
                    list_details ld1 = new list_details();
                    foreach (var per in cat_tot)
                    {
                       
                      
                        ld1.name = ur.UserName;
                        ld1.cat_comp = ld1.cat_comp + per.Completed;
                        ld1.cat_clf = ld1.cat_clf = +per.Rework;
                        // ld1.cat_pen = ld1.cat_pen + (per.Target > per.Completed ? per.Target - per.Completed : 0);

                        ld1.cat_pen = per.Avail;

                        ld1.cat_req = ld1.cat_req +per.Target;

                       // var s = ((Convert.ToDecimal(ld1.cat_comp) / Convert.ToDecimal(ld1.cat_req)) * 100);
                       // ld1.cat_clf = Convert.ToInt16(Math.Round(s));
                    }
                    ld.Add(ld1);
                }
                       
            }
            return ld;

        }
        public List<list_details> BindOverAll_qc(DateTime dte, DateTime dte1)
        {
            dte = DateTime.SpecifyKind(dte, DateTimeKind.Utc);
            dte1 = DateTime.SpecifyKind(dte1, DateTimeKind.Utc);

            List<list_details> ld = new List<list_details>();
            var user_res = _usersRepository.FindAll();
            foreach (var ur in user_res)
            {
                var qry_f_cat_req = Query.And(Query.EQ("UserName", ur.UserName), Query.EQ("Role", "QC"), Query.GTE("CreatedOn", BsonDateTime.Create(dte)), Query.LT("CreatedOn", BsonDateTime.Create(dte1.AddDays(1))));
                var cat_tot = _PerformenceRepository.FindAll(qry_f_cat_req).ToList();


                if (cat_tot != null && cat_tot.Count > 0)
                {
                    list_details ld1 = new list_details();
                    foreach (var per in cat_tot)
                    {


                     
                        ld1.Rev_comp = ld1.Rev_comp + per.Completed;
                        ld1.Rev_clf = ld1.Rev_clf = +per.Rework;
                        // ld1.Rev_pen = ld1.Rev_pen + (per.Target > per.Completed ? per.Target - per.Completed : 0);

                        ld1.Rev_pen = per.Avail;


                        ld1.Rev_req = ld1.Rev_req + per.Target;

                        // var s = ((Convert.ToDecimal(ld1.cat_comp) / Convert.ToDecimal(ld1.cat_req)) * 100);
                        // ld1.cat_clf = Convert.ToInt16(Math.Round(s));
                    }
                    ld1.Revname = ur.UserName;
                    ld.Add(ld1);
                }

            }
            return ld;

        }


        public List<list_details> getBatches()
        {
          
            var BatchList = _BatchinfoRepository.FindAll().ToList();
            var lst = new List<list_details>();
            int cunt = 0;
            foreach (var unq in BatchList)
            {
                var obj = new list_details();             
               
                obj.name = unq.BarchId;
                cunt= cunt+ unq.Delivered;
                obj.Rev_comp = unq.Delivered;
                obj.Rev_pen = unq.Rework;

                lst.Add(obj);
               
            }
            if(lst.Count > 0)
            {
            lst[0].cat_comp = cunt;
            lst[0].cat_pen = 48387 - cunt;
                var c = ((Convert.ToDecimal(cunt) / Convert.ToDecimal(48387)) * 100);
                lst[0].cat_clf = Convert.ToInt16(Math.Round(c));
            }
            
            
            return lst;
        }

        public List<Prosol_Performence> ShowUserdata(string user,string role)
        {
            var sort = SortBy.Descending("CreatedOn");
            var req = Query.And(Query.EQ("UserName", user), Query.EQ("Role", role));
            var Lst = _PerformenceRepository.FindAll(req, sort).ToList();   
            foreach(var one in Lst)
            {
               one.UserName= one.CreatedOn.ToString("MM/dd/yy");
            }
            return Lst;

        }

        // New dashbaord
        public List<Prosol_ActionHistory> BindItemHistory(DateTime dte, DateTime dte1)
        {
            List<Prosol_ActionHistory> LstDash = new List<Prosol_ActionHistory>();

            string[] flds1 = { "Itemcode", "Junk", "ItemStatus", "Duplicates", "CODA_REF" };
            var fields1 = Fields.Include(flds1).Exclude("_id");
            // dte = DateTime.Parse(dte.ToString(), new CultureInfo("en-US", true));
            dte = DateTime.SpecifyKind(dte, DateTimeKind.Utc);
            dte1 = DateTime.SpecifyKind(dte1, DateTimeKind.Utc);
            for (; dte <= dte1; dte = dte.AddDays(1))
            {
                int cunt = 0;
                var QryAll = Query.And(Query.And(Query.NE("Junk", BsonNull.Value), Query.NE("Junk", "")), Query.GTE("CreatedOn", BsonDateTime.Create(dte)), Query.LT("CreatedOn", BsonDateTime.Create(dte.AddDays(1))));
                var dataList = _DatamasterRepository.FindAll(fields1, QryAll).ToList();
                if (dataList.Count > 0)
                {

                    var mdl = new Prosol_ActionHistory();
                    mdl.CreatedOn = DateTime.Parse(dte.ToString());


                    var p = (from i in dataList where i.Junk == "NEW" && (i.ItemStatus == 6 ) select i).ToList();
                    mdl.New_C = p.Count;

                    p = (from i in dataList where i.Junk == "NEW" && i.ItemStatus < 6 && i.ItemStatus != -1 select i).ToList();
                    mdl.New_P = p.Count;
                    cunt = cunt + p.Count;

                    p = (from i in dataList where i.Junk == "CLF" && (i.ItemStatus == 6) select i).ToList();
                    mdl.CLF_C = p.Count;

                    p = (from i in dataList where i.Junk == "CLF" && (i.ItemStatus < 6 || i.ItemStatus == -1) select i).ToList();
                    mdl.CLF_P = p.Count;
                    cunt = cunt + p.Count;

                  

                    mdl.Pending = cunt;
                    mdl.Completed = mdl.New_C + mdl.CLF_C;
                    mdl.total = dataList.Count;

                    LstDash.Add(mdl);

                  

                }
            }
         
            return LstDash;

           
        }

        public List<Prosol_ActionHistory> BindItemHistory1(DateTime dte)
        {
            List<Prosol_ActionHistory> LstDash = new List<Prosol_ActionHistory>();

            string[] flds1 = { "Itemcode", "Junk", "ItemStatus", "Duplicates","Plant", "Catalogue" };
            var fields1 = Fields.Include(flds1).Exclude("_id");
            // dte = DateTime.Parse(dte.ToString(), new CultureInfo("en-US", true));
            dte = DateTime.SpecifyKind(dte, DateTimeKind.Utc);


            // date = DateTime.SpecifyKind(date, DateTimeKind.Utc);

            // for (var dte = DateTime.SpecifyKind(DateTime.Today, DateTimeKind.Utc); DateTime.SpecifyKind(DateTime.Today.AddDays(-30), DateTimeKind.Utc) <= dte; dte= dte.AddDays(-1))
            // {
            int cunt = 0;
            var QryAll = Query.And(Query.And(Query.NE("Junk", BsonNull.Value), Query.NE("Junk", "")), Query.GTE("CreatedOn", BsonDateTime.Create(dte)), Query.LT("CreatedOn", BsonDateTime.Create(dte.AddDays(1))));
            var dataList = _DatamasterRepository.FindAll(fields1, QryAll).ToList();
            if (dataList.Count > 0)
            {

                var mdl = new Prosol_ActionHistory();
                mdl.CreatedOn = DateTime.Parse(dte.ToString());


                var p = (from i in dataList where i.Junk == "NEW" && (i.ItemStatus == 6) select i).ToList();
                mdl.New_C = p.Count;

                p = (from i in dataList where i.Junk == "NEW" && i.ItemStatus < 6 && i.ItemStatus != -1 select i).ToList();
                mdl.New_P = p.Count;
                cunt = cunt + p.Count;

                p = (from i in dataList where i.Junk == "CLF" && (i.ItemStatus == 6 ) select i).ToList();
                mdl.CLF_C = p.Count;

                p = (from i in dataList where i.Junk == "CLF" && (i.ItemStatus < 6 || i.ItemStatus == -1) select i).ToList();
                mdl.CLF_P = p.Count;
                cunt = cunt + p.Count;

             

                mdl.Pending = cunt;
                mdl.Completed = mdl.New_C + mdl.CLF_C;
                mdl.total = dataList.Count;

                LstDash.Add(mdl);

                foreach (var pmdl in dataList.Select(x => x.Itemcode.Substring(0, 11)).Distinct())
                {
                    cunt = 0; int tot = 0;
                    mdl = new Prosol_ActionHistory();

                    mdl.CODA_REF = pmdl;

                    p = (from i in dataList where i.Itemcode.Substring(0,11) == pmdl select i).ToList();
                    tot = p.Count;

                    mdl.CNX_REF = p[0].Itemcode.Substring(0, 11);
                    mdl.Plant = p[0].Plant;
                    mdl.Username = p[0].Catalogue.Name.ToUpper();

                    p = (from i in dataList where i.Itemcode.Substring(0, 11) == pmdl && i.Junk == "NEW" && (i.ItemStatus == 6) select i).ToList();
                    mdl.New_C = p.Count;

                    p = (from i in dataList where i.Itemcode.Substring(0, 11) == pmdl && i.Junk == "NEW" && i.ItemStatus < 6 && i.ItemStatus != -1 select i).ToList();
                    mdl.New_P = p.Count;
                    cunt = cunt + p.Count;

                    p = (from i in dataList where i.Itemcode.Substring(0, 11) == pmdl && i.Junk == "CLF" && (i.ItemStatus == 6) select i).ToList();
                    mdl.CLF_C = p.Count;

                    p = (from i in dataList where i.Itemcode.Substring(0, 11) == pmdl && i.Junk == "CLF" && (i.ItemStatus < 6 || i.ItemStatus == -1) select i).ToList();
                    mdl.CLF_P = p.Count;
                    cunt = cunt + p.Count;

                 
                 

                    /////
                    mdl.Pending = mdl.Pending+cunt;
                    mdl.Completed = mdl.Completed+ (mdl.New_C+ mdl.CLF_C);
                    mdl.total = mdl.total+ tot;

                    LstDash.Add(mdl);
                }

            }
            return LstDash;


        }
        public List<Prosol_Request> BindRequstDate(DateTime dte, string Uid)
        {

            dte = DateTime.SpecifyKind(dte, DateTimeKind.Utc);
            var QryAll = Query.And(Query.Or(Query.EQ("requester", Uid), Query.EQ("approver", Uid)), Query.GTE("requestedOn", BsonDateTime.Create(dte)), Query.LT("requestedOn", BsonDateTime.Create(dte.AddDays(1))));
            var dataList = _ItemRequestRepository.FindAll(QryAll).ToList();
            return dataList;


        }

        public List<Prosol_Request> BindRequst(DateTime dte, DateTime dte1, string Uid)
        {

            dte = DateTime.SpecifyKind(dte, DateTimeKind.Utc);
            dte1 = DateTime.SpecifyKind(dte1, DateTimeKind.Utc);
            var QryAll = Query.And(Query.Or(Query.EQ("requester", Uid), Query.EQ("approver", Uid)), Query.GTE("requestedOn", BsonDateTime.Create(dte)), Query.LT("requestedOn", BsonDateTime.Create(dte1.AddDays(1))));
            var dataList = _ItemRequestRepository.FindAll(QryAll).ToList();
            return dataList;


        }
     
        public List<list_detail> BindAll(DateTime dte, DateTime dte1)
        {
            dte = DateTime.SpecifyKind(dte, DateTimeKind.Utc);
            dte1 = DateTime.SpecifyKind(dte1, DateTimeKind.Utc);
            // Query for total catalog request
            //var qry_f_cat_req = Query.And(Query.NE("Catalogue", BsonNull.Value), Query.NE("Catalogue.Name", "Yasmeen"));           
            var qry_f_cat_req = Query.And(Query.NE("Catalogue", BsonNull.Value), Query.GTE("CreatedOn", BsonDateTime.Create(dte)), Query.LT("CreatedOn", BsonDateTime.Create(dte1.AddDays(1))));
            var catcount1 = _DatamasterRepository.FindAll(qry_f_cat_req).ToList();

            // LINQ for finding count for pending and completed for cataloguers
            var cat_tot = from r in catcount1
                          where r.Catalogue != null
                          group r by r.Catalogue.Name into g
                          select new
                          {
                              Name = g.Key,
                              Counttt = g.Count(),
                              Count = (from a in g where a.ItemStatus == 0 || a.ItemStatus == 1 select a).Count(),
                              Count1 = (from a in g where a.ItemStatus > 1 || a.ItemStatus == -1 select a).Count()
                          };

            // Query for total Review request
            // var qry_f_rev_req = Query.And(Query.NE("Review", BsonNull.Value), Query.NE("Review.Name", "Yasmeen"));
            var qry_f_rev_req = Query.And(Query.NE("Review", BsonNull.Value), Query.GTE("CreatedOn", BsonDateTime.Create(dte)), Query.LT("CreatedOn", BsonDateTime.Create(dte1.AddDays(1))));
            var Revcount1 = _DatamasterRepository.FindAll(qry_f_rev_req).ToList();

            // LINQ for finding count for pending and completed for reviewers
            var rev_tot = from r in Revcount1
                          where r.Review != null
                          group r by r.Review.Name into g
                          select new
                          {
                              Name = g.Key,
                              Counttt = g.Count(),
                              Count2 = (from a in g where (a.ItemStatus == 2 || a.ItemStatus == 3) select a).Count(),
                              Count3 = (from a in g where a.ItemStatus >= 4 || a.ItemStatus == -1 select a).Count()
                          };


            // Get all users and assign their respective completed and pending details
            List<list_detail> ld = new List<list_detail>();  // List detail of comp and pending
            var user_res = _usersRepository.FindAll();
            foreach (var ur in user_res)
            {
                list_detail ld1 = new list_detail(); // single detail of comp and pending
                if (cat_tot.Any(cus => cus.Name == ur.UserName) || rev_tot.Any(cus => cus.Name == ur.UserName))
                {
                    if (cat_tot.Any(cus => cus.Name == ur.UserName))
                    {
                        ld1.name = ur.UserName;
                        ld1.cat_req = cat_tot.Where(x => x.Name == ur.UserName).SingleOrDefault().Counttt;
                        ld1.cat_req_comp = cat_tot.Where(x => x.Name == ur.UserName).SingleOrDefault().Count1;
                        ld1.cat_req_pen = cat_tot.Where(x => x.Name == ur.UserName).SingleOrDefault().Count;
                    }
                    else
                    {
                        ld1.name = ur.UserName;
                        ld1.cat_req = 0;
                        ld1.cat_req_comp = 0;
                        ld1.cat_req_pen = 0;

                    }


                    if (rev_tot.Any(cus1 => cus1.Name == ur.UserName))
                    {
                        ld1.rev_req = rev_tot.Where(x => x.Name == ur.UserName).SingleOrDefault().Counttt;
                        ld1.rev_req_comp = rev_tot.Where(x => x.Name == ur.UserName).SingleOrDefault().Count3;
                        ld1.rev_req_pen = rev_tot.Where(x => x.Name == ur.UserName).SingleOrDefault().Count2;
                    }
                    else
                    {
                        ld1.rev_req = 0;
                        ld1.rev_req_comp = 0;
                        ld1.rev_req_pen = 0;

                    }

                    ld.Add(ld1); // insert single user details of comp and pending to list to be returned to controller

                }

            }


            return ld;

        }
        public List<Prosol_ActionHistory> BindRequestHistory(DateTime dte, DateTime dte1)        {


            List<Prosol_ActionHistory> LstDash = new List<Prosol_ActionHistory>();            Prosol_ActionHistory mdl = new Prosol_ActionHistory();            string[] flds1 = { "Itemcode", "Junk", "ItemStatus" };            var fields1 = Fields.Include(flds1).Exclude("_id");
            //dte = DateTime.Parse(dte.ToString(), new CultureInfo("en-US", true));
            dte = DateTime.SpecifyKind(dte, DateTimeKind.Utc);            dte1 = DateTime.SpecifyKind(dte1, DateTimeKind.Utc);            for (; dte <= dte1; dte = dte.AddDays(1))            {                var reqquery = Query.And(Query.GTE("requestedOn", BsonDateTime.Create(dte)), Query.LT("requestedOn", BsonDateTime.Create(dte.AddDays(1))));                var totalreqraised = _ItemRequestRepository.FindAll(reqquery).ToList();                var mdl1 = new Prosol_ActionHistory();                mdl1.CreatedOn = DateTime.Parse(dte.ToString());                var Apopending = Query.And(Query.EQ("itemStatus", "pending"), Query.GTE("requestedOn", BsonDateTime.Create(dte)), Query.LT("requestedOn", BsonDateTime.Create(dte.AddDays(1))));                var Aprpen = _ItemRequestRepository.FindAll(Apopending).ToList();                var catcomp = Query.And(Query.GTE("ItemStatus", 2), Query.GTE("Catalogue.UpdatedOn", BsonDateTime.Create(dte)), Query.LT("Catalogue.UpdatedOn", BsonDateTime.Create(dte.AddDays(1))));                var catlogcomp = _DatamasterRepository.FindAll(catcomp).ToList();                var catpend = Query.And(Query.Or(Query.EQ("ItemStatus", 1), Query.EQ("ItemStatus", 0)), Query.GTE("CreatedOn", BsonDateTime.Create(dte)), Query.LT("CreatedOn", BsonDateTime.Create(dte.AddDays(1))));                var catpending = _DatamasterRepository.FindAll(catpend).ToList();                var QCpend = Query.And(Query.Or(Query.EQ("ItemStatus", 2), Query.EQ("ItemStatus", 3)), Query.GTE("UpdatedOn", BsonDateTime.Create(dte)), Query.LT("UpdatedOn", BsonDateTime.Create(dte.AddDays(1))));                var QCpending = _DatamasterRepository.FindAll(QCpend).ToList();                var tot = Query.And(Query.EQ("ItemStatus", 0), Query.GTE("CreatedOn", BsonDateTime.Create(dte)), Query.LT("CreatedOn", BsonDateTime.Create(dte.AddDays(1))));                var opnreqcount = _DatamasterRepository.FindAll(tot).ToList();                                var SAPpend = Query.And(Query.EQ("ItemStatus", 6), Query.EQ("Materialcode", BsonNull.Value), Query.GTE("UpdatedOn", BsonDateTime.Create(dte)), Query.LT("UpdatedOn", BsonDateTime.Create(dte.AddDays(1))));                var SAPpending = _DatamasterRepository.FindAll(SAPpend).ToList();                var catsaved = Query.And(Query.EQ("ItemStatus", 1), Query.GTE("Catalogue.UpdatedOn", BsonDateTime.Create(dte)), Query.LT("Catalogue.UpdatedOn", BsonDateTime.Create(dte.AddDays(1))));                var catsave = _DatamasterRepository.FindAll(catsaved).ToList();                var clf = Query.And(Query.EQ("ItemStatus", -1), Query.GTE("UpdatedOn", BsonDateTime.Create(dte)), Query.LT("UpdatedOn", BsonDateTime.Create(dte.AddDays(1))));                var clfcount = _DatamasterRepository.FindAll(clf).ToList();

                var Reqreleased = Query.And(Query.EQ("ItemStatus", 6), Query.NE("Materialcode", BsonNull.Value), Query.NE("Materialcode", ""), Query.GTE("UpdatedOn", BsonDateTime.Create(dte)), Query.LT("UpdatedOn", BsonDateTime.Create(dte.AddDays(1))));                var Relcnt = _DatamasterRepository.FindAll(Reqreleased).ToList();                mdl1.New_Off_P = Aprpen.Count;                mdl1.Update_P = QCpending.Count;                mdl1.Completed = catlogcomp.Count;                mdl1.Pending = catpending.Count;                mdl1.New_P = SAPpending.Count;                mdl1.total = totalreqraised.Count;                mdl1.Issue_P = catsave.Count;                mdl1.CLF_C = clfcount.Count;                mdl1.Clf_Off_C = opnreqcount.Count;                mdl1.Clf_Off_P = Relcnt.Count;                LstDash.Add(mdl1);            }




            return LstDash;        }

        public class list_detail
        {
            public string name { get; set; }
            public int cat_req { get; set; }
            public int cat_req_comp { get; set; }
            public int cat_req_pen { get; set; }

            public int rev_req { get; set; }
            public int rev_req_comp { get; set; }
            public int rev_req_pen { get; set; }


        }

    }
    public class list_details
    {
        public string name { get; set; }


        public int cat_comp { get; set; }

        public int cat_pen { get; set; }

        public int cat_clf { get; set; }

        public int cat_req { get; set; }

        public string Revname { get; set; }


        public int Rev_comp { get; set; }

        public int Rev_pen { get; set; }

        public int Rev_clf { get; set; }

        public int Rev_req { get; set; }
    }


    public class Showpro
    {
        public string date { get; set; }
        public int completed { get; set; }
        public int lagging { get; set; }
        public int Actual { get; set; }
        public int surplus { get; set; }
    }
}
