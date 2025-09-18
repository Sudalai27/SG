using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Prosol.Core.Interface;
using Prosol.Core.Model;
using Prosol.Common;
using MongoDB.Driver.Builders;
using MongoDB.Bson;
using System.Web;
using System.Text.RegularExpressions;
using System.Data;
using MongoDB.Driver;
using System.Globalization;
using System.IO;
using Excel;

namespace Prosol.Core
{

    public partial class ReportService : I_Report
    {
        private readonly IRepository<Prosol_Datamaster> _UserreportRepository;
        private readonly IRepository<Prosol_Request> _UserrequestRepository;

        // private readonly IRepository<Prosol_Plantinfo> _UserreportplntRepository
        private readonly IRepository<Prosol_ERPInfo> _ERPInfoRepository;

        private readonly IRepository<Prosol_Users> _UserlistRepository;
        private readonly IRepository<Prosol_Plants> _UserplntlistRepository;
        private readonly IRepository<Prosol_Departments> _UserdeplistRepository;
        private readonly IRepository<Prosol_Attachment> _attachlistRepository;
        private readonly IRepository<Prosol_NounModifiers> _NMRepository;
        private readonly IRepository<Prosol_Charateristics> _charRepository;
        private readonly IRepository<Prosol_Abbrevate> _AbbrevateRepository;
        private readonly IRepository<Prosol_UNSPSC> _unspsclistRepository;
        private readonly IRepository<Prosol_ERPLog> _ERPLogRepository;

        private readonly IEmailSettings _Emailservc;
        public ReportService(IRepository<Prosol_Datamaster> Userreportservice,
            IRepository<Prosol_ERPInfo> ERPInfoRepository,
            IRepository<Prosol_Users> Userlistservice,
            IRepository<Prosol_Plants> Userplntlistservice,
            IRepository<Prosol_Departments> Userdeptlistservice,
            IRepository<Prosol_Request> Userreqlistservice,
            IRepository<Prosol_Attachment> attachlistRepository,
            IRepository<Prosol_NounModifiers> NMRepository,
             IRepository<Prosol_Abbrevate> abbRepository,
             IRepository<Prosol_Charateristics> charRepository,
            IRepository<Prosol_ERPLog> ERPLogRepository,
            IRepository<Prosol_UNSPSC> unspsclistRepository,
            IEmailSettings Emailservc
           )
        {
            this._UserreportRepository = Userreportservice;
            //  this._UserreportplntRepository = Userreportplntservice;
            this._ERPInfoRepository = ERPInfoRepository;
            this._UserlistRepository = Userlistservice;
            this._UserplntlistRepository = Userplntlistservice;
            this._UserdeplistRepository = Userdeptlistservice;
            this._UserrequestRepository = Userreqlistservice;
            this._attachlistRepository = attachlistRepository;
            this._NMRepository = NMRepository;
            this._charRepository = charRepository;
            this._AbbrevateRepository = abbRepository;
            this._ERPLogRepository = ERPLogRepository;
            this._unspsclistRepository = unspsclistRepository;
            this._Emailservc = Emailservc;
        }
        public List<Dictionary<string, object>> loaddata(string[] options, string where, string value, string fromdate, string todate, string role, string status)
        {

            IMongoQuery query, query1, querychr, queryplnt, query2, qry;
            var fields = Fields.Include(options).Exclude("_id");
            if (where == "UserName")
            {

                if (role == "Cataloguer")
                {
                    if (value != null && value != "null")
                        query = Query.EQ("Catalogue.Name", value);
                    else query = Query.NE("Catalogue", BsonNull.Value);
                }
                else if (role == "Reviewer")
                {
                    if (value != null && value != "null")
                        query = Query.EQ("Review.Name", value);
                    else query = Query.NE("Review", BsonNull.Value);
                }
                else
                {
                    if (value != null && value != "null")
                        query = Query.EQ("Release.Name", value);
                    else query = Query.NE("Release", BsonNull.Value);
                }
            }
            else
            {
                query = Query.EQ("Itemcode", value);
            }
            if (!string.IsNullOrEmpty(status))
            {
                if (status == "Completed")
                {
                    if (role == "Cataloguer")
                        query1 = Query.And(query, Query.GT("ItemStatus", 1), Query.NE("ItemStatus", 7));
                    else if (role == "Reviewer")
                        query1 = Query.And(query, Query.GT("ItemStatus", 3), Query.NE("ItemStatus", 7));
                    else if (role == "Releaser")
                        query1 = Query.And(query, Query.GT("ItemStatus", 5), Query.NE("ItemStatus", 7));
                    else
                        query1 = query;
                }
                else
                {
                    if (role == "Cataloguer")
                    {
                        qry = Query.And(Query.LT("ItemStatus", 2), Query.NE("ItemStatus", -1));
                        //qry = Query.LT("ItemStatus", 2);
                        query1 = Query.And(query, qry);
                    }
                    else if (role == "Reviewer")
                    {
                        qry = Query.And(Query.LT("ItemStatus", 4), Query.GT("ItemStatus", 1));
                        query1 = Query.And(query, qry);
                    }
                    else if (role == "Releaser")
                    {
                        qry = Query.And(Query.LT("ItemStatus", 6), Query.GT("ItemStatus", 3));
                        query1 = Query.And(query, qry);
                    }
                    else
                        query1 = query;

                }
            }
            else
            {

                if (role == "Cataloguer")
                    query1 = Query.And(query, Query.GTE("ItemStatus", 0), Query.NE("ItemStatus", 7));
                else if (role == "Reviewer")
                    query1 = Query.And(query, Query.GTE("ItemStatus", 2), Query.NE("ItemStatus", 7));
                else if (role == "Releaser")
                    query1 = Query.And(query, Query.GTE("ItemStatus", 4), Query.NE("ItemStatus", 7));
                else
                    query1 = query;
            }
            if (!string.IsNullOrEmpty(fromdate) && !string.IsNullOrEmpty(todate))
            {
                var date = DateTime.Parse(fromdate, new CultureInfo("en-US", true));
                date = DateTime.SpecifyKind(date, DateTimeKind.Utc);
                var date1 = DateTime.Parse(todate, new CultureInfo("en-US", true));
                date1 = date1.AddDays(1);
                date1 = DateTime.SpecifyKind(date1, DateTimeKind.Utc);

                if (role == "Cataloguer")
                    query2 = Query.And(query1, Query.GTE("UpdatedOn", BsonDateTime.Create(date)), Query.LTE("UpdatedOn", BsonDateTime.Create(date1)));
                else if (role == "Reviewer")
                    query2 = Query.And(query1, Query.GTE("UpdatedOn", BsonDateTime.Create(date)), Query.LTE("UpdatedOn", BsonDateTime.Create(date1)));
                else
                    query2 = Query.And(query1, Query.GTE("UpdatedOn", BsonDateTime.Create(date)), Query.LTE("UpdatedOn", BsonDateTime.Create(date1)));

            }
            else if (!string.IsNullOrEmpty(fromdate) && string.IsNullOrEmpty(todate))
            {
                var date = DateTime.Parse(fromdate, new CultureInfo("en-US", true));
                date = DateTime.SpecifyKind(date, DateTimeKind.Utc);

                if (role == "Cataloguer")
                    query2 = Query.And(query1, Query.GTE("UpdatedOn", BsonDateTime.Create(date)), Query.LTE("UpdatedOn", BsonDateTime.Create(DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc))));
                else if (role == "Reviewer")
                    query2 = Query.And(query1, Query.GTE("UpdatedOn", BsonDateTime.Create(date)), Query.LTE("UpdatedOn", BsonDateTime.Create(DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc))));
                else
                    query2 = Query.And(query1, Query.GTE("UpdatedOn", BsonDateTime.Create(date)), Query.LTE("UpdatedOn", BsonDateTime.Create(DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc))));

                //  query2 = Query.And(query1, Query.GTE("UpdatedOn", BsonDateTime.Create(date)), Query.LTE("UpdatedOn", BsonDateTime.Create(DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc))));
            }
            else
            {
                if (role == "Cataloguer")
                    query2 = Query.And(query1);
                else if (role == "Reviewer")
                    query2 = Query.And(query1);
                else
                    query2 = Query.And(query1);
            }
            //  var NM_master = _NMRepository.FindAll();
            var datalist = _UserreportRepository.FindAll(fields, query2).ToList();
            List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
            Dictionary<string, object> row;
            List<Dictionary<string, object>> rowsheader = new List<Dictionary<string, object>>();
            Dictionary<string, object> rowh;
            bool goo;
            var mergelist = (dynamic)null;
            if (options.Contains("Plants"))
            {
                var plntlist = _ERPInfoRepository.FindAll().ToList();
                // mergelist = (from data in datalist join plant in plntlist on data.Itemcode equals plant.Itemcode join nm in NM_master on data.Noun equals nm.Noun where data.Modifier== nm.Modifier select new { Plant = plant.Plant != null ? plant.Plant : "", Itemcode = data.Itemcode, Formatted = nm.Formatted  , Materialcode = data.Materialcode, Noun = data.Noun, Modifier = data.Modifier, Legacy = data.Legacy, Longdesc = data.Longdesc, Legacy2 = data.Legacy2, Manufacturer = getmfr(data), Equipment= getequip(data), /*Partno = getpartno(data),*/ Shortdesc = data.Shortdesc, Characteristics = data.Characteristics, Catalogue = data.Catalogue, Review = data.Review, Release = data.Release, ItemStatus  = data.ItemStatus, RejectedBy = data.RejectedBy, Remarks = data.Remarks , Soureurl = data.Soureurl }).ToList();
                mergelist = (from data in datalist join plant in plntlist on data.Itemcode equals plant.Itemcode select new { Plant = plant.Plant != null ? plant.Plant : "", Itemcode = data.Itemcode, Materialcode = data.Materialcode, Noun = data.Noun, Modifier = data.Modifier, UOM = data.UOM, Unspsc = data.Unspsc, Legacy = data.Legacy, Longdesc = data.Longdesc, Legacy2 = data.Legacy2, Manufacturer = getmfr(data), Equipment = getequip(data), /*Partno = getpartno(data),*/ Shortdesc = data.Shortdesc, Characteristics = data.Characteristics, Catalogue = data.Catalogue, Review = data.Review, Release = data.Release, ItemStatus = data.ItemStatus, RejectedBy = data.RejectedBy, Remarks = data.Remarks, RevRemarks = data.RevRemarks, RelRemarks = data.RelRemarks, Additionalinfo = data.Additionalinfo, EnrichedValue = data.EnrichedValue, MissingValue = data.MissingValue,SourceURL=data.Soureurl }).ToList();
                if (mergelist.Count == 0)
                {
                    mergelist = datalist;
                    goo = false;

                }
                else
                {
                    goo = true;
                }
            }
            else
            {

                //  mergelist = datalist;
                mergelist = (from data in datalist select new { Itemcode = data.Itemcode, Materialcode = data.Materialcode, Noun = data.Noun, Modifier = data.Modifier, UOM = data.UOM, Legacy = data.Legacy, Longdesc = data.Longdesc, Legacy2 = data.Legacy2, Manufacturer = getmfr(data), Equipment = data.Equipment, /*Partno = getpartno(data),*/ Shortdesc = data.Shortdesc, Characteristics = data.Characteristics, Catalogue = data.Catalogue, Review = data.Review, Release = data.Release, ItemStatus = data.ItemStatus, RejectedBy = data.RejectedBy, Remarks = data.Remarks, RevRemarks = data.RevRemarks, RelRemarks = data.RelRemarks, Additionalinfo = data.Additionalinfo, Unspsc = data.Unspsc, EnrichedValue = data.EnrichedValue, MissingValue = data.MissingValue, SourceURL = data.Soureurl , exMaterialcode=data.exMaterialcode, Specification=data.Specification }).ToList();
                // mergelist = (from data in datalist join nm in NM_master on data.Noun equals nm.Noun where data.Modifier == nm.Modifier select new { Itemcode = data.Itemcode, Formatted = nm.Formatted, Materialcode = data.Materialcode, Noun = data.Noun, Modifier = data.Modifier, Legacy = data.Legacy, Longdesc = data.Longdesc, Legacy2 = data.Legacy2, Manufacturer = getmfr(data), Equipment = getequip(data), /*Partno = getpartno(data),*/ Shortdesc = data.Shortdesc, Characteristics = data.Characteristics, Catalogue = data.Catalogue, Review = data.Review, Release = data.Release, ItemStatus = data.ItemStatus, RejectedBy = data.RejectedBy, Remarks = data.Remarks, Soureurl = data.Soureurl }).ToList();
                goo = false;
            }
            if (options.Contains("Characteristics"))
            {
                foreach (var code in mergelist)
                {

                    // If characteristics exist, loop through each characteristic
                    if (code.Characteristics != null)
                    {
                        foreach (var characteristic in code.Characteristics)
                        {
                            // Create a base row inside the characteristic loop to include base data and characteristic data
                            var rowWithCharacteristics = new Dictionary<string, object>
                {
                    { "Itemcode", code.Itemcode },
                    { "S-Legacy", options.Contains("Legacy") ? code.Legacy : "" },
                    { "L-Legacy", options.Contains("Legacy2") ? code.Legacy2 : "" },
                    { "Noun", options.Contains("Noun") ? code.Noun : "" },
                    { "Modifier", options.Contains("Modifier") ? code.Modifier : "" },

                    // Add characteristic-specific fields here
                    { "Attribute", characteristic.Characteristic },
                    { "Value", characteristic.Value },
                    { "UOM", characteristic.UOM },
                     { "Additionalinfo", options.Contains("Additionalinfo") ? code.Additionalinfo : "" },
                    { "Unspsc", code.Unspsc },
                     { "Remarks", code.Remarks ?? "" },
                    { "QC-Remarks", code.RevRemarks ?? "" },
                    { "MissingValue", code.MissingValue??"" },
                     { "Cataloguer", code.Catalogue?.Name ?? "" },
                     { "QC", code.Review?.Name ?? "" },
                    { "ItemStatus", GetItemStatus(code.ItemStatus) },
                     { "URL", code.SourceURL?? "" },
                     { "Status", code.Specification?? "" },
                    { "EQ_Name_s", code?.Equipment?.Name ?? string.Empty},
                    { "EQ_Manf", code?.Equipment?.Manufacturer ?? string.Empty},
                    { "EQ_MNo", code?.Equipment?.Modelno ?? string.Empty},
                    { "EQ_TNo", code?.Equipment?.Tagno ?? string.Empty},
                    { "EQ_SNo", code?.Equipment?.Serialno ?? string.Empty},
                    { "EQ_Add", code?.Equipment?.Additionalinfo ?? string.Empty},
                    { "OLD_MATERIALCODE", code.exMaterialcode ?? ""},
                        };

                            rows.Add(rowWithCharacteristics);
                        }
                    }
                    else
                    {
                        // If no characteristics, create a single row with base data and empty characteristic fields
                        var rowWithoutCharacteristics = new Dictionary<string, object>
            {
                { "Itemcode", code.Itemcode },
                    { "S-Legacy", options.Contains("Legacy") ? code.Legacy : "" },
                    { "L-Legacy", options.Contains("Legacy2") ? code.Legacy2 : "" },
                    { "Noun", options.Contains("Noun") ? code.Noun : "" },
                    { "Modifier", options.Contains("Modifier") ? code.Modifier : "" },

                    // Add characteristic-specific fields here
                    { "Attribute","" },
                    { "Value", "" },
                    { "UOM","" },
                     { "Additionalinfo", options.Contains("Additionalinfo") ? code.Additionalinfo : "" },
                    { "Unspsc", code.Unspsc },
                     { "Remarks", code.Remarks ?? "" },
                    { "QC-Remarks", code.RevRemarks ?? "" },
                    { "MissingValue", code.MissingValue ??""},
                     { "Cataloguer", code.Catalogue?.Name ?? "" },
                     { "QC", code.Review?.Name ?? "" },
                    { "ItemStatus", GetItemStatus(code.ItemStatus) },
                     { "URL", code.SourceURL ??""},
                     { "Status", code.Specification ?? ""},
                    { "EQ_Name_s", code?.Equipment?.Name ?? string.Empty},
                    { "EQ_Manf", code?.Equipment?.Manufacturer ?? string.Empty},
                    { "EQ_MNo", code?.Equipment?.Modelno ?? string.Empty},
                    { "EQ_TNo", code?.Equipment?.Tagno ?? string.Empty},
                    { "EQ_SNo", code?.Equipment?.Serialno ?? string.Empty},
                    { "EQ_Add", code?.Equipment?.Additionalinfo ?? string.Empty},
                    { "OLD_MATERIALCODE", code.exMaterialcode ?? ""},

                // Add Vendor Details if the option is present
                { "Vendor Details", options.Contains("Vendorsuppliers") ? code.Manufacturer : "" }
            };

                        rows.Add(rowWithoutCharacteristics);
                    }
                }
            }

            else
            {
                foreach (var code in mergelist)
                {
                    row = new Dictionary<string, object>();

                    // Add Item code and Material code
                    row.Add("Itemcode", code.Itemcode);
                    row.Add("Material Code", code.Materialcode);

                    // Conditional fields based on 'options'
                    row.Add("Noun", options.Contains("Noun") ? code.Noun : "");
                    row.Add("Modifier", options.Contains("Modifier") ? code.Modifier : "");
                    row.Add("UOM", options.Contains("UOM") ? code.UOM : "");
                    row.Add("Legacy", options.Contains("Legacy") ? code.Legacy : "");
                    row.Add("PvData", options.Contains("Legacy2") ? code.Legacy2 : "");
                    row.Add("Shortdesc", options.Contains("Shortdesc") ? code.Shortdesc : "");
                    row.Add("Longdesc", options.Contains("Longdesc") ? code.Longdesc : "");
                    row.Add("Vendor Details", options.Contains("Vendorsuppliers") ? code.Manufacturer : "");
                    row.Add("Additionalinfo", options.Contains("Additionalinfo") ? code.Additionalinfo : "");
                    row.Add("EQ_Name_s", options.Contains("EQ_Name_s") ? code?.Equipment?.Name ?? string.Empty : string.Empty);
                    row.Add("EQ_Manf", options.Contains("EQ_Manf") ? code?.Equipment?.Manufacturer ?? string.Empty : string.Empty);
                    row.Add("EQ_MNo", options.Contains("EQ_MNo") ? code?.Equipment?.Modelno ?? string.Empty : string.Empty);
                    row.Add("EQ_TNo", options.Contains("EQ_TNo") ? code?.Equipment?.Tagno ?? string.Empty : string.Empty);
                    row.Add("EQ_SNo", options.Contains("EQ_SNo") ? code?.Equipment?.Serialno ?? string.Empty : string.Empty);
                    row.Add("EQ_Add", options.Contains("EQ_Add") ? code?.Equipment?.Additionalinfo ?? string.Empty : string.Empty);


                    // Static fields
                    row.Add("Unspsc", code.Unspsc);
                    row.Add("EnrichedValue", code.EnrichedValue);
                    row.Add("MissingValue", code.MissingValue);
                    row.Add("SorceURL", code.SourceURL);

                    // Conditional plants based on 'goo'
                    if (goo && options.Contains("Plants"))
                    {
                        row.Add("Plant", code.Plant);
                    }
                    else
                    {
                        row.Add("Plant", "");
                    }

                    // Cataloguer, Reviewer, Releaser, RejectedBy, and Remarks handling
                    // Cataloguer details
                    row.Add("Cataloguer", code.Catalogue?.Name ?? "");
                    row.Add("Cat-Createdon", code.Catalogue?.UpdatedOn?.ToString() ?? "");
                    row.Add("Cat.Remarks", code.Remarks ?? "");

                    // Reviewer details
                    row.Add("Reviewer", code.Review?.Name ?? "");
                    row.Add("Rev-Createdon", code.Review?.UpdatedOn?.ToString() ?? "");
                    row.Add("Rev.Remarks", code.RevRemarks ?? "");

                    // Releaser details
                    row.Add("Releaser", code.Release?.Name ?? "");
                    row.Add("Rel-Createdon", code.Release?.UpdatedOn?.ToString() ?? "");
                    row.Add("Rel.Remarks", code.RelRemarks ?? "");

                    // RejectedBy details
                    row.Add("RejectedBy", code.RejectedBy?.Name ?? "");
                    row.Add("RejectedOn", code.RejectedBy?.UpdatedOn?.ToString() ?? "");

                    // Characteristics handling
                    if (options.Contains("Characteristics") && code.Characteristics != null)
                    {
                        int i = 1;
                        foreach (var at in code.Characteristics)
                        {
                            row.Add("Attribute" + i, at.Characteristic);
                            row.Add("Value" + i, at.Value);
                            row.Add("UOM" + i, at.UOM);
                            i++;
                        }
                    }

                    rows.Add(row);
                }
            }
            //foreach (var ct in rows.OrderByDescending(s => s.Keys.Count))
            //{
            //    rows.Add(ct);
            //    break;
            //}
            return rows;
        }

        private string GetItemStatus(int itemStatus)
        {
            switch (itemStatus)
            {
                case 0:
                case 1:
                    return "Catalogue";
                case 2:
                case 3:
                    return "QC";
                case 4:
                case 5:
                    return "QA";
                case 6:
                    return "Released";
                case -1:
                    return "Clarification";
                default:
                    return ""; // Handle unexpected values
            }
        }
       
        public List<Dictionary<string, object>> Downloaddata(string username, string status)
        {
            try
            {
                IMongoQuery query;
                var datalist = new List<Prosol_Datamaster>();
                if (status == "cat")
                {
                    query = Query.And(Query.EQ("Catalogue.Name", username), Query.Or(Query.EQ("ItemStatus", 0), Query.EQ("ItemStatus", 1)));

                }
                else if (status == "Rev")
                {
                    query = Query.And(Query.EQ("Review.Name", username), Query.Or(Query.EQ("ItemStatus", 2), Query.EQ("ItemStatus", 3 )));

                }
                else if (status == "All")
                {
                    query = Query.Or(Query.NE("Catalogue", BsonNull.Value), Query.GT("ItemStatus", 0));
                }
                else if (status == "QA")
                {
                    query = Query.And(Query.EQ("Release.Name", username), Query.GTE("ItemStatus", 4), Query.EQ("category", BsonNull.Value));

                }
                else
                {
                    //query = Query.And(Query.EQ("Review.Name", username), Query.Or(Query.EQ("ItemStatus", 2), Query.EQ("ItemStatus", 3)));
                     query = Query.GTE("ItemStatus", 8);
                }
                datalist = _UserreportRepository.FindAll(query).ToList();


                List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
                Dictionary<string, object> row;
                List<Dictionary<string, object>> rowsheader = new List<Dictionary<string, object>>();
                Dictionary<string, object> rowh;

                foreach (var code in datalist)
                {
                    //    var ven = code.Vendorsuppliers.Where(x => x.s == 1).ToList();
                    //     var Charateristics = code.Characteristics.OrderBy(x => x.Squence).ToList();
                    var Charateristics = code.Characteristics;

                    if (status != "All")
                    {
                        if (!string.IsNullOrEmpty(code.Noun) && !string.IsNullOrEmpty(code.Modifier))
                        {
                            var QR = Query.And(Query.EQ("Noun", code.Noun), Query.EQ("Modifier", code.Modifier));
                            var mm = _charRepository.FindAll(QR).ToList();
                            var nm = mm.OrderBy(x => x.Squence).ToList();
                            if (nm.Count > 0)
                            {
                                string NMUnspsc = "";
                                var uns = Query.And(Query.EQ("Noun", code.Noun), (Query.EQ("Modifier", code.Modifier)));
                                var unspc = _unspsclistRepository.FindOne(uns);
                                if (unspc != null)
                                {
                                    if (!String.IsNullOrEmpty(unspc.Commodity))
                                        NMUnspsc = unspc.Commodity;
                                    else NMUnspsc = unspc.Class;
                                }




                                foreach (var nm1 in nm)
                                {
                                    if (Charateristics != null && Charateristics.Count > 0)
                                    {

                                        // foreach (var at in Charateristics)
                                        // {

                                        if (nm1.Noun == code.Noun && nm1.Modifier == code.Modifier && !string.IsNullOrEmpty(nm1.Characteristic))
                                        {
                                            var at = code.Characteristics.Where(x => x.Characteristic == nm1.Characteristic).ToList();
                                            if (at.Count > 0)
                                            {
                                                row = new Dictionary<string, object>();

                                                row.Add("Created On", code.CreatedOn);
                                                row.Add("Itemcode", code.Itemcode);
                                                row.Add("Materialcode", code.Materialcode);
                                                row.Add("S-Legacy", code.Legacy);
                                                row.Add("L-Legacy", code.Legacy2);
                                                //   row.Add("ML-Missingvalue", code.Legacy2);
                                                row.Add("Noun", code.Noun);
                                                row.Add("Modifier", code.Modifier);
                                                row.Add("Attribute", nm1.Characteristic);
                                                row.Add("Value", at[0].Value);
                                                row.Add("UOM", at[0].UOM);
                                                row.Add("Mandatory", nm1.Mandatory);
                                                row.Add("Sequence", nm1.Squence);
                                                row.Add("Additionalinfo", code.Additionalinfo);
                                                if (!String.IsNullOrEmpty(code.Unspsc))
                                                {
                                                    row.Add("Unspsc", code.Unspsc);
                                                }
                                                else row.Add("Unspsc", NMUnspsc);



                                                if (code.Equipment != null)
                                                {
                                                    row.Add("EQ_Name", code.Equipment.Name);
                                                    row.Add("EQ_Name_s", code.Equipment.ENS);
                                                    row.Add("EQ_Manf", code.Equipment.Manufacturer);
                                                    row.Add("EQ_MNo", code.Equipment.Modelno);
                                                    row.Add("EQ_MNo_s", code.Equipment.ENS);
                                                    row.Add("EQ_TNo", code.Equipment.Tagno);
                                                    row.Add("EQ_SNo", code.Equipment.Serialno);
                                                    row.Add("EQ_Add", code.Equipment.Additionalinfo);
                                                }
                                                else
                                                {
                                                    row.Add("EQ_Name", "");
                                                    row.Add("EQ_Name_s", "");
                                                    row.Add("EQ_Manf", "");
                                                    row.Add("EQ_MNo", "");
                                                    row.Add("EQ_MNo_s", "");
                                                    row.Add("EQ_TNo", "");
                                                    row.Add("EQ_SNo", "");
                                                    row.Add("EQ_Add", "");
                                                }
                                                row.Add("Short Desc", string.IsNullOrEmpty(code.Shortdesc) ? code.Shortdesc : "" );
                                                row.Add("Long Desc", string.IsNullOrEmpty(code.Longdesc) ? code.Longdesc : "");
                                                row.Add("Missing Value", string.IsNullOrEmpty(code.MissingValue) ? code.MissingValue : "");
                                                row.Add("Enriched Value", string.IsNullOrEmpty(code.EnrichedValue) ? code.EnrichedValue : "");
                                                if (!string.IsNullOrEmpty(code.Longdesc))
                                                {
                                                    row.Add("Repeated Value", RepeatedValue(code.Longdesc) );
                                                }
                                                else
                                                {
                                                    row.Add("Repeated Value", "");
                                                }
                                                row.Add("Remarks", code.Remarks);
                                                row.Add("QC-Remarks", code.RevRemarks);
                                                row.Add("MissingValue", code.MissingValue);
                                                row.Add("Cataloguer", code.Catalogue != null ? code.Catalogue.Name : "");
                                                row.Add("QC", code.Review != null ? code.Review.Name : "");
                                                if (code.ItemStatus == -1)
                                                {
                                                    row.Add("ItemStatus", "Clarification");
                                                }
                                                else if (code.ItemStatus == 0)
                                                {
                                                    row.Add("ItemStatus", "Not Saved");
                                                }
                                                else if (code.ItemStatus == 1)
                                                {
                                                    row.Add("ItemStatus", "Saved");
                                                }
                                                else if (code.ItemStatus == 2)
                                                {
                                                    row.Add("ItemStatus", "Catalogue Submit");
                                                }
                                                else if (code.ItemStatus == 3)
                                                {
                                                    row.Add("ItemStatus", "QC Saved");
                                                }
                                                else if (code.ItemStatus == 4)
                                                {
                                                    row.Add("ItemStatus", "QC Submit");
                                                }
                                                else if (code.ItemStatus == 5)
                                                {
                                                    row.Add("ItemStatus", "QA Saved");
                                                }
                                                else if (code.ItemStatus == 6 && !string.IsNullOrEmpty(code.category))
                                                {
                                                    row.Add("ItemStatus", "Released-Delivered");
                                                }
                                                else
                                                {
                                                    row.Add("ItemStatus", "Released");
                                                }
                                                row.Add("URL", code.Soureurl);
                                                row.Add("Status", code.Specification);
                                                rows.Add(row);
                                                //break;
                                            }
                                            else
                                            {
                                                row = new Dictionary<string, object>();
                                                row.Add("Created On", code.CreatedOn);
                                                row.Add("Itemcode", code.Itemcode);
                                                row.Add("Materialcode", code.Materialcode);
                                                row.Add("S-Legacy", code.Legacy);
                                                row.Add("L-Legacy", code.Legacy2);
                                                row.Add("Noun", code.Noun);
                                                row.Add("Modifier", code.Modifier);
                                                row.Add("Attribute", nm1.Characteristic);
                                                row.Add("Value", "");
                                                row.Add("UOM", "");
                                                row.Add("Mandatory", nm1.Mandatory);
                                                row.Add("Sequence", nm1.Squence);
                                                row.Add("Additionalinfo", code.Additionalinfo);
                                                if (!String.IsNullOrEmpty(code.Unspsc))
                                                {
                                                    row.Add("Unspsc", code.Unspsc);
                                                }
                                                else row.Add("Unspsc", NMUnspsc);

                                                if (code.Equipment != null)
                                                {
                                                    row.Add("EQ_Name", code.Equipment.Name);
                                                    row.Add("EQ_Name_s", code.Equipment.ENS);
                                                    row.Add("EQ_Manf", code.Equipment.Manufacturer);
                                                    row.Add("EQ_MNo", code.Equipment.Modelno);
                                                    row.Add("EQ_MNo_s", code.Equipment.ENS);
                                                    row.Add("EQ_TNo", code.Equipment.Tagno);
                                                    row.Add("EQ_SNo", code.Equipment.Serialno);
                                                    row.Add("EQ_Add", code.Equipment.Additionalinfo);
                                                }
                                                else
                                                {
                                                    row.Add("EQ_Name", "");
                                                    row.Add("EQ_Name_s", "");
                                                    row.Add("EQ_Manf", "");
                                                    row.Add("EQ_MNo", "");
                                                    row.Add("EQ_MNo_s", "");
                                                    row.Add("EQ_TNo", "");
                                                    row.Add("EQ_SNo", "");
                                                    row.Add("EQ_Add", "");
                                                }
                                                row.Add("Short Desc", string.IsNullOrEmpty(code.Shortdesc) ? code.Shortdesc : "");
                                                row.Add("Long Desc", string.IsNullOrEmpty(code.Longdesc) ? code.Longdesc : "");
                                                row.Add("Missing Value", string.IsNullOrEmpty(code.MissingValue) ? code.MissingValue : "");
                                                row.Add("Enriched Value", string.IsNullOrEmpty(code.EnrichedValue) ? code.EnrichedValue : "");
                                                if (!string.IsNullOrEmpty(code.Longdesc))
                                                {
                                                    row.Add("Repeated Value", RepeatedValue(code.Longdesc));
                                                }
                                                else
                                                {
                                                    row.Add("Repeated Value", "");
                                                }
                                                row.Add("Remarks", code.Remarks);
                                                row.Add("QC-Remarks", code.RevRemarks);
                                                row.Add("MissingValue", code.MissingValue);
                                                row.Add("Cataloguer", code.Catalogue != null ? code.Catalogue.Name : "");
                                                row.Add("QC", code.Review != null ? code.Review.Name : "");
                                                if (code.ItemStatus == -1)
                                                {
                                                    row.Add("ItemStatus", "Clarification");
                                                }
                                                else if (code.ItemStatus == 0)
                                                {
                                                    row.Add("ItemStatus", "Not Saved");
                                                }
                                                else if (code.ItemStatus == 1)
                                                {
                                                    row.Add("ItemStatus", "Saved");
                                                }
                                                else if (code.ItemStatus == 2)
                                                {
                                                    row.Add("ItemStatus", "Catalogue Submit");
                                                }
                                                else if (code.ItemStatus == 3)
                                                {
                                                    row.Add("ItemStatus", "QC Saved");
                                                }
                                                else if (code.ItemStatus == 4)
                                                {
                                                    row.Add("ItemStatus", "QC Submit");
                                                }
                                                else if (code.ItemStatus == 5)
                                                {
                                                    row.Add("ItemStatus", "QA Saved");
                                                }
                                                else if (code.ItemStatus == 6 && !string.IsNullOrEmpty(code.category))
                                                {
                                                    row.Add("ItemStatus", "Released-Delivered");
                                                }
                                                else
                                                {
                                                    row.Add("ItemStatus", "Released");
                                                }
                                                row.Add("URL", code.Soureurl);
                                                row.Add("Status", code.Specification);
                                                rows.Add(row);
                                            }
                                        }

                                        // }
                                    }
                                    else
                                    {

                                        row = new Dictionary<string, object>();
                                        row.Add("Created On", code.CreatedOn);
                                        row.Add("Itemcode", code.Itemcode);
                                        row.Add("Materialcode", code.Materialcode);
                                        row.Add("S-Legacy", code.Legacy);
                                        row.Add("L-Legacy", code.Legacy2);
                                        //  row.Add("ML-Missingvalue", code.Legacy2);
                                        row.Add("Noun", code.Noun);
                                        row.Add("Modifier", code.Modifier);
                                        row.Add("Attribute", nm1.Characteristic);
                                        row.Add("Value", "");
                                        row.Add("UOM", "");
                                        row.Add("Mandatory", nm1.Mandatory);
                                        row.Add("Sequence", nm1.Squence);
                                        row.Add("Additionalinfo", code.Additionalinfo);

                                        row.Add("Unspsc", NMUnspsc);



                                        row.Add("Soureurl", code.Soureurl);
                                        if (code.Equipment != null)
                                        {
                                            row.Add("EQ_Name", code.Equipment.Name);
                                            row.Add("EQ_Name_s", code.Equipment.ENS);
                                            row.Add("EQ_Manf", code.Equipment.Manufacturer);
                                            row.Add("EQ_MNo", code.Equipment.Modelno);
                                            row.Add("EQ_MNo_s", code.Equipment.ENS);
                                            row.Add("EQ_TNo", code.Equipment.Tagno);
                                            row.Add("EQ_SNo", code.Equipment.Serialno);
                                            row.Add("EQ_Add", code.Equipment.Additionalinfo);
                                        }
                                        //row.Add("Alt_Unspsc", code.Referenceno);
                                        //row.Add("Status", code.Application);
                                        //row.Add("Soureurl", code.Soureurl);
                                        //row.Add("MFR_Name", ven.Count > 0 && !string.IsNullOrEmpty(ven[0].Name) ? ven[0].Name : "");
                                        //row.Add("MFR_PartNo", ven.Count > 0 && !string.IsNullOrEmpty(ven[0].RefNo) ? ven[0].RefNo : "");
                                        //row.Add("Batch", code.batch);
                                        row.Add("Short Desc", string.IsNullOrEmpty(code.Shortdesc) ? code.Shortdesc : "");
                                        row.Add("Long Desc", string.IsNullOrEmpty(code.Longdesc) ? code.Longdesc : "");
                                        row.Add("Missing Value", string.IsNullOrEmpty(code.MissingValue) ? code.MissingValue : "");
                                        row.Add("Enriched Value", string.IsNullOrEmpty(code.EnrichedValue) ? code.EnrichedValue : "");
                                        if (!string.IsNullOrEmpty(code.Longdesc))
                                        {
                                            row.Add("Repeated Value", RepeatedValue(code.Longdesc));
                                        }
                                        else
                                        {
                                            row.Add("Repeated Value", "");
                                        }
                                        row.Add("Remarks", code.Remarks);
                                        row.Add("QC-Remarks", code.RevRemarks);
                                        row.Add("MissingValue", code.MissingValue);
                                        row.Add("Cataloguer", code.Catalogue != null ? code.Catalogue.Name : "");
                                        row.Add("QC", code.Review != null ? code.Review.Name : "");
                                        if (code.ItemStatus == -1)
                                        {
                                            row.Add("ItemStatus", "Clarification");
                                        }
                                        else if (code.ItemStatus == 0)
                                        {
                                            row.Add("ItemStatus", "Not Saved");
                                        }
                                        else if (code.ItemStatus == 1)
                                        {
                                            row.Add("ItemStatus", "Saved");
                                        }
                                        else if (code.ItemStatus == 2)
                                        {
                                            row.Add("ItemStatus", "Catalogue Submit");
                                        }
                                        else if (code.ItemStatus == 3)
                                        {
                                            row.Add("ItemStatus", "QC Saved");
                                        }
                                        else if (code.ItemStatus == 4)
                                        {
                                            row.Add("ItemStatus", "QC Submit");
                                        }
                                        else if (code.ItemStatus == 5)
                                        {
                                            row.Add("ItemStatus", "QA Saved");
                                        }
                                        else if (code.ItemStatus == 6 && !string.IsNullOrEmpty(code.category))
                                        {
                                            row.Add("ItemStatus", "Released-Delivered");
                                        }
                                        else
                                        {
                                            row.Add("ItemStatus", "Released");
                                        }
                                        row.Add("URL", code.Soureurl);
                                        row.Add("Status", code.Specification);
                                        rows.Add(row);
                                    }

                                }

                            }
                            else
                            {
                                row = new Dictionary<string, object>();
                                row.Add("Created On", code.CreatedOn);
                                row.Add("Itemcode", code.Itemcode);
                                row.Add("Materialcode", code.Materialcode);
                                row.Add("S-Legacy", code.Legacy);
                                row.Add("L-Legacy", code.Legacy2);
                                //  row.Add("ML-Missingvalue", code.Legacy2);
                                row.Add("Noun", "");
                                row.Add("Modifier", "");
                                row.Add("Attribute", "");
                                row.Add("Value", "");
                                row.Add("UOM", "");
                                row.Add("Mandatory", "");
                                row.Add("Sequence", "");
                                row.Add("Additionalinfo", code.Additionalinfo);

                                row.Add("Unspsc", "");

                                row.Add("Soureurl", code.Soureurl);
                                if (code.Equipment != null)
                                {
                                    row.Add("EQ_Name", code.Equipment.Name);
                                    row.Add("EQ_Name_s", code.Equipment.ENS);
                                    row.Add("EQ_Manf", code.Equipment.Manufacturer);
                                    row.Add("EQ_MNo", code.Equipment.Modelno);
                                    row.Add("EQ_MNo_s", code.Equipment.ENS);
                                    row.Add("EQ_TNo", code.Equipment.Tagno);
                                    row.Add("EQ_SNo", code.Equipment.Serialno);
                                    row.Add("EQ_Add", code.Equipment.Additionalinfo);
                                }
                                //row.Add("Alt_Unspsc", code.Referenceno);
                                //row.Add("Status", code.Application);
                                //row.Add("Soureurl", code.Soureurl);
                                //row.Add("MFR_Name", ven.Count > 0 && !string.IsNullOrEmpty(ven[0].Name) ? ven[0].Name : "");
                                //row.Add("MFR_PartNo", ven.Count > 0 && !string.IsNullOrEmpty(ven[0].RefNo) ? ven[0].RefNo : "");
                                //row.Add("Batch", code.batch);
                                row.Add("Remarks", code.Remarks);
                                row.Add("QC-Remarks", code.RevRemarks);
                                row.Add("MissingValue", code.MissingValue);
                                row.Add("Cataloguer", code.Catalogue != null ? code.Catalogue.Name : "");
                                row.Add("QC", code.Review != null ? code.Review.Name : "");
                                if (code.ItemStatus == -1)
                                {
                                    row.Add("ItemStatus", "Clarification");
                                }
                                else if (code.ItemStatus == 0)
                                {
                                    row.Add("ItemStatus", "Not Saved");
                                }
                                else if (code.ItemStatus == 1)
                                {
                                    row.Add("ItemStatus", "Saved");
                                }
                                else if (code.ItemStatus == 2)
                                {
                                    row.Add("ItemStatus", "Catalogue Submit");
                                }
                                else if (code.ItemStatus == 3)
                                {
                                    row.Add("ItemStatus", "QC Saved");
                                }
                                else if (code.ItemStatus == 4)
                                {
                                    row.Add("ItemStatus", "QC Submit");
                                }
                                else if (code.ItemStatus == 5)
                                {
                                    row.Add("ItemStatus", "QA Saved");
                                }
                                else if (code.ItemStatus == 6 && !string.IsNullOrEmpty(code.category))
                                {
                                    row.Add("ItemStatus", "Released-Delivered");
                                }
                                else
                                {
                                    row.Add("ItemStatus", "Released");
                                }
                                row.Add("URL", code.Soureurl);
                                row.Add("Status", code.Specification);
                                rows.Add(row);
                            }
                        }
                        else
                        {
                            row = new Dictionary<string, object>();
                            row.Add("Created On", code.CreatedOn);
                            row.Add("Itemcode", code.Itemcode);
                            row.Add("Materialcode", code.Materialcode);
                            row.Add("S-Legacy", code.Legacy);
                            row.Add("L-Legacy", code.Legacy2);
                            //  row.Add("ML-Missingvalue", code.Legacy2);
                            row.Add("Noun", "");
                            row.Add("Modifier", "");
                            row.Add("Attribute", "");
                            row.Add("Value", "");
                            row.Add("UOM", "");
                            row.Add("Mandatory", "");
                            row.Add("Sequence", "");
                            row.Add("Additionalinfo", code.Additionalinfo);

                            row.Add("Unspsc", "");

                            if (code.Equipment != null)
                            {
                                row.Add("EQ_Name", code.Equipment.Name);
                                row.Add("EQ_Name_s", code.Equipment.ENS);
                                row.Add("EQ_Manf", code.Equipment.Manufacturer);
                                row.Add("EQ_MNo", code.Equipment.Modelno);
                                row.Add("EQ_MNo_s", code.Equipment.ENS);
                                row.Add("EQ_TNo", code.Equipment.Tagno);
                                row.Add("EQ_SNo", code.Equipment.Serialno);
                                row.Add("EQ_Add", code.Equipment.Additionalinfo);
                            }
                            //row.Add("Alt_Unspsc", code.Referenceno);
                            //row.Add("Status", code.Application);
                            //row.Add("Soureurl", code.Soureurl);
                            //row.Add("MFR_Name", ven.Count > 0 && !string.IsNullOrEmpty(ven[0].Name) ? ven[0].Name : "");
                            //row.Add("MFR_PartNo", ven.Count > 0 && !string.IsNullOrEmpty(ven[0].RefNo) ? ven[0].RefNo : "");
                            //row.Add("Batch", code.batch);
                            row.Add("Remarks", code.Remarks);
                            row.Add("QC-Remarks", code.RevRemarks);
                            row.Add("MissingValue", code.MissingValue);
                            row.Add("Cataloguer", code.Catalogue != null ? code.Catalogue.Name : "");
                            row.Add("QC", code.Review != null ? code.Review.Name : "");
                            if (code.ItemStatus == -1)
                            {
                                row.Add("ItemStatus", "Clarification");
                            }
                            else if (code.ItemStatus == 0)
                            {
                                row.Add("ItemStatus", "Not Saved");
                            }
                            else if (code.ItemStatus == 1)
                            {
                                row.Add("ItemStatus", "Saved");
                            }
                            else if (code.ItemStatus == 2)
                            {
                                row.Add("ItemStatus", "Catalogue Submit");
                            }
                            else if (code.ItemStatus == 3)
                            {
                                row.Add("ItemStatus", "QC Saved");
                            }
                            else if (code.ItemStatus == 4)
                            {
                                row.Add("ItemStatus", "QC Submit");
                            }
                            else if (code.ItemStatus == 5)
                            {
                                row.Add("ItemStatus", "QA Saved");
                            }
                            else if (code.ItemStatus == 6 && !string.IsNullOrEmpty(code.category))
                            {
                                row.Add("ItemStatus", "Released-Delivered");
                            }
                            else
                            {
                                row.Add("ItemStatus", "Released");
                            }
                            row.Add("URL", code.Soureurl);
                            row.Add("Status", code.Specification);
                            rows.Add(row);
                        }
                    }
                    else
                    {
                        row = new Dictionary<string, object>();
                        row.Add("Created On", code.CreatedOn);
                        row.Add("Itemcode", code.Itemcode);
                        row.Add("Materialcode", code.Materialcode);
                        //   row.Add("Legacy", code.Legacy);
                        //  row.Add("ML-Missingvalue", code.Legacy2);
                        row.Add("Noun", string.IsNullOrEmpty(code.Noun) ? "" : code.Noun);
                        row.Add("Modifier", string.IsNullOrEmpty(code.Modifier) ? "" : code.Modifier);
                        row.Add("Shortdesc", code.Shortdesc);
                        //   row.Add("Value", "");
                        // row.Add("UOM", "");
                        //  row.Add("Mandatory", "");
                        // row.Add("Sequence", "");
                        //  row.Add("Additionalinfo", code.Additionalinfo);
                        //  row.Add("Unspsc", code.Unspsc);
                        //  row.Add("MissingValue", code.MissingValue);
                        //      row.Add("Status", code.Application);
                        //  row.Add("Soureurl", code.Soureurl);
                        //  row.Add("Batch", code.batch);
                        // row.Add("Remarks", code.Remarks);
                        row.Add("Cataloguer", code.Catalogue != null ? code.Catalogue.Name : "");
                        row.Add("QC", code.Review != null ? code.Review.Name : "");
                        if (code.ItemStatus == -1)
                        {
                            row.Add("ItemStatus", "Clarification");
                        }
                        else if (code.ItemStatus == 0)
                        {
                            row.Add("ItemStatus", "Not Saved");
                        }
                        else if (code.ItemStatus == 1)
                        {
                            row.Add("ItemStatus", "Saved");
                        }
                        else if (code.ItemStatus == 2)
                        {
                            row.Add("ItemStatus", "Catalogue Submit");
                        }
                        else if (code.ItemStatus == 3)
                        {
                            row.Add("ItemStatus", "QC Saved");
                        }
                        else if (code.ItemStatus == 4)
                        {
                            row.Add("ItemStatus", "QC Submit");
                        }
                        else if (code.ItemStatus == 5)
                        {
                            row.Add("ItemStatus", "QA Saved");
                        }
                        else if (code.ItemStatus == 6 && !string.IsNullOrEmpty(code.category))
                        {
                            row.Add("ItemStatus", "Released-Delivered");
                        }
                        else
                        {
                            row.Add("ItemStatus", "Released");
                        }

                        row.Add("QC-UpdatedOn", code.Review != null ? code.Review.UpdatedOn.ToString() : "");
                        row.Add("URL", code.Soureurl);
                        row.Add("Status", code.Specification);
                        rows.Add(row);

                    }
                }
                return rows;
            }
            catch (Exception e)
            {
                return null;
            }


        }

        public List<Dictionary<string, object>> Downloadvendordata(string username, string status)
        {

            IMongoQuery query;
            var datalist = new List<Prosol_Datamaster>();
            if (status == "cat")
            {
                query = Query.And(Query.EQ("Catalogue.Name", username), Query.Or(Query.EQ("ItemStatus", 0), Query.EQ("ItemStatus", 1)));

            }
            else if (status == "Rev")
            {
                query = Query.And(Query.EQ("Review.Name", username), Query.Or(Query.EQ("ItemStatus", 2), Query.EQ("ItemStatus", 3)));

            }
            else if (status == "All")
            {
                query = Query.GT("ItemStatus", 0);
            }
            else if (status == "QA")
            {
                query = Query.And(Query.EQ("Release.Name", username), Query.GTE("ItemStatus", 4), Query.EQ("category", BsonNull.Value));

            }
            else
            {
             query = Query.And(Query.EQ("Review.Name", username), Query.Or(Query.EQ("ItemStatus", 2), Query.EQ("ItemStatus", 3)));
                //      query =  Query.GTE("ItemStatus", 8);
            }
            datalist = _UserreportRepository.FindAll(query).ToList();


            List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
            Dictionary<string, object> row;
            List<Dictionary<string, object>> rowsheader = new List<Dictionary<string, object>>();
            Dictionary<string, object> rowh;

            foreach (var code in datalist)
            {
                int M = 0, s = 0, flg = 0;
                row = new Dictionary<string, object>();
                row.Add("Itemcode", code.Itemcode);

                if (code.Vendorsuppliers != null && code.Vendorsuppliers.Count > 0)
                {
                    foreach (var at in code.Vendorsuppliers)
                    {

                        //if (at.Type == "MANUFACTURER")
                        //{
                        row.Add("LABEL_" + M, at.Type);
                        row.Add("NAME_" + M, at.Name);
                        row.Add("Flag_" + M, at.Refflag);
                        row.Add("No_" + M, at.RefNo);
                        row.Add("S_" + M, at.s);
                        row.Add("L_" + M, at.l);
                        M++;
                        //    rows.Add(row);
                        flg = 1;

                        //   }
                        //else if (at.Type == "SUPPLIER")
                        //{
                        //    row.Add("SUP_NAME_" + s, at.Name);
                        //    row.Add("SUP_Flag_" + s, at.Refflag);
                        //    row.Add("SUP_No_" + s, at.RefNo);
                        //    row.Add("SUP_S_" + s, at.s);
                        //    row.Add("SUP_L_" + s, at.l);
                        //    s++;
                        //}else if(!string.IsNullOrEmpty(at.RefNo))
                        //{
                        //    row.Add("MFR_NAME_" + M, "");
                        //    row.Add("MFR_Flag_" + M, at.Refflag);
                        //    row.Add("MFR_No_" + M, at.RefNo);
                        //    row.Add("MFR_S_" + M, at.s);
                        //    row.Add("MFR_L_" + M, at.l);
                        //    M++;
                        //}


                    }
                    rows.Add(row);


                }
                if (flg == 0)
                {
                    row.Add("LABEL_" + M, "");
                    row.Add("NAME_" + M, "");
                    row.Add("Flag_" + M, "");
                    row.Add("No_" + M, "");
                    row.Add("S_" + M, "");
                    row.Add("L_" + M, "");
                    rows.Add(row);

                }
            }



            return rows;

        }
        public List<Dictionary<string, object>> Downloadvendordata1(string[] options, string where, string value, string fromdate, string todate, string role, string status)
        {
            IMongoQuery query, query1, querychr, queryplnt, query2, qry;
            var fields = Fields.Include(options).Exclude("_id");
            if (where == "UserName")
            {

                if (role == "Cataloguer")
                {
                    if (value != null && value != "null" && value != "undefined")
                        query = Query.EQ("Catalogue.Name", value);
                    else query = Query.NE("Catalogue", BsonNull.Value);
                }
                else if (role == "Reviewer")
                {
                    if (value != null && value != "null" && value != "undefined")
                        query = Query.EQ("Review.Name", value);
                    else query = Query.NE("Review", BsonNull.Value);
                }
                else
                {
                    if (value != null && value != "null" && value != "undefined")
                        query = Query.EQ("Release.Name", value);
                    else query = Query.NE("Release", BsonNull.Value);
                }
            }
            else
            {
                query = Query.EQ("Itemcode", value);
            }
            if (!string.IsNullOrEmpty(status))
            {
                if (status == "Completed")
                {
                    if (role == "Cataloguer")
                        query1 = Query.And(query, Query.GT("ItemStatus", 1), Query.NE("ItemStatus", 7));
                    else if (role == "Reviewer")
                        query1 = Query.And(query, Query.GT("ItemStatus", 3), Query.NE("ItemStatus", 7));
                    else if (role == "Releaser")
                        query1 = Query.And(query, Query.GT("ItemStatus", 5), Query.NE("ItemStatus", 7));
                    else
                        query1 = query;
                }
                else
                {
                    if (role == "Cataloguer")
                    {
                        qry = Query.And(Query.LT("ItemStatus", 2), Query.NE("ItemStatus", -1));
                        //qry = Query.LT("ItemStatus", 2);
                        query1 = Query.And(query, qry);
                    }
                    else if (role == "Reviewer")
                    {
                        qry = Query.And(Query.LT("ItemStatus", 4), Query.GT("ItemStatus", 1));
                        query1 = Query.And(query, qry);
                    }
                    else if (role == "Releaser")
                    {
                        qry = Query.And(Query.LT("ItemStatus", 6), Query.GT("ItemStatus", 3));
                        query1 = Query.And(query, qry);
                    }
                    else
                        query1 = query;

                }
            }
            else
            {

                if (role == "Cataloguer")
                    query1 = Query.And(query, Query.GTE("ItemStatus", 0), Query.NE("ItemStatus", 7));
                else if (role == "Reviewer")
                    query1 = Query.And(query, Query.GTE("ItemStatus", 2), Query.NE("ItemStatus", 7));
                else if (role == "Releaser")
                    query1 = Query.And(query, Query.GTE("ItemStatus", 4), Query.NE("ItemStatus", 7));
                else
                    query1 = query;
            }
            if (!string.IsNullOrEmpty(fromdate) && !string.IsNullOrEmpty(todate))
            {
                var date = DateTime.Parse(fromdate, new CultureInfo("en-US", true));
                date = DateTime.SpecifyKind(date, DateTimeKind.Utc);
                var date1 = DateTime.Parse(todate, new CultureInfo("en-US", true));
                date1 = date1.AddDays(1);
                date1 = DateTime.SpecifyKind(date1, DateTimeKind.Utc);

                if (role == "Cataloguer")
                    query2 = Query.And(query1, Query.GTE("UpdatedOn", BsonDateTime.Create(date)), Query.LTE("UpdatedOn", BsonDateTime.Create(date1)));
                else if (role == "Reviewer")
                    query2 = Query.And(query1, Query.GTE("UpdatedOn", BsonDateTime.Create(date)), Query.LTE("UpdatedOn", BsonDateTime.Create(date1)));
                else
                    query2 = Query.And(query1, Query.GTE("UpdatedOn", BsonDateTime.Create(date)), Query.LTE("UpdatedOn", BsonDateTime.Create(date1)));

            }
            else if (!string.IsNullOrEmpty(fromdate) && string.IsNullOrEmpty(todate))
            {
                var date = DateTime.Parse(fromdate, new CultureInfo("en-US", true));
                date = DateTime.SpecifyKind(date, DateTimeKind.Utc);

                if (role == "Cataloguer")
                    query2 = Query.And(query1, Query.GTE("UpdatedOn", BsonDateTime.Create(date)), Query.LTE("UpdatedOn", BsonDateTime.Create(DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc))));
                else if (role == "Reviewer")
                    query2 = Query.And(query1, Query.GTE("UpdatedOn", BsonDateTime.Create(date)), Query.LTE("UpdatedOn", BsonDateTime.Create(DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc))));
                else
                    query2 = Query.And(query1, Query.GTE("UpdatedOn", BsonDateTime.Create(date)), Query.LTE("UpdatedOn", BsonDateTime.Create(DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc))));

                //  query2 = Query.And(query1, Query.GTE("UpdatedOn", BsonDateTime.Create(date)), Query.LTE("UpdatedOn", BsonDateTime.Create(DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc))));
            }
            else
            {
                if (role == "Cataloguer")
                    query2 = Query.And(query1);
                else if (role == "Reviewer")
                    query2 = Query.And(query1);
                else
                    query2 = Query.And(query1);
            }
            //  var NM_master = _NMRepository.FindAll();
            var datalist = _UserreportRepository.FindAll(query2).ToList();

            List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
            Dictionary<string, object> row;
            List<Dictionary<string, object>> rowsheader = new List<Dictionary<string, object>>();
            Dictionary<string, object> rowh;

            foreach (var code in datalist)
            {
                int M = 0, s = 0, flg = 0;
                row = new Dictionary<string, object>();
                row.Add("Itemcode", code.Itemcode);

                if (code.Vendorsuppliers != null && code.Vendorsuppliers.Count > 0)
                {
                    foreach (var at in code.Vendorsuppliers)
                    {

                        //if (at.Type == "MANUFACTURER")
                        //{
                        row.Add("LABEL_" + M, at.Type);
                        row.Add("NAME_" + M, at.Name);
                        row.Add("Flag_" + M, at.Refflag);
                        row.Add("No_" + M, at.RefNo);
                        row.Add("S_" + M, at.s);
                        row.Add("L_" + M, at.l);
                        M++;
                        //    rows.Add(row);
                        flg = 1;

                        //   }
                        //else if (at.Type == "SUPPLIER")
                        //{
                        //    row.Add("SUP_NAME_" + s, at.Name);
                        //    row.Add("SUP_Flag_" + s, at.Refflag);
                        //    row.Add("SUP_No_" + s, at.RefNo);
                        //    row.Add("SUP_S_" + s, at.s);
                        //    row.Add("SUP_L_" + s, at.l);
                        //    s++;
                        //}else if(!string.IsNullOrEmpty(at.RefNo))
                        //{
                        //    row.Add("MFR_NAME_" + M, "");
                        //    row.Add("MFR_Flag_" + M, at.Refflag);
                        //    row.Add("MFR_No_" + M, at.RefNo);
                        //    row.Add("MFR_S_" + M, at.s);
                        //    row.Add("MFR_L_" + M, at.l);
                        //    M++;
                        //}


                    }
                    rows.Add(row);


                }
                if (flg == 0)
                {
                    row.Add("LABEL_" + M, "");
                    row.Add("NAME_" + M, "");
                    row.Add("Flag_" + M, "");
                    row.Add("No_" + M, "");
                    row.Add("S_" + M, "");
                    row.Add("L_" + M, "");
                    rows.Add(row);

                }
            }



            return rows;

        }
        //public List<Dictionary<string, object>> loaddata1(string[] options, string where, string value, string fromdate, string todate, string role, string status)
        //{

        //    IMongoQuery query2;
        //    var fields = Fields.Include(options).Exclude("_id");

        //    query2 = Query.EQ("ItemStatus", -1);
        //    var datalist = _UserreportRepository.FindAll(fields, query2).ToList();
        //    //  var NM_master = _NMRepository.FindAll();
        //    List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
        //    Dictionary<string, object> row;
        //    List<Dictionary<string, object>> rowsheader = new List<Dictionary<string, object>>();
        //    Dictionary<string, object> rowh;
        //    bool goo;
        //    var mergelist = (dynamic)null;
        //    if (options.Contains("Plants"))
        //    {
        //        var plntlist = _ERPInfoRepository.FindAll().ToList();
        //        mergelist = (from data in datalist join plant in plntlist on data.Itemcode equals plant.Itemcode select new { Plant = plant.Plant != null ? plant.Plant : "", Itemcode = data.Itemcode, Materialcode = data.Materialcode, Noun = data.Noun, Modifier = data.Modifier, UOM = data.UOM, Unspsc = data.Unspsc, Legacy = data.Legacy, Longdesc = data.Longdesc, Legacy2 = data.Legacy2, Manufacturer = getmfr(data), Equipment = getequip(data), /*Partno = getpartno(data),*/ Shortdesc = data.Shortdesc, Characteristics = data.Characteristics, Catalogue = data.Catalogue, Review = data.Review, Release = data.Release, ItemStatus = data.ItemStatus, RejectedBy = data.RejectedBy, Remarks = data.Remarks, Additionalinfo = data.Additionalinfo, EnrichedValue = data.EnrichedValue, MissingValue = data.MissingValue }).ToList();
        //        // mergelist = (from data in datalist join plant in plntlist on data.Itemcode equals plant.Itemcode join nm in NM_master on data.Noun equals nm.Noun where data.Modifier == nm.Modifier select new { Plant = plant.Plant != null ? plant.Plant : "", Itemcode = data.Itemcode, Formatted = nm.Formatted, Materialcode = data.Materialcode, Noun = data.Noun, Modifier = data.Modifier, Legacy = data.Legacy, Longdesc = data.Longdesc, Legacy2 = data.Legacy2, Manufacturer = getmfr(data), Equipment = getequip(data), /*Partno = getpartno(data),*/ Shortdesc = data.Shortdesc, Characteristics = data.Characteristics, Catalogue = data.Catalogue, Review = data.Review, Release = data.Release, ItemStatus = data.ItemStatus, RejectedBy = data.RejectedBy, Remarks = data.Remarks, Soureurl = data.Soureurl }).ToList();
        //        if (mergelist.Count == 0)
        //        {
        //            mergelist = datalist;
        //            goo = false;

        //        }
        //        else
        //        {
        //            goo = true;
        //        }
        //    }
        //    else
        //    {
        //        mergelist = (from data in datalist select new { Itemcode = data.Itemcode, Materialcode = data.Materialcode, Noun = data.Noun, Modifier = data.Modifier, UOM = data.UOM, Unspsc = data.Unspsc, Legacy = data.Legacy, Longdesc = data.Longdesc, Legacy2 = data.Legacy2, Manufacturer = getmfr(data), Equipment = getequip(data), /*Partno = getpartno(data),*/ Shortdesc = data.Shortdesc, Characteristics = data.Characteristics, Catalogue = data.Catalogue, Review = data.Review, Release = data.Release, ItemStatus = data.ItemStatus, RejectedBy = data.RejectedBy, Remarks = data.Remarks, RevRemarks = data.RevRemarks, RelRemarks = data.RelRemarks, Additionalinfo = data.Additionalinfo, EnEnrichedValue = data.EnrichedValue, MissingValue = data.MissingValue }).ToList();
        //        //  mergelist = datalist;

        //        // mergelist = (from data in datalist join nm in NM_master on data.Noun equals nm.Noun where data.Modifier == nm.Modifier select new { Itemcode = data.Itemcode, Formatted = nm.Formatted, Materialcode = data.Materialcode, Noun = data.Noun, Modifier = data.Modifier, Legacy = data.Legacy, Longdesc = data.Longdesc, Legacy2 = data.Legacy2, Manufacturer = getmfr(data), Equipment = getequip(data), /*Partno = getpartno(data),*/ Shortdesc = data.Shortdesc, Characteristics = data.Characteristics, Catalogue = data.Catalogue, Review = data.Review, Release = data.Release, ItemStatus = data.ItemStatus, RejectedBy = data.RejectedBy, Remarks = data.Remarks, Soureurl = data.Soureurl }).ToList();
        //        goo = false;
        //    }
        //    foreach (var code in datalist)
        //    {
        //        //    var ven = code.Vendorsuppliers.Where(x => x.s == 1).ToList();
        //        //     var Charateristics = code.Characteristics.OrderBy(x => x.Squence).ToList();
        //        var Charateristics = code.Characteristics;

        //        //if (code.Itemcode == "510175605")
        //        //{

        //        //}
        //        if (status != "All")
        //        {
        //            if (!string.IsNullOrEmpty(code.Noun) && !string.IsNullOrEmpty(code.Modifier))
        //            {
        //                var QR = Query.And(Query.EQ("Noun", code.Noun), Query.EQ("Modifier", code.Modifier));
        //                var mm = _charRepository.FindAll(QR).ToList();
        //                var nm = mm.OrderBy(x => x.Squence).ToList();
        //                if (nm.Count > 0)
        //                {
        //                    string NMUnspsc = "";
        //                    var uns = Query.And(Query.EQ("Noun", code.Noun), (Query.EQ("Modifier", code.Modifier)));
        //                    var unspc = _unspsclistRepository.FindOne(uns);
        //                    if (unspc != null)
        //                    {
        //                        if (!String.IsNullOrEmpty(unspc.Commodity))
        //                            NMUnspsc = unspc.Commodity;
        //                        else NMUnspsc = unspc.Class;
        //                    }




        //                    foreach (var nm1 in nm)
        //                    {
        //                        if (Charateristics != null && Charateristics.Count > 0)
        //                        {

        //                            // foreach (var at in Charateristics)
        //                            // {

        //                            if (nm1.Noun == code.Noun && nm1.Modifier == code.Modifier && !string.IsNullOrEmpty(nm1.Characteristic))
        //                            {
        //                                var at = code.Characteristics.Where(x => x.Characteristic == nm1.Characteristic).ToList();
        //                                if (at.Count > 0)
        //                                {
        //                                    row = new Dictionary<string, object>();

        //                                    row.Add("Created On", code.CreatedOn);
        //                                    row.Add("Itemcode", code.Itemcode);
        //                                    row.Add("Materialcode", code.Materialcode);
        //                                    row.Add("S-Legacy", code.Legacy);
        //                                    row.Add("L-Legacy", code.Legacy2);
        //                                    //   row.Add("ML-Missingvalue", code.Legacy2);
        //                                    row.Add("Noun", code.Noun);
        //                                    row.Add("Modifier", code.Modifier);
        //                                    row.Add("Attribute", nm1.Characteristic);
        //                                    row.Add("Value", at[0].Value);
        //                                    row.Add("UOM", at[0].UOM);
        //                                    row.Add("Mandatory", nm1.Mandatory);
        //                                    row.Add("Sequence", nm1.Squence);
        //                                    row.Add("Additionalinfo", code.Additionalinfo);
        //                                    if (!String.IsNullOrEmpty(code.Unspsc))
        //                                    {
        //                                        row.Add("Unspsc", code.Unspsc);
        //                                    }
        //                                    else row.Add("Unspsc", NMUnspsc);



        //                                    if (code.Equipment != null)
        //                                    {
        //                                        row.Add("EQ_Name", code.Equipment.Name);
        //                                        row.Add("EQ_Name_s", code.Equipment.ENS);
        //                                        row.Add("EQ_Manf", code.Equipment.Manufacturer);
        //                                        row.Add("EQ_MNo", code.Equipment.Modelno);
        //                                        row.Add("EQ_MNo_s", code.Equipment.ENS);
        //                                        row.Add("EQ_TNo", code.Equipment.Tagno);
        //                                        row.Add("EQ_SNo", code.Equipment.Serialno);
        //                                        row.Add("EQ_Add", code.Equipment.Additionalinfo);
        //                                    }
        //                                    else
        //                                    {
        //                                        row.Add("EQ_Name", "");
        //                                        row.Add("EQ_Name_s", "");
        //                                        row.Add("EQ_Manf", "");
        //                                        row.Add("EQ_MNo", "");
        //                                        row.Add("EQ_MNo_s", "");
        //                                        row.Add("EQ_TNo", "");
        //                                        row.Add("EQ_SNo", "");
        //                                        row.Add("EQ_Add", "");
        //                                    }
        //                                    row.Add("Remarks", code.Remarks);
        //                                    row.Add("QC-Remarks", code.RevRemarks);
        //                                    row.Add("MissingValue", code.MissingValue);
        //                                    row.Add("Cataloguer", code.Catalogue != null ? code.Catalogue.Name : "");
        //                                    row.Add("QC", code.Review != null ? code.Review.Name : "");
        //                                    if (code.ItemStatus == -1)
        //                                    {
        //                                        row.Add("ItemStatus", "Clarification");
        //                                    }
        //                                    else if (code.ItemStatus == 0)
        //                                    {
        //                                        row.Add("ItemStatus", "Not Saved");
        //                                    }
        //                                    else if (code.ItemStatus == 1)
        //                                    {
        //                                        row.Add("ItemStatus", "Saved");
        //                                    }
        //                                    else if (code.ItemStatus == 2)
        //                                    {
        //                                        row.Add("ItemStatus", "Catalogue Submit");
        //                                    }
        //                                    else if (code.ItemStatus == 3)
        //                                    {
        //                                        row.Add("ItemStatus", "QC Saved");
        //                                    }
        //                                    else if (code.ItemStatus == 4)
        //                                    {
        //                                        row.Add("ItemStatus", "QC Submit");
        //                                    }
        //                                    else if (code.ItemStatus == 5)
        //                                    {
        //                                        row.Add("ItemStatus", "QA Saved");
        //                                    }
        //                                    else if (code.ItemStatus == 6 && !string.IsNullOrEmpty(code.category))
        //                                    {
        //                                        row.Add("ItemStatus", "Released-Delivered");
        //                                    }
        //                                    else
        //                                    {
        //                                        row.Add("ItemStatus", "Released");
        //                                    }
        //                                    row.Add("URL", code.Soureurl);
        //                                    row.Add("Status", code.Specification);
        //                                    rows.Add(row);
        //                                    //break;
        //                                }
        //                                else
        //                                {
        //                                    row = new Dictionary<string, object>();
        //                                    row.Add("Created On", code.CreatedOn);
        //                                    row.Add("Itemcode", code.Itemcode);
        //                                    row.Add("Materialcode", code.Materialcode);
        //                                    row.Add("S-Legacy", code.Legacy);
        //                                    row.Add("L-Legacy", code.Legacy2);
        //                                    row.Add("Noun", code.Noun);
        //                                    row.Add("Modifier", code.Modifier);
        //                                    row.Add("Attribute", nm1.Characteristic);
        //                                    row.Add("Value", "");
        //                                    row.Add("UOM", "");
        //                                    row.Add("Mandatory", nm1.Mandatory);
        //                                    row.Add("Sequence", nm1.Squence);
        //                                    row.Add("Additionalinfo", code.Additionalinfo);
        //                                    if (!String.IsNullOrEmpty(code.Unspsc))
        //                                    {
        //                                        row.Add("Unspsc", code.Unspsc);
        //                                    }
        //                                    else row.Add("Unspsc", NMUnspsc);

        //                                    if (code.Equipment != null)
        //                                    {
        //                                        row.Add("EQ_Name", code.Equipment.Name);
        //                                        row.Add("EQ_Name_s", code.Equipment.ENS);
        //                                        row.Add("EQ_Manf", code.Equipment.Manufacturer);
        //                                        row.Add("EQ_MNo", code.Equipment.Modelno);
        //                                        row.Add("EQ_MNo_s", code.Equipment.ENS);
        //                                        row.Add("EQ_TNo", code.Equipment.Tagno);
        //                                        row.Add("EQ_SNo", code.Equipment.Serialno);
        //                                        row.Add("EQ_Add", code.Equipment.Additionalinfo);
        //                                    }
        //                                    else
        //                                    {
        //                                        row.Add("EQ_Name", "");
        //                                        row.Add("EQ_Name_s", "");
        //                                        row.Add("EQ_Manf", "");
        //                                        row.Add("EQ_MNo", "");
        //                                        row.Add("EQ_MNo_s", "");
        //                                        row.Add("EQ_TNo", "");
        //                                        row.Add("EQ_SNo", "");
        //                                        row.Add("EQ_Add", "");
        //                                    }
        //                                    row.Add("Remarks", code.Remarks);
        //                                    row.Add("QC-Remarks", code.RevRemarks);
        //                                    row.Add("MissingValue", code.MissingValue);
        //                                    row.Add("Cataloguer", code.Catalogue != null ? code.Catalogue.Name : "");
        //                                    row.Add("QC", code.Review != null ? code.Review.Name : "");
        //                                    if (code.ItemStatus == -1)
        //                                    {
        //                                        row.Add("ItemStatus", "Clarification");
        //                                    }
        //                                    else if (code.ItemStatus == 0)
        //                                    {
        //                                        row.Add("ItemStatus", "Not Saved");
        //                                    }
        //                                    else if (code.ItemStatus == 1)
        //                                    {
        //                                        row.Add("ItemStatus", "Saved");
        //                                    }
        //                                    else if (code.ItemStatus == 2)
        //                                    {
        //                                        row.Add("ItemStatus", "Catalogue Submit");
        //                                    }
        //                                    else if (code.ItemStatus == 3)
        //                                    {
        //                                        row.Add("ItemStatus", "QC Saved");
        //                                    }
        //                                    else if (code.ItemStatus == 4)
        //                                    {
        //                                        row.Add("ItemStatus", "QC Submit");
        //                                    }
        //                                    else if (code.ItemStatus == 5)
        //                                    {
        //                                        row.Add("ItemStatus", "QA Saved");
        //                                    }
        //                                    else if (code.ItemStatus == 6 && !string.IsNullOrEmpty(code.category))
        //                                    {
        //                                        row.Add("ItemStatus", "Released-Delivered");
        //                                    }
        //                                    else
        //                                    {
        //                                        row.Add("ItemStatus", "Released");
        //                                    }
        //                                    row.Add("URL", code.Soureurl);
        //                                    row.Add("Status", code.Specification);
        //                                    rows.Add(row);
        //                                }
        //                            }

        //                            // }
        //                        }
        //                        else
        //                        {

        //                            row = new Dictionary<string, object>();
        //                            row.Add("Created On", code.CreatedOn);
        //                            row.Add("Itemcode", code.Itemcode);
        //                            row.Add("Materialcode", code.Materialcode);
        //                            row.Add("S-Legacy", code.Legacy);
        //                            row.Add("L-Legacy", code.Legacy2);
        //                            //  row.Add("ML-Missingvalue", code.Legacy2);
        //                            row.Add("Noun", code.Noun);
        //                            row.Add("Modifier", code.Modifier);
        //                            row.Add("Attribute", nm1.Characteristic);
        //                            row.Add("Value", "");
        //                            row.Add("UOM", "");
        //                            row.Add("Mandatory", nm1.Mandatory);
        //                            row.Add("Sequence", nm1.Squence);
        //                            row.Add("Additionalinfo", code.Additionalinfo);

        //                            row.Add("Unspsc", NMUnspsc);



        //                            row.Add("Soureurl", code.Soureurl);
        //                            if (code.Equipment != null)
        //                            {
        //                                row.Add("EQ_Name", code.Equipment.Name);
        //                                row.Add("EQ_Name_s", code.Equipment.ENS);
        //                                row.Add("EQ_Manf", code.Equipment.Manufacturer);
        //                                row.Add("EQ_MNo", code.Equipment.Modelno);
        //                                row.Add("EQ_MNo_s", code.Equipment.ENS);
        //                                row.Add("EQ_TNo", code.Equipment.Tagno);
        //                                row.Add("EQ_SNo", code.Equipment.Serialno);
        //                                row.Add("EQ_Add", code.Equipment.Additionalinfo);
        //                            }
        //                            //row.Add("Alt_Unspsc", code.Referenceno);
        //                            //row.Add("Status", code.Application);
        //                            //row.Add("Soureurl", code.Soureurl);
        //                            //row.Add("MFR_Name", ven.Count > 0 && !string.IsNullOrEmpty(ven[0].Name) ? ven[0].Name : "");
        //                            //row.Add("MFR_PartNo", ven.Count > 0 && !string.IsNullOrEmpty(ven[0].RefNo) ? ven[0].RefNo : "");
        //                            //row.Add("Batch", code.batch);
        //                            row.Add("Remarks", code.Remarks);
        //                            row.Add("QC-Remarks", code.RevRemarks);
        //                            row.Add("MissingValue", code.MissingValue);
        //                            row.Add("Cataloguer", code.Catalogue != null ? code.Catalogue.Name : "");
        //                            row.Add("QC", code.Review != null ? code.Review.Name : "");
        //                            if (code.ItemStatus == -1)
        //                            {
        //                                row.Add("ItemStatus", "Clarification");
        //                            }
        //                            else if (code.ItemStatus == 0)
        //                            {
        //                                row.Add("ItemStatus", "Not Saved");
        //                            }
        //                            else if (code.ItemStatus == 1)
        //                            {
        //                                row.Add("ItemStatus", "Saved");
        //                            }
        //                            else if (code.ItemStatus == 2)
        //                            {
        //                                row.Add("ItemStatus", "Catalogue Submit");
        //                            }
        //                            else if (code.ItemStatus == 3)
        //                            {
        //                                row.Add("ItemStatus", "QC Saved");
        //                            }
        //                            else if (code.ItemStatus == 4)
        //                            {
        //                                row.Add("ItemStatus", "QC Submit");
        //                            }
        //                            else if (code.ItemStatus == 5)
        //                            {
        //                                row.Add("ItemStatus", "QA Saved");
        //                            }
        //                            else if (code.ItemStatus == 6 && !string.IsNullOrEmpty(code.category))
        //                            {
        //                                row.Add("ItemStatus", "Released-Delivered");
        //                            }
        //                            else
        //                            {
        //                                row.Add("ItemStatus", "Released");
        //                            }
        //                            row.Add("URL", code.Soureurl);
        //                            row.Add("Status", code.Specification);
        //                            rows.Add(row);
        //                        }

        //                    }

        //                }
        //                else
        //                {
        //                    row = new Dictionary<string, object>();
        //                    row.Add("Created On", code.CreatedOn);
        //                    row.Add("Itemcode", code.Itemcode);
        //                    row.Add("Materialcode", code.Materialcode);
        //                    row.Add("S-Legacy", code.Legacy);
        //                    row.Add("L-Legacy", code.Legacy2);
        //                    //  row.Add("ML-Missingvalue", code.Legacy2);
        //                    row.Add("Noun", "");
        //                    row.Add("Modifier", "");
        //                    row.Add("Attribute", "");
        //                    row.Add("Value", "");
        //                    row.Add("UOM", "");
        //                    row.Add("Mandatory", "");
        //                    row.Add("Sequence", "");
        //                    row.Add("Additionalinfo", code.Additionalinfo);

        //                    row.Add("Unspsc", "");

        //                    row.Add("Soureurl", code.Soureurl);
        //                    if (code.Equipment != null)
        //                    {
        //                        row.Add("EQ_Name", code.Equipment.Name);
        //                        row.Add("EQ_Name_s", code.Equipment.ENS);
        //                        row.Add("EQ_Manf", code.Equipment.Manufacturer);
        //                        row.Add("EQ_MNo", code.Equipment.Modelno);
        //                        row.Add("EQ_MNo_s", code.Equipment.ENS);
        //                        row.Add("EQ_TNo", code.Equipment.Tagno);
        //                        row.Add("EQ_SNo", code.Equipment.Serialno);
        //                        row.Add("EQ_Add", code.Equipment.Additionalinfo);
        //                    }
        //                    //row.Add("Alt_Unspsc", code.Referenceno);
        //                    //row.Add("Status", code.Application);
        //                    //row.Add("Soureurl", code.Soureurl);
        //                    //row.Add("MFR_Name", ven.Count > 0 && !string.IsNullOrEmpty(ven[0].Name) ? ven[0].Name : "");
        //                    //row.Add("MFR_PartNo", ven.Count > 0 && !string.IsNullOrEmpty(ven[0].RefNo) ? ven[0].RefNo : "");
        //                    //row.Add("Batch", code.batch);
        //                    row.Add("Remarks", code.Remarks);
        //                    row.Add("QC-Remarks", code.RevRemarks);
        //                    row.Add("MissingValue", code.MissingValue);
        //                    row.Add("Cataloguer", code.Catalogue != null ? code.Catalogue.Name : "");
        //                    row.Add("QC", code.Review != null ? code.Review.Name : "");
        //                    if (code.ItemStatus == -1)
        //                    {
        //                        row.Add("ItemStatus", "Clarification");
        //                    }
        //                    else if (code.ItemStatus == 0)
        //                    {
        //                        row.Add("ItemStatus", "Not Saved");
        //                    }
        //                    else if (code.ItemStatus == 1)
        //                    {
        //                        row.Add("ItemStatus", "Saved");
        //                    }
        //                    else if (code.ItemStatus == 2)
        //                    {
        //                        row.Add("ItemStatus", "Catalogue Submit");
        //                    }
        //                    else if (code.ItemStatus == 3)
        //                    {
        //                        row.Add("ItemStatus", "QC Saved");
        //                    }
        //                    else if (code.ItemStatus == 4)
        //                    {
        //                        row.Add("ItemStatus", "QC Submit");
        //                    }
        //                    else if (code.ItemStatus == 5)
        //                    {
        //                        row.Add("ItemStatus", "QA Saved");
        //                    }
        //                    else if (code.ItemStatus == 6 && !string.IsNullOrEmpty(code.category))
        //                    {
        //                        row.Add("ItemStatus", "Released-Delivered");
        //                    }
        //                    else
        //                    {
        //                        row.Add("ItemStatus", "Released");
        //                    }
        //                    row.Add("URL", code.Soureurl);
        //                    row.Add("Status", code.Specification);
        //                    rows.Add(row);
        //                }
        //            }
        //            else
        //            {
        //                row = new Dictionary<string, object>();
        //                row.Add("Created On", code.CreatedOn);
        //                row.Add("Itemcode", code.Itemcode);
        //                row.Add("Materialcode", code.Materialcode);
        //                row.Add("S-Legacy", code.Legacy);
        //                row.Add("L-Legacy", code.Legacy2);
        //                //  row.Add("ML-Missingvalue", code.Legacy2);
        //                row.Add("Noun", "");
        //                row.Add("Modifier", "");
        //                row.Add("Attribute", "");
        //                row.Add("Value", "");
        //                row.Add("UOM", "");
        //                row.Add("Mandatory", "");
        //                row.Add("Sequence", "");
        //                row.Add("Additionalinfo", code.Additionalinfo);

        //                row.Add("Unspsc", "");

        //                if (code.Equipment != null)
        //                {
        //                    row.Add("EQ_Name", code.Equipment.Name);
        //                    row.Add("EQ_Name_s", code.Equipment.ENS);
        //                    row.Add("EQ_Manf", code.Equipment.Manufacturer);
        //                    row.Add("EQ_MNo", code.Equipment.Modelno);
        //                    row.Add("EQ_MNo_s", code.Equipment.ENS);
        //                    row.Add("EQ_TNo", code.Equipment.Tagno);
        //                    row.Add("EQ_SNo", code.Equipment.Serialno);
        //                    row.Add("EQ_Add", code.Equipment.Additionalinfo);
        //                }
        //                //row.Add("Alt_Unspsc", code.Referenceno);
        //                //row.Add("Status", code.Application);
        //                //row.Add("Soureurl", code.Soureurl);
        //                //row.Add("MFR_Name", ven.Count > 0 && !string.IsNullOrEmpty(ven[0].Name) ? ven[0].Name : "");
        //                //row.Add("MFR_PartNo", ven.Count > 0 && !string.IsNullOrEmpty(ven[0].RefNo) ? ven[0].RefNo : "");
        //                //row.Add("Batch", code.batch);
        //                row.Add("Remarks", code.Remarks);
        //                row.Add("QC-Remarks", code.RevRemarks);
        //                row.Add("MissingValue", code.MissingValue);
        //                row.Add("Cataloguer", code.Catalogue != null ? code.Catalogue.Name : "");
        //                row.Add("QC", code.Review != null ? code.Review.Name : "");
        //                if (code.ItemStatus == -1)
        //                {
        //                    row.Add("ItemStatus", "Clarification");
        //                }
        //                else if (code.ItemStatus == 0)
        //                {
        //                    row.Add("ItemStatus", "Not Saved");
        //                }
        //                else if (code.ItemStatus == 1)
        //                {
        //                    row.Add("ItemStatus", "Saved");
        //                }
        //                else if (code.ItemStatus == 2)
        //                {
        //                    row.Add("ItemStatus", "Catalogue Submit");
        //                }
        //                else if (code.ItemStatus == 3)
        //                {
        //                    row.Add("ItemStatus", "QC Saved");
        //                }
        //                else if (code.ItemStatus == 4)
        //                {
        //                    row.Add("ItemStatus", "QC Submit");
        //                }
        //                else if (code.ItemStatus == 5)
        //                {
        //                    row.Add("ItemStatus", "QA Saved");
        //                }
        //                else if (code.ItemStatus == 6 && !string.IsNullOrEmpty(code.category))
        //                {
        //                    row.Add("ItemStatus", "Released-Delivered");
        //                }
        //                else
        //                {
        //                    row.Add("ItemStatus", "Released");
        //                }
        //                row.Add("URL", code.Soureurl);
        //                row.Add("Status", code.Specification);
        //                rows.Add(row);
        //            }
        //        }
        //        else
        //        {
        //            row = new Dictionary<string, object>();
        //            row.Add("Created On", code.CreatedOn);
        //            row.Add("Itemcode", code.Itemcode);
        //            row.Add("Materialcode", code.Materialcode);
        //            //   row.Add("Legacy", code.Legacy);
        //            //  row.Add("ML-Missingvalue", code.Legacy2);
        //            row.Add("Noun", string.IsNullOrEmpty(code.Noun) ? "" : code.Noun);
        //            row.Add("Modifier", string.IsNullOrEmpty(code.Modifier) ? "" : code.Modifier);
        //            row.Add("Shortdesc", code.Shortdesc);
        //            //   row.Add("Value", "");
        //            // row.Add("UOM", "");
        //            //  row.Add("Mandatory", "");
        //            // row.Add("Sequence", "");
        //            //  row.Add("Additionalinfo", code.Additionalinfo);
        //            //  row.Add("Unspsc", code.Unspsc);
        //            //  row.Add("MissingValue", code.MissingValue);
        //            //      row.Add("Status", code.Application);
        //            //  row.Add("Soureurl", code.Soureurl);
        //            //  row.Add("Batch", code.batch);
        //            // row.Add("Remarks", code.Remarks);
        //            row.Add("Cataloguer", code.Catalogue != null ? code.Catalogue.Name : "");
        //            row.Add("QC", code.Review != null ? code.Review.Name : "");
        //            if (code.ItemStatus == -1)
        //            {
        //                row.Add("ItemStatus", "Clarification");
        //            }
        //            else if (code.ItemStatus == 0)
        //            {
        //                row.Add("ItemStatus", "Not Saved");
        //            }
        //            else if (code.ItemStatus == 1)
        //            {
        //                row.Add("ItemStatus", "Saved");
        //            }
        //            else if (code.ItemStatus == 2)
        //            {
        //                row.Add("ItemStatus", "Catalogue Submit");
        //            }
        //            else if (code.ItemStatus == 3)
        //            {
        //                row.Add("ItemStatus", "QC Saved");
        //            }
        //            else if (code.ItemStatus == 4)
        //            {
        //                row.Add("ItemStatus", "QC Submit");
        //            }
        //            else if (code.ItemStatus == 5)
        //            {
        //                row.Add("ItemStatus", "QA Saved");
        //            }
        //            else if (code.ItemStatus == 6 && !string.IsNullOrEmpty(code.category))
        //            {
        //                row.Add("ItemStatus", "Released-Delivered");
        //            }
        //            else
        //            {
        //                row.Add("ItemStatus", "Released");
        //            }

        //            row.Add("QC-UpdatedOn", code.Review != null ? code.Review.UpdatedOn.ToString() : "");
        //            row.Add("URL", code.Soureurl);
        //            row.Add("Status", code.Specification);
        //            rows.Add(row);

        //        }
        //    }
        //    //foreach (var ct in rows.OrderByDescending(s => s.Keys.Count))
        //    //{
        //    //    rows.Add(ct);
        //    //    break;
        //    //}
        //    return rows;
        //}

        public List<Dictionary<string, object>> loaddata1(string[] options, string where, string value, string fromdate, string todate, string role, string status)
        {

            IMongoQuery query2;
            var fields = Fields.Include(options).Exclude("_id");

            query2 = Query.EQ("ItemStatus", -1);
            var datalist = _UserreportRepository.FindAll(fields, query2).ToList();
            //  var NM_master = _NMRepository.FindAll();
            List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
            Dictionary<string, object> row;
            List<Dictionary<string, object>> rowsheader = new List<Dictionary<string, object>>();
            Dictionary<string, object> rowh;
            bool goo;
            var mergelist = (dynamic)null;
            if (options.Contains("Plants"))
            {
                var plntlist = _ERPInfoRepository.FindAll().ToList();
                mergelist = (from data in datalist join plant in plntlist on data.Itemcode equals plant.Itemcode select new { Plant = plant.Plant != null ? plant.Plant : "", Itemcode = data.Itemcode, Materialcode = data.Materialcode, Noun = data.Noun, Modifier = data.Modifier, UOM = data.UOM, Unspsc = data.Unspsc, Legacy = data.Legacy, Longdesc = data.Longdesc, Legacy2 = data.Legacy2, Manufacturer = getmfr(data), Equipment = getequip(data), /*Partno = getpartno(data),*/ Shortdesc = data.Shortdesc, Characteristics = data.Characteristics, Catalogue = data.Catalogue, Review = data.Review, Release = data.Release, ItemStatus = data.ItemStatus, RejectedBy = data.RejectedBy, Remarks = data.Remarks, Additionalinfo = data.Additionalinfo, EnrichedValue = data.EnrichedValue, MissingValue = data.MissingValue }).ToList();
                // mergelist = (from data in datalist join plant in plntlist on data.Itemcode equals plant.Itemcode join nm in NM_master on data.Noun equals nm.Noun where data.Modifier == nm.Modifier select new { Plant = plant.Plant != null ? plant.Plant : "", Itemcode = data.Itemcode, Formatted = nm.Formatted, Materialcode = data.Materialcode, Noun = data.Noun, Modifier = data.Modifier, Legacy = data.Legacy, Longdesc = data.Longdesc, Legacy2 = data.Legacy2, Manufacturer = getmfr(data), Equipment = getequip(data), /*Partno = getpartno(data),*/ Shortdesc = data.Shortdesc, Characteristics = data.Characteristics, Catalogue = data.Catalogue, Review = data.Review, Release = data.Release, ItemStatus = data.ItemStatus, RejectedBy = data.RejectedBy, Remarks = data.Remarks, Soureurl = data.Soureurl }).ToList();
                if (mergelist.Count == 0)
                {
                    mergelist = datalist;
                    goo = false;

                }
                else
                {
                    goo = true;
                }
            }
            else
            {
                mergelist = (from data in datalist select new { Itemcode = data.Itemcode, Materialcode = data.Materialcode, Noun = data.Noun, Modifier = data.Modifier, UOM = data.UOM, Unspsc = data.Unspsc, Legacy = data.Legacy, Longdesc = data.Longdesc, Legacy2 = data.Legacy2, Manufacturer = getmfr(data), Equipment = getequip(data), /*Partno = getpartno(data),*/ Shortdesc = data.Shortdesc, Characteristics = data.Characteristics, Catalogue = data.Catalogue, Review = data.Review, Release = data.Release, ItemStatus = data.ItemStatus, RejectedBy = data.RejectedBy, Remarks = data.Remarks, RevRemarks = data.RevRemarks, RelRemarks = data.RelRemarks, Additionalinfo = data.Additionalinfo, EnEnrichedValue = data.EnrichedValue, MissingValue = data.MissingValue }).ToList();
                //  mergelist = datalist;

                // mergelist = (from data in datalist join nm in NM_master on data.Noun equals nm.Noun where data.Modifier == nm.Modifier select new { Itemcode = data.Itemcode, Formatted = nm.Formatted, Materialcode = data.Materialcode, Noun = data.Noun, Modifier = data.Modifier, Legacy = data.Legacy, Longdesc = data.Longdesc, Legacy2 = data.Legacy2, Manufacturer = getmfr(data), Equipment = getequip(data), /*Partno = getpartno(data),*/ Shortdesc = data.Shortdesc, Characteristics = data.Characteristics, Catalogue = data.Catalogue, Review = data.Review, Release = data.Release, ItemStatus = data.ItemStatus, RejectedBy = data.RejectedBy, Remarks = data.Remarks, Soureurl = data.Soureurl }).ToList();
                goo = false;
            }
            if (options.Contains("Characteristics"))
            {
                int flg = 0;
                foreach (var code in mergelist)
                {
                    row = new Dictionary<string, object>();
                    row.Add("Itemcode", code.Itemcode);
                    row.Add("Material code", code.Materialcode);

                    if (options.Contains("Noun"))
                        row.Add("Noun", code.Noun);
                    else
                        row.Add("Noun", "");
                    if (options.Contains("Modifier"))
                        row.Add("Modifier", code.Modifier);
                    else
                        row.Add("Modifier", "");
                    if (options.Contains("UOM"))
                        row.Add("UOM", code.UOM);
                    else
                        row.Add("UOM", "");
                    if (options.Contains("Unspsc"))
                        row.Add("Unspsc", code.Unspsc);
                    else
                        row.Add("Unspsc", "");
                    if (options.Contains("Legacy"))
                        row.Add("Legacy", code.Legacy);
                    else
                        row.Add("Legacy", "");
                    if (options.Contains("Legacy2"))
                        row.Add("PvData", code.Legacy2);
                    else
                        row.Add("PvData", "");
                    if (options.Contains("Shortdesc"))
                        row.Add("Shortdesc", code.Shortdesc);
                    else
                        row.Add("Shortdesc", "");
                    if (options.Contains("Longdesc"))
                        row.Add("Longdesc", code.Longdesc);
                    else
                        row.Add("Longdesc", "");
                    if (options.Contains("Additionalinfo"))
                        row.Add("Additionalinfo", code.Additionalinfo);
                    else
                        row.Add("Additionalinfo", "");

                    row.Add("EnrichedValue", code.EnEnrichedValue);


                    row.Add("MissingValue", code.MissingValue);

                    //if (code.Formatted == 0)

                    //    row.Add("nmtype", "OEM");

                    //else if (code.Formatted == 1)

                    //    row.Add("nmtype", "Genric");

                    //else if (code.Formatted == 2)
                    //    row.Add("nmtype", "OPM");

                    if (options.Contains("Vendorsuppliers"))

                        row.Add("Vendor Details", code.Manufacturer);
                    else row.Add("Vendor Details", "");

                    if (options.Contains("Equipment"))
                        row.Add("Equipment", code.Equipment);
                    else row.Add("Equipment", "");

                    //if (options.Contains("Partno"))
                    //{
                    //    row.Add("Part No", code.Partno);
                    //}

                    if (code.Catalogue != null)
                    {
                        row.Add("Cataloguer", code.Catalogue.Name);
                        if (code.Catalogue.UpdatedOn != null)
                        {
                            row.Add("Cat-Createdon", code.Catalogue.UpdatedOn);
                        }
                        else
                            row.Add("Cat-Createdon", "");
                    }
                    else
                    {
                        row.Add("Cataloguer", "");
                        row.Add("Cat-Createdon", "");
                    }



                    if (code.Review != null)
                    {
                        row.Add("Reviewer", code.Review.Name);
                        if (code.Review.UpdatedOn != null)
                        {
                            row.Add("Rev-Createdon", code.Review.UpdatedOn);
                        }
                        else
                            row.Add("Rev-Createdon", "");

                    }
                    else
                    {
                        row.Add("Reviewer", "");
                        row.Add("Rev-Createdon", "");
                    }


                    if (code.Release != null)
                    {
                        row.Add("Releaser", code.Release.Name);
                        if (code.Release.UpdatedOn != null)
                        {
                            row.Add("Rel-Createdon", code.Release.UpdatedOn);
                        }
                        else
                            row.Add("Rel-Createdon", "");

                    }
                    else
                    {
                        row.Add("Releaser", "");
                        row.Add("Rel-Createdon", "");
                    }


                    if (code.RejectedBy != null)
                    {
                        row.Add("RejectedBy", code.RejectedBy.Name);
                        if (code.RejectedBy.UpdatedOn != null)
                        {
                            row.Add("RejectedOn", code.RejectedBy.UpdatedOn);
                        }
                        else
                            row.Add("RejectedOn", "");

                    }
                    else
                    {
                        row.Add("RejectedBy", "");
                        row.Add("RejectedOn", "");
                    }
                    //if (code.Remarks != null)
                    //{
                    //    row.Add("Remarks", code.Remarks);
                    //}
                    //else row.Add("Remarks", "");
                    if (code.Remarks != null)
                    {
                        row.Add("Cat.Remarks", code.Remarks);
                    }
                    else
                        row.Add("Cat.Remarks", "");

                    if (code.RevRemarks != null)
                    {
                        row.Add("Rev.Remarks", code.RevRemarks);
                    }
                    else
                        row.Add("Rev.Remarks", "");

                    if (code.RelRemarks != null)
                    {
                        row.Add("Rel.Remarks", code.RelRemarks);
                    }
                    else
                        row.Add("Rel.Remarks", "");
                    if (goo == true)
                    {
                        if (options.Contains("Plants"))
                            row.Add("Plant", code.Plant);
                    }
                    if (options.Contains("Characteristics"))
                    {
                        if (code.Characteristics != null)
                        {
                            int i = 1;
                            foreach (var at in code.Characteristics)
                            {
                                row.Add("Attribute" + i, at.Characteristic);
                                row.Add("Value" + i, at.Value);
                                row.Add("UOM" + i, at.UOM);
                                // row.Add("Source" + i, at.Source);
                                // row.Add("SourceUrl" + i, at.SourceUrl);
                                i++;
                            }
                        }
                    }
                    rows.Add(row);
                }
            }
            else
            {
                foreach (var code in mergelist)
                {
                    row = new Dictionary<string, object>();
                    row.Add("Itemcode", code.Itemcode);
                    row.Add("Matrial Code", code.Materialcode);
                    if (options.Contains("Noun"))
                        row.Add("Noun", code.Noun);
                    else
                        row.Add("Noun", "");
                    if (options.Contains("Modifier"))
                        row.Add("Modifier", code.Modifier);
                    else
                        row.Add("Modifier", "");
                    if (options.Contains("UOM"))
                        row.Add("UOM", code.UOM);
                    else
                        row.Add("UOM", "");
                    if (options.Contains("Unspsc"))
                        row.Add("Unspsc", code.Unspsc);
                    else
                        row.Add("Unspsc", "");
                    if (options.Contains("Legacy"))
                        row.Add("Legacy", code.Legacy);
                    else
                        row.Add("Legacy", "");
                    if (options.Contains("Legacy2"))
                        row.Add("PvData", code.Legacy2);
                    else
                        row.Add("PvData", "");
                    if (options.Contains("Shortdesc"))
                        row.Add("Shortdesc", code.Shortdesc);
                    else
                        row.Add("Shortdesc", "");
                    if (options.Contains("Longdesc"))
                        row.Add("Longdesc", code.Longdesc);
                    else
                        row.Add("Longdesc", "");
                    if (options.Contains("Additionalinfo"))
                        row.Add("Additionalinfo", code.Additionalinfo);
                    else
                        row.Add("Additionalinfo", "");

                    row.Add("EnrichedValue", code.EnEnrichedValue);

                    row.Add("MissingValue", code.MissingValue);

                    if (options.Contains("Vendorsuppliers"))

                        row.Add("Vendor Details", code.Manufacturer);
                    else row.Add("Vendor Details", "");

                    if (options.Contains("Equipment"))
                        row.Add("Equipment", code.Equipment);
                    else row.Add("Equipment", "");

                    if (code.Catalogue != null)
                    {
                        row.Add("Cataloguer", code.Catalogue.Name);
                        if (code.Catalogue.UpdatedOn != null)
                        {
                            row.Add("Cat-Createdon", code.Catalogue.UpdatedOn);
                        }
                        else
                            row.Add("Cat-Createdon", "");
                    }
                    else
                    {
                        row.Add("Cataloguer", "");
                        row.Add("Cat-Createdon", "");
                    }



                    if (code.Review != null)
                    {
                        row.Add("Reviewer", code.Review.Name);
                        if (code.Review.UpdatedOn != null)
                        {
                            row.Add("Rev-Createdon", code.Review.UpdatedOn);
                        }
                        else
                            row.Add("Rev-Createdon", "");

                    }
                    else
                    {
                        row.Add("Reviewer", "");
                        row.Add("Rev-Createdon", "");
                    }


                    if (code.Release != null)
                    {
                        row.Add("Releaser", code.Release.Name);
                        if (code.Release.UpdatedOn != null)
                        {
                            row.Add("Rel-Createdon", code.Release.UpdatedOn);
                        }
                        else
                            row.Add("Rel-Createdon", "");

                    }
                    else
                    {
                        row.Add("Releaser", "");
                        row.Add("Rel-Createdon", "");
                    }


                    if (code.RejectedBy != null)
                    {
                        row.Add("RejectedBy", code.RejectedBy.Name);
                        if (code.RejectedBy.UpdatedOn != null)
                        {
                            row.Add("RejectedOn", code.RejectedBy.UpdatedOn);
                        }
                        else
                            row.Add("RejectedOn", "");

                    }
                    else
                    {
                        row.Add("RejectedBy", "");
                        row.Add("RejectedOn", "");
                    }
                    //if (code.Remarks != null)
                    //{
                    //    row.Add("Remarks", code.Remarks);
                    //}
                    //else row.Add("Remarks", "");
                    if (code.Remarks != null)
                    {
                        row.Add("Cat.Remarks", code.Remarks);
                    }
                    else
                        row.Add("Cat.Remarks", "");

                    if (code.RevRemarks != null)
                    {
                        row.Add("Rev.Remarks", code.RevRemarks);
                    }
                    else
                        row.Add("Rev.Remarks", "");

                    if (code.RelRemarks != null)
                    {
                        row.Add("Rel.Remarks", code.RelRemarks);
                    }
                    else
                        row.Add("Rel.Remarks", "");

                    //if (options.Contains("Partno"))
                    //{
                    //    row.Add("Part No", code.Partno);

                    //}


                    if (options.Contains("Plants"))
                        if (goo == true)
                        {
                            row.Add("Plant", code.Plant);
                        }
                    if (options.Contains("Characteristics"))
                        if (code.Characteristics != null)
                        {
                            int i = 1;
                            foreach (var at in code.Characteristics)
                            {
                                row.Add("Attribute" + i, at.Characteristic);
                                row.Add("Value" + i, at.Value);
                                row.Add("UOM" + i, at.UOM);
                                i++;
                            }
                        }
                    rows.Add(row);
                }
            }
            //foreach (var ct in rows.OrderByDescending(s => s.Keys.Count))
            //{
            //    rows.Add(ct);
            //    break;
            //}
            return rows;
        }

        public List<Dictionary<string, object>> loaddata2(string[] options, string where, string value, string fromdate, string todate, string role, string status)
        {

            IMongoQuery query, query1, querychr, queryplnt, query2, qry;
            var fields = Fields.Include(options).Exclude("_id");
            if (where == "UserName")
            {

                if (role == "Cataloguer")
                {
                    if (value != null && value != "null" && value != "undefined")
                        query = Query.EQ("Catalogue.Name", value);
                    else query = Query.NE("Catalogue", BsonNull.Value);
                }
                else if (role == "Reviewer")
                {
                    if (value != null && value != "null" && value != "undefined")
                        query = Query.EQ("Review.Name", value);
                    else query = Query.NE("Review", BsonNull.Value);
                }
                else
                {
                    if (value != null && value != "null" && value != "undefined")
                        query = Query.EQ("Release.Name", value);
                    else query = Query.NE("Release", BsonNull.Value);
                }
            }
            else
            {
                query = Query.EQ("Itemcode", value);
            }
            if (!string.IsNullOrEmpty(status))
            {
                if (status == "Completed")
                {
                    if (role == "Cataloguer")
                        query1 = Query.And(query, Query.GT("ItemStatus", 1), Query.NE("ItemStatus", 7));
                    else if (role == "Reviewer")
                        query1 = Query.And(query, Query.GT("ItemStatus", 3), Query.NE("ItemStatus", 7));
                    else if (role == "Releaser")
                        query1 = Query.And(query, Query.GT("ItemStatus", 5), Query.NE("ItemStatus", 7));
                    else
                        query1 = query;
                }
                else
                {
                    if (role == "Cataloguer")
                    {
                        qry = Query.And(Query.LT("ItemStatus", 2), Query.NE("ItemStatus", -1), Query.NE("ItemStatus", 0));
                        //qry = Query.LT("ItemStatus", 2);
                        query1 = Query.And(query, qry);
                    }
                    else if (role == "Reviewer")
                    {
                        qry = Query.And(Query.LT("ItemStatus", 4), Query.GT("ItemStatus", 1));
                        query1 = Query.And(query, qry);
                    }
                    else if (role == "Releaser")
                    {
                        qry = Query.And(Query.LT("ItemStatus", 6), Query.GT("ItemStatus", 3));
                        query1 = Query.And(query, qry);
                    }
                    else
                        query1 = query;

                }
            }
            else
            {

                if (role == "Cataloguer")
                    query1 = Query.And(query, Query.GTE("ItemStatus", 0), Query.NE("ItemStatus", 7));
                else if (role == "Reviewer")
                    query1 = Query.And(query, Query.GTE("ItemStatus", 2), Query.NE("ItemStatus", 7));
                else if (role == "Releaser")
                    query1 = Query.And(query, Query.GTE("ItemStatus", 4), Query.NE("ItemStatus", 7));
                else
                    query1 = query;
            }
            if ((!string.IsNullOrEmpty(fromdate) && !string.IsNullOrEmpty(todate))|| fromdate!=null &&todate!=null)
            {
                var date = DateTime.Parse(fromdate, new CultureInfo("en-US", true));
                date = DateTime.SpecifyKind(date, DateTimeKind.Utc);
                var date1 = DateTime.Parse(todate, new CultureInfo("en-US", true));
                date1 = date1.AddDays(1);
                date1 = DateTime.SpecifyKind(date1, DateTimeKind.Utc);

                if (role == "Cataloguer")
                    query2 = Query.And(query1, Query.GTE("UpdatedOn", BsonDateTime.Create(date)), Query.LTE("UpdatedOn", BsonDateTime.Create(date1)));
                else if (role == "Reviewer")
                    query2 = Query.And(query1, Query.GTE("UpdatedOn", BsonDateTime.Create(date)), Query.LTE("UpdatedOn", BsonDateTime.Create(date1)));
                else
                    query2 = Query.And(query1, Query.GTE("UpdatedOn", BsonDateTime.Create(date)), Query.LTE("UpdatedOn", BsonDateTime.Create(date1)));

            }
            else if (!string.IsNullOrEmpty(fromdate) && string.IsNullOrEmpty(todate))
            {
                var date = DateTime.Parse(fromdate, new CultureInfo("en-US", true));
                date = DateTime.SpecifyKind(date, DateTimeKind.Utc);

                if (role == "Cataloguer")
                    query2 = Query.And(query1, Query.GTE("UpdatedOn", BsonDateTime.Create(date)), Query.LTE("UpdatedOn", BsonDateTime.Create(DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc))));
                else if (role == "Reviewer")
                    query2 = Query.And(query1, Query.GTE("UpdatedOn", BsonDateTime.Create(date)), Query.LTE("UpdatedOn", BsonDateTime.Create(DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc))));
                else
                    query2 = Query.And(query1, Query.GTE("UpdatedOn", BsonDateTime.Create(date)), Query.LTE("UpdatedOn", BsonDateTime.Create(DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc))));

                //  query2 = Query.And(query1, Query.GTE("UpdatedOn", BsonDateTime.Create(date)), Query.LTE("UpdatedOn", BsonDateTime.Create(DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc))));
            }
            else
            {
                if (role == "Cataloguer")
                    query2 = Query.And(query1);
                else if (role == "Reviewer")
                    query2 = Query.And(query1);
                else
                    query2 = Query.And(query1);
            }
            //  var NM_master = _NMRepository.FindAll();
            var datalist = _UserreportRepository.FindAll(query2).ToList();



            //var fields = Fields.Include(options).Exclude("_id");
            //var datalist = _UserreportRepository.FindAll(fields).ToList();

            // var NM_master = _NMRepository.FindAll();

            List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
            Dictionary<string, object> row;
            List<Dictionary<string, object>> rowsheader = new List<Dictionary<string, object>>();
            Dictionary<string, object> rowh;
            //bool goo;
            //var mergelist = (dynamic)null;
            //var plntlist = _ERPInfoRepository.FindAll().ToList();
            //// mergelist = (from data in datalist join plant in plntlist on data.Itemcode equals plant.Itemcode join nm in NM_master on data.Noun equals nm.Noun where data.Modifier == nm.Modifier select new { Plant = plant.Plant != null ? plant.Plant : "", Itemcode = data.Itemcode, Materialcode = data.Materialcode, Formatted = nm.Formatted, Noun = data.Noun, Modifier = data.Modifier, Legacy = data.Legacy, Longdesc = data.Longdesc, Legacy2 = data.Legacy2, Manufacturer = getmfr(data), Equipment = getequip(data), /*Partno = getpartno(data),*/ Shortdesc = data.Shortdesc, Characteristics = data.Characteristics, Catalogue = data.Catalogue, Review = data.Review, Release = data.Release, ItemStatus = data.ItemStatus, RejectedBy = data.RejectedBy, Remarks = data.Remarks, RevRemarks = data.RevRemarks, RelRemarks = data.RelRemarks, Soureurl = data.Soureurl }).ToList();
            //mergelist = (from data in datalist select new { Itemcode = data.Itemcode, Materialcode = data.Materialcode, Noun = data.Noun, Modifier = data.Modifier, UOM = data.UOM, Legacy = data.Legacy, Longdesc = data.Longdesc, Legacy2 = data.Legacy2, Manufacturer = getmfr(data), Equipment = getequip(data), /*Partno = getpartno(data),*/ Shortdesc = data.Shortdesc, Characteristics = data.Characteristics, Catalogue = data.Catalogue, Review = data.Review, Release = data.Release, ItemStatus = data.ItemStatus, RejectedBy = data.RejectedBy, Remarks = data.Remarks, RevRemarks = data.RevRemarks, RelRemarks = data.RelRemarks, Soureurl = data.Soureurl, Additionalinfo = data.Additionalinfo, category = data.category }).ToList();
            ////  mergelist = (from data in datalist join plant in plntlist on data.Itemcode equals plant.Itemcode select new { Plant = plant.Plant != null ? plant.Plant : "", Itemcode = data.Itemcode, Materialcode = data.Materialcode, Noun = data.Noun, Modifier = data.Modifier, UOM = data.UOM, Legacy = data.Legacy, Longdesc = data.Longdesc, Legacy2 = data.Legacy2, Manufacturer = getmfr(data), Equipment = getequip(data), /*Partno = getpartno(data),*/ Shortdesc = data.Shortdesc, Characteristics = data.Characteristics, Catalogue = data.Catalogue, Review = data.Review, Release = data.Release, ItemStatus = data.ItemStatus, RejectedBy = data.RejectedBy, Remarks = data.Remarks , RevRemarks = data.RevRemarks, RelRemarks = data.RelRemarks, Soureurl = data.Soureurl, Additionalinfo =data.Additionalinfo }).ToList();
            //if (mergelist.Count == 0)
            //{
            //    mergelist = datalist;
            //    goo = false;

            //}
            //else
            //{
            //    goo = true;
            //}

            //int flg = 0;

            foreach (var code in datalist)
            {
                //    var ven = code.Vendorsuppliers.Where(x => x.s == 1).ToList();
                //     var Charateristics = code.Characteristics.OrderBy(x => x.Squence).ToList();
                var Charateristics = code.Characteristics;

                if (code.Itemcode == "710060359")
                {

                }
                if (!string.IsNullOrEmpty(code.Noun) && !string.IsNullOrEmpty(code.Modifier))
                {
                    var QR = Query.And(Query.EQ("Noun", code.Noun), Query.EQ("Modifier", code.Modifier));
                    var mm = _charRepository.FindAll(QR).ToList();
                    var nm = mm.OrderBy(x => x.Squence).ToList();
                    if (nm.Count > 0)
                    {
                        string NMUnspsc = "";
                        var uns = Query.And(Query.EQ("Noun", code.Noun), (Query.EQ("Modifier", code.Modifier)));
                        var unspc = _unspsclistRepository.FindOne(uns);
                        if (unspc != null)
                        {
                            if (!String.IsNullOrEmpty(unspc.Commodity))
                                NMUnspsc = unspc.Commodity;
                            else NMUnspsc = unspc.Class;
                        }




                        foreach (var nm1 in nm)
                        {
                            if (Charateristics != null && Charateristics.Count > 0)
                            {

                                // foreach (var at in Charateristics)
                                // {

                                if (nm1.Noun == code.Noun && nm1.Modifier == code.Modifier && !string.IsNullOrEmpty(nm1.Characteristic))
                                {
                                    var at = code.Characteristics.Where(x => x.Characteristic == nm1.Characteristic).ToList();
                                    if (at.Count > 0)
                                    {
                                        row = new Dictionary<string, object>();

                                        row.Add("Itemcode", code.Itemcode);
                                        row.Add("S-Legacy", code.Legacy);
                                        row.Add("L-Legacy", code.Legacy2);
                                        row.Add("Noun", code.Noun);
                                        row.Add("Modifier", code.Modifier);
                                        row.Add("Attribute", nm1.Characteristic);
                                        row.Add("Value", at[0].Value);
                                        row.Add("UOM", at[0].UOM);
                                        row.Add("Mandatory", nm1.Mandatory);
                                        row.Add("Sequence", nm1.Squence);
                                        row.Add("Additionalinfo", code.Additionalinfo);
                                        row.Add("Unspsc", code.Unspsc);
                                        row.Add("Remarks", code.Remarks);
                                        row.Add("QC-Remarks", code.RevRemarks);
                                        row.Add("MissingValue", code.MissingValue);
                                        if (code.Catalogue != null)
                                        {
                                            if (code.Catalogue.Name != null)
                                            {
                                                row.Add("Cataloguer", code.Catalogue.Name);
                                            }
                                        }
                                        else
                                            row.Add("Cataloguer", "");
                                        if (code.Review != null)
                                        {
                                            if (code.Review.Name != null)
                                            {
                                                row.Add("QC", code.Review.Name);
                                            }
                                        }
                                        else
                                            row.Add("QC", "");
                                        if (code.ItemStatus == 0)
                                        {
                                            row.Add("ItemStatus", "Catalogue Pending");
                                        }
                                        else if (code.ItemStatus == 1)
                                        {
                                            row.Add("ItemStatus", "Catalogue Saved");
                                        }
                                        else if (code.ItemStatus == 2)
                                        {
                                            row.Add("ItemStatus", "QC Pending");
                                        }
                                        else if (code.ItemStatus == 3)
                                        {
                                            row.Add("ItemStatus", "QC Saved");
                                        }
                                        else if (code.ItemStatus >= 4)
                                        {
                                            row.Add("ItemStatus", "Released");
                                        }
                                        row.Add("URL", code.Soureurl);
                                        row.Add("Status", code.Specification);
                                        if (code.Equipment != null)
                                        {
                                            row.Add("EQ_Name", code.Equipment.Name);
                                            row.Add("EQ_Name_s", code.Equipment.ENS);
                                            row.Add("EQ_Manf", code.Equipment.Manufacturer);
                                            row.Add("EQ_MNo", code.Equipment.Modelno);
                                            row.Add("EQ_MNo_s", code.Equipment.ENS);
                                            row.Add("EQ_TNo", code.Equipment.Tagno);
                                            row.Add("EQ_SNo", code.Equipment.Serialno);
                                            row.Add("EQ_Add", code.Equipment.Additionalinfo);
                                        }
                                        else
                                        {
                                            row.Add("EQ_Name", "");
                                            row.Add("EQ_Name_s", "");
                                            row.Add("EQ_Manf", "");
                                            row.Add("EQ_MNo", "");
                                            row.Add("EQ_MNo_s", "");
                                            row.Add("EQ_TNo", "");
                                            row.Add("EQ_SNo", "");
                                            row.Add("EQ_Add", "");
                                        }
                                        row.Add("OLD_MATERIALCODE", code.exMaterialcode);

                                        rows.Add(row);
                                        //break;
                                    }
                                    else
                                    {
                                        row = new Dictionary<string, object>();
                                        //row.Add("Created On", code.CreatedOn);
                                        row.Add("Itemcode", code.Itemcode);
                                        row.Add("S-Legacy", code.Legacy);
                                        row.Add("L-Legacy", code.Legacy2);
                                        row.Add("Noun", code.Noun);
                                        row.Add("Modifier", code.Modifier);
                                        row.Add("Attribute", nm1.Characteristic);
                                        row.Add("Value", "");
                                        row.Add("UOM", "");
                                        row.Add("Mandatory", nm1.Mandatory);
                                        row.Add("Sequence", nm1.Squence);
                                        row.Add("Additionalinfo", code.Additionalinfo);
                                        row.Add("Unspsc", code.Unspsc);
                                        row.Add("Remarks", code.Remarks);
                                        row.Add("QC-Remarks", code.RevRemarks);
                                        row.Add("MissingValue", code.MissingValue);
                                        if (code.Catalogue != null)
                                        {
                                            if (code.Catalogue.Name != null)
                                            {
                                                row.Add("Cataloguer", code.Catalogue.Name);
                                            }
                                        }
                                        else
                                            row.Add("Cataloguer", "");
                                        if (code.Review != null)
                                        {
                                            if (code.Review.Name != null)
                                            {
                                                row.Add("QC", code.Review.Name);
                                            }
                                        }
                                        else
                                            row.Add("QC", "");
                                        if (code.ItemStatus == 0)
                                        {
                                            row.Add("ItemStatus", "Catalogue Pending");
                                        }
                                        else if (code.ItemStatus == 1)
                                        {
                                            row.Add("ItemStatus", "Catalogue Saved");
                                        }
                                        else if (code.ItemStatus == 2)
                                        {
                                            row.Add("ItemStatus", "QC Pending");
                                        }
                                        else if (code.ItemStatus == 3)
                                        {
                                            row.Add("ItemStatus", "QC Saved");
                                        }
                                        else if (code.ItemStatus >= 4)
                                        {
                                            row.Add("ItemStatus", "Released");
                                        }
                                        row.Add("URL", code.Soureurl);
                                        row.Add("Status", code.Specification);
                                        if (code.Equipment != null)
                                        {
                                            row.Add("EQ_Name", code.Equipment.Name);
                                            row.Add("EQ_Name_s", code.Equipment.ENS);
                                            row.Add("EQ_Manf", code.Equipment.Manufacturer);
                                            row.Add("EQ_MNo", code.Equipment.Modelno);
                                            row.Add("EQ_MNo_s", code.Equipment.ENS);
                                            row.Add("EQ_TNo", code.Equipment.Tagno);
                                            row.Add("EQ_SNo", code.Equipment.Serialno);
                                            row.Add("EQ_Add", code.Equipment.Additionalinfo);
                                        }
                                        else
                                        {
                                            row.Add("EQ_Name", "");
                                            row.Add("EQ_Name_s", "");
                                            row.Add("EQ_Manf", "");
                                            row.Add("EQ_MNo", "");
                                            row.Add("EQ_MNo_s", "");
                                            row.Add("EQ_TNo", "");
                                            row.Add("EQ_SNo", "");
                                            row.Add("EQ_Add", "");
                                        }
                                        row.Add("OLD_MATERIALCODE", code.exMaterialcode);

                                        rows.Add(row);
                                    }
                                }

                                // }
                            }
                            else
                            {

                                row = new Dictionary<string, object>();
                                //row.Add("Created On", code.CreatedOn);
                                row.Add("Itemcode", code.Itemcode);
                                row.Add("S-Legacy", code.Legacy);
                                row.Add("L-Legacy", code.Legacy2);
                                row.Add("Noun", code.Noun);
                                row.Add("Modifier", code.Modifier);
                                row.Add("Attribute", nm1.Characteristic);
                                row.Add("Value", "");
                                row.Add("UOM", "");
                                row.Add("Mandatory", nm1.Mandatory);
                                row.Add("Sequence", nm1.Squence);
                                row.Add("Additionalinfo", code.Additionalinfo);
                                row.Add("Unspsc", code.Unspsc);
                                row.Add("Remarks", code.Remarks);
                                row.Add("QC-Remarks", code.RevRemarks);
                                row.Add("MissingValue", code.MissingValue);
                                if (code.Catalogue != null)
                                {
                                    if (code.Catalogue.Name != null)
                                    {
                                        row.Add("Cataloguer", code.Catalogue.Name);
                                    }
                                }
                                else
                                    row.Add("Cataloguer", "");
                                if (code.Review != null)
                                {
                                    if (code.Review.Name != null)
                                    {
                                        row.Add("QC", code.Review.Name);
                                    }
                                }
                                else
                                    row.Add("QC", "");
                                if (code.ItemStatus == 0)
                                {
                                    row.Add("ItemStatus", "Catalogue Pending");
                                }
                                else if (code.ItemStatus == 1)
                                {
                                    row.Add("ItemStatus", "Catalogue Saved");
                                }
                                else if (code.ItemStatus == 2)
                                {
                                    row.Add("ItemStatus", "QC Pending");
                                }
                                else if (code.ItemStatus == 3)
                                {
                                    row.Add("ItemStatus", "QC Saved");
                                }
                                else if (code.ItemStatus >= 4)
                                {
                                    row.Add("ItemStatus", "Released");
                                }
                                row.Add("URL", code.Soureurl);
                                row.Add("Status", code.Specification);
                                if (code.Equipment != null)
                                {
                                    row.Add("EQ_Name", code.Equipment.Name);
                                    row.Add("EQ_Name_s", code.Equipment.ENS);
                                    row.Add("EQ_Manf", code.Equipment.Manufacturer);
                                    row.Add("EQ_MNo", code.Equipment.Modelno);
                                    row.Add("EQ_MNo_s", code.Equipment.ENS);
                                    row.Add("EQ_TNo", code.Equipment.Tagno);
                                    row.Add("EQ_SNo", code.Equipment.Serialno);
                                    row.Add("EQ_Add", code.Equipment.Additionalinfo);
                                }
                                else
                                {
                                    row.Add("EQ_Name", "");
                                    row.Add("EQ_Name_s", "");
                                    row.Add("EQ_Manf", "");
                                    row.Add("EQ_MNo", "");
                                    row.Add("EQ_MNo_s", "");
                                    row.Add("EQ_TNo", "");
                                    row.Add("EQ_SNo", "");
                                    row.Add("EQ_Add", "");
                                }
                                row.Add("OLD_MATERIALCODE", code.exMaterialcode);
                                rows.Add(row);
                            }

                        }

                    }
                    else
                    {
                        row = new Dictionary<string, object>();
                        //row.Add("Created On", code.CreatedOn);
                        row.Add("Itemcode", code.Itemcode);
                        row.Add("S-Legacy", code.Legacy);
                        row.Add("L-Legacy", code.Legacy2);
                        row.Add("Noun", code.Noun);
                        row.Add("Modifier", code.Modifier);
                        row.Add("Attribute", "");
                        row.Add("Value", "");
                        row.Add("UOM", "");
                        row.Add("Mandatory", "");
                        row.Add("Sequence", "");
                        row.Add("Additionalinfo", code.Additionalinfo);
                        row.Add("Unspsc", code.Unspsc);
                        row.Add("Remarks", code.Remarks);
                        row.Add("QC-Remarks", code.RevRemarks);
                        row.Add("MissingValue", code.MissingValue);
                        if (code.Catalogue != null)
                        {
                            if (code.Catalogue.Name != null)
                            {
                                row.Add("Cataloguer", code.Catalogue.Name);
                            }
                        }
                        else
                            row.Add("Cataloguer", "");
                        if (code.Review != null)
                        {
                            if (code.Review.Name != null)
                            {
                                row.Add("QC", code.Review.Name);
                            }
                        }
                        else
                            row.Add("QC", "");
                        if (code.ItemStatus == 0)
                        {
                            row.Add("ItemStatus", "Catalogue Pending");
                        }
                        else if (code.ItemStatus == 1)
                        {
                            row.Add("ItemStatus", "Catalogue Saved");
                        }
                        else if (code.ItemStatus == 2)
                        {
                            row.Add("ItemStatus", "QC Pending");
                        }
                        else if (code.ItemStatus == 3)
                        {
                            row.Add("ItemStatus", "QC Saved");
                        }
                        else if (code.ItemStatus >= 4)
                        {
                            row.Add("ItemStatus", "Released");
                        }
                        row.Add("URL", code.Soureurl);
                        row.Add("Status", code.Specification);
                        if (code.Equipment != null)
                        {
                            row.Add("EQ_Name", code.Equipment.Name);
                            row.Add("EQ_Name_s", code.Equipment.ENS);
                            row.Add("EQ_Manf", code.Equipment.Manufacturer);
                            row.Add("EQ_MNo", code.Equipment.Modelno);
                            row.Add("EQ_MNo_s", code.Equipment.ENS);
                            row.Add("EQ_TNo", code.Equipment.Tagno);
                            row.Add("EQ_SNo", code.Equipment.Serialno);
                            row.Add("EQ_Add", code.Equipment.Additionalinfo);
                        }
                        else
                        {
                            row.Add("EQ_Name", "");
                            row.Add("EQ_Name_s", "");
                            row.Add("EQ_Manf", "");
                            row.Add("EQ_MNo", "");
                            row.Add("EQ_MNo_s", "");
                            row.Add("EQ_TNo", "");
                            row.Add("EQ_SNo", "");
                            row.Add("EQ_Add", "");
                        }
                        row.Add("OLD_MATERIALCODE", code.exMaterialcode);
                        rows.Add(row);
                    }
                }
                else
                {
                    row = new Dictionary<string, object>();
                    //row.Add("Created On", code.CreatedOn);
                    row.Add("Itemcode", code.Itemcode);
                    row.Add("S-Legacy", code.Legacy);
                    row.Add("L-Legacy", code.Legacy2);
                    row.Add("Noun", code.Noun);
                    row.Add("Modifier", code.Modifier);
                    row.Add("Attribute", "");
                    row.Add("Value", "");
                    row.Add("UOM", "");
                    row.Add("Mandatory", "");
                    row.Add("Sequence", "");
                    row.Add("Additionalinfo", code.Additionalinfo);
                    row.Add("Unspsc", code.Unspsc);
                    row.Add("Remarks", code.Remarks);
                    row.Add("QC-Remarks", code.RevRemarks);
                    row.Add("MissingValue", code.MissingValue);
                    if(code.Catalogue != null)
                    {
                        if (code.Catalogue.Name != null)
                        {
                            row.Add("Cataloguer", code.Catalogue.Name);
                        }
                    }
                    else
                        row.Add("Cataloguer", "");
                    if(code.Review != null)
                    {
                        if (code.Review.Name != null)
                        {
                            row.Add("QC", code.Review.Name);
                        }
                    }
                    else
                        row.Add("QC", "");
                    if (code.ItemStatus == 0)
                    {
                        row.Add("ItemStatus", "Catalogue Pending");
                    }
                    else if (code.ItemStatus == 1)
                    {
                        row.Add("ItemStatus", "Catalogue Saved");
                    }
                    else if (code.ItemStatus == 2)
                    {
                        row.Add("ItemStatus", "QC Pending");
                    }
                    else if (code.ItemStatus == 3)
                    {
                        row.Add("ItemStatus", "QC Saved");
                    }
                    else if (code.ItemStatus >= 4)
                    {
                        row.Add("ItemStatus", "Released");
                    }
                    row.Add("URL", code.Soureurl);
                    row.Add("Status", code.Specification);
                    if (code.Equipment != null)
                    {
                        row.Add("EQ_Name", code.Equipment.Name);
                        row.Add("EQ_Name_s", code.Equipment.ENS);
                        row.Add("EQ_Manf", code.Equipment.Manufacturer);
                        row.Add("EQ_MNo", code.Equipment.Modelno);
                        row.Add("EQ_MNo_s", code.Equipment.ENS);
                        row.Add("EQ_TNo", code.Equipment.Tagno);
                        row.Add("EQ_SNo", code.Equipment.Serialno);
                        row.Add("EQ_Add", code.Equipment.Additionalinfo);
                    }
                    else
                    {
                        row.Add("EQ_Name", "");
                        row.Add("EQ_Name_s", "");
                        row.Add("EQ_Manf", "");
                        row.Add("EQ_MNo", "");
                        row.Add("EQ_MNo_s", "");
                        row.Add("EQ_TNo", "");
                        row.Add("EQ_SNo", "");
                        row.Add("EQ_Add", "");
                    }
                    row.Add("OLD_MATERIALCODE", code.exMaterialcode);
                    rows.Add(row);
                }
            }

            return rows;
        }
        //public List<Dictionary<string, object>> loaddata2(string[] options, string fromdate, string todate)
        //{

        //    IMongoQuery query2;
        //    var datalist = new List<Prosol_Datamaster>();
        //    var fields = Fields.Include(options).Exclude("_id");

        //    if (!string.IsNullOrEmpty(fromdate) && !string.IsNullOrEmpty(todate))
        //    {
        //        var date = DateTime.Parse(fromdate, new CultureInfo("en-US", true));
        //        date = DateTime.SpecifyKind(date, DateTimeKind.Utc);
        //        var date1 = DateTime.Parse(todate, new CultureInfo("en-US", true));
        //        date1 = date1.AddDays(1);
        //        date1 = DateTime.SpecifyKind(date1, DateTimeKind.Utc);
        //        query2 = Query.And(Query.GTE("UpdatedOn", BsonDateTime.Create(date)), Query.LTE("UpdatedOn", BsonDateTime.Create(date1)));
        //        datalist = _UserreportRepository.FindAll(fields, query2).ToList();
        //    }
        //    else if (!string.IsNullOrEmpty(fromdate) && string.IsNullOrEmpty(todate))
        //    {
        //        var date = DateTime.Parse(fromdate, new CultureInfo("en-US", true));
        //        date = DateTime.SpecifyKind(date, DateTimeKind.Utc);
        //        query2 = Query.And(Query.GTE("UpdatedOn", BsonDateTime.Create(date)), Query.LTE("UpdatedOn", BsonDateTime.Create(DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc))));
        //        datalist = _UserreportRepository.FindAll(fields, query2).ToList();
        //    }




        //    //var fields = Fields.Include(options).Exclude("_id");
        //    //var datalist = _UserreportRepository.FindAll(fields).ToList();

        //    // var NM_master = _NMRepository.FindAll();

        //    List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
        //    Dictionary<string, object> row;
        //    List<Dictionary<string, object>> rowsheader = new List<Dictionary<string, object>>();
        //    Dictionary<string, object> rowh;
        //    bool goo;
        //    var mergelist = (dynamic)null;
        //    var plntlist = _ERPInfoRepository.FindAll().ToList();
        //    // mergelist = (from data in datalist join plant in plntlist on data.Itemcode equals plant.Itemcode join nm in NM_master on data.Noun equals nm.Noun where data.Modifier == nm.Modifier select new { Plant = plant.Plant != null ? plant.Plant : "", Itemcode = data.Itemcode, Materialcode = data.Materialcode, Formatted = nm.Formatted, Noun = data.Noun, Modifier = data.Modifier, Legacy = data.Legacy, Longdesc = data.Longdesc, Legacy2 = data.Legacy2, Manufacturer = getmfr(data), Equipment = getequip(data), /*Partno = getpartno(data),*/ Shortdesc = data.Shortdesc, Characteristics = data.Characteristics, Catalogue = data.Catalogue, Review = data.Review, Release = data.Release, ItemStatus = data.ItemStatus, RejectedBy = data.RejectedBy, Remarks = data.Remarks, RevRemarks = data.RevRemarks, RelRemarks = data.RelRemarks, Soureurl = data.Soureurl }).ToList();
        //    mergelist = (from data in datalist select new { Itemcode = data.Itemcode, Materialcode = data.Materialcode, Noun = data.Noun, Modifier = data.Modifier, UOM = data.UOM, Legacy = data.Legacy, Longdesc = data.Longdesc, Legacy2 = data.Legacy2, Manufacturer = getmfr(data), Equipment = getequip(data), /*Partno = getpartno(data),*/ Shortdesc = data.Shortdesc, Characteristics = data.Characteristics, Catalogue = data.Catalogue, Review = data.Review, Release = data.Release, ItemStatus = data.ItemStatus, RejectedBy = data.RejectedBy, Remarks = data.Remarks, RevRemarks = data.RevRemarks, RelRemarks = data.RelRemarks, Soureurl = data.Soureurl, Additionalinfo = data.Additionalinfo, category = data.category }).ToList();
        //    //  mergelist = (from data in datalist join plant in plntlist on data.Itemcode equals plant.Itemcode select new { Plant = plant.Plant != null ? plant.Plant : "", Itemcode = data.Itemcode, Materialcode = data.Materialcode, Noun = data.Noun, Modifier = data.Modifier, UOM = data.UOM, Legacy = data.Legacy, Longdesc = data.Longdesc, Legacy2 = data.Legacy2, Manufacturer = getmfr(data), Equipment = getequip(data), /*Partno = getpartno(data),*/ Shortdesc = data.Shortdesc, Characteristics = data.Characteristics, Catalogue = data.Catalogue, Review = data.Review, Release = data.Release, ItemStatus = data.ItemStatus, RejectedBy = data.RejectedBy, Remarks = data.Remarks , RevRemarks = data.RevRemarks, RelRemarks = data.RelRemarks, Soureurl = data.Soureurl, Additionalinfo =data.Additionalinfo }).ToList();
        //    if (mergelist.Count == 0)
        //    {
        //        mergelist = datalist;
        //        goo = false;

        //    }
        //    else
        //    {
        //        goo = true;
        //    }

        //    int flg = 0;
        //    foreach (var code in mergelist)
        //    {
        //        row = new Dictionary<string, object>();

        //        row.Add("Itemcode", code.Itemcode);

        //        row.Add("Material code", code.Materialcode);

        //        if (options.Contains("Noun"))
        //            row.Add("Noun", code.Noun);
        //        else
        //            row.Add("Noun", "");
        //        if (options.Contains("Modifier"))
        //            row.Add("Modifier", code.Modifier);
        //        else
        //            row.Add("Modifier", "");
        //        if (options.Contains("UOM"))
        //            row.Add("UOM", code.UOM);
        //        else
        //            row.Add("UOM", "");
        //        if (options.Contains("Legacy"))
        //            row.Add("Legacy", code.Legacy);
        //        else
        //            row.Add("Legacy", "");
        //        if (options.Contains("Legacy2"))
        //            row.Add("PvData", code.Legacy2);
        //        else
        //            row.Add("PvData", "");
        //        if (options.Contains("Shortdesc"))
        //            row.Add("Shortdesc", code.Shortdesc);
        //        else
        //            row.Add("Shortdesc", "");
        //        if (options.Contains("Longdesc"))
        //            row.Add("Longdesc", code.Longdesc);
        //        else
        //            row.Add("Longdesc", "");
        //        if (options.Contains("Additionalinfo"))
        //            row.Add("Additionalinfo", code.Additionalinfo);
        //        else
        //            row.Add("Additionalinfo", "");

        //        if (options.Contains("Vendorsuppliers"))

        //            row.Add("Vendor Details", code.Manufacturer);
        //        else row.Add("Vendor Details", "");

        //        if (options.Contains("Equipment"))
        //            row.Add("Equipment", code.Equipment);
        //        else row.Add("Equipment", "");
        //        //if (options.Contains("Partno"))
        //        //    {
        //        //        row.Add("Part No", code.Partno);
        //        //    }
        //        //if (options.Contains("Additionalinfo"))
        //        //    row.Add("Additionalinfo", code.Additionalinfo);
        //        //else
        //        //    row.Add("Additionalinfo", "");
        //        //if (code.Formatted == 0)

        //        //    row.Add("nmtype", "OEM");

        //        //else if (code.Formatted == 1)

        //        //    row.Add("nmtype", "Genric");

        //        //else if (code.Formatted == 2)
        //        //    row.Add("nmtype", "OPM");

        //        if (code.Catalogue != null)
        //        {
        //            row.Add("Cataloguer", code.Catalogue.Name);
        //            if (code.Catalogue.UpdatedOn != null)
        //            {
        //                row.Add("Cat-Createdon", code.Catalogue.UpdatedOn);
        //            }
        //            else
        //                row.Add("Cat-Createdon", "");
        //        }
        //        else
        //        {
        //            row.Add("Cataloguer", "");
        //            row.Add("Cat-Createdon", "");
        //        }



        //        if (code.Review != null)
        //        {
        //            row.Add("Reviewer", code.Review.Name);
        //            if (code.Review.UpdatedOn != null)
        //            {
        //                row.Add("Rev-Createdon", code.Review.UpdatedOn);
        //            }
        //            else
        //                row.Add("Rev-Createdon", "");

        //        }
        //        else
        //        {
        //            row.Add("Reviewer", "");
        //            row.Add("Rev-Createdon", "");
        //        }


        //        if (code.Release != null)
        //        {
        //            row.Add("Releaser", code.Release.Name);
        //            if (code.Release.UpdatedOn != null)
        //            {
        //                row.Add("Rel-Createdon", code.Release.UpdatedOn);
        //            }
        //            else
        //                row.Add("Rel-Createdon", "");

        //        }
        //        else
        //        {
        //            row.Add("Releaser", "");
        //            row.Add("Rel-Createdon", "");
        //        }


        //        if (code.RejectedBy != null)
        //        {
        //            row.Add("RejectedBy", code.RejectedBy.Name);
        //            if (code.RejectedBy.UpdatedOn != null)
        //            {
        //                row.Add("RejectedOn", code.RejectedBy.UpdatedOn);
        //            }
        //            else
        //                row.Add("RejectedOn", "");

        //        }
        //        else
        //        {
        //            row.Add("RejectedBy", "");
        //            row.Add("RejectedOn", "");
        //        }


        //        if (code.ItemStatus == 0 || code.ItemStatus == 1)
        //            row.Add("ItemStatus", "Catalogue");
        //        else if (code.ItemStatus == 2 || code.ItemStatus == 3)
        //            row.Add("ItemStatus", "QC");
        //        else if (code.ItemStatus == 4 || code.ItemStatus == 5)
        //            row.Add("ItemStatus", "QA");
        //        else if (code.ItemStatus == -1)
        //            row.Add("ItemStatus", "Clarification");
        //        else if (code.ItemStatus == 6 && string.IsNullOrEmpty(code.category))
        //            row.Add("ItemStatus", "Released");
        //        else row.Add("ItemStatus", "Released-Delivered");

        //        //row.Add("Cat.Remarks", code.Remarks);
        //        //row.Add("Rev.Remarks", code.RevRemarks);
        //        //row.Add("Rel.Remarks", code.RelRemarks);
        //        if (code.Remarks != null)
        //        {
        //            row.Add("Cat.Remarks", code.Remarks);
        //        }
        //        else
        //            row.Add("Cat.Remarks", "");

        //        if (code.RevRemarks != null)
        //        {
        //            row.Add("Rev.Remarks", code.RevRemarks);
        //        }
        //        else
        //            row.Add("Rev.Remarks", "");

        //        if (code.RelRemarks != null)
        //        {
        //            row.Add("Rel.Remarks", code.RelRemarks);
        //        }
        //        else
        //            row.Add("Rel.Remarks", "");
        //        if (goo == true)
        //        {
        //            if (options.Contains("Plants"))
        //                row.Add("Plant", code.Plant);
        //        }
        //        if (options.Contains("Characteristics"))
        //            if (code.Characteristics != null)
        //            {
        //                int i = 1;
        //                foreach (var at in code.Characteristics)
        //                {
        //                    if (at.Characteristic != null)
        //                        row.Add("Attribute" + i, at.Characteristic);
        //                    row.Add("Value" + i, at.Value);
        //                    row.Add("UOM" + i, at.UOM);
        //                    /// row.Add("Source" + i, at.Source);
        //                    // row.Add("SourceUrl" + i, at.SourceUrl);
        //                    i++;
        //                }
        //            }

        //        if (code.Soureurl != null)
        //        {
        //            row.Add("Soureurl", code.Soureurl);
        //        }
        //        rows.Add(row);
        //    }


        //    return rows;
        //}


        public string getequip(Prosol_Datamaster data)
        {
            string mfrr = "";
            string mfrr1 = "";
            if (data.Equipment != null)

            {
                if (data.Equipment.Name != null && data.Equipment.Name != "")
                {
                    mfrr += "Name" + ":" + data.Equipment.Name + ",";

                }


                if (data.Equipment.Manufacturer != null && data.Equipment.Manufacturer != "")
                {
                    mfrr += "Manufacturer" + ":" + data.Equipment.Manufacturer + ",";

                }
                if (data.Equipment.Modelno != null && data.Equipment.Modelno != "")
                {
                    mfrr += "Modelno" + ":" + data.Equipment.Modelno + ",";

                }


                if (data.Equipment.Tagno != null && data.Equipment.Tagno != "")
                {
                    mfrr += "Tagno" + ":" + data.Equipment.Tagno + ",";

                }
                if (data.Equipment.Serialno != null && data.Equipment.Serialno != "")
                {
                    mfrr += "Serialno" + ":" + data.Equipment.Serialno + ",";

                }


                if (data.Equipment.Additionalinfo != null && data.Equipment.Additionalinfo != "")
                {
                    mfrr += "Additionalinfo" + ":" + data.Equipment.Additionalinfo + ",";

                }
                if (mfrr.Length != 0)
                {
                    mfrr1 = mfrr.Remove(mfrr.Length - 1);
                }


            }

            return mfrr1;
        }

        public string getmfr(Prosol_Datamaster data)
        {
            string mfrr = "";
            string mfrr1 = "";
            if (data.Vendorsuppliers != null)
                foreach (Vendorsuppliers vs in data.Vendorsuppliers)
                {
                    //if (vs.s == 1)
                    //{ v
                    //    return vs.Name;
                    //}
                    //if(vs.Name != null && vs.Name != "")
                    //{
                    //    if(!mfrr.Contains(vs.Name))
                    //    mfrr = mfrr == "" ? vs.Name : mfrr +"/"+ vs.Name;
                    //}
                    //  int g = 0;
                    // if (vs.l == 1 && g == 0 && vs.s == 1 && vs.Name != null && vs.Name != "")


                    //if ( vs.Name != null && vs.Name != "" && vs.RefNo != null && vs.RefNo != "")
                    //{
                    //    mfrr += vs.Type + ":" + vs.Name + "," + vs.Refflag + ":" + vs.RefNo + ",";

                    //}
                    if (vs.Name != null && vs.Name != "")
                    {
                        mfrr += vs.Type + ":" + vs.Name + ",";

                    }


                    if (vs.RefNo != null && vs.RefNo != "")
                    {
                        mfrr += vs.Refflag + ":" + vs.RefNo + "/";
                        mfrr1 = mfrr.Remove(mfrr.Length - 1);
                    }


                }
            return mfrr1; ;
        }

        //public IEnumerable<Vendorsuppliers> getmfr(Prosol_Datamaster data)
        //{
        //    var lst = new List<Vendorsuppliers>();
        //    if (data.Vendorsuppliers.Count > 0)
        //    {

        //        foreach (Vendorsuppliers vs in data.Vendorsuppliers)
        //        {
        //            var obj = new Vendorsuppliers();
        //            obj.Name =vs.Name;
        //            obj.RefNo=vs.RefNo;
        //            obj.Refflag = vs.Refflag;
        //            obj.Type = vs.Type;
        //            lst.Add(obj);
        //        }


        //    }
        //    return lst;
        //}


        public IEnumerable<Prosol_Plants> getplant()
        {
            var query = Query.EQ("Islive", true);
            var mxplnt = _UserplntlistRepository.FindAll(query).ToList();
            return mxplnt;
        }

        public IEnumerable<Prosol_Users> getuser(string role, string[] plants)
        {


            string[] userflds = { "UserName", "Userid" };
            var fields = Fields.Include(userflds).Exclude("_id");
            var query = Query.And(Query.EQ("Roles.Name", role), Query.In("Plantcode", new BsonArray(plants)), Query.EQ("Islive", "Active"));
            var mxplnt = _UserlistRepository.FindAll(fields, query).ToList();
            return mxplnt;
        }

        public IEnumerable<Prosol_Users> getuseronly(string username)
        {
            string[] userflds = { "UserName", "Userid" };
            var fields = Fields.Include(userflds).Exclude("_id");
            var query = Query.And(Query.EQ("UserName", username), Query.EQ("Islive", "Active"));
            var mxplnt = _UserlistRepository.FindAll(fields, query).ToList();
            return mxplnt;
        }

        public IEnumerable<Prosol_Datamaster> getcode(string role)
        {
            string[] itemfld = { "Itemcode" };
            var fields = Fields.Include(itemfld).Exclude("_id");
            var query = Query.EQ("ItemStatus", Convert.ToInt16(role));
            var codelist = _UserreportRepository.FindAll(fields, query).ToList();
            return codelist;
        }

        public IEnumerable<Prosol_Departments> getdepartment()
        {
            var sort = SortBy.Ascending("Departmentname");
            string[] depfield = { "Departmentname" };
            var fields = Fields.Include(depfield).Exclude("_id");
            var gtdepartment = _UserdeplistRepository.FindAll(fields).ToList();
            return gtdepartment;
        }


        public IEnumerable<Prosol_Datamaster> trackmulticodelist(string codestr)
        {
            //  string[] search_field = { "Itemcode", "Legacy", "Noun", "Modifier", "Legacy2" };
            // var fields = Fields.Include(search_field).Exclude("_id");
            var query = Query.Or(Query.EQ("Itemcode", codestr), (Query.EQ("Materialcode", codestr)));
            var getdata = _UserreportRepository.FindAll(query).ToList();
            return getdata;
        }



        public IEnumerable<Prosol_ERPInfo> getplant(string Itemcode)
        {
            var query = Query.EQ("Itemcode", Itemcode);
            var getplant = _ERPInfoRepository.FindAll(query).ToList();
            return getplant;

        }
        public IEnumerable<Prosol_Datamaster> bulkv()
        {
            var get = _UserreportRepository.FindAll().ToList();

            return get;

        }

        public IEnumerable<Prosol_Charateristics> bulkchar()
        {

            var sort = SortBy.Ascending("Noun");

            //  string[] depfield = { "Noun", "Modifier", "Characteristic", "Values", "_id" };
            // var fields = Fields.Include(depfield);

            var get = _charRepository.FindAll(sort).ToList();
            return get;

        }
        public IEnumerable<Prosol_Charateristics> bulkchar1(string cat, string cat1)
        {


            string[] str1 = { "Noun", "Modifier", "Characteristic", "Values", "_id" };
            var fields = Fields.Include(str1);
            var query = Query.And(Query.EQ("Noun", cat), Query.EQ("Modifier", cat1));

            var val = _charRepository.FindAll(fields, query).ToList();
            return val;
        }



        public Prosol_Abbrevate getvalue(string id)
        {
            var q = Query.EQ("_id", new ObjectId(id));
            var q1 = _AbbrevateRepository.FindOne(q);
            return q1;

        }

        public IEnumerable<Prosol_Datamaster> bulkvv(string term)
        {
            string[] str1 = { "Itemcode", "Vendorsuppliers" };
            var fields = Fields.Include(str1);

            if (term.Contains('*'))
            {


                var QryLst = new List<IMongoQuery>();

                string[] sepArr = term.Split('*');
                if (sepArr.Length > 2)
                {
                    foreach (string str in sepArr)
                    {
                        if (str != "")
                        {
                            var Qry1 = Query.Matches("Itemcode", BsonRegularExpression.Create(new Regex(str.TrimStart().TrimEnd(), RegexOptions.IgnoreCase)));



                            QryLst.Add(Qry1);

                        }
                    }
                }
                else
                {
                    foreach (string str in sepArr)
                    {
                        if (str != "")
                        {
                            if (term.IndexOf('*') > 0)
                            {
                                //Start with
                                var Qry1 = Query.Matches("Itemcode", BsonRegularExpression.Create(new Regex(string.Format("^{0}", str.TrimStart().TrimEnd()), RegexOptions.IgnoreCase)));



                                QryLst.Add(Qry1);

                            }
                            else
                            {
                                //End with

                                var Qry1 = Query.Matches("Itemcode", BsonRegularExpression.Create(new Regex(str.TrimStart().TrimEnd() + "$", RegexOptions.IgnoreCase)));




                                QryLst.Add(Qry1);


                            }

                        }
                    }


                }
                var query = Query.Or(QryLst);
                var arrResult = _UserreportRepository.FindAll(fields, query).ToList();
                return arrResult;


            }
            else
            {


                var qry1 = Query.EQ("Itemcode", term);

                var Result = _UserreportRepository.FindAll(qry1).ToList();
                return Result;
            }

        }

        public List<Dictionary<string, object>> Trackload(string plant, string fromdate, string todate, string option)
        {
            IMongoQuery qury1, qury2, qury3, qury4, quryplnt;
            if (option == "Created")
            {
                //qury1 = Query.And(Query.EQ("ItemStatus", 6), Query.NE("Duplicates", "Yes"));
                qury1 = Query.GTE("ItemStatus", 1);
            }
            else if (option == "Duplicate")
            {
                //qury1 = Query.And(Query.NE("Duplicates", BsonNull.Value), Query.NE("Duplicates", ""));
                qury1 = Query.And(Query.EQ("ItemStatus", 6), Query.EQ("Duplicates", "Yes"));
            }
            else if (option == "Request")
            {

                qury1 = Query.GTE("ItemStatus", 0);

            }
            else if (option == "ReqTracking")
            {
                if (plant == "All")
                {
                    qury1 = Query.EQ("itemStatus", "pending");
                }
                else
                {
                    qury1 = Query.And(Query.EQ("itemStatus", "pending"), Query.EQ("plant", plant));
                }

            }
            else
            {
                qury1 = Query.EQ("ItemStatus", -1);


            }

            if (!string.IsNullOrEmpty(fromdate) && !string.IsNullOrEmpty(todate))
            {

                var date = DateTime.Parse(fromdate, new CultureInfo("en-US", true));
                date = DateTime.SpecifyKind(date, DateTimeKind.Utc);
                var date1 = DateTime.Parse(todate, new CultureInfo("en-US", true));
                date1 = date1.AddDays(1);
                date1 = DateTime.SpecifyKind(date1, DateTimeKind.Utc);

                if (option == "Created")
                {
                    qury2 = Query.And(qury1, Query.GTE("UpdatedOn", BsonDateTime.Create(date)), Query.LTE("UpdatedOn", BsonDateTime.Create(date1)));
                }
                else if (option == "Duplicate")
                {
                    qury2 = Query.And(qury1, Query.GTE("UpdatedOn", BsonDateTime.Create(date)), Query.LTE("UpdatedOn", BsonDateTime.Create(date1)));
                }
                else if (option == "Request")
                {
                    qury2 = Query.And(qury1, Query.GTE("UpdatedOn", BsonDateTime.Create(date)), Query.LTE("UpdatedOn", BsonDateTime.Create(date1)));
                }
                else if (option == "ReqTracking")
                {
                    qury2 = Query.And(qury1, Query.GTE("requestedOn", BsonDateTime.Create(date)), Query.LTE("requestedOn", BsonDateTime.Create(date1)));

                }
                else
                {
                    qury2 = Query.And(qury1, Query.GTE("UpdatedOn", BsonDateTime.Create(date)), Query.LTE("UpdatedOn", BsonDateTime.Create(date1)));
                }



            }
            else if (!string.IsNullOrEmpty(fromdate) && string.IsNullOrEmpty(todate))
            {
                var date = DateTime.Parse(fromdate, new CultureInfo("en-US", true));
                date = DateTime.SpecifyKind(date, DateTimeKind.Utc);
                if (option == "Created")
                {
                    qury2 = Query.And(qury1, Query.GTE("UpdatedOn", BsonDateTime.Create(date)), Query.LTE("UpdatedOn", BsonDateTime.Create(DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc))));
                }
                else if (option == "Duplicate")
                {
                    qury2 = Query.And(qury1, Query.GTE("UpdatedOn", BsonDateTime.Create(date)), Query.LTE("UpdatedOn", BsonDateTime.Create(DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc))));
                }
                else if (option == "Request")
                {
                    qury2 = Query.And(qury1, Query.GTE("UpdatedOn", BsonDateTime.Create(date)), Query.LTE("UpdatedOn", BsonDateTime.Create(DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc))));
                }
                else if (option == "ReqTracking")
                {
                    qury2 = Query.And(qury1, Query.GTE("requestedOn", BsonDateTime.Create(date)), Query.LTE("requestedOn", BsonDateTime.Create(DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc))));

                }
                else
                {
                    qury2 = Query.And(qury1, Query.GTE("UpdatedOn", BsonDateTime.Create(date)), Query.LTE("UpdatedOn", BsonDateTime.Create(DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc))));
                }


            }
            else
            {
                qury2 = qury1;

            }
            List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
            Dictionary<string, object> row;
            List<Dictionary<string, object>> rowsheader = new List<Dictionary<string, object>>();
            Dictionary<string, object> rowh;
            bool goo1;
            var mergelist1 = (dynamic)null;
            if (option == "Created")
            {
                // string[] flds = { "Itemcode", "CreatedOn", "Legacy", "Shortdesc", "Catalogue.Name", "Review.Name", "Release.Name", "Remarks" };
                // var fields = Fields.Include(flds).Exclude("_id");
                var plntlist = new List<Prosol_ERPInfo>();
                var datalist1 = _UserreportRepository.FindAll(qury2).ToList();
                if (plant == "All")
                {
                    plntlist = _ERPInfoRepository.FindAll().ToList();
                }
                else
                {
                    quryplnt = Query.EQ("Plant", plant);
                    plntlist = _ERPInfoRepository.FindAll(quryplnt).ToList();
                }
                var uniqueItems = plntlist.GroupBy(item => item.Itemcode).Select(group => group.First()).ToList();
                var newmergelst = (from data in datalist1 join plnt in uniqueItems on data.Itemcode equals plnt.Itemcode select new { Plant = plnt.Plant, Plant_ = plnt.Plant_, MaterialStrategicGroup = plnt.MaterialStrategicGroup, MaterialStrategicGroup_ = plnt.MaterialStrategicGroup_, Materialtype_ = plnt.Materialtype_, Itemcode = data.Itemcode, Materialcode = data.Materialcode, exMaterialcode = data.exMaterialcode, CreatedOn = data.CreatedOn, Characteristics = data.Characteristics, UpdatedOn = data.UpdatedOn, Equipment = data.Equipment, Additionalinfo = data.Additionalinfo, Vendorsuppliers = data.Vendorsuppliers, Legacy = data.Legacy, Legacy2 = data.Legacy2, Noun = data.Noun, Modifier = data.Modifier, UOM = data.UOM, HSN = data.HSNID, Duplicate = data.Duplicates, RevRemarks = data.RevRemarks, UNSPSC = data.Unspsc, MissingValue = data.MissingValue, Soureurl = data.Soureurl, EnrichedValue = data.EnrichedValue, Shortdesc = data.Shortdesc, Longdesc = data.Longdesc, Catalogue = data.Catalogue != null ? data.Catalogue.Name : "", Review = data.Review != null ? data.Review.Name : "", Remarks = data.Remarks, StorageLocation = plnt.StorageLocation, MaterialType = plnt.Materialtype, MaterialGroup = plnt.MaterialStrategicGroup, ProfitCenter = plnt.ProfitCenter, StorageBin = plnt.StorageBin, ValuationClass = plnt.ValuationClass, PriceControl = plnt.PriceControl, PriceDetermination = plnt.Price_Determination, BatchManagement = plnt.BatchManagement, IndustrySector = plnt.Industrysector, Division = plnt.Division, PurchasingGroup = plnt.PurchasingGroup }).ToList();

                foreach (var mrg in newmergelst)
                {
                    if (mrg.Itemcode == "140049686")
                    {

                    }
                    row = new Dictionary<string, object>();
                    row.Add("ITEM CODE", mrg.Itemcode);
                    row.Add("PLANT", mrg.Plant);
                    row.Add("PLANT DESCRIPTION", mrg.Plant_);
                    row.Add("MATERIAL NO", mrg.Materialcode);
                    row.Add("MATERIAL DESCRIPTION", mrg.Legacy);
                    row.Add("PO / LONG DESCRIPTION", mrg.Legacy2);
                    row.Add("BASE UNIT OF MEASURE", mrg.UOM);
                    row.Add("MATERIAL TYPE", mrg.MaterialType);
                    row.Add("MATERIAL TYPE DESC", mrg.Materialtype_);
                    row.Add("MATERIAL GROUP", mrg.MaterialStrategicGroup);
                    row.Add("MATERIAL GROUP DESC", mrg.MaterialStrategicGroup_);
                    row.Add("HSN CODE", mrg.HSN);
                    row.Add("OLD MATERIAL NO", mrg.exMaterialcode);
                    row.Add("PURCHASING GROUP", mrg.PurchasingGroup);
                    if(!string.IsNullOrEmpty(mrg.UNSPSC))
                    {
                        row.Add("UNSPSC_CODE", mrg.UNSPSC);
                        var cmQry = Query.EQ("Commodity" , mrg.UNSPSC);
                        var commodity = _unspsclistRepository.FindOne(cmQry);
                        if(commodity != null)
                        {
                            row.Add("UNSPSC_TITLE", commodity.CommodityTitle);
                        }
                        else
                        {
                            row.Add("UNSPSC_TITLE", "");
                        }
                    }
                    else
                    {
                        row.Add("UNSPSC_CODE", "");
                        row.Add("UNSPSC_TITLE", "");
                    }
                    row.Add("NOUN", mrg.Noun);
                    row.Add("MODIFIER", mrg.Modifier);
                    row.Add("NEW SHORT DESCRIPTION", mrg.Shortdesc);
                    row.Add("NEW PO / LONG DESCRIPTION", mrg.Longdesc);
                    //if (mrg.Characteristics != null && mrg.Characteristics.Count > 0)
                    //{
                    //    int attrCnt = 21;
                    //    for (var i = 0; i <= attrCnt; i++)
                    //    {
                    //        if(mrg.Characteristics[i].Characteristic != null)
                    //        {
                    //            row.Add("ATTRIBUTE NAME "+i+1, mrg.Characteristics[i].Characteristic);
                    //        }
                    //        else
                    //        {
                    //            row.Add("ATTRIBUTE NAME " + i + 1, "");
                    //        }
                    //        if(mrg.Characteristics[i].Value != null)
                    //        {
                    //            row.Add("ATTRIBUTE VALUE " + i+1, mrg.Characteristics[i].Value);
                    //        }
                    //        else
                    //        {
                    //            row.Add("ATTRIBUTE VALUE " + i + 1, "");
                    //        }
                    //        if(mrg.Characteristics[i].UOM != null)
                    //        {
                    //            row.Add("AV UOM " + i+1, mrg.Characteristics[i].UOM);
                    //        }
                    //        else
                    //        {
                    //            row.Add("AV UOM " + i + 1, "");
                    //        }
                    //    }
                    //}
                    var charQry = Query.And(Query.EQ("Noun", mrg.Noun),Query.EQ("Modifier",mrg.Modifier));
                    var charLst = _charRepository.FindAll(charQry).ToList();
                    if(mrg.Characteristics != null)
                    {
                        if (charLst.Count() != mrg.Characteristics.Count())
                        {
                            foreach (var item in charLst)
                            {
                                if (!mrg.Characteristics.Any(c => c.Characteristic == item.Characteristic))
                                {
                                    mrg.Characteristics.Add(new Prosol_AttributeList
                                    {
                                        Characteristic = item.Characteristic,
                                        Value = "",
                                        UOM = "",
                                        Squence = item.Squence,
                                        ShortSquence = item.ShortSquence,
                                        Source = null,
                                        SourceUrl = null
                                    });
                                }
                            }
                        }
                    }
                    for (int i = 1; i <= 46; i++)
                    {
                        if (mrg.Characteristics != null && i <= mrg.Characteristics.Count)
                        {
                            var attr = mrg.Characteristics[i - 1];
                            if (attr.Characteristic == "STANDARD")
                            {

                            }
                            if (attr.Characteristic != null)
                            {
                                row.Add("ATTRIBUTE NAME " + i, attr.Characteristic);
                            }
                            else
                            {
                                row.Add("ATTRIBUTE NAME " + i, "");
                            }

                            if (attr.Value != null)
                            {
                                row.Add("ATTRIBUTE VALUE " + i, attr.Value);
                            }
                            else
                            {
                                row.Add("ATTRIBUTE VALUE " + i, "");
                            }

                            if (attr.UOM != null)
                            {
                                row.Add("AV UOM " + i, attr.UOM);
                            }
                            else
                            {
                                row.Add("AV UOM " + i, "");
                            }
                        }
                        else
                        {
                            row.Add("ATTRIBUTE NAME " + i, "");
                            row.Add("ATTRIBUTE VALUE " + i, "");
                            row.Add("AV UOM " + i, "");
                        }
                    }
                    row.Add("ADDITIONAL INFORMATION", mrg.Additionalinfo);
                    string equDetails = "";
                    if (mrg.Equipment != null)
                    {
                        if (!string.IsNullOrEmpty(mrg.Equipment.Name))
                        {
                            equDetails += "EQUIPMENT NAME:" + mrg.Equipment.Name + ",";
                        }
                        if (!string.IsNullOrEmpty(mrg.Equipment.Modelno))
                        {
                            equDetails += "EQUIPMENT MODELNO:" + mrg.Equipment.Modelno + ",";
                        }
                        if (!string.IsNullOrEmpty(mrg.Equipment.Serialno))
                        {
                            equDetails += "EQUIPMENT SERIALNO:" + mrg.Equipment.Serialno + ",";
                        }
                        if (!string.IsNullOrEmpty(mrg.Equipment.Tagno))
                        {
                            equDetails += "EQUIPMENT TAGNO:" + mrg.Equipment.Tagno + ",";
                        }
                        if (!string.IsNullOrEmpty(mrg.Equipment.Additionalinfo))
                        {
                            equDetails += "EQUIPMENT ADDITIONAL INFO:" + mrg.Equipment.Additionalinfo + ",";
                        }
                        if (equDetails.EndsWith(","))
                        {
                            int equCount = equDetails.Count();
                            equDetails = equDetails.Remove(equCount-1);
                        }
                    }
                    row.Add("EQUIPMENT DETAILS", equDetails);
                    string modelno = "";
                    string brand = "";
                    string designation = "";
                    string drwno = "";
                    string posno = "";
                    string serial = "";
                    string supplier = "";
                    string suppartno = "";
                    var partLst = new List<string>();
                    var mfrLst = new List<string>();
                    if (mrg.Vendorsuppliers != null)
                    {
                        foreach (var ven in mrg.Vendorsuppliers)
                        {
                            if(ven.Refflag == "ITEM MODEL")
                            {
                                modelno = ven.RefNo;
                            }
                            if(ven.Refflag == "DESIGNATION")
                            {
                                designation = ven.RefNo;
                            }
                            if(ven.Refflag == "BRAND NAME")
                            {
                                brand = ven.Name;
                            }
                            if(ven.Refflag == "DRAWING NUMBER")
                            {
                                drwno = ven.RefNo;
                            }
                            if(ven.Refflag == "POSITION NUMBER")
                            {
                                posno = ven.RefNo;
                            }
                            if(ven.Refflag == "SERIAL NUMBER")
                            {
                                serial = ven.RefNo;
                            }
                            if(ven.Refflag == "SUPPLIER PART NUMBER")
                            {
                                suppartno = ven.RefNo;
                            }
                            if (ven.Type == "SUPPLIER")
                            {
                                supplier = ven.Name;
                            }
                            if (ven.Refflag == "PART NUMBER")
                            {
                                partLst.Add(ven.RefNo);
                            }
                            if(ven.Type == "MANUFACTURER")
                            {
                                mfrLst.Add(ven.Name);
                            }
                        }
                    }
                    row.Add("ITEM MODEL", modelno);
                    row.Add("BRAND NAME", brand);
                    row.Add("DESIGNATION", designation);
                    for (var i = 0; i < 2; i++)
                    {
                        if (partLst != null && partLst.Count > i)
                        {
                            row.Add("MFR PART NO " + (i + 1), partLst[i] ?? "");
                        }
                        else
                        {
                            row.Add("MFR PART NO " + (i + 1), "");
                        }

                        if (mfrLst != null && mfrLst.Count > i)
                        {
                            row.Add("MFR NAME " + (i + 1), mfrLst[i] ?? "");
                        }
                        else
                        {
                            row.Add("MFR NAME " + (i + 1), "");
                        }

                    }

                    row.Add("DRAWING NUMBER", drwno);
                    row.Add("POSITION NUMBER", posno);
                    row.Add("SERIAL NUMBER", serial);
                    row.Add("VENDOR/SUPPLIER NAME", supplier);
                    row.Add("VENDOR/SUPPLIER PART NO", suppartno);
                    row.Add("URL", mrg.Soureurl);
                    row.Add("URL-1", "");
                    row.Add("COMMENTS", mrg.Remarks);
                    row.Add("CLARIFICATIONS", mrg.RevRemarks);
                    row.Add("DUPLICATE", mrg.Duplicate);

                    rows.Add(row);
                    // }
                }

            }


            else if (option == "Duplicate")
            {

                var datalist1 = _UserreportRepository.FindAll(qury2).ToList();
                //var duplicatelist = (dynamic)null;

                //var lst = new List<string>();
                //foreach (var dupl in datalist1)
                //{
                //    if (dupl.Materialcode != null)
                //    {
                //        var newqury = Query.EQ("Materialcode", dupl.Materialcode);
                //        duplicatelist = _UserreportRepository.FindAll(newqury).ToList();
                //        if (duplicatelist != null)
                //        {
                //            if (duplicatelist.Count > 1)
                //            {
                //                if (!lst.Contains(dupl.Materialcode))
                //                    lst.Add(dupl.Materialcode);

                //            }
                //        }
                //    }
                //}
                //foreach (var l in lst)
                //{
                //    var temp = Query.EQ("Materialcode", l);
                //    var duplicatelist1 = _UserreportRepository.FindAll(temp).ToList();
                foreach (var cde in datalist1)
                {

                    row = new Dictionary<string, object>();
                    row.Add("Item Code", cde.Itemcode);
                    row.Add("Material Code", cde.Materialcode);
                    if (cde.CreatedOn != null)
                    {
                        DateTime date = DateTime.Parse(Convert.ToString(cde.CreatedOn));
                        row.Add("CreatedOn", date.ToString("dd/MM/yyyy"));
                    }
                    else row.Add("CreatedOn", "");
                    row.Add("Legacy", cde.Legacy);
                    row.Add("Shortdesc", cde.Shortdesc);
                    row.Add("Longdesc", cde.Longdesc);
                    if (cde.Catalogue != null)
                        row.Add("Cataloguer", cde.Catalogue.Name);
                    else row.Add("Cataloguer", "");

                    if (cde.Review != null)
                        row.Add("QC", cde.Review.Name);
                    else row.Add("QC", "");

                    if (cde.Release != null)
                        row.Add("QA", cde.Release.Name);
                    else row.Add("QA", "");
                    row.Add("Remarks", cde.Remarks);
                    row.Add("Duplicates", cde.Duplicates);

                    rows.Add(row);



                }

                //}
            }
            else if (option == "Request")
            {
                var datalist1 = _UserreportRepository.FindAll(qury2).ToList();
                var plntlist = new List<Prosol_ERPInfo>();
                if (plant == "All")
                {
                    plntlist = _ERPInfoRepository.FindAll().ToList();
                }
                else
                {
                    quryplnt = Query.EQ("Plant", plant);
                    plntlist = _ERPInfoRepository.FindAll(quryplnt).ToList();
                }
                var uniqueItems = plntlist.GroupBy(item => item.Itemcode).Select(group => group.First()).ToList();
                mergelist1 = (from data in datalist1 join plnt in uniqueItems on data.Itemcode equals plnt.Itemcode orderby data.Itemcode select new { Plant = plnt.Plant, Itemcode = data.Itemcode, Materialcode = data.Materialcode, CreatedOn = data.UpdatedOn, Legacy = data.Legacy, Legacy2 = data.Legacy2, Noun = data.Noun, Modifier = data.Modifier, ItemStatus = data.ItemStatus, Shortdesc = data.Shortdesc, Longdesc = data.Longdesc, Catalogue = data.Catalogue != null ? data.Catalogue.Name : "", Review = data.Review != null ? data.Review.Name : "", Release = data.Release != null ? data.Release.Name : "", Remarks = data.Remarks, Duplicate = data.Duplicates }).ToList();
                if (mergelist1.Count == 0)
                {
                    goo1 = false;
                }
                else
                {
                    goo1 = true;
                }
                foreach (var cde in mergelist1)
                {

                    row = new Dictionary<string, object>();
                    row.Add("Item Code", cde.Itemcode);
                    row.Add("Material Code", cde.Materialcode);
                    if (cde.CreatedOn != null)
                    {
                        DateTime date = DateTime.Parse(Convert.ToString(cde.CreatedOn));
                        row.Add("CreatedOn", date.ToString("dd/MM/yyyy"));
                    }
                    else row.Add("CreatedOn", "");
                    row.Add("Legacy", cde.Legacy);
                    row.Add("Legacy 2", cde.Legacy2);
                    row.Add("Noun", cde.Noun);
                    row.Add("Modifier", cde.Modifier);
                    row.Add("Shortdesc", cde.Shortdesc);
                    row.Add("Longdesc", cde.Longdesc);
                    if(cde.ItemStatus == 0)
                    {
                        row.Add("Status", "Catalogue Pending");
                    }
                    else if(cde.ItemStatus == 1)
                    {
                        row.Add("Status", "Catalogue Saved");
                    }
                    else if(cde.ItemStatus == 2)
                    {
                        row.Add("Status", "QC Pending");
                    }
                    else if(cde.ItemStatus == 3)
                    {
                        row.Add("Status", "QC Saved");
                    }
                    else if(cde.ItemStatus >= 4)
                    {
                        row.Add("Status", "Released");
                    }
                    if (!string.IsNullOrEmpty(cde.Catalogue))
                        row.Add("Cataloguer", cde.Catalogue);
                    else
                        row.Add("Cataloguer", "");
                    if (!string.IsNullOrEmpty(cde.Review))
                        row.Add("QC", cde.Review);
                    else
                        row.Add("QC", "");
                    row.Add("Remarks", cde.Remarks);
                    
                    rows.Add(row);
                }
            }
            else if (option == "ReqTracking")
            {
                var date = DateTime.Parse(fromdate, new CultureInfo("en-US", true));
                date = DateTime.SpecifyKind(date, DateTimeKind.Utc);
                var date1 = DateTime.Parse(todate, new CultureInfo("en-US", true));
                date1 = date1.AddDays(1);
                date1 = DateTime.SpecifyKind(date1, DateTimeKind.Utc);
                var sortt = SortBy.Ascending("requestedOn");

                var datalist1 = _UserrequestRepository.FindAll(qury2, sortt).ToList();
                // var newmerged = (dynamic)null;

                if (datalist1.Count > 0)
                {
                    foreach (var cde in datalist1)
                    {
                        row = new Dictionary<string, object>();

                        row.Add("Request ID", cde.itemId);
                        row.Add("Plant", cde.plant);
                        if (cde.source.Length > 40)
                        {
                            var lg = cde.source.Substring(0, 40);
                            lg = lg + "....";
                            row.Add("Source", lg);
                        }
                        else
                        {
                            row.Add("Source", cde.source);
                        }



                        DateTime date3 = DateTime.Parse(Convert.ToString(cde.requestedOn));
                        row.Add("Requested Date", date3.ToString("dd/MM/yyyy"));

                        row.Add("CatRecievedDate", "");
                        if (cde.rejectedOn != null)
                        {
                            DateTime date4 = DateTime.Parse(Convert.ToString(cde.rejectedOn));
                            row.Add("RejectedOn/ClarificationOn", date4.ToString("dd/MM/yyyy"));
                        }
                        else
                        {
                            row.Add("RejectedOn/ClarificationOn", "");
                        }
                        if (cde.Clarified_Date != null)
                        {
                            DateTime clfdate = DateTime.Parse(Convert.ToString(cde.Clarified_Date));
                            row.Add("ClarifiedDate", clfdate.ToString("dd/MM/yyyy"));
                        }
                        else
                        {
                            row.Add("ClarifiedDate", "");
                        }

                        row.Add("Status", "Pending with Approver");
                        row.Add("Contact", "Murali.P@sunpharma.com");

                        rows.Add(row);
                    }
                }
                if (plant == "All")
                {
                    var reqlist = _UserrequestRepository.FindAll().ToList();
                    var qurydatamaster = Query.And(Query.GTE("CreatedOn", BsonDateTime.Create(date)), Query.LTE("CreatedOn", BsonDateTime.Create(date1)), (Query.Or(Query.EQ("ItemStatus", -1), Query.EQ("ItemStatus", 0), Query.EQ("ItemStatus", 1), Query.EQ("ItemStatus", 2), Query.EQ("ItemStatus", 3), Query.EQ("ItemStatus", 6))), Query.Or(Query.EQ("Materialcode", BsonNull.Value), Query.EQ("Materialcode", "")));
                    var Dlist = _UserreportRepository.FindAll(qurydatamaster).ToList();

                    var newmerged = (from data in reqlist join mast in Dlist on data.itemId equals mast.Itemcode orderby data.requestedOn select new { Plant = mast.Plant, requestedOn = data.requestedOn, Itemcode = mast.Itemcode, Legacy = mast.Legacy, Materialcode = mast.Materialcode, ItemStatus = mast.ItemStatus, CreatedOn = mast.CreatedOn, rejectedOn = data.rejectedOn, Clarified_Date = data.Clarified_Date }).ToList();

                    if (newmerged.Count > 0)
                    {

                        foreach (var cde in newmerged)
                        {
                            row = new Dictionary<string, object>();

                            row.Add("Request ID", cde.Itemcode);
                            row.Add("Plant", cde.Plant);
                            if (cde.Legacy.Length > 40)
                            {
                                var lg = cde.Legacy.Substring(0, 40);
                                lg = lg + "....";
                                row.Add("Source", lg);
                            }
                            else
                            {
                                row.Add("Source", cde.Legacy);
                            }



                            DateTime date2 = DateTime.Parse(Convert.ToString(cde.requestedOn));
                            row.Add("Requested Date", date2.ToString("dd/MM/yyyy"));
                            DateTime catdate = DateTime.Parse(Convert.ToString(cde.CreatedOn));
                            row.Add("CatRecievedDate", catdate.ToString("dd/MM/yyyy"));
                            if (cde.rejectedOn != null)
                            {
                                DateTime date4 = DateTime.Parse(Convert.ToString(cde.rejectedOn));
                                row.Add("RejectedOn/ClarificationOn", date4.ToString("dd/MM/yyyy"));
                            }
                            else
                            {
                                row.Add("RejectedOn/ClarificationOn", "");
                            }
                            if (cde.Clarified_Date != null)
                            {
                                DateTime clfdate = DateTime.Parse(Convert.ToString(cde.Clarified_Date));
                                row.Add("ClarifiedDate", clfdate.ToString("dd/MM/yyyy"));
                            }
                            else
                            {
                                row.Add("ClarifiedDate", "");
                            }
                            if (cde.ItemStatus == 0 || cde.ItemStatus == 1)
                            {
                                row.Add("Status", "Pending with Cataloguer");
                                row.Add("Contact", "Victor@codasol.com");



                            }
                            if (cde.ItemStatus == -1)
                            {
                                row.Add("Status", "Pending with Requester");
                                row.Add("Contact", "Need Clarification");
                            }
                            else if (cde.ItemStatus == 6 && string.IsNullOrEmpty(cde.Materialcode))
                            {
                                row.Add("Status", "Pending with SUN SAP Team");
                                row.Add("Contact", "vishal.d@enstrapp.net");

                            }
                            else if (cde.ItemStatus == 2 || cde.ItemStatus == 3)
                            {
                                row.Add("Status", "Pending with QC");
                                row.Add("Contact", "Ashutosh.Bhalerao@sunpharma.com, Bimla.Devi@sunpharma.com ,Nirav.Shah@sunpharma.com ");
                            }
                            //else
                            //{
                            //    row.Add("Status", "Item Released");
                            //    row.Add("Contact", "Email sent with material code");
                            //}

                            rows.Add(row);
                        }
                    }
                }
                else
                {
                    var qurydatamaster = Query.And(Query.GTE("CreatedOn", BsonDateTime.Create(date)), Query.LTE("CreatedOn", BsonDateTime.Create(date1)), Query.EQ("Plant", plant), (Query.Or(Query.EQ("ItemStatus", -1), Query.EQ("ItemStatus", 0), Query.EQ("ItemStatus", 1), Query.EQ("ItemStatus", 2), Query.EQ("ItemStatus", 3), Query.EQ("ItemStatus", 6))), Query.Or(Query.EQ("Materialcode", BsonNull.Value), Query.EQ("Materialcode", "")));
                    var Dlist = _UserreportRepository.FindAll(qurydatamaster).ToList();

                    var reqlist = _UserrequestRepository.FindAll().ToList();
                    var newmerged = (from data in reqlist join mast in Dlist on data.itemId equals mast.Itemcode orderby data.requestedOn select new { Plant = mast.Plant, requestedOn = data.requestedOn, Itemcode = mast.Itemcode, Legacy = mast.Legacy, Materialcode = mast.Materialcode, ItemStatus = mast.ItemStatus, CreatedOn = mast.CreatedOn, rejectedOn = data.rejectedOn, Clarified_Date = data.Clarified_Date }).ToList();



                    if (newmerged.Count > 0)
                    {
                        foreach (var cde in newmerged)
                        {
                            row = new Dictionary<string, object>();

                            row.Add("Request ID", cde.Itemcode);
                            row.Add("Plant", cde.Plant);
                            if (cde.Legacy.Length > 40)
                            {
                                var lg = cde.Legacy.Substring(0, 40);
                                lg = lg + "....";
                                row.Add("Source", lg);
                            }
                            else
                            {
                                row.Add("Source", cde.Legacy);
                            }


                            DateTime date2 = DateTime.Parse(Convert.ToString(cde.requestedOn));
                            row.Add("Requested Date", date2.ToString("dd/MM/yyyy"));
                            DateTime catdate = DateTime.Parse(Convert.ToString(cde.CreatedOn));
                            row.Add("CatRecievedDate", catdate.ToString("dd/MM/yyyy"));

                            if (cde.rejectedOn != null)
                            {
                                DateTime date4 = DateTime.Parse(Convert.ToString(cde.rejectedOn));
                                row.Add("RejectedOn/ClarificationOn", date4.ToString("dd/MM/yyyy"));
                            }
                            else
                            {
                                row.Add("RejectedOn/ClarificationOn", "");
                            }
                            if (cde.Clarified_Date != null)
                            {
                                DateTime clfdate = DateTime.Parse(Convert.ToString(cde.Clarified_Date));
                                row.Add("ClarifiedDate", clfdate.ToString("dd/MM/yyyy"));
                            }
                            else
                            {
                                row.Add("ClarifiedDate", "");
                            }
                            if (cde.ItemStatus == 0 || cde.ItemStatus == 1)
                            {
                                row.Add("Status", "Pending with Cataloguer");
                                row.Add("Contact", "Victor@codasol.com");



                            }
                            if (cde.ItemStatus == -1)
                            {
                                row.Add("Status", "Pending with Requester");
                                row.Add("Contact", "Need Clarification");
                            }

                            else if (cde.ItemStatus == 6 && string.IsNullOrEmpty(cde.Materialcode))
                            {
                                row.Add("Status", "Pending with SUN SAP Team");
                                row.Add("Contact", "vishal.d@enstrapp.net");

                            }
                            else if (cde.ItemStatus == 2 || cde.ItemStatus == 3)
                            {
                                row.Add("Status", "Pending with QC");
                                row.Add("Contact", "Ashutosh.Bhalerao@sunpharma.com, Bimla.Devi@sunpharma.com ,Nirav.Shah@sunpharma.com ");
                            }
                            //else
                            //{
                            //    row.Add("Status", "Item Released");
                            //    row.Add("Contact", "Email sent with material code");
                            //}

                            rows.Add(row);
                        }
                    }
                }

            }
            else
            {
                //  string[] flds = { "requestId", "itemId", "source", "plant", "requester", "requestedOn", "approver", "itemStatus", "approvedOn", "rejectedOn" };

                var datalist1 = _UserreportRepository.FindAll(qury2).ToList();
                quryplnt = Query.EQ("Plant", plant);
                var plntlist = _ERPInfoRepository.FindAll(quryplnt).ToList();
                mergelist1 = (from data in datalist1 join plnt in plntlist on data.Itemcode equals plnt.Itemcode orderby data.Itemcode select new { Plant = plnt.Plant, Itemcode = data.Itemcode, Materialcode = data.Materialcode, CreatedOn = data.UpdatedOn, Legacy = data.Legacy, Shortdesc = data.Shortdesc, Longdesc = data.Longdesc, Catalogue = data.Catalogue != null ? data.Catalogue.Name : "", Review = data.Review != null ? data.Review.Name : "", Release = data.Release != null ? data.Release.Name : "", Remarks = data.Remarks, RevRemarks = data.RevRemarks, RelRemarks = data.RelRemarks, RejectedBy = data.RejectedBy != null ? data.RejectedBy.Name : "", RejectedOn = data.RejectedBy != null ? data.RejectedBy.UpdatedOn : null }).ToList();
                if (mergelist1.Count == 0)
                {
                    goo1 = false;
                }
                else
                {
                    goo1 = true;
                }

                foreach (var cde in mergelist1)
                {

                    row = new Dictionary<string, object>();
                    // row.Add("Item Code", cde.Itemcode);
                    row.Add("Material Code", cde.Materialcode);
                    if (cde.CreatedOn != null)
                    {
                        DateTime date = DateTime.Parse(Convert.ToString(cde.CreatedOn));
                        row.Add("CreatedOn", date.ToString("dd/MM/yyyy"));
                    }
                    else row.Add("CreatedOn", "");
                    row.Add("Legacy", cde.Legacy);
                    row.Add("Shortdesc", cde.Shortdesc);
                    row.Add("Longdesc", cde.Longdesc);
                    row.Add("Cataloguer", cde.Catalogue.Name);
                    row.Add("QC", cde.Review.Name);
                    row.Add("QA", cde.Release.Name);

                    row.Add("Remarks", cde.Remarks);
                    row.Add("RevRemarks", cde.RevRemarks);
                    row.Add("RelRemarks", cde.RelRemarks);
                    row.Add("RejectedBy", cde.RejectedBy);
                    if (cde.RejectedOn != null)
                    {
                        DateTime date11 = DateTime.Parse(Convert.ToString(cde.RejectedOn));
                        row.Add("RejectedOn", date11.ToString("dd/MM/yyyy"));
                    }
                    else row.Add("RejectedOn", "");

                    //row.Add("RejectedOn", cde.RejectedOn);

                    // row.Add("Duplicates", cde.Duplicate);

                    if (goo1 == true)
                    {
                        row.Add("Plant", cde.Plant);
                    }
                    rows.Add(row);
                }



            }
            return rows;
        }
        private string frameLong(string itemcode)
        {
            string strLTxt = "";
            var Qry = Query.EQ("Itemcode", itemcode);
            var dmObj = _UserreportRepository.FindOne(Qry);
            if (dmObj != null)
            {
                //Noun & modifier add
                strLTxt = dmObj.Noun + ' ' + dmObj.Modifier + '\n';
                if (string.IsNullOrEmpty(dmObj.Modifier) || dmObj.Modifier == "NO MODIFIER")
                    strLTxt = dmObj.Noun + '\n';

                //Characteristics add
                if (dmObj.Characteristics != null && dmObj.Characteristics.Count > 0)
                {
                    foreach (var obj in dmObj.Characteristics)
                    {
                        if (!string.IsNullOrEmpty(obj.Value) && !string.IsNullOrEmpty(obj.UOM))
                        {
                            strLTxt = strLTxt + obj.Characteristic;
                            for (int i = 0; i < (30 - obj.Characteristic.Length); i++)
                            {
                                strLTxt = strLTxt + " ";
                            }
                            strLTxt = strLTxt + obj.Value + ' ' + obj.UOM + '\n';
                        }
                        else
                        {
                            if (!string.IsNullOrEmpty(obj.Value))
                            {
                                strLTxt = strLTxt + obj.Characteristic;
                                for (int i = 0; i < (30 - obj.Characteristic.Length); i++)
                                {
                                    strLTxt = strLTxt + " ";
                                }
                                strLTxt = strLTxt + obj.Value + '\n';
                            }
                        }


                    }
                }
                if (dmObj.Vendorsuppliers != null && dmObj.Vendorsuppliers.Count > 0)
                {

                    foreach (var obj in dmObj.Vendorsuppliers)
                    {
                        if (!string.IsNullOrEmpty(obj.Type) && !string.IsNullOrEmpty(obj.Name))
                        {
                            strLTxt = strLTxt + obj.Type;
                            for (int i = 0; i < (30 - obj.Type.Length); i++)
                            {
                                strLTxt = strLTxt + " ";
                            }
                            strLTxt = strLTxt + obj.Name + '\n';
                        }
                        if (!string.IsNullOrEmpty(obj.Refflag) && !string.IsNullOrEmpty(obj.RefNo))
                        {
                            strLTxt = strLTxt + obj.Refflag;
                            for (int i = 0; i < (30 - obj.Refflag.Length); i++)
                            {
                                strLTxt = strLTxt + " ";
                            }
                            strLTxt = strLTxt + obj.RefNo + '\n';
                        }


                    }
                }
                if (dmObj.Equipment != null)
                {
                    if (!string.IsNullOrEmpty(dmObj.Equipment.Name))
                    {
                        strLTxt = strLTxt + "EQUIPMENT NAME";
                        for (int i = 0; i < (30 - "EQUIPMENT NAME".Length); i++)
                        {
                            strLTxt = strLTxt + " ";
                        }
                        strLTxt = strLTxt + dmObj.Equipment.Name + '\n';
                    }
                    if (!string.IsNullOrEmpty(dmObj.Equipment.Modelno))
                    {
                        strLTxt = strLTxt + "MODEL NO";
                        for (int i = 0; i < (30 - "MODEL NO".Length); i++)
                        {
                            strLTxt = strLTxt + " ";
                        }
                        strLTxt = strLTxt + dmObj.Equipment.Modelno + '\n';
                    }
                    if (!string.IsNullOrEmpty(dmObj.Equipment.Manufacturer))
                    {
                        strLTxt = strLTxt + "EQUIPMENT MANUFACTURER";
                        for (int i = 0; i < (30 - "EQUIPMENT MANUFACTURER".Length); i++)
                        {
                            strLTxt = strLTxt + " ";
                        }
                        strLTxt = strLTxt + dmObj.Equipment.Manufacturer + '\n';
                    }
                    if (!string.IsNullOrEmpty(dmObj.Equipment.Tagno))
                    {
                        strLTxt = strLTxt + "TAG NO";
                        for (int i = 0; i < (30 - "TAG NO".Length); i++)
                        {
                            strLTxt = strLTxt + " ";
                        }
                        strLTxt = strLTxt + dmObj.Equipment.Tagno + '\n';
                    }

                    if (!string.IsNullOrEmpty(dmObj.Equipment.Serialno))
                    {
                        strLTxt = strLTxt + "SERIAL NO";
                        for (int i = 0; i < (30 - "SERIAL NO".Length); i++)
                        {
                            strLTxt = strLTxt + " ";
                        }
                        strLTxt = strLTxt + dmObj.Equipment.Serialno + '\n';
                    }


                    if (!string.IsNullOrEmpty(dmObj.Equipment.Additionalinfo))
                    {
                        strLTxt = strLTxt + "EQUIPMENT ADDITIONAL INFORMATION:"+ dmObj.Equipment.Additionalinfo + '\n';
                    }
                }
                if (!string.IsNullOrEmpty(dmObj.Additionalinfo))
                {
                    strLTxt = strLTxt + "ADDITIONAL INFORMATION:" + dmObj.Additionalinfo + '\n';
                }


                return strLTxt;

            }

            else return "";

        }
        public List<Dictionary<string, object>> Trackload_att(string plant, string fromdate, string todate, string option)
        {
            IMongoQuery qury1, qury2, qury3, qury4, quryplnt;
        
             qury1 = Query.And(Query.EQ("ItemStatus", 6), Query.NE("Duplicates", "Yes"));
            if (option == "Duplicate")
                qury1 = Query.And(Query.EQ("ItemStatus", 6), Query.EQ("Duplicates", "Yes"));


            if (!string.IsNullOrEmpty(fromdate) && !string.IsNullOrEmpty(todate))
            {

                var date = DateTime.Parse(fromdate, new CultureInfo("en-US", true));
                date = DateTime.SpecifyKind(date, DateTimeKind.Utc);
                var date1 = DateTime.Parse(todate, new CultureInfo("en-US", true));
                date1 = date1.AddDays(1);
                date1 = DateTime.SpecifyKind(date1, DateTimeKind.Utc);


                qury2 = Query.And(qury1, Query.GTE("UpdatedOn", BsonDateTime.Create(date)), Query.LTE("UpdatedOn", BsonDateTime.Create(date1)));





            }
            else if (!string.IsNullOrEmpty(fromdate) && string.IsNullOrEmpty(todate))
            {
                var date = DateTime.Parse(fromdate, new CultureInfo("en-US", true));
                date = DateTime.SpecifyKind(date, DateTimeKind.Utc);

                qury2 = Query.And(qury1, Query.GTE("UpdatedOn", BsonDateTime.Create(date)), Query.LTE("UpdatedOn", BsonDateTime.Create(DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc))));

            }
            else
            {
                qury2 = qury1;

            }
            List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
            Dictionary<string, object> row;
            List<Dictionary<string, object>> rowsheader = new List<Dictionary<string, object>>();
            Dictionary<string, object> rowh;
            bool goo1;
            var mergelist1 = (dynamic)null;
            if (option == "Created" || option == "Duplicate")
            {
                // string[] flds = { "Itemcode", "CreatedOn", "Legacy", "Shortdesc", "Catalogue.Name", "Review.Name", "Release.Name", "Remarks" };
                // var fields = Fields.Include(flds).Exclude("_id");
                var plntlist = new List<Prosol_ERPInfo>();
                var datalist1 = _UserreportRepository.FindAll(qury2).ToList();
                if (plant == "All")
                {
                    plntlist = _ERPInfoRepository.FindAll().ToList();
                }
                else
                {
                    quryplnt = Query.EQ("Plant", plant);
                    plntlist = _ERPInfoRepository.FindAll(quryplnt).ToList();
                }
                var newList = new List<string>();
                var oldList = new List<string>()
                        {
                            "CENTRE DISTANCE BETWEEN BOLT HOLES",
                            "CUM EXPOSURE MAXIMUM TEMPERATURE",
                            "BLADE CUTTING EDGE REVERSIBILITY",
                            "CHEMICAL COMPOSITION PERCENTAGE",
                            "TRACTOR MOUNTING DESIGN FEATURE",
                            "HEADSTOCK FACEPLATE/CHUCK ATTACHMENT METHOD",
                            "EXTINGUISHING AGENT FOR WHICH DESIGNED",
                            "EXTINGUISHING AGENT DISCHARGE METHOD",
                            "HEADSTOCK SPINDLE NOSE TAPER SIZE DESIGNATOR",
                            "CHEMICAL COMPOSITION PERCENTAGE"
                        };
                var sentList = new List<KeyValuePair<string, string>>
                            {
                                new KeyValuePair<string, string>("CENTRE DISTANCE BETWEEN BOLT HOLES", "CENTRE_DISTANCE_BOLT_HOLES"),
                                new KeyValuePair<string, string>("CUM EXPOSURE MAXIMUM TEMPERATURE", "CUM_EXPOSURE_MAX_TEMPERATURE"),
                                new KeyValuePair<string, string>("BLADE CUTTING EDGE REVERSIBILITY", "BLADE_CUT_EDGE_REVERSIBILITY"),
                                new KeyValuePair<string, string>("CHEMICAL COMPOSITION PERCENTAGE", "CHEMICAL_COMPOSITIN_PERCENTAGE"),
                                new KeyValuePair<string, string>("TRACTOR MOUNTING DESIGN FEATURE", "TRACTOR_MOUNT_DESIGN_FEATURE"),
                                new KeyValuePair<string, string>("HEADSTOCK FACEPLATE/CHUCK ATTACHMENT METHOD", "HEADSTOCK_FACEPLATE_CHUCK"),
                                new KeyValuePair<string, string>("EXTINGUISHING AGENT FOR WHICH DESIGNED", "DESIGNED:EXTINGUISHING_AGENT_DESIGNED"),
                                new KeyValuePair<string, string>("EXTINGUISHING AGENT DISCHARGE METHOD", "EXTINGUISHING_AGENT_DISCHARGE"),
                                new KeyValuePair<string, string>("HEADSTOCK SPINDLE NOSE TAPER SIZE DESIGNATOR", "HEADSTOCK_SPINDLE_NOSE_TAPER"),
                                new KeyValuePair<string, string>("HEADSTOCK HOLLOW SPINDLE DRIVE CENTER FEATURE", "HEADSTOCK_HOLLOW_SPINDLE_DRIVE")
                            };
                var newmergelst = (from data in datalist1 join plnt in plntlist on data.Itemcode equals plnt.Itemcode select new { Plant = plnt.Plant, Itemcode = data.Itemcode, Materialcode = data.Materialcode, Noun = data.Noun, Modifier = data.Modifier, Characteristics = data.Characteristics, vendor = data.Vendorsuppliers, Equipment = data.Equipment, Additinal = data.Additionalinfo }).ToList();

                foreach (var mrg in newmergelst)
                {
                    var query = Query.And(Query.EQ("Noun", mrg.Noun), Query.EQ("Modifier", mrg.Modifier));
                    var nmList = _NMRepository.FindOne(query);

                    if (mrg.Characteristics != null)
                    {


                        foreach (Prosol_AttributeList pattri in mrg.Characteristics)
                        {
                           
                            if (oldList.Contains(pattri.Characteristic))
                            {
                                foreach (var charc in sentList)
                                {
                                    if (charc.Key == pattri.Characteristic)
                                    {
                                        pattri.Characteristic = charc.Value;
                                        break;
                                    }
                                }
                            }
                            else
                            {
                                if (pattri.Characteristic.Contains(" "))
                                {
                                    string temp = Regex.Replace(pattri.Characteristic, @"[^\w\d]", " ");
                                    temp = temp.Replace("  ", " ");
                                    temp = temp.Replace("   ", " ");
                                    pattri.Characteristic = temp.Replace(" ", "_");
                                  
                                }
                            }

                            row = new Dictionary<string, object>();

                            row.Add("Itemcode", mrg.Itemcode);

                            //if (mrg.Modifier == "NO MODIFIER")
                            //    row.Add("Noun & Modifier", mrg.Noun);
                            //else row.Add("Noun & Modifier", mrg.Noun + " " + mrg.Modifier);



                            //var query = ;
                            var Noun_Mod = "";
                            if (!string.IsNullOrEmpty(mrg.Noun))
                            {
                                if (!string.IsNullOrEmpty(nmList.NounDefinition))
                                {
                                    Noun_Mod = nmList.NounDefinition;
                                }
                                else
                                {
                                    Noun_Mod = mrg.Noun + " " + mrg.Modifier;
                                    if (mrg.Modifier == "NO MODIFIER")
                                        Noun_Mod = mrg.Noun;
                                    Noun_Mod = Regex.Replace(Noun_Mod, @"[^\w\d]", " ");
                                    Noun_Mod = Noun_Mod.Replace(" ", "_");
                                    Noun_Mod = Noun_Mod.Replace("__", "_");
                                    Noun_Mod = Noun_Mod.Replace("___", "_");

                                }

                            }
                            row.Add("Noun & Modifier", Noun_Mod);

                            row.Add("Characteristic", pattri.Characteristic);
                            if (!string.IsNullOrEmpty(pattri.UOM)) row.Add("Value", pattri.Value + ' ' + pattri.UOM);
                            else row.Add("Value", pattri.Value);
                            rows.Add(row);

                        }
                    }

                    if (!string.IsNullOrEmpty(mrg.Additinal))
                    {
                        row = new Dictionary<string, object>();
                        row.Add("Itemcode", mrg.Itemcode);
                        //if (mrg.Modifier == "NO MODIFIER")
                        //    row.Add("Noun & Modifier", mrg.Noun);
                        //else row.Add("Noun & Modifier", mrg.Noun + " " + mrg.Modifier);

                        var Noun_Mod = "";
                        if (!string.IsNullOrEmpty(mrg.Noun))
                        {
                            if (!string.IsNullOrEmpty(nmList.NounDefinition))
                            {
                                Noun_Mod = nmList.NounDefinition;
                            }
                            else
                            {
                                Noun_Mod = mrg.Noun + " " + mrg.Modifier;
                                if (mrg.Modifier == "NO MODIFIER")
                                    Noun_Mod = mrg.Noun;
                                Noun_Mod = Regex.Replace(Noun_Mod, @"[^\w\d]", " ");
                                Noun_Mod = Noun_Mod.Replace(" ", "_");
                                Noun_Mod = Noun_Mod.Replace("__", "_");
                                Noun_Mod = Noun_Mod.Replace("___", "_");

                            }

                        }
                        row.Add("Noun & Modifier", Noun_Mod);

                        row.Add("Characteristic", "ADDITIONAL INFORMATION");
                        row.Add("Value", mrg.Additinal);
                        rows.Add(row);
                    }
                    if(mrg.vendor!=null && mrg.vendor.Count > 0)
                    {
                        foreach(var vn in mrg.vendor)
                        {
                            if (!string.IsNullOrEmpty(vn.Name))
                            {
                                row = new Dictionary<string, object>();
                                row.Add("Itemcode", mrg.Itemcode);
                                //if (mrg.Modifier == "NO MODIFIER")
                                //    row.Add("Noun & Modifier", mrg.Noun);
                                //else row.Add("Noun & Modifier", mrg.Noun + " " + mrg.Modifier);
                                var Noun_Mod = "";
                                if (!string.IsNullOrEmpty(mrg.Noun))
                                {
                                    if (!string.IsNullOrEmpty(nmList.NounDefinition))
                                    {
                                        Noun_Mod = nmList.NounDefinition;
                                    }
                                    else
                                    {
                                        Noun_Mod = mrg.Noun + " " + mrg.Modifier;
                                        if (mrg.Modifier == "NO MODIFIER")
                                            Noun_Mod = mrg.Noun;
                                        Noun_Mod = Regex.Replace(Noun_Mod, @"[^\w\d]", " ");
                                        Noun_Mod = Noun_Mod.Replace(" ", "_");
                                        Noun_Mod = Noun_Mod.Replace("__", "_");
                                        Noun_Mod = Noun_Mod.Replace("___", "_");

                                    }

                                }
                                row.Add("Noun & Modifier", Noun_Mod);

                                row.Add("Characteristic", vn.Type);
                                row.Add("Value", vn.Name);
                                rows.Add(row);
                            }
                            if (!string.IsNullOrEmpty(vn.RefNo))
                            {
                                row = new Dictionary<string, object>();
                                row.Add("Itemcode", mrg.Itemcode);
                                //if (mrg.Modifier == "NO MODIFIER")
                                //    row.Add("Noun & Modifier", mrg.Noun);
                                //else row.Add("Noun & Modifier", mrg.Noun + " " + mrg.Modifier);

                                var Noun_Mod = "";
                                if (!string.IsNullOrEmpty(mrg.Noun))
                                {
                                    if (!string.IsNullOrEmpty(nmList.NounDefinition))
                                    {
                                        Noun_Mod = nmList.NounDefinition;
                                    }
                                    else
                                    {
                                        Noun_Mod = mrg.Noun + " " + mrg.Modifier;
                                        if (mrg.Modifier == "NO MODIFIER")
                                            Noun_Mod = mrg.Noun;
                                        Noun_Mod = Regex.Replace(Noun_Mod, @"[^\w\d]", " ");
                                        Noun_Mod = Noun_Mod.Replace(" ", "_");
                                        Noun_Mod = Noun_Mod.Replace("__", "_");
                                        Noun_Mod = Noun_Mod.Replace("___", "_");

                                    }

                                }
                                row.Add("Noun & Modifier", Noun_Mod);

                                row.Add("Characteristic", vn.Refflag);
                                row.Add("Value", vn.RefNo);
                                rows.Add(row);
                            }
                        }
                    }
                    if (mrg.Equipment != null)
                    {

                        if (!string.IsNullOrEmpty(mrg.Equipment.Name))
                        {
                            row = new Dictionary<string, object>();
                            row.Add("Itemcode", mrg.Itemcode);
                            //if (mrg.Modifier == "NO MODIFIER")
                            //    row.Add("Noun & Modifier", mrg.Noun);
                            //else row.Add("Noun & Modifier", mrg.Noun + " " + mrg.Modifier);

                            var Noun_Mod = "";
                            if (!string.IsNullOrEmpty(mrg.Noun))
                            {
                                if (!string.IsNullOrEmpty(nmList.NounDefinition))
                                {
                                    Noun_Mod = nmList.NounDefinition;
                                }
                                else
                                {
                                    Noun_Mod = mrg.Noun + " " + mrg.Modifier;
                                    if (mrg.Modifier == "NO MODIFIER")
                                        Noun_Mod = mrg.Noun;
                                    Noun_Mod = Regex.Replace(Noun_Mod, @"[^\w\d]", " ");
                                    Noun_Mod = Noun_Mod.Replace(" ", "_");
                                    Noun_Mod = Noun_Mod.Replace("__", "_");
                                    Noun_Mod = Noun_Mod.Replace("___", "_");

                                }

                            }
                            row.Add("Noun & Modifier", Noun_Mod);

                            row.Add("Characteristic", "EQUIPMENT NAME");
                            row.Add("Value", mrg.Equipment.Name);
                            rows.Add(row);

                        }
                        if (!string.IsNullOrEmpty(mrg.Equipment.Modelno))
                        {
                            row = new Dictionary<string, object>();
                            row.Add("Itemcode", mrg.Itemcode);
                            //if (mrg.Modifier == "NO MODIFIER")
                            //    row.Add("Noun & Modifier", mrg.Noun);
                            //else row.Add("Noun & Modifier", mrg.Noun + " " + mrg.Modifier);

                            var Noun_Mod = "";
                            if (!string.IsNullOrEmpty(mrg.Noun))
                            {
                                if (!string.IsNullOrEmpty(nmList.NounDefinition))
                                {
                                    Noun_Mod = nmList.NounDefinition;
                                }
                                else
                                {
                                    Noun_Mod = mrg.Noun + " " + mrg.Modifier;
                                    if (mrg.Modifier == "NO MODIFIER")
                                        Noun_Mod = mrg.Noun;
                                    Noun_Mod = Regex.Replace(Noun_Mod, @"[^\w\d]", " ");
                                    Noun_Mod = Noun_Mod.Replace(" ", "_");
                                    Noun_Mod = Noun_Mod.Replace("__", "_");
                                    Noun_Mod = Noun_Mod.Replace("___", "_");

                                }

                            }
                            row.Add("Noun & Modifier", Noun_Mod);

                            row.Add("Characteristic", "EQUIPMENT MODEL NUMBER");
                            row.Add("Value", mrg.Equipment.Modelno);
                            rows.Add(row);

                        }
                        if (!string.IsNullOrEmpty(mrg.Equipment.Manufacturer))
                        {
                            row = new Dictionary<string, object>();
                            row.Add("Itemcode", mrg.Itemcode);
                            //if (mrg.Modifier == "NO MODIFIER")
                            //    row.Add("Noun & Modifier", mrg.Noun);
                            //else row.Add("Noun & Modifier", mrg.Noun + " " + mrg.Modifier);

                            var Noun_Mod = "";
                            if (!string.IsNullOrEmpty(mrg.Noun))
                            {
                                if (!string.IsNullOrEmpty(nmList.NounDefinition))
                                {
                                    Noun_Mod = nmList.NounDefinition;
                                }
                                else
                                {
                                    Noun_Mod = mrg.Noun + " " + mrg.Modifier;
                                    if (mrg.Modifier == "NO MODIFIER")
                                        Noun_Mod = mrg.Noun;
                                    Noun_Mod = Regex.Replace(Noun_Mod, @"[^\w\d]", " ");
                                    Noun_Mod = Noun_Mod.Replace(" ", "_");
                                    Noun_Mod = Noun_Mod.Replace("__", "_");
                                    Noun_Mod = Noun_Mod.Replace("___", "_");

                                }

                            }
                            row.Add("Noun & Modifier", Noun_Mod);

                            row.Add("Characteristic", "EQUIPMENT MANUFACTURER");
                            row.Add("Value", mrg.Equipment.Manufacturer);
                            rows.Add(row);

                        }
                        if (!string.IsNullOrEmpty(mrg.Equipment.Tagno))
                        {
                            row = new Dictionary<string, object>();
                            row.Add("Itemcode", mrg.Itemcode);
                            //if (mrg.Modifier == "NO MODIFIER")
                            //    row.Add("Noun & Modifier", mrg.Noun);
                            //else row.Add("Noun & Modifier", mrg.Noun + " " + mrg.Modifier);

                            var Noun_Mod = "";
                            if (!string.IsNullOrEmpty(mrg.Noun))
                            {
                                if (!string.IsNullOrEmpty(nmList.NounDefinition))
                                {
                                    Noun_Mod = nmList.NounDefinition;
                                }
                                else
                                {
                                    Noun_Mod = mrg.Noun + " " + mrg.Modifier;
                                    if (mrg.Modifier == "NO MODIFIER")
                                        Noun_Mod = mrg.Noun;
                                    Noun_Mod = Regex.Replace(Noun_Mod, @"[^\w\d]", " ");
                                    Noun_Mod = Noun_Mod.Replace(" ", "_");
                                    Noun_Mod = Noun_Mod.Replace("__", "_");
                                    Noun_Mod = Noun_Mod.Replace("___", "_");

                                }

                            }
                            row.Add("Noun & Modifier", Noun_Mod);

                            row.Add("Characteristic", "EQUIPMENT TAG NUMBER");
                            row.Add("Value", mrg.Equipment.Tagno);
                            rows.Add(row);

                        }
                        if (!string.IsNullOrEmpty(mrg.Equipment.Serialno))
                        {
                            row = new Dictionary<string, object>();
                            row.Add("Itemcode", mrg.Itemcode);
                            //if (mrg.Modifier == "NO MODIFIER")
                            //    row.Add("Noun & Modifier", mrg.Noun);
                            //else row.Add("Noun & Modifier", mrg.Noun + " " + mrg.Modifier);

                            var nm = "";
                            var Noun_Mod = "";
                            if (!string.IsNullOrEmpty(mrg.Noun))
                            {
                                if (!string.IsNullOrEmpty(nmList.NounDefinition))
                                {
                                    Noun_Mod = nmList.NounDefinition;
                                }
                                else
                                {
                                    Noun_Mod = mrg.Noun + " " + mrg.Modifier;
                                    if (mrg.Modifier == "NO MODIFIER")
                                        Noun_Mod = mrg.Noun;
                                    Noun_Mod = Regex.Replace(Noun_Mod, @"[^\w\d]", " ");
                                    Noun_Mod = Noun_Mod.Replace(" ", "_");
                                    Noun_Mod = Noun_Mod.Replace("__", "_");
                                    Noun_Mod = Noun_Mod.Replace("___", "_");

                                }

                            }
                            row.Add("Noun & Modifier", Noun_Mod);

                            row.Add("Characteristic", "EQUIPMENT SERIAL NUMBER");
                            row.Add("Value", mrg.Equipment.Serialno);
                            rows.Add(row);

                        }
                        if (!string.IsNullOrEmpty(mrg.Equipment.Additionalinfo))
                        {
                            row = new Dictionary<string, object>();
                            row.Add("Itemcode", mrg.Itemcode);
                            //if (mrg.Modifier == "NO MODIFIER")
                            //    row.Add("Noun & Modifier", mrg.Noun);
                            //else row.Add("Noun & Modifier", mrg.Noun + " " + mrg.Modifier);

                            var Noun_Mod = "";
                            if (!string.IsNullOrEmpty(mrg.Noun))
                            {
                                if (!string.IsNullOrEmpty(nmList.NounDefinition))
                                {
                                    Noun_Mod = nmList.NounDefinition;
                                }
                                else
                                {
                                    Noun_Mod = mrg.Noun + " " + mrg.Modifier;
                                    if (mrg.Modifier == "NO MODIFIER")
                                        Noun_Mod = mrg.Noun;
                                    Noun_Mod = Regex.Replace(Noun_Mod, @"[^\w\d]", " ");
                                    Noun_Mod = Noun_Mod.Replace(" ", "_");
                                    Noun_Mod = Noun_Mod.Replace("__", "_");
                                    Noun_Mod = Noun_Mod.Replace("___", "_");

                                }

                            }
                            row.Add("Noun & Modifier", Noun_Mod);

                            row.Add("Characteristic", "EQUIPMENT ADDITIONAL INFORMATION");
                            row.Add("Value", mrg.Equipment.Additionalinfo);
                            rows.Add(row);

                        }
                    }
                }
                
            }
            return rows;
        }

        public List<Dictionary<string, object>> Delivery(string plant, string fromdate, string todate, string option)
        {
            IMongoQuery qury1, qury2, quryplnt;
            IMongoSortBy sortField = SortBy.Ascending("Noun");
            if (option == "Duplicate")
            {
                qury1 = Query.And(Query.EQ("ItemStatus", 6),Query.NE("Duplicates", BsonNull.Value), Query.NE("Materialcode", BsonNull.Value),
                    Query.NE("Materialcode", ""), Query.NE("Duplicates", ""),Query.NE("Shortdesc", ""), Query.NE("Shortdesc", BsonNull.Value));
            }
            else if (option == "Clarification")
            {
                qury1 = Query.EQ("ItemStatus", -1);
            }
            else if (option == "Unique")
            {
                qury1 = Query.And(Query.NE("Materialcode", BsonNull.Value),
                    Query.NE("Materialcode", ""), Query.EQ("ItemStatus", 6));
            }
            else if (option == "Critical")
            {
                qury1 = Query.And(Query.NE("Materialcode", BsonNull.Value),Query.NE("Materialcode", ""), Query.EQ("ItemStatus", 6), Query.NE("Shortdesc", ""), Query.NE("Shortdesc", BsonNull.Value));
            }
            else
            {
                qury1 = Query.EQ("ItemStatus", 6);
            }
            if (!string.IsNullOrEmpty(fromdate) && !string.IsNullOrEmpty(todate))
            {

                var date = DateTime.Parse(fromdate, new CultureInfo("en-US", true));
                date = DateTime.SpecifyKind(date, DateTimeKind.Utc);
                var date1 = DateTime.Parse(todate, new CultureInfo("en-US", true));
                date1 = date1.AddDays(1);
                date1 = DateTime.SpecifyKind(date1, DateTimeKind.Utc);

                if (option == "Duplicate")
                {
                    qury2 = Query.And(qury1, Query.GTE("UpdatedOn", BsonDateTime.Create(date)), Query.LTE("UpdatedOn", BsonDateTime.Create(date1)));
                }
                else if (option == "Clarification")
                {
                    qury2 = Query.And(qury1, Query.GTE("UpdatedOn", BsonDateTime.Create(date)), Query.LTE("UpdatedOn", BsonDateTime.Create(date1)));
                }
                else if (option == "Unique")
                {
                    qury2 = Query.And(qury1, Query.GTE("UpdatedOn", BsonDateTime.Create(date)), Query.LTE("UpdatedOn", BsonDateTime.Create(date1)));
                }
                else if (option == "Critical")
                {
                    qury2 = Query.And(qury1, Query.GTE("UpdatedOn", BsonDateTime.Create(date)), Query.LTE("UpdatedOn", BsonDateTime.Create(date1)));
                }
                else
                {
                    qury2 = Query.And(qury1, Query.GTE("UpdatedOn", BsonDateTime.Create(date)), Query.LTE("UpdatedOn", BsonDateTime.Create(date1)));
                }



            }
            else if (!string.IsNullOrEmpty(fromdate) && string.IsNullOrEmpty(todate))
            {
                var date = DateTime.Parse(fromdate, new CultureInfo("en-US", true));
                date = DateTime.SpecifyKind(date, DateTimeKind.Utc);
                if (option == "Duplicate")
                {
                    qury2 = Query.And(qury1, Query.GTE("UpdatedOn", BsonDateTime.Create(date)), Query.LTE("UpdatedOn", BsonDateTime.Create(DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc))));
                }
                else if (option == "Clarification")
                {
                    qury2 = Query.And(qury1, Query.GTE("UpdatedOn", BsonDateTime.Create(date)), Query.LTE("UpdatedOn", BsonDateTime.Create(DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc))));
                }
                else if (option == "Unique")
                {
                    qury2 = Query.And(qury1, Query.GTE("UpdatedOn", BsonDateTime.Create(date)), Query.LTE("UpdatedOn", BsonDateTime.Create(DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc))));
                }
                else if (option == "Critical")
                {
                    qury2 = Query.And(qury1, Query.GTE("UpdatedOn", BsonDateTime.Create(date)), Query.LTE("UpdatedOn", BsonDateTime.Create(DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc))));
                }
                else
                {
                    qury2 = Query.And(qury1, Query.GTE("UpdatedOn", BsonDateTime.Create(date)), Query.LTE("UpdatedOn", BsonDateTime.Create(DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc))));
                }


            }
            else
            {
                qury2 = qury1;

            }
            List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
            Dictionary<string, object> row;
            List<Dictionary<string, object>> rowsheader = new List<Dictionary<string, object>>();
            Dictionary<string, object> rowh;
            bool goo1;
            var mergelist1 = (dynamic)null;
            if (option == "Duplicate")
            {
                var datalist1 = _UserreportRepository.FindAll(qury2,sortField).ToList();
                var filterlist = datalist1.Where(x => x.Itemcode != x.Materialcode &&  x.Materialcode == x.Duplicates && x.Duplicates != null &&
               x.Duplicates != "").ToList();
                List<Prosol_Datamaster> SortedList = filterlist.OrderBy(o => o.Materialcode).ToList();
                foreach (var cde in SortedList)
                {
                    row = new Dictionary<string, object>();
                    row.Add("MATERIALCODE", cde.Materialcode);
                    row.Add("ITEMCODE", cde.Itemcode);
                    row.Add("LEGACY", cde.Legacy);
                    var query = Query.And(Query.EQ("Noun", cde.Noun), Query.EQ("Modifier", cde.Modifier));
                    var x = _NMRepository.FindOne(query);
                    if (x != null)
                    {
                        if (x.Formatted == 0)
                        {
                            row.Add("CATEGORY", "OEM");
                        }
                        else if (x.Formatted == 1)
                        {
                            row.Add("CATEGORY", "GENERIC");
                        }
                        else if (x.Formatted == 2)
                        {
                            row.Add("CATEGORY", "OPM");

                        }
                    }
                    else
                    {
                        row.Add("CATEGORY", "");
                    }
                    row.Add("NOUN", cde.Noun);
                    row.Add("MODIFIER", cde.Modifier);
                    row.Add("SHORT DESCRIPTION", cde.Shortdesc);
                    row.Add("UOM", cde.UOM);
                    row.Add("LONG DESCRIPTION", cde.Longdesc);
                    if (cde.RevRemarks != null)
                    {
                        row.Add("REMARKS", cde.Remarks +"REV-REMARKS: " +cde.RevRemarks);
                    }
                    else

                    {
                        row.Add("REMARKS", cde.Remarks);
                    }
                       

                    rows.Add(row);
                }
            }
            else if (option == "Clarification")
            {

                var datalist1 = _UserreportRepository.FindAll(qury2,sortField).ToList();
                foreach (var cde in datalist1)
                {

                    row = new Dictionary<string, object>();
                    row.Add("ITEMCODE", cde.Itemcode);
                    row.Add("LEGACY", cde.Legacy);
                    if (cde.RevRemarks != null)
                    {
                        row.Add("REMARKS", cde.Remarks + "REV-REMARKS: " + cde.RevRemarks);
                    }
                    else

                    {
                        row.Add("REMARKS", cde.Remarks);
                    }
                    rows.Add(row);
                }

            }
            else if (option == "Unique")
            {
                var datalist1 = _UserreportRepository.FindAll(qury2).ToList();
                var filterlist = datalist1.Where(x => x.Materialcode == x.Itemcode).ToList();
                var fList = new List<Prosol_Datamaster>();
                var CriticalList = new List<Prosol_Datamaster>();
                foreach (Prosol_Datamaster pdm in filterlist)
                {
                    if(filterlist.Count(x => x.Shortdesc == pdm.Shortdesc) == 1)
                    {
                        fList.Add(pdm);
                    }                    

                }
                List<Prosol_Datamaster> SortedList = fList.OrderBy(o => o.Noun).ToList();
                foreach (var cde in SortedList)
                {

                    row = new Dictionary<string, object>();
                    row.Add("ITEMCODE", cde.Itemcode);
                    row.Add("MATERIALCODE", cde.Materialcode);
                    row.Add("LEGACY", cde.Legacy);
                    var query = Query.And(Query.EQ("Noun", cde.Noun), Query.EQ("Modifier", cde.Modifier));
                    var x = _NMRepository.FindOne(query);
                    if (x != null)
                    {
                        if (x.Formatted == 0)
                        {
                            row.Add("CATEGORY", "OEM");
                        }
                        else if (x.Formatted == 1)
                        {
                            row.Add("CATEGORY", "GENERIC");
                        }
                        else if (x.Formatted == 2)
                        {
                            row.Add("CATEGORY", "OPM");

                        }
                    }
                    else
                    {
                        row.Add("CATEGORY", "");
                    }
                    row.Add("NOUN", cde.Noun);
                    row.Add("MODIFIER", cde.Modifier);
                    row.Add("SHORT DESCRIPTION", cde.Shortdesc);
                    row.Add("UOM", cde.UOM);
                    row.Add("LONG DESCRIPTION", cde.Longdesc);
                    if (cde.RevRemarks != null)
                    {
                        row.Add("REMARKS", cde.Remarks + "REV-REMARKS: " + cde.RevRemarks);
                    }
                    else

                    {
                        row.Add("REMARKS", cde.Remarks);
                    }
                    rows.Add(row);
                }
            }
            else if (option == "Critical")
            {
                var datalist1 = _UserreportRepository.FindAll(qury2).ToList();
                var filterlist = datalist1.Where(x => x.Materialcode == x.Itemcode).ToList();
                var fList = new List<Prosol_Datamaster>();
                var CriticalList = new List<Prosol_Datamaster>();
                foreach (Prosol_Datamaster pdm in filterlist)
                {
                    if (filterlist.Count(x => x.Shortdesc == pdm.Shortdesc) > 1)
                    {
                        fList.Add(pdm);
                    }
                    

                }
                List<Prosol_Datamaster> SortedList = fList.OrderBy(o => o.Noun).ToList();
                foreach (var cde in SortedList)
                {

                    row = new Dictionary<string, object>();
                    row.Add("ITEMCODE", cde.Itemcode);
                    row.Add("MATERIALCODE", cde.Materialcode);
                    row.Add("LEGACY", cde.Legacy);
                    var query = Query.And(Query.EQ("Noun", cde.Noun), Query.EQ("Modifier", cde.Modifier));
                    var x = _NMRepository.FindOne(query);
                    if (x != null)
                    {
                        if (x.Formatted == 0)
                        {
                            row.Add("CATEGORY", "OEM");
                        }
                        else if (x.Formatted == 1)
                        {
                            row.Add("CATEGORY", "GENERIC");
                        }
                        else if (x.Formatted == 2)
                        {
                            row.Add("CATEGORY", "OPM");

                        }
                    }
                    else
                    {
                        row.Add("CATEGORY", "");
                    }
                    row.Add("NOUN", cde.Noun);
                    row.Add("MODIFIER", cde.Modifier);
                    row.Add("SHORT DESCRIPTION", cde.Shortdesc);
                    row.Add("UOM", cde.UOM);
                    row.Add("LONG DESCRIPTION", cde.Longdesc);
                    if (cde.RevRemarks != null)
                    {
                        row.Add("REMARKS", cde.Remarks + "REV-REMARKS: " + cde.RevRemarks);
                    }
                    else

                    {
                        row.Add("REMARKS", cde.Remarks);
                    }
                    rows.Add(row);
                }
            }
            else
            {
                //  string[] flds = { "requestId", "itemId", "source", "plant", "requester", "requestedOn", "approver", "itemStatus", "approvedOn", "rejectedOn" };

                var datalist1 = _UserreportRepository.FindAll(qury2).ToList();
                quryplnt = Query.EQ("Plant", plant);
                var plntlist = _ERPInfoRepository.FindAll(quryplnt).ToList();
                mergelist1 = (from data in datalist1 join plnt in plntlist on data.Itemcode equals plnt.Itemcode orderby data.Itemcode select new { Plant = plnt.Plant, Itemcode = data.Itemcode, Materialcode = data.Materialcode, CreatedOn = data.UpdatedOn, Legacy = data.Legacy, Shortdesc = data.Shortdesc, Longdesc = data.Longdesc, Catalogue = data.Catalogue != null ? data.Catalogue.Name : "", Review = data.Review != null ? data.Review.Name : "", Release = data.Release != null ? data.Release.Name : "", Remarks = data.Remarks, RevRemarks = data.RevRemarks, RelRemarks = data.RelRemarks, RejectedBy = data.RejectedBy != null ? data.RejectedBy.Name : "", RejectedOn = data.RejectedBy != null ? data.RejectedBy.UpdatedOn : null }).ToList();
                if (mergelist1.Count == 0)
                {
                    goo1 = false;
                }
                else
                {
                    goo1 = true;
                }

                foreach (var cde in mergelist1)
                {

                    row = new Dictionary<string, object>();
                    // row.Add("Item Code", cde.Itemcode);
                    row.Add("Material Code", cde.Materialcode);
                    if (cde.CreatedOn != null)
                    {
                        DateTime date = DateTime.Parse(Convert.ToString(cde.CreatedOn));
                        row.Add("CreatedOn", date.ToString("dd/MM/yyyy"));
                    }
                    else row.Add("CreatedOn", "");
                    row.Add("Legacy", cde.Legacy);
                    row.Add("Shortdesc", cde.Shortdesc);
                    row.Add("Longdesc", cde.Longdesc);
                    row.Add("Cataloguer", cde.Catalogue.Name);
                    row.Add("QC", cde.Review.Name);
                    row.Add("QA", cde.Release.Name);

                    row.Add("Remarks", cde.Remarks);
                    row.Add("RevRemarks", cde.RevRemarks);
                    row.Add("RelRemarks", cde.RelRemarks);
                    row.Add("RejectedBy", cde.RejectedBy);
                    if (cde.RejectedOn != null)
                    {
                        DateTime date11 = DateTime.Parse(Convert.ToString(cde.RejectedOn));
                        row.Add("RejectedOn", date11.ToString("dd/MM/yyyy"));
                    }
                    else row.Add("RejectedOn", "");

                    //row.Add("RejectedOn", cde.RejectedOn);

                    // row.Add("Duplicates", cde.Duplicate);

                    if (goo1 == true)
                    {
                        row.Add("Plant", cde.Plant);
                    }
                    rows.Add(row);
                }



            }

            return rows;
        }
        //public string SAP_Upload(HttpPostedFileBase file)
        //{
        //    int cunt = 0;
        //    Stream stream = file.InputStream;
        //    IExcelDataReader reader = null;
        //    if (file.FileName.EndsWith(".xls"))
        //    {
        //        reader = ExcelReaderFactory.CreateBinaryReader(stream);
        //    }
        //    else if (file.FileName.EndsWith(".xlsx"))
        //    {
        //        reader = ExcelReaderFactory.CreateOpenXmlReader(stream);
        //    }
        //    reader.IsFirstRowAsColumnNames = true;
        //    var res = reader.AsDataSet();
        //    reader.Close();
        //    DataTable dt = res.Tables[0];
        //  string errorcodes = "";
        //    string res1 = "";
        //    var LstNM = new List<Prosol_UOM>();
        //    List<string> ItmList = new List<string>();
          

        //    foreach (DataRow dr in dt.Rows)
        //    {
        //        if (dr[0].ToString() != "" && dr[1].ToString() != "")
        //        {
        //            var query = Query.EQ("Itemcode", dr[0].ToString());
        //            var mdl = _UserreportRepository.FindOne(query);


        //            var query1 = Query.EQ("Materialcode", dr[1].ToString());
        //            var matcode = _UserreportRepository.FindOne(query1);

        //            if (string.IsNullOrEmpty(mdl.Materialcode) && matcode == null)
        //            {
        //                mdl.Materialcode = dr[1].ToString().Trim();

        //                mdl.UpdatedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
        //                _UserreportRepository.Add(mdl);
        //                var Qry1 = Query.EQ("itemId", dr[0].ToString());
        //                var req_obj = _UserrequestRepository.FindOne(Qry1);
        //                if (req_obj != null)
        //                {
        //                    req_obj.group = dr[1].ToString().Trim();
        //                    req_obj.itemStatus = "Released";
        //                    _UserrequestRepository.Add(req_obj);
        //                }
        //                ItmList.Add(dr[0].ToString());

        //                cunt++;
        //            }                    
        //            else if (!string.IsNullOrEmpty(mdl.Materialcode) && mdl.Materialcode == dr[1].ToString().Trim())
        //            {
        //                var Qry1 =Query.And( Query.EQ("itemId", dr[0].ToString()), Query.NE("itemStatus","Released"));
        //                var req_obj = _UserrequestRepository.FindOne(Qry1);
        //                if (req_obj != null)
        //                {
        //                    req_obj.group = dr[1].ToString().Trim();
        //                    req_obj.itemStatus = "Released";
        //                    _UserrequestRepository.Add(req_obj);
        //                    ItmList.Add(dr[0].ToString());
                           
        //                }
        //                cunt++;
        //            }
        //            else if (string.IsNullOrEmpty(mdl.Materialcode) && matcode != null)
        //            {
        //                errorcodes = errorcodes + dr[0].ToString() + ",";

        //                // mdl.Materialcode = matcode.Materialcode;
        //                // mdl.Duplicates = matcode.Materialcode;
        //                //_UserreportRepository.Add(mdl);
                      
        //            }
        //            //else
        //            //{

        //            //    errorcodes = errorcodes + dr[0].ToString() + ",";
        //            //}
        //        }
        //        if (errorcodes != "")
        //        {

        //            res1 = cunt + " " + "uploaded successfully\n Error codes : " + errorcodes;
        //        }
        //        else
        //        {
        //            res1 = cunt + " " + "uploaded successfully";
        //        }

        //    }
        //    if(ItmList.Count>0)
        //    send2Enduser(ItmList);

        //    return res1;

        //}
        //private string send2Enduser(List<string> ItmList)
        //{

        //    try
        //    {
        //        var Qry = Query.In("itemId", new BsonArray(ItmList.ToArray()));
        //        var deliveryLst = _UserrequestRepository.FindAll(Qry);
        //        foreach (var oneRw in deliveryLst.Select(i => new { i.requester }).Distinct())
        //        {
        //            var tbl = new DataTable();
        //            tbl.Columns.Add("RequestId");
        //            tbl.Columns.Add("Materialcode");
        //            tbl.Columns.Add("Plant");
        //            tbl.Columns.Add("Storage Location");
        //            tbl.Columns.Add("Material Type");
        //            tbl.Columns.Add("Material Group");
        //            tbl.Columns.Add("Batch Management");
        //            tbl.Columns.Add("UOM");
        //            tbl.Columns.Add("Source");

        //            foreach (var oneRw1 in deliveryLst.Where(x => x.requester == oneRw.requester))
        //            {
        //                //  if (oneRw.requester == oneRw1.requester)
        //                // {

        //                var row = tbl.NewRow();
        //                row["RequestId"] = oneRw1.itemId;
        //                row["Materialcode"] = oneRw1.group;
        //                row["Plant"] = oneRw1.plant;
        //                row["Storage Location"] = oneRw1.storage_Location;
        //                row["Material Type"] = oneRw1.Materialtype;
        //                row["Material Group"] = oneRw1.MaterialStrategicGroup;
        //                row["Batch Management"] = oneRw1.Batch;
        //                row["UOM"] = oneRw1.UOM;
        //                row["Source"] = oneRw1.source;
        //                tbl.Rows.Add(row);
        //                // }
        //                //else break;
        //            }

        //            var Qryy = Query.EQ("Userid", oneRw.requester);
        //            var Requester_Email = _UserlistRepository.FindOne(Qryy);
        //            string email_to = Requester_Email.EmailId;
        //            string subject = "Material codes release notification from PROSOL";
        //            bool val = _Emailservc.sendmail(email_to, subject, _Emailservc.getmailbody(tbl));
        //        }
        //        return "Success";
        //    }
        //    catch (Exception e)
        //    {
        //        return e.ToString();
        //    }
        //}
        public IEnumerable<Prosol_ERPInfo> Getmaterialtypedata(string Materialtype)
        {

            var query = Query.EQ("Materialtype", Materialtype);
            var get = _ERPInfoRepository.FindAll(query).ToList();
            return get;

        }
        public IEnumerable<Prosol_Datamaster> getalldata(string plant, string fromdate, string todate)
        {
            var date = DateTime.Parse(fromdate, new CultureInfo("en-US", true));
            date = DateTime.SpecifyKind(date, DateTimeKind.Utc);
            var date1 = DateTime.Parse(todate, new CultureInfo("en-US", true));
            date1 = date1.AddDays(1);
            date1 = DateTime.SpecifyKind(date1, DateTimeKind.Utc);
            var query = Query.And(Query.EQ("ItemStatus", 6), Query.GTE("UpdatedOn", BsonDateTime.Create(date)), Query.LTE("UpdatedOn", BsonDateTime.Create(date1)));
           
            var get = _UserreportRepository.FindAll(query).ToList();
            return get;

        }
        public List<Dictionary<string, object>> loadstatusdata(string[] options, string fromdate, string todate)
        {
            //  var QryLst = new List<IMongoQuery>();
          //  int[] gtoption1 = { };
            List<BsonValue> tets1 = new List<BsonValue>();
          
           
            var requestdata = new List<Prosol_Request>();
            var fields = Fields.Exclude("_id");
            var date = DateTime.Parse(fromdate, new CultureInfo("en-US", true));
            date = DateTime.SpecifyKind(date, DateTimeKind.Utc);
            var date1 = DateTime.Parse(todate, new CultureInfo("en-US", true));
            date1 = date1.AddDays(1);
            date1 = DateTime.SpecifyKind(date1, DateTimeKind.Utc);
            foreach (string x in options)
            {

                if (x == "Request")
                {
                    var query1 = Query.And(Query.EQ("itemStatus", "pending"), Query.GTE("requestedOn", BsonDateTime.Create(date)), Query.LTE("requestedOn", BsonDateTime.Create(date1)));
                    requestdata = _UserrequestRepository.FindAll(query1).ToList();
                }
                else if (x == "Approve")
                {
                    tets1.Add(0);
                   // var query = Query.EQ("ItemStatus", 0);
                   //  QryLst.Add(query);
                }
                else if (x == "Catalogue")
                {
                    //var query = Query.EQ("ItemStatus", 1);
                    //QryLst.Add(query);
                    tets1.Add(1);
                }
                else if (x == "QA")
                {
                    //var query = Query.A nd(Query.EQ("ItemStatus", 2), Query.EQ("ItemStatus", 3));
                    // QryLst.Add(query);
                    tets1.Add(2);
                    tets1.Add(3);
                }
                else if (x == "QC")
                {
                    //var query = Query.And(Query.EQ("ItemStatus", 4), Query.EQ("ItemStatus", 5));
                    //QryLst.Add(query);
                    tets1.Add(4);
                    tets1.Add(5);
                }
                else if (x == "Released")
                {
                    //var query = Query.EQ("ItemStatus", 6);
                    //QryLst.Add(query);
                    tets1.Add(6);
                }
            }
            
            var users = _UserlistRepository.FindAll().ToList();
            List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
            Dictionary<string, object> row;
            List<Dictionary<string, object>> rowsheader = new List<Dictionary<string, object>>();
            Dictionary<string, object> rowh;
            if (requestdata.Count > 0)
            {
                foreach (var code in requestdata)
                {
                    var user = users.Where(x => x.Userid == code.requester).ToList();
                    row = new Dictionary<string, object>();
                    row.Add("Itemcode", code.itemId);
                    row.Add("Material code", "");
                    row.Add("Noun", "");
                    row.Add("Modifier", "");
                    row.Add("UOM", "");
                    row.Add("Legacy", code.source);
                    row.Add("PvData", "");
                    row.Add("Shortdesc", "");
                    row.Add("Longdesc", "");
                    row.Add("Additionalinfo", "");
                    row.Add("ItemStatus", "Request");
                    row.Add("Vendor Details", "");
                    row.Add("Equipment Details", "");
                    row.Add("Requester", user[0].UserName);
                    row.Add("Req-Createdon", code.requestedOn);
                    row.Add("Cataloguer", "");
                    row.Add("Cat-Createdon", "");
                    row.Add("Reviewer", "");
                    row.Add("Rev-Createdon", "");
                    row.Add("Releaser", "");
                    row.Add("Rel-Createdon", "");
                    row.Add("RejectedBy", "");
                    row.Add("RejectedOn", "");

                    row.Add("Cat.Remarks", "");
                    row.Add("Rev.Remarks", "");
                    row.Add("Rel.Remarks", "");
                    row.Add("Plant", "");
                    rows.Add(row);
                }
            }
            bool goo;
            var mergelist = (dynamic)null;


            if (tets1.Count() > 0)
            {
                var query2 = Query.In("ItemStatus", tets1.ToArray());
                var query3 = Query.And(query2, Query.GTE("UpdatedOn", BsonDateTime.Create(date)), Query.LTE("UpdatedOn", BsonDateTime.Create(date1)));
                var datalist = _UserreportRepository.FindAll(fields, query3).ToList();

                //  mergelist = datalist;
                mergelist = (from data in datalist select new { Itemcode = data.Itemcode, Materialcode = data.Materialcode, Noun = data.Noun, Modifier = data.Modifier, UOM = data.UOM, Legacy = data.Legacy, Longdesc = data.Longdesc, Legacy2 = data.Legacy2, Manufacturer = getmfr(data), Equipment = getequip(data), /*Partno = getpartno(data),*/ Shortdesc = data.Shortdesc, Characteristics = data.Characteristics, Catalogue = data.Catalogue, Review = data.Review, Release = data.Release, ItemStatus = data.ItemStatus, RejectedBy = data.RejectedBy, Remarks = data.Remarks, RevRemarks = data.RevRemarks, RelRemarks = data.RelRemarks, Additionalinfo = data.Additionalinfo }).ToList();
                // mergelist = (from data in datalist join nm in NM_master on data.Noun equals nm.Noun where data.Modifier == nm.Modifier select new { Itemcode = data.Itemcode, Formatted = nm.Formatted, Materialcode = data.Materialcode, Noun = data.Noun, Modifier = data.Modifier, Legacy = data.Legacy, Longdesc = data.Longdesc, Legacy2 = data.Legacy2, Manufacturer = getmfr(data), Equipment = getequip(data), /*Partno = getpartno(data),*/ Shortdesc = data.Shortdesc, Characteristics = data.Characteristics, Catalogue = data.Catalogue, Review = data.Review, Release = data.Release, ItemStatus = data.ItemStatus, RejectedBy = data.RejectedBy, Remarks = data.Remarks, soureurl = data.Soureurl }).ToList();
                goo = false;

                int flg = 0;
                foreach (var code in mergelist)
                {
                    row = new Dictionary<string, object>();
                    row.Add("Itemcode", code.Itemcode);
                    row.Add("Material code", code.Materialcode);

                    if (code.Noun != null && code.Noun != "")
                        row.Add("Noun", code.Noun);
                    else row.Add("Noun", "");

                    if (code.Modifier != null && code.Modifier != "")
                        row.Add("Modifier", code.Modifier);
                    else row.Add("Modifier", "");

                    if (code.UOM != null && code.UOM != "")
                        row.Add("UOM", code.UOM);
                    else row.Add("UOM", "");

                    if (code.Legacy != null && code.Legacy != "")
                        row.Add("Legacy", code.Legacy);
                    else row.Add("Legacy", "");

                    if (code.Legacy2 != null && code.Legacy2 != "")
                        row.Add("PvData", code.Legacy2);
                    else row.Add("PvData", "");

                    if (code.Shortdesc != null && code.Shortdesc != "")
                        row.Add("Shortdesc", code.Shortdesc);
                    else row.Add("Shortdesc", "");

                    if (code.Longdesc != null && code.Longdesc != "")
                        row.Add("Longdesc", code.Longdesc);
                    else row.Add("Longdesc", "");

                    if (code.Additionalinfo != null && code.Additionalinfo != "")
                        row.Add("Additionalinfo", code.Additionalinfo);
                    else row.Add("Additionalinfo", "");

                    if (code.ItemStatus == 0 || code.ItemStatus == 1)
                        row.Add("ItemStatus", "Catalogue");
                    else if (code.ItemStatus == 2 || code.ItemStatus == 3)
                        row.Add("ItemStatus", "QC");
                    else if (code.ItemStatus == 4 || code.ItemStatus == 5)
                        row.Add("ItemStatus", "QA");
                    else if (code.ItemStatus == 6)
                        row.Add("ItemStatus", "Released");
                    else if (code.ItemStatus == -1)
                        row.Add("ItemStatus", "Clarification");
                    else row.Add("ItemStatus", "");

                    if (code.Manufacturer != null && code.Manufacturer != "")

                        row.Add("Vendor Details", code.Manufacturer);
                    else row.Add("Vendor Details", "");

                    if (code.Equipment != null && code.Equipment != "")
                        row.Add("Equipment Details", code.Equipment);
                    else row.Add("Equipment Details", "");
                    if (code.Catalogue != null)
                    {
                        row.Add("Cataloguer", code.Catalogue.Name);
                        if (code.Catalogue.UpdatedOn != null)
                        {
                            row.Add("Cat-Createdon", code.Catalogue.UpdatedOn);
                        }
                        else
                            row.Add("Cat-Createdon", "");
                    }
                    else
                    {
                        row.Add("Cataloguer", "");
                        row.Add("Cat-Createdon", "");
                    }



                    if (code.Review != null)
                    {
                        row.Add("Reviewer", code.Review.Name);
                        if (code.Review.UpdatedOn != null)
                        {
                            row.Add("Rev-Createdon", code.Review.UpdatedOn);
                        }
                        else
                            row.Add("Rev-Createdon", "");

                    }
                    else
                    {
                        row.Add("Reviewer", "");
                        row.Add("Rev-Createdon", "");
                    }


                    if (code.Release != null)
                    {
                        row.Add("Releaser", code.Release.Name);
                        if (code.Release.UpdatedOn != null)
                        {
                            row.Add("Rel-Createdon", code.Release.UpdatedOn);
                        }
                        else
                            row.Add("Rel-Createdon", "");

                    }
                    else
                    {
                        row.Add("Releaser", "");
                        row.Add("Rel-Createdon", "");
                    }


                    if (code.RejectedBy != null)
                    {
                        row.Add("RejectedBy", code.RejectedBy.Name);
                        if (code.RejectedBy.UpdatedOn != null)
                        {
                            row.Add("RejectedOn", code.RejectedBy.UpdatedOn);
                        }
                        else
                            row.Add("RejectedOn", "");

                    }
                    else
                    {
                        row.Add("RejectedBy", "");
                        row.Add("RejectedOn", "");
                    }
                    if (code.Remarks != null)
                    {
                        row.Add("Cat.Remarks", code.Remarks);
                    }
                    else
                        row.Add("Cat.Remarks", "");

                    if (code.RevRemarks != null)
                    {
                        row.Add("Rev.Remarks", code.RevRemarks);
                    }
                    else
                        row.Add("Rev.Remarks", "");

                    if (code.RelRemarks != null)
                    {
                        row.Add("Rel.Remarks", code.RelRemarks);
                    }
                    else
                        row.Add("Rel.Remarks", "");

                    if (goo == true)
                    {
                        if (code.Plant != null)
                            row.Add("Plant", code.Plant);
                        else row.Add("Plant", "");
                    }

                    if (code.Characteristics != null)
                    {
                        int i = 1;
                        foreach (var at in code.Characteristics)
                        {
                            row.Add("Attribute" + i, at.Characteristic);
                            row.Add("Value" + i, at.Value);
                            row.Add("UOM" + i, at.UOM);
                            // row.Add("Source" + i, at.Source);
                            //  row.Add("SourceUrl" + i, at.SourceUrl);
                            i++;
                        }
                    }
                    rows.Add(row);
                }
            }
            return rows;
        }
        public List<Prosol_ERPLog> geterplogs(string code)
        {
            var Qry1 = Query.Or(Query.EQ("Itemcode", code), (Query.EQ("Materialcode", code)));
            var Result = _ERPLogRepository.FindAll(Qry1).ToList();
            return Result;
        }

        private string RepeatedValue(string cat)
        {
            //BEARING,BALL,TYPE: SELF - ALIGNING,DESIGNATION: 2311 K,INSIDE DIAMETER:55 MM,OUTSIDE DIAMETER:120 MM,


            string constr = "", tmpStr = "";
            string[] tmpArr = cat.Split(',');
            int inc = 0;
            foreach (string str1 in tmpArr)
            {
                if (str1.Contains(':'))
                {
                    string[] strplt = str1.Split(':');
                    tmpArr[inc] = strplt[1];
                }
                if (inc < (tmpArr.Length - 1))
                    tmpStr = tmpStr + tmpArr[inc] + ",";

                inc++;
            }

            string[] repp = tmpStr.Split(' ', ',', ';');
            foreach (string str in repp)
            {

                int flg = 0;
                foreach (string str1 in repp)
                {
                    if (str == str1)
                    {
                        if (flg == 1)
                        {
                            string[] forCheck = constr.Split(',');
                            if (!forCheck.Contains(str))
                                constr = constr + str + ",";
                            //  constr = constr.TrimStart(',').TrimEnd(':');
                        }
                        flg = 1;
                    }

                }
            }

            return constr;
        }
        public List<Dictionary<string, object>> DownloadVertical(List<Prosol_Datamaster> datalist)
        {
            List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
            Dictionary<string, object> row;
            List<Dictionary<string, object>> rowsheader = new List<Dictionary<string, object>>();

            foreach (var code in datalist)
            {
                var Charateristics = code.Characteristics;
                if (!string.IsNullOrEmpty(code.Noun) && !string.IsNullOrEmpty(code.Modifier))
                {
                    var QR = Query.And(Query.EQ("Noun", code.Noun), Query.EQ("Modifier", code.Modifier));
                    var mm = _charRepository.FindAll(QR).ToList();
                    var nm = mm.OrderBy(x => x.Squence).ToList();
                    if (nm.Count > 0)
                    {
                        string NMUnspsc = "";
                        var uns = Query.And(Query.EQ("Noun", code.Noun), (Query.EQ("Modifier", code.Modifier)));
                        var unspc = _unspsclistRepository.FindOne(uns);
                        if (unspc != null)
                        {
                            if (!String.IsNullOrEmpty(unspc.Commodity))
                                NMUnspsc = unspc.Commodity;
                            else NMUnspsc = unspc.Class;
                        }




                        foreach (var nm1 in nm)
                        {
                            if (Charateristics != null && Charateristics.Count > 0)
                            {

                                // foreach (var at in Charateristics)
                                // {

                                if (nm1.Noun == code.Noun && nm1.Modifier == code.Modifier && !string.IsNullOrEmpty(nm1.Characteristic))
                                {
                                    var at = code.Characteristics.Where(x => x.Characteristic == nm1.Characteristic).ToList();
                                    if (at.Count > 0)
                                    {
                                        row = new Dictionary<string, object>();

                                        row.Add("Itemcode", code.Itemcode);
                                        row.Add("S-Legacy", code.Legacy);
                                        row.Add("L-Legacy", code.Legacy2);
                                        row.Add("Noun", code.Noun);
                                        row.Add("Modifier", code.Modifier);
                                        row.Add("Attribute", nm1.Characteristic);
                                        row.Add("Value", at[0].Value);
                                        row.Add("Combine", at[0].Combine);
                                        row.Add("UOM", at[0].UOM);
                                        row.Add("Mandatory", nm1.Mandatory);
                                        row.Add("Sequence", nm1.Squence);
                                        row.Add("Additionalinfo", code.Additionalinfo);
                                        row.Add("Unspsc", code.Unspsc);
                                        row.Add("Remarks", code.Remarks);
                                        row.Add("QC-Remarks", code.RevRemarks);
                                        row.Add("MissingValue", code.MissingValue);
                                        if (code.Catalogue != null)
                                        {
                                            if (code.Catalogue.Name != null)
                                            {
                                                row.Add("Cataloguer", code.Catalogue.Name);
                                            }
                                        }
                                        else
                                            row.Add("Cataloguer", "");
                                        if (code.Review != null)
                                        {
                                            if (code.Review.Name != null)
                                            {
                                                row.Add("QC", code.Review.Name);
                                            }
                                        }
                                        else
                                            row.Add("QC", "");
                                        if (code.ItemStatus == 0)
                                        {
                                            row.Add("ItemStatus", "Catalogue Pending");
                                        }
                                        else if (code.ItemStatus == 1)
                                        {
                                            row.Add("ItemStatus", "Catalogue Saved");
                                        }
                                        else if (code.ItemStatus == 2)
                                        {
                                            row.Add("ItemStatus", "QC Pending");
                                        }
                                        else if (code.ItemStatus == 3)
                                        {
                                            row.Add("ItemStatus", "QC Saved");
                                        }
                                        else if (code.ItemStatus >= 4)
                                        {
                                            row.Add("ItemStatus", "Released");
                                        }
                                        row.Add("URL", code.Soureurl);
                                        row.Add("Status", code.Specification);
                                        if (code.Equipment != null)
                                        {
                                            row.Add("EQ_Name", code.Equipment.Name);
                                            row.Add("EQ_Name_s", code.Equipment.ENS);
                                            row.Add("EQ_Manf", code.Equipment.Manufacturer);
                                            row.Add("EQ_MNo", code.Equipment.Modelno);
                                            row.Add("EQ_MNo_s", code.Equipment.ENS);
                                            row.Add("EQ_TNo", code.Equipment.Tagno);
                                            row.Add("EQ_SNo", code.Equipment.Serialno);
                                            row.Add("EQ_Add", code.Equipment.Additionalinfo);
                                        }
                                        else
                                        {
                                            row.Add("EQ_Name", "");
                                            row.Add("EQ_Name_s", "");
                                            row.Add("EQ_Manf", "");
                                            row.Add("EQ_MNo", "");
                                            row.Add("EQ_MNo_s", "");
                                            row.Add("EQ_TNo", "");
                                            row.Add("EQ_SNo", "");
                                            row.Add("EQ_Add", "");
                                        }
                                        row.Add("OLD_MATERIALCODE", code.exMaterialcode);

                                        rows.Add(row);
                                        //break;
                                    }
                                    else
                                    {
                                        row = new Dictionary<string, object>();
                                        //row.Add("Created On", code.CreatedOn);
                                        row.Add("Itemcode", code.Itemcode);
                                        row.Add("S-Legacy", code.Legacy);
                                        row.Add("L-Legacy", code.Legacy2);
                                        row.Add("Noun", code.Noun);
                                        row.Add("Modifier", code.Modifier);
                                        row.Add("Attribute", nm1.Characteristic);
                                        row.Add("Value", "");
                                        row.Add("Combine", "");
                                        row.Add("UOM", "");
                                        row.Add("Mandatory", nm1.Mandatory);
                                        row.Add("Sequence", nm1.Squence);
                                        row.Add("Additionalinfo", code.Additionalinfo);
                                        row.Add("Unspsc", code.Unspsc);
                                        row.Add("Remarks", code.Remarks);
                                        row.Add("QC-Remarks", code.RevRemarks);
                                        row.Add("MissingValue", code.MissingValue);
                                        if (code.Catalogue != null)
                                        {
                                            if (code.Catalogue.Name != null)
                                            {
                                                row.Add("Cataloguer", code.Catalogue.Name);
                                            }
                                        }
                                        else
                                            row.Add("Cataloguer", "");
                                        if (code.Review != null)
                                        {
                                            if (code.Review.Name != null)
                                            {
                                                row.Add("QC", code.Review.Name);
                                            }
                                        }
                                        else
                                            row.Add("QC", "");
                                        if (code.ItemStatus == 0)
                                        {
                                            row.Add("ItemStatus", "Catalogue Pending");
                                        }
                                        else if (code.ItemStatus == 1)
                                        {
                                            row.Add("ItemStatus", "Catalogue Saved");
                                        }
                                        else if (code.ItemStatus == 2)
                                        {
                                            row.Add("ItemStatus", "QC Pending");
                                        }
                                        else if (code.ItemStatus == 3)
                                        {
                                            row.Add("ItemStatus", "QC Saved");
                                        }
                                        else if (code.ItemStatus >= 4)
                                        {
                                            row.Add("ItemStatus", "Released");
                                        }
                                        row.Add("URL", code.Soureurl);
                                        row.Add("Status", code.Specification);
                                        if (code.Equipment != null)
                                        {
                                            row.Add("EQ_Name", code.Equipment.Name);
                                            row.Add("EQ_Name_s", code.Equipment.ENS);
                                            row.Add("EQ_Manf", code.Equipment.Manufacturer);
                                            row.Add("EQ_MNo", code.Equipment.Modelno);
                                            row.Add("EQ_MNo_s", code.Equipment.ENS);
                                            row.Add("EQ_TNo", code.Equipment.Tagno);
                                            row.Add("EQ_SNo", code.Equipment.Serialno);
                                            row.Add("EQ_Add", code.Equipment.Additionalinfo);
                                        }
                                        else
                                        {
                                            row.Add("EQ_Name", "");
                                            row.Add("EQ_Name_s", "");
                                            row.Add("EQ_Manf", "");
                                            row.Add("EQ_MNo", "");
                                            row.Add("EQ_MNo_s", "");
                                            row.Add("EQ_TNo", "");
                                            row.Add("EQ_SNo", "");
                                            row.Add("EQ_Add", "");
                                        }
                                        row.Add("OLD_MATERIALCODE", code.exMaterialcode);

                                        rows.Add(row);
                                    }
                                }

                                // }
                            }
                            else
                            {

                                row = new Dictionary<string, object>();
                                //row.Add("Created On", code.CreatedOn);
                                row.Add("Itemcode", code.Itemcode);
                                row.Add("S-Legacy", code.Legacy);
                                row.Add("L-Legacy", code.Legacy2);
                                row.Add("Noun", code.Noun);
                                row.Add("Modifier", code.Modifier);
                                row.Add("Attribute", nm1.Characteristic);
                                row.Add("Value", "");
                                row.Add("Combine", "");
                                row.Add("UOM", "");
                                row.Add("Mandatory", nm1.Mandatory);
                                row.Add("Sequence", nm1.Squence);
                                row.Add("Additionalinfo", code.Additionalinfo);
                                row.Add("Unspsc", code.Unspsc);
                                row.Add("Remarks", code.Remarks);
                                row.Add("QC-Remarks", code.RevRemarks);
                                row.Add("MissingValue", code.MissingValue);
                                if (code.Catalogue != null)
                                {
                                    if (code.Catalogue.Name != null)
                                    {
                                        row.Add("Cataloguer", code.Catalogue.Name);
                                    }
                                }
                                else
                                    row.Add("Cataloguer", "");
                                if (code.Review != null)
                                {
                                    if (code.Review.Name != null)
                                    {
                                        row.Add("QC", code.Review.Name);
                                    }
                                }
                                else
                                    row.Add("QC", "");
                                if (code.ItemStatus == 0)
                                {
                                    row.Add("ItemStatus", "Catalogue Pending");
                                }
                                else if (code.ItemStatus == 1)
                                {
                                    row.Add("ItemStatus", "Catalogue Saved");
                                }
                                else if (code.ItemStatus == 2)
                                {
                                    row.Add("ItemStatus", "QC Pending");
                                }
                                else if (code.ItemStatus == 3)
                                {
                                    row.Add("ItemStatus", "QC Saved");
                                }
                                else if (code.ItemStatus >= 4)
                                {
                                    row.Add("ItemStatus", "Released");
                                }
                                row.Add("URL", code.Soureurl);
                                row.Add("Status", code.Specification);
                                if (code.Equipment != null)
                                {
                                    row.Add("EQ_Name", code.Equipment.Name);
                                    row.Add("EQ_Name_s", code.Equipment.ENS);
                                    row.Add("EQ_Manf", code.Equipment.Manufacturer);
                                    row.Add("EQ_MNo", code.Equipment.Modelno);
                                    row.Add("EQ_MNo_s", code.Equipment.ENS);
                                    row.Add("EQ_TNo", code.Equipment.Tagno);
                                    row.Add("EQ_SNo", code.Equipment.Serialno);
                                    row.Add("EQ_Add", code.Equipment.Additionalinfo);
                                }
                                else
                                {
                                    row.Add("EQ_Name", "");
                                    row.Add("EQ_Name_s", "");
                                    row.Add("EQ_Manf", "");
                                    row.Add("EQ_MNo", "");
                                    row.Add("EQ_MNo_s", "");
                                    row.Add("EQ_TNo", "");
                                    row.Add("EQ_SNo", "");
                                    row.Add("EQ_Add", "");
                                }
                                row.Add("OLD_MATERIALCODE", code.exMaterialcode);
                                rows.Add(row);
                            }

                        }

                    }
                    else
                    {
                        row = new Dictionary<string, object>();
                        //row.Add("Created On", code.CreatedOn);
                        row.Add("Itemcode", code.Itemcode);
                        row.Add("S-Legacy", code.Legacy);
                        row.Add("L-Legacy", code.Legacy2);
                        row.Add("Noun", code.Noun);
                        row.Add("Modifier", code.Modifier);
                        row.Add("Attribute", "");
                        row.Add("Value", "");
                        row.Add("Combine", "");
                        row.Add("UOM", "");
                        row.Add("Mandatory", "");
                        row.Add("Sequence", "");
                        row.Add("Additionalinfo", code.Additionalinfo);
                        row.Add("Unspsc", code.Unspsc);
                        row.Add("Remarks", code.Remarks);
                        row.Add("QC-Remarks", code.RevRemarks);
                        row.Add("MissingValue", code.MissingValue);
                        if (code.Catalogue != null)
                        {
                            if (code.Catalogue.Name != null)
                            {
                                row.Add("Cataloguer", code.Catalogue.Name);
                            }
                        }
                        else
                            row.Add("Cataloguer", "");
                        if (code.Review != null)
                        {
                            if (code.Review.Name != null)
                            {
                                row.Add("QC", code.Review.Name);
                            }
                        }
                        else
                            row.Add("QC", "");
                        if (code.ItemStatus == 0)
                        {
                            row.Add("ItemStatus", "Catalogue Pending");
                        }
                        else if (code.ItemStatus == 1)
                        {
                            row.Add("ItemStatus", "Catalogue Saved");
                        }
                        else if (code.ItemStatus == 2)
                        {
                            row.Add("ItemStatus", "QC Pending");
                        }
                        else if (code.ItemStatus == 3)
                        {
                            row.Add("ItemStatus", "QC Saved");
                        }
                        else if (code.ItemStatus >= 4)
                        {
                            row.Add("ItemStatus", "Released");
                        }
                        row.Add("URL", code.Soureurl);
                        row.Add("Status", code.Specification);
                        if (code.Equipment != null)
                        {
                            row.Add("EQ_Name", code.Equipment.Name);
                            row.Add("EQ_Name_s", code.Equipment.ENS);
                            row.Add("EQ_Manf", code.Equipment.Manufacturer);
                            row.Add("EQ_MNo", code.Equipment.Modelno);
                            row.Add("EQ_MNo_s", code.Equipment.ENS);
                            row.Add("EQ_TNo", code.Equipment.Tagno);
                            row.Add("EQ_SNo", code.Equipment.Serialno);
                            row.Add("EQ_Add", code.Equipment.Additionalinfo);
                        }
                        else
                        {
                            row.Add("EQ_Name", "");
                            row.Add("EQ_Name_s", "");
                            row.Add("EQ_Manf", "");
                            row.Add("EQ_MNo", "");
                            row.Add("EQ_MNo_s", "");
                            row.Add("EQ_TNo", "");
                            row.Add("EQ_SNo", "");
                            row.Add("EQ_Add", "");
                        }
                        row.Add("OLD_MATERIALCODE", code.exMaterialcode);
                        rows.Add(row);
                    }
                }
                else
                {
                    row = new Dictionary<string, object>();
                    //row.Add("Created On", code.CreatedOn);
                    row.Add("Itemcode", code.Itemcode);
                    row.Add("S-Legacy", code.Legacy);
                    row.Add("L-Legacy", code.Legacy2);
                    row.Add("Noun", code.Noun);
                    row.Add("Modifier", code.Modifier);
                    row.Add("Attribute", "");
                    row.Add("Value", "");
                    row.Add("Combine", "");
                    row.Add("UOM", "");
                    row.Add("Mandatory", "");
                    row.Add("Sequence", "");
                    row.Add("Additionalinfo", code.Additionalinfo);
                    row.Add("Unspsc", code.Unspsc);
                    row.Add("Remarks", code.Remarks);
                    row.Add("QC-Remarks", code.RevRemarks);
                    row.Add("MissingValue", code.MissingValue);
                    if (code.Catalogue != null)
                    {
                        if (code.Catalogue.Name != null)
                        {
                            row.Add("Cataloguer", code.Catalogue.Name);
                        }
                    }
                    else
                        row.Add("Cataloguer", "");
                    if (code.Review != null)
                    {
                        if (code.Review.Name != null)
                        {
                            row.Add("QC", code.Review.Name);
                        }
                    }
                    else
                        row.Add("QC", "");
                    if (code.ItemStatus == 0)
                    {
                        row.Add("ItemStatus", "Catalogue Pending");
                    }
                    else if (code.ItemStatus == 1)
                    {
                        row.Add("ItemStatus", "Catalogue Saved");
                    }
                    else if (code.ItemStatus == 2)
                    {
                        row.Add("ItemStatus", "QC Pending");
                    }
                    else if (code.ItemStatus == 3)
                    {
                        row.Add("ItemStatus", "QC Saved");
                    }
                    else if (code.ItemStatus >= 4)
                    {
                        row.Add("ItemStatus", "Released");
                    }
                    row.Add("URL", code.Soureurl);
                    row.Add("Status", code.Specification);
                    if (code.Equipment != null)
                    {
                        row.Add("EQ_Name", code.Equipment.Name);
                        row.Add("EQ_Name_s", code.Equipment.ENS);
                        row.Add("EQ_Manf", code.Equipment.Manufacturer);
                        row.Add("EQ_MNo", code.Equipment.Modelno);
                        row.Add("EQ_MNo_s", code.Equipment.ENS);
                        row.Add("EQ_TNo", code.Equipment.Tagno);
                        row.Add("EQ_SNo", code.Equipment.Serialno);
                        row.Add("EQ_Add", code.Equipment.Additionalinfo);
                    }
                    else
                    {
                        row.Add("EQ_Name", "");
                        row.Add("EQ_Name_s", "");
                        row.Add("EQ_Manf", "");
                        row.Add("EQ_MNo", "");
                        row.Add("EQ_MNo_s", "");
                        row.Add("EQ_TNo", "");
                        row.Add("EQ_SNo", "");
                        row.Add("EQ_Add", "");
                    }
                    row.Add("OLD_MATERIALCODE", code.exMaterialcode);
                    rows.Add(row);
                }
            }

            return rows;
        }
        public List<Dictionary<string, object>> DownloadVendorVertical(List<Prosol_Datamaster> datalist)
        {
            List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
            Dictionary<string, object> row;
            List<Dictionary<string, object>> rowsheader = new List<Dictionary<string, object>>();

            foreach (var code in datalist)
            {
                int M = 0, s = 0, flg = 0;
                row = new Dictionary<string, object>();
                row.Add("Itemcode", code.Itemcode);

                if (code.Vendorsuppliers != null && code.Vendorsuppliers.Count > 0)
                {
                    foreach (var at in code.Vendorsuppliers)
                    {

                        //if (at.Type == "MANUFACTURER")
                        //{
                        row.Add("LABEL_" + M, at.Type);
                        row.Add("NAME_" + M, at.Name);
                        row.Add("Flag_" + M, at.Refflag);
                        row.Add("No_" + M, at.RefNo);
                        row.Add("S_" + M, at.s);
                        row.Add("L_" + M, at.l);
                        M++;
                        //    rows.Add(row);
                        flg = 1;

                        //   }
                        //else if (at.Type == "SUPPLIER")
                        //{
                        //    row.Add("SUP_NAME_" + s, at.Name);
                        //    row.Add("SUP_Flag_" + s, at.Refflag);
                        //    row.Add("SUP_No_" + s, at.RefNo);
                        //    row.Add("SUP_S_" + s, at.s);
                        //    row.Add("SUP_L_" + s, at.l);
                        //    s++;
                        //}else if(!string.IsNullOrEmpty(at.RefNo))
                        //{
                        //    row.Add("MFR_NAME_" + M, "");
                        //    row.Add("MFR_Flag_" + M, at.Refflag);
                        //    row.Add("MFR_No_" + M, at.RefNo);
                        //    row.Add("MFR_S_" + M, at.s);
                        //    row.Add("MFR_L_" + M, at.l);
                        //    M++;
                        //}


                    }
                    rows.Add(row);


                }
                if (flg == 0)
                {
                    row.Add("LABEL_" + M, "");
                    row.Add("NAME_" + M, "");
                    row.Add("Flag_" + M, "");
                    row.Add("No_" + M, "");
                    row.Add("S_" + M, "");
                    row.Add("L_" + M, "");
                    rows.Add(row);

                }
            }

            return rows;
        }
    }
}
