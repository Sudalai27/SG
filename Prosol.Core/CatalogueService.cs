using Excel;
using MongoDB.Bson;
using MongoDB.Driver;
using MongoDB.Driver.Builders;
using Prosol.Core.Interface;
using Prosol.Core.Model;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Web;

namespace Prosol.Core
{
    public class CatalogueService : ICatalogue
    {

        private readonly IRepository<Prosol_Vendor> _VendorRepository;
        private readonly IRepository<Prosol_Datamaster> _DatamasterRepository;
        private readonly IRepository<Prosol_Sequence> _SequenceRepository;
        private readonly IRepository<Prosol_UOMSettings> _UOMRepository;
        private readonly IRepository<Prosol_NounModifiers> _nounModifierRepository;
        private readonly IRepository<Prosol_Users> _usersRepository;
        private readonly IRepository<Prosol_Abbrevate> _abbreivateRepository;
        private readonly IRepository<Prosol_ERPInfo> _erpRepository;
        private readonly IRepository<Prosol_Plants> _PlanttRepository;
        private readonly IRepository<Prosol_Attachment> _attchmentRepository;
        private readonly IRepository<Prosol_Charateristics> _CharacteristicRepository;
        private readonly IRepository<Prosol_UOMMODEL> _uomlistRepository;
        private readonly IRepository<Prosol_Attribute> _attributeRepository;
        private readonly IRepository<Prosol_UOM> _uomRepository;
        private readonly IRepository<Prosol_Logic> _logicRepository;
        private readonly IRepository<Prosol_Request> _ProsolRequest;
        private readonly I_ItemRequest _ItemRequestService;
        private readonly IEmailSettings _Emailservc;
        private readonly IRepository<Prosol_Vendortype> _VendortypeRepository;
        private readonly IRepository<Prosol_Reftype> _ReftypeRepository;
        private readonly IRepository<Prosol_HSNModel> _HSNlistRepository;
        private readonly IRepository<Prosol_UNSPSC> _unspsclistRepository;
        private readonly IRepository<Prosol_ERPLog> _erplogRepository;
        private readonly IRepository<Prosol_AttributesGroup> _AttrgrpRepository;
        private readonly INounModifier _NounModifiService;

        public CatalogueService(IRepository<Prosol_Vendor> vendorRepository,
            IRepository<Prosol_Datamaster> datamasterRepository,
            IRepository<Prosol_Sequence> seqRepository,
            IRepository<Prosol_UOMSettings> UOMRepository,
            IRepository<Prosol_NounModifiers> nounModifierRepository,
            IRepository<Prosol_Users> usersRepository,
            IRepository<Prosol_Abbrevate> abbreivateRepository,
            IRepository<Prosol_ERPInfo> erpRepository,
            IRepository<Prosol_Attachment> attchmentRepository,
            IRepository<Prosol_Plants> PlantRepository,
            IRepository<Prosol_Charateristics> attributesRepository,
            IRepository<Prosol_UOMMODEL> uomlistRepository,
            IRepository<Prosol_Attribute> attributeRepository,
            IRepository<Prosol_UOM> uomRepository,
              IRepository<Prosol_HSNModel> HSNModel,
            IRepository<Prosol_Logic> logicRepository,
             IRepository<Prosol_Reftype> ReftypeRepository,
              IRepository<Prosol_UNSPSC> unspsclistRepository,
               IRepository<Prosol_ERPLog> erplogRepository,
            IRepository<Prosol_Request> ProsolRequest, IEmailSettings Emailservc, I_ItemRequest ItemRequestService, IRepository<Prosol_Vendortype> VendortypeRepository,
            INounModifier NMservice, IRepository<Prosol_AttributesGroup> AttrgrpRepository)
        {

            this._HSNlistRepository = HSNModel;
            this._VendorRepository = vendorRepository;
            this._DatamasterRepository = datamasterRepository;
            this._SequenceRepository = seqRepository;
            this._UOMRepository = UOMRepository;
            this._nounModifierRepository = nounModifierRepository;
            this._usersRepository = usersRepository;
            this._abbreivateRepository = abbreivateRepository;
            this._erpRepository = erpRepository;
            this._attchmentRepository = attchmentRepository;
            this._PlanttRepository = PlantRepository;
            this._CharacteristicRepository = attributesRepository;
            this._uomlistRepository = uomlistRepository;
            this._attributeRepository = attributeRepository;
            this._uomRepository = uomRepository;
            this._logicRepository = logicRepository;
            this._ProsolRequest = ProsolRequest;
            this._Emailservc = Emailservc;
            this._ItemRequestService = ItemRequestService;
            this._VendortypeRepository = VendortypeRepository;
            this._ReftypeRepository = ReftypeRepository;
            this._unspsclistRepository = unspsclistRepository;
            this._erplogRepository = erplogRepository;
            this._AttrgrpRepository = AttrgrpRepository;
            _NounModifiService = NMservice;
        }
        //public virtual int BulkData(HttpPostedFileBase file)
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

        //    // **update vendoesupplier in datamaster**

        //    //foreach (DataRow dr in dt.Rows)
        //    //{
        //    //    List<Vendorsuppliers> lvs = new List<Vendorsuppliers>();
        //    //    string str = dr[0].ToString();
        //    //    string str2 = dr[1].ToString();
        //    //    string str3 = dr[3].ToString();
        //    //    var qy = Query.And(Query.EQ("Materialcode", dr[0].ToString()), Query.EQ("ItemStatus", 0));

        //    //    var ress = _DatamasterRepository.FindOne(qy);


        //    //    if (ress != null)
        //    //    {

        //    //        int cou = 1;
        //    //        for (int rr = 1; rr <= 5; rr = rr + 2)
        //    //        {
        //    //            if (dr[rr].ToString() != "" & dr[rr].ToString() != null)
        //    //            {
        //    //                Vendorsuppliers vs = new Vendorsuppliers();
        //    //                vs.slno = cou;
        //    //                vs.Code = "";
        //    //                vs.Name = dr[rr + 1].ToString().Trim().ToUpper();
        //    //                vs.Type = "SUPPLIER";
        //    //                vs.RefNo = dr[rr].ToString().Trim().ToUpper();
        //    //                vs.RefNoDup = null;
        //    //                vs.Refflag = "SUPPLIER PART NUMBER";
        //    //                vs.s = 0;
        //    //                vs.l = 1;
        //    //                vs.shortmfr = null;
        //    //                lvs.Add(vs);
        //    //                cou++;
        //    //            }
        //    //        }
        //    //        ress.Vendorsuppliers = lvs;
        //    //        _DatamasterRepository.Add(ress);
        //    //    }

        //    //}

        //    //var query = Query.EQ("Description", "Short_OEM");
        //    //var query = Query.EQ("Description", "Long");
        //    //var sort = SortBy.Ascending("Seq").Ascending("Description");
        //    //var seqList = _SequenceRepository.FindAll(query, sort).ToList();
        //    //var UOMSet = _UOMsettingRepository.FindOne();
        //    //var AbbrList = _AbbrevateRepository.FindAll();

        //    //foreach (DataRow drw in dt.Rows)
        //    //{
        //    //    if (drw[0].ToString() != "")
        //    //    {
        //    //        var Qry = Query.EQ("Materialcode", drw[0].ToString());
        //    //        var ress = _DatamasterRepository.FindOne(Qry);
        //    //        if (ress != null)
        //    //        {
        //    //            if (ress.Vendorsuppliers != null)
        //    //            {
        //    //                foreach (Vendorsuppliers slm in ress.Vendorsuppliers)
        //    //                {
        //    //                    if (slm.Refflag == "DRAWING & POSITION NUMBER")
        //    //                    {
        //    //                        slm.Refflag = drw[1].ToString();
        //    //                        slm.RefNo = drw[2].ToString();

        //    //                    }

        //    //                }

        //    //            }

        //    //            var Lst = checkDuplicate(ress);
        //    //            if (Lst != null && Lst.Count > 1)
        //    //            {
        //    //                foreach (Prosol_Datamaster dd in Lst)
        //    //                {

        //    //                    dd.Duplicates = ress.Itemcode;
        //    //                    _DatamasterRepository.Add(dd);

        //    //                }
        //    //            }

        //    //            var mdl = new Equipments();
        //    //            mdl.Name = drw[1].ToString();
        //    //            mdl.Modelno = drw[2].ToString();
        //    //            mdl.Tagno = drw[3].ToString();
        //    //            mdl.Serialno = drw[4].ToString();
        //    //            mdl.Additionalinfo = drw[5].ToString();
        //    //            mdl.Manufacturer = drw[6].ToString();

        //    //            ress.Equipment = mdl;

        //    //            var ress = new Prosol_Datamaster();
        //    //            ress.Itemcode = drw[0].ToString();
        //    //            ress.Shortdesc = drw[1].ToString();
        //    //            ress.Longdesc = drw[2].ToString();
        //    //            ress.Legacy = drw[3].ToString();
        //    //            ress.Itemcode = drw[1].ToString();
        //    //            ress.Modifier = drw[2].ToString();
        //    //            ress.Additionalinfo = drw[1].ToString();
        //    //            var userobj = new Prosol_UpdatedBy();
        //    //            var qry = Query.EQ("UserName", drw[6].ToString());
        //    //            var userdetails = _usersRepository.FindOne(qry);
        //    //            upd.UpdatedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
        //    //            ress.Catalogue = upd;
        //    //            ress.Review = upd;
        //    //            ress.Release = upd;

        //    //            ress.ItemStatus = 4;
        //    //            ress.Shortdesc = ShortDesc(ress, seqList, UOMSet, AbbrList);
        //    //            ress.Longdesc = LongDesc(ress, seqList, UOMSet);
        //    //            ress.CreatedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);

        //    //            var lmd = new Prosol_ERPInfo();
        //    //            lmd.Itemcode = drw[0].ToString();
        //    //            lmd.Plant = "CP";
        //    //            lmd.Plant_ = "Saudi Chemical Plant";
        //    //            _erpRepository.Add(lmd);

        //    //            if (ress.Equipment != null && ress.Equipment.Modelno != "")
        //    //            {
        //    //                ress.Equipment.Modelno = drw[1].ToString();
        //    //            }
        //    //            ress.Duplicates = drw[1].ToString();
        //    //            _DatamasterRepository.Add(ress);
        //    //            cunt++;

        //    //            // }
        //    //        }

        //    //    }
        //    //}
        //    //var qry = Query.And(Query.NE("Duplicates", BsonNull.Value), Query.NE("Duplicates", ""));
        //    //var ListObj = _DatamasterRepository.FindAll().ToList();

        //    //foreach (Prosol_Datamaster ress in ListObj)
        //    //{
        //    //    var qy = Query.EQ("Itemcode", ress.Itemcode);
        //    //    var obj = _erpRepository.FindOne(qy);
        //    //    if (obj == null)
        //    //    {
        //    //        obj.Itemcode = ress.Itemcode;
        //    //        obj.Plant = "CP";
        //    //        obj.Plant_ = "Advanced Petrochemical Company";
        //    //        _erpRepository.Add(obj);

        //    //    }

        //    //    if (ress.Noun != null && ress.Modifier != "" && ress.Noun != "" && ress.Modifier != null)
        //    //    {
        //    //        if (ress.Vendorsuppliers != null)
        //    //        {
        //    //            foreach (Vendorsuppliers mdl in ress.Vendorsuppliers)
        //    //            {
        //    //                if (mdl.RefNo != null && mdl.RefNo != "")
        //    //                    mdl.RefNoDup = Regex.Replace(mdl.RefNo, @"[^\w\d]", "");
        //    //            }
        //    //            _DatamasterRepository.Add(ress);
        //    //        }

        //    //        var Lst = checkDuplicate(ress);
        //    //        if (Lst != null && Lst.Count > 1)
        //    //        {
        //    //            foreach (Prosol_Datamaster dd in Lst)
        //    //            {

        //    //                dd.Duplicates = ress.Itemcode;
        //    //                _DatamasterRepository.Add(dd);

        //    //            }
        //    //        }
        //    //    }



        //    //    cunt++;
        //    //}

        //    return cunt;

        //}
        public virtual string BulkData(HttpPostedFileBase file)
        {
            var item = new List<string>();
            string err = "";
            try
            {
                int cunt = 0;
                Prosol_Datamaster pd = new Prosol_Datamaster();
                Prosol_UpdatedBy userobj = new Prosol_UpdatedBy();
                Stream stream = file.InputStream;
                IExcelDataReader reader = null;
                if (file.FileName.EndsWith(".xls"))
                {
                    reader = ExcelReaderFactory.CreateBinaryReader(stream);
                }
                else if (file.FileName.EndsWith(".xlsx"))
                {
                    reader = ExcelReaderFactory.CreateOpenXmlReader(stream);
                }
                reader.IsFirstRowAsColumnNames = true;
                var res = reader.AsDataSet();
                reader.Close();
                DataTable dt = res.Tables[0];

                string[] columns = { "ITEMCODE", "S-LEGACY", "L-LEGACY", "NOUN", "MODIFIER", "ATTRIBUTE", "VALUE", "UOM", "MANDATORY", "SEQUENCE", "ADDITIONALINFO", "UNSPSC", "REMARKS", "QC-REMARKS", "MISSINGVALUE", "CATALOGUER", "QC", "ITEMSTATUS", "EQ_NAME", "EQ_NAME_S", "EQ_MANF", "EQ_MNO", "EQ_MNO_S", "EQ_TNO", "EQ_SNO", "EQ_ADD", "URL", "STATUS", "OLD_MATERIALCODE" };
                string[] vencolumns = { "ITEMCODE", "LABEL", "NAME", "FLAG", "NO", "S", "L" };
                //      string[] status = { "Standardized", "Enriched", "Enriched-0", "No Match", "Mis Match" };

                if (dt.Rows.Count > 0)
                {


                    // DataView view = new DataView(dt);
                    // DataTable distinctValues = view.ToTable(true, "Itemcode");


                    foreach (DataColumn d in dt.Columns)
                    {
                        if (columns.Contains(d.ColumnName.ToUpper()) == false)
                        {

                            return d.ColumnName + " is invalid columns name,please use below columns names:-  Itemcode , s-Legacy , L-Legacy,	Noun ,	Modifier ,	Attribute ,	Value ,	UOM ,	Mandatory ,Sequence,	Additionalinfo ,	Unspsc , Remarks ,	QC-Remarks ,	MissingValue ,	Cataloguer ,	QC, Itemstatus ,EQ_NAME,EQ_NAME_S,EQ_MANF,EQ_MNO,EQ_MNO_S,EQ_TNO,EQ_SNO,EQ_ADD,URL,STATUS,OLD_MATERIALCODE";


                        }

                    }


                    var mdl3 = _uomRepository.FindAll().ToArray();
                    var qry = Query.NE("UOMList", BsonNull.Value);
                    var mdl4 = _attributeRepository.FindAll(qry).ToArray();
                    string itemcode = "";
                    foreach (DataRow drw in dt.Rows)
                    {
                        if (itemcode != drw[0].ToString() && !string.IsNullOrEmpty(drw[0].ToString()) && !item.Contains(drw[0].ToString()))
                        {
                            List<String> charlist = new List<String>();
                            itemcode = drw[0].ToString();
                            var ress = new Prosol_Datamaster();
                            var attrList = new List<Prosol_AttributeList>();
                            var query1 = Query.And(Query.EQ("Itemcode", drw[0].ToString()));
                            var mdl1 = _DatamasterRepository.FindOne(query1);
                            if (mdl1 != null)
                            {

                                if (!string.IsNullOrEmpty(drw["Noun"].ToString()) && !string.IsNullOrEmpty(drw["Modifier"].ToString()) && !string.IsNullOrEmpty(drw["Attribute"].ToString()))
                                {
                                    var query2 = Query.And(Query.EQ("Noun", drw["Noun"].ToString()), Query.EQ("Modifier", drw["Modifier"].ToString()));
                                    var mdl2 = _CharacteristicRepository.FindAll(query2).ToList();
                                    if (mdl2 == null || mdl2.Count == 0)
                                    {
                                        return itemcode + " : Noun: " + drw["Noun"].ToString() + " Modifier: " + drw["Modifier"].ToString() + " are not available in the Dictionary";
                                    }


                                    attrList = (from DataRow drw1 in dt.Rows
                                                where drw1["Itemcode"].ToString() == drw[0].ToString()
                                                select new Prosol_AttributeList()
                                                {
                                                    Characteristic = drw1["Attribute"].ToString(),
                                                    Value = drw1["Value"].ToString(),
                                                    UOM = drw1["UOM"].ToString(),
                                                    //  Mandatory = drw1["Mandatory"].ToString(),
                                                    Squence = Convert.ToInt16(drw1["Sequence"]),
                                                    ShortSquence = Convert.ToInt16(drw1["Sequence"])
                                                }).OrderBy(x => x.ShortSquence).ToList();

                                    if (mdl2.Count != attrList.Count)
                                    {
                                        return itemcode + " : Characteristics is MisMatch with Dictionary";
                                    }

                                    foreach (var x in attrList)
                                    {
                                        if (string.IsNullOrEmpty(x.Value) && !string.IsNullOrEmpty(x.UOM))
                                        {
                                            x.UOM = "";
                                        }
                                        if (mdl2.Any(g => g.Characteristic == x.Characteristic) == false)
                                        {
                                            return itemcode + " : Characteristic: " + x.Characteristic + " is not available in the Dictionary";
                                        }
                                        if (x.Value.Length > 40)
                                        {
                                            return itemcode + " : Characteristic: " + x.Characteristic + " Value:" + x.Value + " is exceeded of 40 chars limit";
                                        }
                                        if (!String.IsNullOrEmpty(x.UOM) && (mdl3.Any(g => g.Unitname == x.UOM) == false))
                                        {
                                            return itemcode + " : Characteristic: " + x.Characteristic + "; Value:" + x.Value + "; UOM :" + x.UOM + " is not exist in the master, please add it";
                                        }
                                        if (charlist.Any(str => str.Equals(x.Characteristic)))
                                        {
                                            return itemcode + " : Characteristic: " + x.Characteristic + " is Duplicate";
                                        }

                                        if (!String.IsNullOrEmpty(x.UOM))
                                        {
                                            var q = mdl3.Where(g => g.Unitname == x.UOM).ToList();
                                            if (mdl4.Any(g => g.UOMList.Contains(Convert.ToString(q[0]._id))) == false)
                                            {
                                                return itemcode + ": UOM :" + x.UOM + " is not linked with  Characteristic: " + x.Characteristic + " in the Attribute master, please add it";
                                            }

                                        }
                                        charlist.Add(x.Characteristic);
                                    }
                                }
                                if (!string.IsNullOrEmpty(drw["Noun"].ToString()))
                                    mdl1.Noun = drw["Noun"].ToString();
                                if (!string.IsNullOrEmpty(drw["Modifier"].ToString()))
                                    mdl1.Modifier = drw["Modifier"].ToString();
                                mdl1.Characteristics = attrList;
                                if (!string.IsNullOrEmpty(drw["Additionalinfo"].ToString()))
                                    mdl1.Additionalinfo = drw["Additionalinfo"].ToString();
                                if (!string.IsNullOrEmpty(drw["Unspsc"].ToString()))
                                    mdl1.Unspsc = drw["Unspsc"].ToString();
                                if (!string.IsNullOrEmpty(drw["Remarks"].ToString()))
                                    mdl1.Remarks = drw["Remarks"].ToString();
                                if (!string.IsNullOrEmpty(drw["QC-Remarks"].ToString()))
                                    mdl1.RevRemarks = drw["QC-Remarks"].ToString();
                                mdl1.Equipment = new Equipments();
                                if (!string.IsNullOrEmpty(drw["EQ_Name"].ToString()))
                                    mdl1.Equipment.Name = drw["EQ_Name"].ToString();
                                if (!string.IsNullOrEmpty(drw["EQ_Name_s"].ToString()))
                                    mdl1.Equipment.ENS = !string.IsNullOrEmpty((drw["EQ_Name_s"].ToString())) ? Convert.ToInt16(drw["EQ_Name_s"].ToString()) : 0;
                                if (!string.IsNullOrEmpty(drw["EQ_Manf"].ToString()))
                                    mdl1.Equipment.Manufacturer = drw["EQ_Manf"].ToString();
                                if (!string.IsNullOrEmpty(drw["EQ_MNo"].ToString()))
                                    mdl1.Equipment.Modelno = drw["EQ_MNo"].ToString();
                                if (!string.IsNullOrEmpty(drw["EQ_MNo_s"].ToString()))
                                    mdl1.Equipment.EMS = !string.IsNullOrEmpty((drw["EQ_MNo_s"].ToString())) ? Convert.ToInt16(drw["EQ_MNo_s"].ToString()) : 0;
                                if (!string.IsNullOrEmpty(drw["EQ_TNo"].ToString()))
                                    mdl1.Equipment.Tagno = drw["EQ_TNo"].ToString();
                                if (!string.IsNullOrEmpty(drw["EQ_SNo"].ToString()))
                                    mdl1.Equipment.Serialno = drw["EQ_SNo"].ToString();
                                if (!string.IsNullOrEmpty(drw["EQ_Add"].ToString()))
                                    mdl1.Equipment.Additionalinfo = drw["EQ_Add"].ToString();
                                if (!string.IsNullOrEmpty(drw["URL"].ToString()))
                                    mdl1.Soureurl = drw["URL"].ToString();
                                if (!string.IsNullOrEmpty(drw["STATUS"].ToString()))
                                    mdl1.Specification = drw["STATUS"].ToString();
                                if (!string.IsNullOrEmpty(drw["OLD_MATERIALCODE"].ToString()))
                                    mdl1.exMaterialcode = drw["OLD_MATERIALCODE"].ToString();

                                if (mdl1.ItemStatus == 2 || mdl1.ItemStatus == 3)
                                {
                                    mdl1.ItemStatus = 3;
                                }
                                else if ((mdl1.ItemStatus >= 4) && string.IsNullOrEmpty(mdl1.category))
                                {
                                    mdl1.ItemStatus = 6;
                                }
                                else if (mdl1.ItemStatus == 0 || mdl1.ItemStatus == 1)
                                {
                                    mdl1.ItemStatus = 1;
                                }

                                mdl1.UpdatedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
                                _DatamasterRepository.Add(mdl1);

                                cunt++;
                                item.Add(mdl1.Itemcode);

                            }
                            else
                            {
                                return "Itemcode:- " + itemcode + " not available in database, Please import this item in File=>Import";
                            }
                        }

                    }
                }

                DataTable dt1 = res.Tables[1];
                if (dt1.Rows.Count > 0)
                {

                    foreach (DataColumn d in dt1.Columns)
                    {
                        string c = "";
                        if (d.ColumnName.ToUpper() == "ITEMCODE")
                        {
                            c = d.ColumnName.ToUpper();
                        }
                        else
                        {
                            c = d.ColumnName.ToUpper().Remove(d.ColumnName.IndexOf("_"));
                        }

                        if (!vencolumns.Contains(c))
                        {

                            return d.ColumnName + " is invalid columns name,please use below columns names:-  ITEMCODE,LABEL_, NAME_, FLAG_,NO_,S_,L_";

                        }

                    }
                    foreach (DataRow drw1 in dt1.Rows)
                    {

                        var query1 = Query.And(Query.EQ("Itemcode", drw1[0].ToString()));
                        var mdl1 = _DatamasterRepository.FindOne(query1);
                        var query2 = Query.And(Query.EQ("Noun", mdl1.Noun), Query.EQ("Modifier", mdl1.Modifier));
                        var mdl2 = _nounModifierRepository.FindOne(query2);


                        if (mdl1 != null)
                        {
                            err = mdl1.Itemcode;
                            int flg = 0; int inc = 0, sup = 0;
                            //if (mdl1.Vendorsuppliers != null && mdl1.Vendorsuppliers.Count > 0)
                            //{

                            //    foreach (var v in mdl1.Vendorsuppliers)
                            //    {

                            //        if (!string.IsNullOrEmpty(drw1["NAME_" + inc].ToString()) || !string.IsNullOrEmpty(drw1["NO_" + inc].ToString()))
                            //        {
                            //            v.Type = drw1["LABEL_" + inc].ToString();
                            //            v.Name = drw1["NAME_" + inc].ToString();
                            //            v.Refflag = drw1["FLAG_" + inc].ToString();
                            //            v.RefNo = drw1["NO_" + inc].ToString();
                            //            v.s = Convert.ToInt16(drw1["S_" + inc]);
                            //            v.l = Convert.ToInt16(drw1["L_" + inc]);
                            //        }
                            //        inc++;



                            //    }
                            //    while (dt1.Columns.Contains("NAME_" + inc) && (!string.IsNullOrEmpty(drw1["NAME_" + inc].ToString()) || !string.IsNullOrEmpty(drw1["NO_" + inc].ToString())))
                            //    {
                            //        var v = new Vendorsuppliers();
                            //        v.Type = drw1["LABEL_" + inc].ToString();
                            //        v.Name = drw1["NAME_" + inc].ToString();
                            //        v.Refflag = drw1["FLAG_" + inc].ToString();
                            //        v.RefNo = drw1["NO_" + inc].ToString();
                            //        v.s = Convert.ToInt16(drw1["S_" + inc]);
                            //        v.l = Convert.ToInt16(drw1["L_" + inc]);
                            //        inc++;
                            //        mdl1.Vendorsuppliers.Add(v);
                            //    }
                            //}
                            //else
                            //{
                            mdl1.Vendorsuppliers = new List<Vendorsuppliers>();
                            while (dt1.Columns.Contains("NAME_" + inc) && (!string.IsNullOrEmpty(drw1["NAME_" + inc].ToString()) || !string.IsNullOrEmpty(drw1["NO_" + inc].ToString())))
                            {

                                var v = new Vendorsuppliers();
                                v.Type = drw1["LABEL_" + inc].ToString();
                                v.Name = drw1["NAME_" + inc].ToString();
                                v.Refflag = drw1["FLAG_" + inc].ToString();
                                v.RefNo = drw1["NO_" + inc].ToString();
                                v.s = Convert.ToInt16(drw1["S_" + inc]);
                                v.l = Convert.ToInt16(drw1["L_" + inc]);
                                mdl1.Vendorsuppliers.Add(v);
                                inc++;
                            }
                            //  }

                            if (mdl1.Vendorsuppliers != null)
                            {
                                foreach (var v in mdl1.Vendorsuppliers)
                                {
                                    if (!string.IsNullOrEmpty(v.Name))
                                    {
                                        var q = Query.EQ("Name", v.Name);
                                        var m = _VendorRepository.FindOne(q);
                                        if (m == null)
                                        {
                                            return "Itemcode:- " + mdl1.Itemcode + " Please add Vendor in VendorMaster " + v.Name;
                                        }
                                    }

                                }
                            }

                            if ((mdl2.Formatted == 0 || mdl2.Formatted == 2))
                            {
                                int ven = 0;
                                if (mdl1.Vendorsuppliers != null)
                                {
                                    foreach (var v in mdl1.Vendorsuppliers)
                                    {
                                        if (v.s == 1)
                                        {
                                            ven = 1;
                                        }

                                    }
                                }
                                if (ven == 0)
                                {
                                    return "Itemcode:- " + mdl1.Itemcode + " Please Check OPM,OEM Vendor";

                                }
                            }

                            _DatamasterRepository.Add(mdl1);
                            // cunt++;
                        }


                    }
                }

                return cunt + " item(s) uploaded successfully";
            }
            catch (Exception e)
            {
                return err + ':' + e.ToString();
            }
        }

        //public virtual int BulkAttribute(HttpPostedFileBase file)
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
        //    foreach (DataRow drw in dt.Rows)
        //    {
        //        if (!string.IsNullOrEmpty(drw[0].ToString()) && !string.IsNullOrEmpty(drw[1].ToString()))
        //        {


        //            var query = Query.And(Query.EQ("Itemcode", drw[0].ToString()), Query.EQ("category", BsonNull.Value));
        //            var vn = _DatamasterRepository.FindOne(query);
        //            if (vn != null)
        //            {
        //                if (vn.ItemStatus >= 5)
        //                {
        //                    vn.ItemStatus = 2;
        //                    vn.Rework = "rel";
        //                    vn.Remarks = vn.Remarks + " " + drw[1].ToString();
        //                }
        //                else if (vn.ItemStatus == 2 || vn.ItemStatus == 3)
        //                {
        //                    vn.ItemStatus = 0;
        //                    vn.Reworkcat = "rev";
        //                    vn.Remarks = vn.Remarks + " " + drw[1].ToString();
        //                }


        //                var rs = _DatamasterRepository.Add(vn);
        //                cunt++;

        //            }
        //        }


        //    }
        //    //DataTable resTbl = dt.AsEnumerable().GroupBy(x => x.Field<string>("Itemcode")).Select(x => x.First()).CopyToDataTable();
        //    //foreach (DataRow dr in resTbl.Rows)
        //    //{


        //    //    if (dr[0].ToString() != "")
        //    //    {

        //    //        var attrList = new List<Prosol_AttributeList>();

        //    //        attrList = (from DataRow drw in dt.Rows
        //    //                    where drw["Itemcode"].ToString() == dr[0].ToString()


        //    //                    select new Prosol_AttributeList()
        //    //                    {


        //    //                        Characteristic = drw["CHARACTERISTIC"].ToString(),
        //    //                        Value = drw["VALUES"].ToString(),
        //    //                        UOM = drw["UNIT"].ToString()
        //    //                    }).ToList();


        //    //        var query = Query.EQ("Itemcode", dr[0].ToString());
        //    //        var mdl = _DatamasterRepository.FindOne(query);
        //    //        if (mdl != null)
        //    //        {
        //    //            var l = new List<Prosol_AttributeList>();
        //    //            foreach (Prosol_AttributeList v in attrList)
        //    //            {
        //    //                var m = new Prosol_AttributeList();
        //    //                var d = Query.And(Query.EQ("Noun", mdl.Noun), Query.EQ("Modifier", mdl.Modifier), Query.EQ("Characteristic", v.Characteristic));
        //    //                var m1 = _CharacteristicRepository.FindOne(d);

        //    //                m.Characteristic = v.Characteristic;
        //    //                m.Value = v.Value;
        //    //                m.UOM = v.UOM;
        //    //                m.ShortSquence = m1.ShortSquence;
        //    //                m.Squence = m1.Squence;

        //    //                l.Add(m);


        //    //            }
        //    //            mdl.Characteristics = l;
        //    //            _DatamasterRepository.Add(mdl);
        //    //            cunt++;
        //    //        }

        //    //    }
        //    //}

        //    return cunt;

        //}



        //public virtual int BulkVendor(HttpPostedFileBase file)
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

        //    //     DataTable resTbl = dt.AsEnumerable().GroupBy(x => x.Field<string>("materialcode")).Select(x => x.First()).CopyToDataTable();

        //    //  var LstNM = new List<Prosol_Datamaster>();
        //    foreach (DataRow dr in dt.Rows)
        //    {
        //        if (dr[0].ToString() != "")
        //        {

        //            //var attrList = new List<Vendorsuppliers>();
        //            //attrList = (from DataRow drw in dt.Rows
        //            //            where drw["materialcode"].ToString() == dr[0].ToString()
        //            //            select new Vendorsuppliers()
        //            //            {
        //            //                Type = drw["Vendor Type"].ToString(),
        //            //                Name = drw["Name"].ToString(),
        //            //                Refflag = drw["Ref Flag"].ToString(),
        //            //                RefNo = drw["Ref No"].ToString(),
        //            //                RefNoDup = drw["Ref No"] != null ? Regex.Replace(drw["Ref No"].ToString(), @"[^\w\d]", "") : "",
        //            //                s = Convert.ToInt16(drw["S"]),
        //            //                l = Convert.ToInt16(drw["L"])
        //            //            }).ToList();

        //            var query = Query.EQ("Itemcode", dr[0].ToString());
        //            var mdl = _DatamasterRepository.FindOne(query);
        //            if (mdl != null && string.IsNullOrEmpty(mdl.category))
        //            {
        //                mdl.ItemStatus = -1;
        //                if(!string.IsNullOrEmpty(dr[1].ToString()))
        //                {mdl.Remarks= dr[1].ToString();}
        //                if (!string.IsNullOrEmpty(dr[2].ToString()))
        //                { mdl.RevRemarks = dr[2].ToString();}
        //                mdl.UpdatedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
        //                _DatamasterRepository.Add(mdl);
        //                cunt++;
        //            }

        //        }
        //    }

        //    return cunt;

        //}

        public virtual int BulkAttribute(HttpPostedFileBase file)
        {
            int cunt = 0;
            Stream stream = file.InputStream;
            IExcelDataReader reader = null;
            if (file.FileName.EndsWith(".xls"))
            {
                reader = ExcelReaderFactory.CreateBinaryReader(stream);
            }
            else if (file.FileName.EndsWith(".xlsx"))
            {
                reader = ExcelReaderFactory.CreateOpenXmlReader(stream);
            }
            reader.IsFirstRowAsColumnNames = true;
            var res = reader.AsDataSet();
            reader.Close();
            DataTable dt = res.Tables[0];
            foreach (DataRow drw in dt.Rows)
            {
                if (drw[3] != null && drw[3].ToString() != "")
                {

                    var ress = new Prosol_Abbrevate();
                    var query = Query.EQ("Value", drw[2].ToString());
                    var mdl = _abbreivateRepository.FindOne(query);
                    if (mdl == null)
                    {
                        ress.Value = drw[2].ToString();
                        ress.Abbrevated = drw[3].ToString();
                        _abbreivateRepository.Add(ress);
                    }
                }


            }
            DataTable resTbl = dt.AsEnumerable().GroupBy(x => x.Field<string>("Itemcode")).Select(x => x.First()).CopyToDataTable();
            foreach (DataRow dr in resTbl.Rows)
            {


                if (dr[0].ToString() != "")
                {

                    var attrList = new List<Prosol_AttributeList>();

                    attrList = (from DataRow drw in dt.Rows
                                where drw["Itemcode"].ToString() == dr[0].ToString()


                                select new Prosol_AttributeList()
                                {


                                    Characteristic = drw["CHARACTERISTIC"].ToString(),
                                    Value = drw["VALUES"].ToString(),
                                    UOM = drw["UNIT"].ToString(),
                                    SourceUrl = drw["SourceUrl"].ToString(),
                                    Source = drw["Source"].ToString(),
                                    Combine = Convert.ToInt32(drw["Combine"].ToString())
                                }).ToList();


                    var query = Query.EQ("Itemcode", dr[0].ToString());
                    var mdl = _DatamasterRepository.FindOne(query);
                    if (mdl != null)
                    {
                        var l = new List<Prosol_AttributeList>();
                        foreach (Prosol_AttributeList v in attrList)
                        {
                            var m = new Prosol_AttributeList();
                            //var d = Query.And(Query.EQ("Noun", mdl.Noun), Query.EQ("Modifier", mdl.Modifier), Query.EQ("Characteristic", v.Characteristic));
                            //var m1 = _CharacteristicRepository.FindOne(d);

                            m.Characteristic = v.Characteristic;
                            m.Value = v.Value;
                            m.UOM = v.UOM;
                            m.ShortSquence = 0;
                            m.Squence = 0;
                            m.Source = v.Source;
                            m.SourceUrl = v.SourceUrl;
                            m.Combine = v.Combine;
                            l.Add(m);


                        }
                        mdl.Characteristics = l;
                        mdl.Soureurl = attrList[0].SourceUrl;
                        var res1 = _DatamasterRepository.Add(mdl);
                        if (!res1)
                        {

                        }
                        cunt++;
                    }

                }

            }

            return cunt;

        }
        public virtual int BulkVendor(HttpPostedFileBase file)
        {
            int cunt = 0;
            Stream stream = file.InputStream;
            IExcelDataReader reader = null;
            if (file.FileName.EndsWith(".xls"))
            {
                reader = ExcelReaderFactory.CreateBinaryReader(stream);
            }
            else if (file.FileName.EndsWith(".xlsx"))
            {
                reader = ExcelReaderFactory.CreateOpenXmlReader(stream);
            }
            reader.IsFirstRowAsColumnNames = true;
            var res = reader.AsDataSet();
            reader.Close();
            DataTable dt1 = res.Tables[0];

            //DataTable resTbl = dt1.AsEnumerable().GroupBy(x => x.Field<string>("Itemcode")).Select(x => x.First()).CopyToDataTable();

            //var LstNM = new List<Prosol_Datamaster>();
            foreach (DataRow drw1 in dt1.Rows)
            {

                var query1 = Query.And(Query.EQ("Itemcode", drw1[0].ToString()));
                var mdl1 = _DatamasterRepository.FindOne(query1);

                if (mdl1 != null)
                {
                    int flg = 0; int inc = 0, sup = 0;
                    if (mdl1.Vendorsuppliers != null && mdl1.Vendorsuppliers.Count > 0)
                    {

                        foreach (var v in mdl1.Vendorsuppliers)
                        {

                            //if (!string.IsNullOrEmpty(drw1["NAME_" + inc].ToString()) || !string.IsNullOrEmpty(drw1["NO_" + inc].ToString()))
                            //{
                            v.Type = drw1["LABEL_" + inc].ToString();
                            v.Name = drw1["NAME_" + inc].ToString();
                            v.Refflag = drw1["FLAG_" + inc].ToString();
                            v.RefNo = drw1["NO_" + inc].ToString();
                            v.s = 1;
                            v.l = 1;
                            //   }
                            inc++;


                        }
                        while (dt1.Columns.Contains("NAME_" + inc) && (!string.IsNullOrEmpty(drw1["NAME_" + inc].ToString()) || !string.IsNullOrEmpty(drw1["NO_" + inc].ToString()) || !string.IsNullOrEmpty(drw1["FLAG_" + inc].ToString())))
                        {
                            var v = new Vendorsuppliers();
                            v.Type = drw1["LABEL_" + inc].ToString();
                            v.Name = drw1["NAME_" + inc].ToString();
                            v.Refflag = drw1["FLAG_" + inc].ToString();
                            v.RefNo = drw1["NO_" + inc].ToString();
                            //v.s = Convert.ToInt16(drw1["S_" + inc]);
                            //v.l = Convert.ToInt16(drw1["L_" + inc]);
                            v.s = 1;
                            v.l = 1;
                            inc++;
                            mdl1.Vendorsuppliers.Add(v);
                        }
                    }
                    else
                    {
                        while (dt1.Columns.Contains("NAME_" + inc) && (!string.IsNullOrEmpty(drw1["NAME_" + inc].ToString()) || !string.IsNullOrEmpty(drw1["NO_" + inc].ToString())))
                        {
                            mdl1.Vendorsuppliers = new List<Vendorsuppliers>();
                            var v = new Vendorsuppliers();
                            v.Type = drw1["LABEL_" + inc].ToString();
                            v.Name = drw1["NAME_" + inc].ToString();
                            v.Refflag = drw1["FLAG_" + inc].ToString();
                            v.RefNo = drw1["NO_" + inc].ToString();
                            //v.s = Convert.ToInt16(drw1["S_" + inc]);
                            //v.l = Convert.ToInt16(drw1["L_" + inc]);
                            v.s = 1;
                            v.l = 1;
                            mdl1.Vendorsuppliers.Add(v);
                            inc++;
                        }
                    }
                }

                //if (mdl1.Vendorsuppliers != null)
                //{
                //    foreach (var v in mdl1.Vendorsuppliers)
                //    {
                //        if (!string.IsNullOrEmpty(v.Name))
                //        {
                //            var q = Query.EQ("Name", v.Name);
                //            var m = _VendorRepository.FindOne(q);
                //            if (m == null)
                //            {
                //                return "Itemcode:- " + mdl1.Itemcode + " Please add Vendor in VendorMaster " + v.Name;
                //            }
                //        }

                //    }
                //}

                //if ((mdl2.Formatted == 0 || mdl2.Formatted == 2))
                //{
                //    int ven = 0;
                //    if (mdl1.Vendorsuppliers != null)
                //    {
                //        foreach (var v in mdl1.Vendorsuppliers)
                //        {
                //            if (v.s == 1)
                //            {
                //                ven = 1;
                //            }

                //        }
                //    }
                //    if (ven == 0)
                //    {
                //        return "Itemcode:- " + mdl1.Itemcode + " Please Check OPM,OEM Vendor";

                //    }
                //}

                _DatamasterRepository.Add(mdl1);
                cunt++;
            }

            return cunt;

        }
        //public virtual int BulkEquip(HttpPostedFileBase file)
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

        //    //       DataTable resTbl = dt.AsEnumerable().GroupBy(x => x.Field<string>("Itemcode")).Select(x => x.First()).CopyToDataTable();


        //    //foreach (DataRow dr in resTbl.Rows)
        //    //{
        //    //    if (dr[0].ToString() != "")
        //    //    {

        //    //        var mdl = new Equipments();
        //    //        mdl.Name = dr[1].ToString();
        //    //        mdl.Modelno = dr[3].ToString();
        //    //        mdl.Tagno = dr[5].ToString();
        //    //        mdl.Serialno = dr[6].ToString();
        //    //        mdl.Additionalinfo = dr[2].ToString();
        //    //        mdl.Manufacturer = dr[4].ToString();
        //    //        //mdl.Soureurl = dr[7].ToString();
        //    //        mdl.ENS = Convert.ToInt32(dr[7].ToString());
        //    //        mdl.EMS = Convert.ToInt32(dr[8].ToString());

        //    //        var query = Query.EQ("Itemcode", dr[0].ToString());
        //    //        var mdl1 = _DatamasterRepository.FindOne(query);
        //    //        if (mdl1 != null)
        //    //        {

        //    //            mdl1.Equipment = mdl;

        //    //            _DatamasterRepository.Add(mdl1);
        //    //            cunt++;
        //    //        }

        //    //    }
        //    //}
        //    if (dt != null)
        //    {
        //        foreach (DataRow dr in dt.Rows)
        //        {
        //            //var x = new Prosol_Datamaster();
        //            var parent= Query.And(Query.EQ("Itemcode", dr[1].ToString()),Query.NE("Duplicate","Yes"));
        //            var p = _DatamasterRepository.FindOne(parent);
        //            if (p != null)
        //            {
        //                var child = Query.EQ("Itemcode", dr[0].ToString());
        //                var c = _DatamasterRepository.FindOne(child);
        //                if (c != null)
        //                {
        //                    //c.Itemcode = dr[0].ToString();
        //                    c.UpdatedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
        //                    c.Materialcode = p.Itemcode;
        //                    c.Noun = p.Noun;
        //                    c.Modifier = p.Modifier;
        //                    c.Shortdesc = p.Shortdesc;
        //                    c.Longdesc = p.Longdesc;
        //                    c.UOM = p.UOM;
        //                    c.Characteristics = p.Characteristics;
        //                    // vn1[0].Duplicates = existing_code;
        //                    c.Duplicates = "Yes";


        //                    c.Vendorsuppliers = p.Vendorsuppliers;
        //                    c.Unspsc = p.Unspsc;
        //                    c.ItemStatus = 6;
        //                    _DatamasterRepository.Add(c);
        //                    cunt++;
        //                }
        //            }

        //            //if(x == null || x.ItemStatus == 0)
        //            //{ 
        //            //    if(x == null)
        //            //    { x = new Prosol_Datamaster(); }
        //            //x.Itemcode = dr[0].ToString();
        //            //x.Legacy = dr[1].ToString();
        //            //x.Noun = dr[2].ToString();
        //            //x.Modifier = dr[3].ToString();
        //            //x.Additionalinfo = dr[4].ToString();
        //            //var LattMdl = new List<Prosol_AttributeList>();
        //            //for (int i = 5; i <= 74;)
        //            //{
        //            //    if (dr[i] != null)
        //            //    {
        //            //        var attMdl = new Prosol_AttributeList();
        //            //        if (!string.IsNullOrEmpty(dr[i].ToString()))
        //            //        {
        //            //            attMdl.Characteristic = dr[i++].ToString();
        //            //            attMdl.Value = dr[i++].ToString();
        //            //            LattMdl.Add(attMdl);
        //            //        }
        //            //        else break;
        //            //    }
        //            //    else break;
        //            //}
        //            //if (LattMdl.Count > 0)
        //            //{
        //            //    x.Characteristics = LattMdl;
        //            //}
        //            //var ListattMdl = new List<Vendorsuppliers>();
        //            //for (int i = 75; i <= dr.ItemArray.Length - 1;)
        //            //{
        //            //    if (dr[i] != null)
        //            //    {
        //            //        var Mdl = new Vendorsuppliers();
        //            //        if (!string.IsNullOrEmpty(dr[i].ToString()) || !string.IsNullOrEmpty(dr[i + 1].ToString()) || !string.IsNullOrEmpty(dr[i + 2].ToString()))
        //            //        {
        //            //            Mdl.Type = dr[i++].ToString();
        //            //            Mdl.Name = dr[i++].ToString();
        //            //            Mdl.Refflag = dr[i++].ToString();
        //            //            Mdl.RefNo = dr[i++].ToString();
        //            //            ListattMdl.Add(Mdl);
        //            //        }
        //            //            else break;
        //            //        }
        //            //    else break;
        //            //}

        //            //if (ListattMdl.Count > 0)
        //            //{
        //            //    x.Vendorsuppliers = ListattMdl;
        //            //}
        //            //    x.CreatedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
        //            //_DatamasterRepository.Add(x);
        //            //cunt++;
        //            //}
        //        }

        //        return cunt;
        //    }

        //    return cunt;

        //}

        public virtual int BulkEquip(HttpPostedFileBase file)
        {
            int cunt = 0;
            Stream stream = file.InputStream;
            IExcelDataReader reader = null;
            if (file.FileName.EndsWith(".xls"))
            {
                reader = ExcelReaderFactory.CreateBinaryReader(stream);
            }
            else if (file.FileName.EndsWith(".xlsx"))
            {
                reader = ExcelReaderFactory.CreateOpenXmlReader(stream);
            }
            reader.IsFirstRowAsColumnNames = true;
            var res = reader.AsDataSet();
            reader.Close();
            DataTable dt = res.Tables[0];

            DataTable resTbl = dt.AsEnumerable().GroupBy(x => x.Field<string>("Itemcode")).Select(x => x.First()).CopyToDataTable();


            foreach (DataRow dr in resTbl.Rows)
            {
                if (dr[0].ToString() != "")
                {

                    var mdl = new Equipments();
                    mdl.Name = dr[1].ToString();
                    mdl.Modelno = dr[3].ToString();
                    mdl.Tagno = dr[5].ToString();
                    mdl.Serialno = dr[6].ToString();
                    mdl.Additionalinfo = dr[2].ToString();
                    mdl.Manufacturer = dr[4].ToString();
                    //mdl.Soureurl = dr[7].ToString();
                    mdl.ENS = Convert.ToInt32(dr[7].ToString());
                    mdl.EMS = Convert.ToInt32(dr[8].ToString());

                    var query = Query.EQ("Itemcode", dr[0].ToString());
                    var mdl1 = _DatamasterRepository.FindOne(query);
                    if (mdl1 != null)
                    {

                        mdl1.Equipment = mdl;

                        _DatamasterRepository.Add(mdl1);
                        cunt++;
                    }

                }
            }

            return cunt;

        }
        //public virtual int BulkShortLong(HttpPostedFileBase file)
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

        //    var query = Query.EQ("Description", "Short_Generic");
        //    var sort = SortBy.Ascending("Seq").Ascending("Description");
        //    var seqList = _SequenceRepository.FindAll(query, sort).ToList();
        //    var AbbrList = _abbreivateRepository.FindAll().ToList();
        //    var UOMSet = _UOMRepository.FindOne();

        //    var sort1 = SortBy.Ascending("Seq").Ascending("Description");
        //    var query1 = Query.EQ("Description", "Long");
        //    var seqList1 = _SequenceRepository.FindAll(query1, sort).ToList();

        //    var str = new List<string>();
        //    foreach (DataRow drw in dt.Rows)
        //    {
        //        str.Add(drw[0].ToString());

        //    }
        //    var qry = Query.In("Itemcode", new BsonArray(str));
        //    var Listdata = _DatamasterRepository.FindAll(qry).ToList();
        //    if (Listdata.Count > 0)
        //    {
        //        foreach (var cat in Listdata)
        //        {

        //            cat.Shortdesc = bulkShortDesc(cat, seqList, UOMSet, AbbrList);

        //            var proCat = new Prosol_Datamaster();
        //            var LstVendors = new List<Vendorsuppliers>();
        //            if (cat.Vendorsuppliers != null && cat.Vendorsuppliers.Count > 0)
        //            {
        //                foreach (Vendorsuppliers LstAtt in cat.Vendorsuppliers)
        //                {
        //                    if ((LstAtt.Name != null && LstAtt.Name != "") || (LstAtt.RefNo != "" && LstAtt.RefNo != null))
        //                    {

        //                        var vndMdl = new Vendorsuppliers();
        //                        vndMdl.slno = LstAtt.slno;
        //                        vndMdl.Code = LstAtt.Code;
        //                        vndMdl.Name = LstAtt.Name;
        //                        vndMdl.Type = LstAtt.Type;
        //                        vndMdl.RefNo = LstAtt.RefNo;
        //                        vndMdl.Refflag = LstAtt.Refflag;
        //                        vndMdl.s = LstAtt.s;
        //                        vndMdl.l = LstAtt.l;
        //                        vndMdl.shortmfr = LstAtt.shortmfr;

        //                        LstVendors.Add(vndMdl);
        //                    }


        //                }
        //            }


        //            //Attribute

        //            var lstCharateristics = new List<Prosol_AttributeList>();
        //            if (cat.Characteristics != null)
        //            {

        //                foreach (Prosol_AttributeList LstAtt in cat.Characteristics)
        //                {
        //                    var AttrMdl = new Prosol_AttributeList();
        //                    AttrMdl.Characteristic = LstAtt.Characteristic;
        //                    AttrMdl.Value = LstAtt.Value;
        //                    AttrMdl.UOM = LstAtt.UOM;
        //                    AttrMdl.Squence = LstAtt.Squence;
        //                    AttrMdl.ShortSquence = LstAtt.ShortSquence;
        //                    AttrMdl.Source = LstAtt.Source;

        //                    lstCharateristics.Add(AttrMdl);

        //                }
        //            }
        //            proCat._id = cat._id;
        //            proCat.Itemcode = cat.Itemcode;
        //            proCat.Noun = cat.Noun;
        //            proCat.Modifier = cat.Modifier;
        //            proCat.Partno = cat.Partno;
        //            proCat.Characteristics = lstCharateristics;
        //            proCat.Vendorsuppliers = LstVendors;


        //            //Equipment

        //            if (cat.Equipment != null)
        //            {
        //                var Equi_mdl = new Equipments();
        //                Equi_mdl.Name = cat.Equipment.Name;
        //                Equi_mdl.Manufacturer = cat.Equipment.Manufacturer;
        //                Equi_mdl.Modelno = cat.Equipment.Modelno;
        //                Equi_mdl.Tagno = cat.Equipment.Tagno;
        //                Equi_mdl.Serialno = cat.Equipment.Serialno;
        //                Equi_mdl.Additionalinfo = cat.Equipment.Additionalinfo;
        //                Equi_mdl.EMS = cat.Equipment.EMS;
        //                Equi_mdl.ENS = cat.Equipment.ENS;

        //                proCat.Equipment = Equi_mdl;

        //            }

        //        gan:
        //            var Qry = Query.And(Query.NE("Itemcode", cat.Itemcode), Query.EQ("Shortdesc", cat.Shortdesc), Query.GT("ItemStatus", 0));

        //            var DaList = _DatamasterRepository.FindAll(Qry).ToList();
        //            if (DaList != null && DaList.Count > 0)
        //            {

        //                foreach (Prosol_Datamaster dm in DaList)
        //                {
        //                    if (dm.Characteristics != null && proCat.Characteristics != null)
        //                    {
        //                        foreach (Prosol_AttributeList mdol in dm.Characteristics)
        //                        {
        //                            int lnx = 0;
        //                            foreach (Prosol_AttributeList mdl in proCat.Characteristics)
        //                            {
        //                                if (mdl.Characteristic == mdol.Characteristic)
        //                                {
        //                                    if (mdl.Value == null)
        //                                        mdl.Value = "";
        //                                    if (mdol.Value == null)
        //                                        mdol.Value = "";
        //                                    if (mdl.Value != mdol.Value && !string.IsNullOrEmpty(mdl.Value) && !string.IsNullOrEmpty(mdol.Value))
        //                                    {
        //                                        if (lnx > 1)
        //                                        {
        //                                            int gfl = 0;
        //                                            for (int dx = lnx; dx <= lnx; dx--)
        //                                            {
        //                                                if (dx == 0)
        //                                                    break;
        //                                                if (!string.IsNullOrEmpty(proCat.Characteristics[dx - 1].Value))
        //                                                {
        //                                                    proCat.Characteristics[dx - 1].Value = "";
        //                                                    gfl = 1;
        //                                                    break;
        //                                                }
        //                                            }
        //                                            if (gfl == 1)
        //                                            {
        //                                                cat.Shortdesc = bulkShortDesc(proCat, seqList, UOMSet, AbbrList);
        //                                                goto gan;
        //                                            }
        //                                            else break;

        //                                        }


        //                                    }

        //                                }
        //                                lnx++;
        //                            }
        //                        }


        //                    }
        //                }

        //            }

        //            cat.Longdesc = bulkLongDesc(cat, seqList1);
        //            cat.MissingValue = MissingValue(cat);
        //            string val = PapulatedValue(cat);
        //           if (!string.IsNullOrEmpty(val))
        //            cat.EnrichedValue = val;

        //            cat.Maincode = DateTime.Now.ToString("dd-MM-yy HH:mm");
        //            _DatamasterRepository.Add(cat);
        //            cunt++;
        //        }

        //    }
        //    return cunt;
        //}

        public virtual Tuple<int, string> BulkShortLong(HttpPostedFileBase file)
        {
            int count = 0;
            string failedItemCode = null;

            Stream stream = file.InputStream;
            IExcelDataReader reader = null;

            if (file.FileName.EndsWith(".xls"))
            {
                reader = ExcelReaderFactory.CreateBinaryReader(stream);
            }
            else if (file.FileName.EndsWith(".xlsx"))
            {
                reader = ExcelReaderFactory.CreateOpenXmlReader(stream);
            }

            reader.IsFirstRowAsColumnNames = true;
            var res = reader.AsDataSet();
            reader.Close();
            DataTable dt = res.Tables[0];

            foreach (DataRow drw in dt.Rows)
            {
                try
                {
                    var query1 = Query.EQ("Itemcode", drw[0].ToString());
                    var mdl1 = _DatamasterRepository.FindOne(query1);
                    if (mdl1 != null)
                    {
                        var ListCharas = mdl1.Characteristics;
                        var lstCharateristics = new List<Prosol_AttributeList>();

                        if (ListCharas != null && ListCharas.Count > 0)
                        {
                            foreach (Prosol_AttributeList LstAtt in ListCharas)
                            {
                                var AttrMdl = new Prosol_AttributeList
                                {
                                    Characteristic = LstAtt.Characteristic,
                                    Value = LstAtt.Value,
                                    UOM = LstAtt.UOM
                                };

                                var d = Query.And(Query.EQ("Noun", mdl1.Noun), Query.EQ("Modifier", mdl1.Modifier), Query.EQ("Characteristic", AttrMdl.Characteristic));
                                var m1 = _CharacteristicRepository.FindOne(d);

                                if (m1 != null)
                                {
                                    AttrMdl.ShortSquence = m1.ShortSquence;
                                    AttrMdl.Squence = m1.Squence;
                                    AttrMdl.Source = LstAtt.Source;
                                    lstCharateristics.Add(AttrMdl);
                                }
                            }
                        }

                        mdl1.Shortdesc = ShortDesc(mdl1);
                        mdl1.Longdesc = LongDesc(mdl1);
                        mdl1.MissingValue = MissingValue(mdl1);
                        mdl1.EnrichedValue = PapulatedValue(mdl1);
                        if (mdl1.ItemStatus == 0)
                            mdl1.ItemStatus = 1;

                        _DatamasterRepository.Add(mdl1);
                        count++;
                    }
                    else
                    {
                        failedItemCode = drw[0].ToString();
                    }
                }
                catch (Exception ex)
                {
                    failedItemCode = drw[0].ToString();
                    return new Tuple<int, string>(count, failedItemCode);
                }
            }

            return new Tuple<int, string>(count, failedItemCode);
        }

        public virtual int BulkRework(HttpPostedFileBase file)
        {
            int cunt = 0;
            Stream stream = file.InputStream;
            IExcelDataReader reader = null;
            if (file.FileName.EndsWith(".xls"))
            {
                reader = ExcelReaderFactory.CreateBinaryReader(stream);
            }
            else if (file.FileName.EndsWith(".xlsx"))
            {
                reader = ExcelReaderFactory.CreateOpenXmlReader(stream);
            }
            reader.IsFirstRowAsColumnNames = true;
            var res = reader.AsDataSet();
            reader.Close();
            DataTable dt = res.Tables[0];
            foreach (DataRow drw in dt.Rows)
            {
                var query1 = Query.EQ("Itemcode", drw[0].ToString());
                var mdl1 = _DatamasterRepository.FindOne(query1);
                if (mdl1 != null)
                {
                    mdl1.ItemStatus = 0;
                    mdl1.Reworkcat = "rev";
                    mdl1.RevRemarks = drw[1].ToString();
                    _DatamasterRepository.Add(mdl1);
                    cunt++;
                }

            }


            return cunt;
        }
        public virtual int BulkNM(HttpPostedFileBase file)
        {
            int cunt = 0;
            string error = "";
            Stream stream = file.InputStream;
            IExcelDataReader reader = null;
            if (file.FileName.EndsWith(".xls"))
            {
                reader = ExcelReaderFactory.CreateBinaryReader(stream);
            }
            else if (file.FileName.EndsWith(".xlsx"))
            {
                reader = ExcelReaderFactory.CreateOpenXmlReader(stream);
            }
            reader.IsFirstRowAsColumnNames = true;
            var res = reader.AsDataSet();
            reader.Close();
            DataTable dt = res.Tables[0];
            foreach (DataRow drw in dt.Rows)
            {
                var query1 = Query.EQ("Itemcode", drw[0].ToString());
                var mdl1 = _DatamasterRepository.FindOne(query1);
                if (mdl1 != null)
                {
                    mdl1.Noun = drw[1].ToString();
                    mdl1.Modifier = drw[2].ToString();
                    mdl1.Unspsc = drw[3].ToString();
                    mdl1.Additionalinfo = drw[4].ToString();
                    mdl1.Specification = drw[5].ToString();
                    _DatamasterRepository.Add(mdl1);
                    cunt++;
                }

            }

            return cunt;
        }


        public IEnumerable<Prosol_Vendor> GetVendorList(string term)
        {

            var query = Query.And(Query.EQ("Enabled", true), Query.Matches("Name", BsonRegularExpression.Create(new Regex(term, RegexOptions.IgnoreCase))));
            var arrResult = _VendorRepository.FindAll(query);
            return arrResult;
        }


        public String[] GenerateShortLong(Prosol_Datamaster cat)
        {

            String[] strArr = { "", "", "", "", "" };
            strArr[0] = ShortDesc(cat);
            strArr[1] = LongDesc(cat);
            cat.Shortdesc = strArr[0];
            cat.Longdesc = strArr[1];

            strArr[2] = MissingValue(cat);
            strArr[3] = PapulatedValue(cat);

            // cat.Longdesc = strArr[1];
            // strArr[4] = RepeatedValue(cat);

            return strArr;
        }
        //private string MissingValue(Prosol_Datamaster cat)
        //{
        //   // string tmpstr = Regex.Replace(cat.Legacy.Trim(), @"[^\w\d]", " ");
        //   // string[] legarray = tmpstr.Split(' ');
        //    string[] legarray = cat.Legacy.Trim().Split(' ',',',':',';');

        //  //  string tmpstr1 = Regex.Replace(cat.Longdesc.Trim(), @"[^\w\d]", " ");
        //   // string[] longarray = tmpstr1.Split(' ');
        //    string[] longarray = cat.Longdesc.Trim().Split(' ', ',', ':', ';');
        //    string[] shortarray = cat.Shortdesc.Trim().Split(' ', ',', ':', ';');
        //    string str = "";

        //    foreach (string arry in legarray)
        //    {

        //        if (!longarray.Contains(arry) && !shortarray.Contains(arry))
        //        {
        //            if (arry != "EQUIPMENT")
        //            {
        //                str = str + arry + " ";
        //            }
        //            //  str = legarray + " ";

        //        }

        //    }
        //    return str;
        //}
        private string MissingValue(Prosol_Datamaster cat)
        {
            // string tmpstr = Regex.Replace(cat.Legacy.Trim(), @"[^\w\d]", " ");
            // string[] legarray = tmpstr.Split(' ');
            //string[] legarray = cat.Legacy.Trim().Split(' ',',',':',';');
            string Legacy = cat.Legacy + cat.Legacy2;
            string[] legarray = Legacy.Split(new char[] { ' ', ',', ':', ';' }, StringSplitOptions.RemoveEmptyEntries)
                                .Select(s => s.Trim())
                                .ToArray();

            //  string tmpstr1 = Regex.Replace(cat.Longdesc.Trim(), @"[^\w\d]", " ");
            // string[] longarray = tmpstr1.Split(' ');
            string[] longarray = cat.Longdesc.Trim().Split(' ', ',', ':', ';');
            //string[] shortarray = cat.Equipment_Short.Trim().Split(' ', ',', ':', ';');
            string str = "";

            foreach (string arry in legarray)
            {

                if (!longarray.Contains(arry) /*&& !shortarray.Contains(arry)*/)
                {
                    if (arry != "EQUIPMENT")
                    {
                        str += arry + ",";
                    }
                    //  str = legarray + " ";

                }

            }
            if (str.EndsWith(","))
            {
                str = str.Substring(0, str.Length - 1);
            }
            bool containsWhitespaceOrComma = str.Any(c => char.IsWhiteSpace(c) || c == ',');

            if (containsWhitespaceOrComma)
            {
                string[] recheckArray = Regex.Split(str.Trim(), @"[\s,]+")
                .Where(s => !string.IsNullOrWhiteSpace(s))
                .ToArray();
                str = "";
                foreach (var rearry in recheckArray)
                {
                    if (!longarray.Contains(rearry))
                    {
                        str += rearry + ",";
                    }
                }
            }
            //string[] recheckArray = str.Trim().Split(',').ToArray();
            //str = "";
            //foreach (var rearry in recheckArray)
            //{
            //    if (!cat.Longdesc.Contains(rearry))
            //    {
            //        str += rearry + ",";
            //    }
            //}
            if (str.EndsWith(","))
            {
                str = str.Substring(0, str.Length - 1);
            }
            return str;
        }
        private string PapulatedValue(Prosol_Datamaster cat)
        {
            string Legacy = cat.Legacy + cat.Legacy2;
            if (!string.IsNullOrEmpty(Legacy) && !string.IsNullOrEmpty(Legacy))
            {
                string[] longarray = cat.Longdesc.Trim().Split(',', ':', ';');
                string[] shortarray = cat.Shortdesc.Trim().Split(' ', ',', ':', ';');

                string str = "";

                var nwlst = new List<string>();
                foreach (string arry in longarray)
                {
                    if (!Legacy.ToUpper().Contains(arry.ToUpper().Trim()))
                    {

                        nwlst.Add(arry.Trim());

                    }

                }

                if (cat.Vendorsuppliers != null && cat.Vendorsuppliers.Count > 0)
                {
                    foreach (var Chara in cat.Vendorsuppliers)
                    {
                        if (!string.IsNullOrEmpty(Chara.Type))
                        {
                            nwlst.Remove(Chara.Type.Trim());

                        }
                        if (!string.IsNullOrEmpty(Chara.Refflag))
                        {
                            nwlst.Remove(Chara.Refflag.Trim());

                        }

                    }
                }

                foreach (var Chara in cat.Characteristics)
                {
                    if (Chara.Value != null)
                    {
                        if (!string.IsNullOrEmpty(Chara.Value.Trim()))

                        {
                            nwlst.Remove(Chara.Characteristic.Trim());

                        }
                    }

                }
                nwlst.Remove("EQUIPMENT NAME");
                nwlst.Remove("EQUIPMENT MANUFACTURER");
                nwlst.Remove("EQUIPMENT MODELNO");
                nwlst.Remove("EQUIPMENT TAGNO");
                nwlst.Remove("EQUIPMENT SERIALNO");
                nwlst.Remove("ADDITIONAL INFORMATION");
                nwlst.Remove("ADDITIONAL INFORMATION(EQUIPMENT)");
                foreach (var n in nwlst)
                {
                    str = str + n + ',';
                }
                string[] tempArry = str.Trim().Split(',');
                var finalLst = tempArry.ToList();
                string[] legachyArry = cat.Longdesc.Trim().Split(',');
                foreach (string arry in tempArry)
                {
                    foreach (string leg in legachyArry)
                    {
                        if (leg.Replace(" ", "").ToUpper().Trim() == arry.Replace(" ", "").ToUpper().Trim())
                        {

                            finalLst.Remove(arry);

                        }
                    }

                }
                str = "";
                foreach (var n in finalLst)
                {
                    str = str + n + ',';
                }
                return str.TrimEnd(',');
            }
            else
            {
                return "";
            }
        }
        //   repeatedvalue
        //private string RepeatedValue(Prosol_Datamaster cat)
        //{
        //    string constr = "";
        //    string[] repp = cat.Longdesc.Split(' ', ',', ':', ';');
        //    foreach (string str in repp)
        //    {
        //        int flg = 0;
        //        foreach (string str1 in repp)
        //        {
        //            if (str == str1)
        //            {
        //                if (flg == 1)
        //                {
        //                    string[] forcheck = constr.Split(',');
        //                    if (!forcheck.Contains(str))
        //                        constr = constr + str + ",";
        //                }
        //                flg = 1;
        //            }
        //        }
        //    }

        //    return constr;
        //}

        //private string ShortDesc(Prosol_Datamaster cat)
        //{

        //    string mfrref = "";
        //    var regex = new Regex("(?:[^0-9 ]|(?<=['\"])s)", RegexOptions.Compiled);
        //    var FormattedQuery = Query.And(Query.EQ("Noun", cat.Noun), Query.EQ("Modifier", cat.Modifier));
        //    var NMList = _nounModifierRepository.FindAll(FormattedQuery).ToList();

        //    var sort = SortBy.Ascending("Seq").Ascending("Description");
        //    var query = Query.EQ("Description", "Short_OEM");
        //    string ShortStr = "", strNM = "";

        //    var seqList = _SequenceRepository.FindAll(query, sort).ToList();
        //    var UOMSet = _UOMRepository.FindOne();

        //    var AbbrList = _abbreivateRepository.FindAll();
        //    //Short_Generic
        //    List<shortFrame> lst = new List<shortFrame>();
        //    foreach (Prosol_Sequence sq in seqList)
        //    {
        //        if (sq.Required == "Yes")
        //        {
        //            switch (sq.CatId)
        //            {
        //                case 101:


        //                    if (NMList.Formatted == 1 || NMList.Formatted == 2)
        //                    {

        //                        if (NMList.Nounabv != null && NMList.Nounabv != "")
        //                            ShortStr += NMList.Nounabv + sq.Separator;
        //                        else ShortStr += cat.Noun + sq.Separator;
        //                    }
        //                    else
        //                    {
        //                        if (cat.Characteristics != null)
        //                        {
        //                            var sObj = cat.Characteristics.OrderBy(x => x.Squence).FirstOrDefault();
        //                            var abbObj = (from Abb in AbbrList where Abb.Value.Equals(sObj.Value, StringComparison.OrdinalIgnoreCase) select Abb).FirstOrDefault();
        //                            if (abbObj != null && (abbObj.Abbrevated != null && abbObj.Abbrevated != ""))
        //                            //var query = Query.Matches("Itemcode", new BsonRegularExpression("^[0-9]*$"));
        //                            {


        //                                string result1 = abbObj.Abbrevated != null ? Regex.Replace(abbObj.Abbrevated, @"\s+", "") : "";
        //                            if (regex.IsMatch(result1))
        //                                {

        //                                    ShortStr += result1 + sq.Separator;
        //                                }
        //                                else
        //                                {
        //                                    ShortStr += abbObj.Abbrevated + sq.Separator;
        //                                }
        //                            }
        //                            else ShortStr += sObj.Value + sq.Separator;
        //                        }
        //                    }
        //                    strNM = ShortStr;


        //                    break;

        //                case 103:
        //                    int flg = 0;



        //                    int i = 0;
        //                    if (cat.Characteristics != null)
        //                    {
        //                        foreach (Prosol_AttributeList chM in cat.Characteristics.OrderBy(x => x.ShortSquence))
        //                        {
        //                            if (NMList.Formatted == 1 || flg == 1 || NMList.Formatted == 2)
        //                            {

        //                                if (chM.Value != null && chM.Value != "")
        //                                {
        //                                    string strValue = "";
        //                                    var frmMdl = new shortFrame();
        //                                    frmMdl.position = chM.Squence;


        //                                    if (chM.Value.Contains(','))
        //                                    {
        //                                        string tmpstr = "";
        //                                        var abbObj = (from Abb in AbbrList where Abb.Value.Equals(chM.Value, StringComparison.OrdinalIgnoreCase) select Abb).FirstOrDefault();
        //                                        if (abbObj != null && (abbObj.Abbrevated != null && abbObj.Abbrevated != ""))
        //                                        {
        //                                            string result1 = abbObj.Abbrevated != null ? Regex.Replace(abbObj.Abbrevated, @"\s+", "") : "";
        //                                            if (regex.IsMatch(result1))
        //                                            {

        //                                                tmpstr += result1.TrimStart().TrimEnd() + ',';
        //                                            }
        //                                            else
        //                                            {
        //                                                tmpstr += abbObj.Abbrevated.TrimStart().TrimEnd() + ',';
        //                                            }

        //                                        }
        //                                        else
        //                                        {
        //                                            string[] strsplt = chM.Value.Split(',');
        //                                            foreach (string str in strsplt)
        //                                            {
        //                                                abbObj = (from Abb in AbbrList where Abb.Value.Equals(str, StringComparison.OrdinalIgnoreCase) select Abb).FirstOrDefault();
        //                                                if (abbObj != null && (abbObj.Abbrevated != null && abbObj.Abbrevated != ""))
        //                                                {
        //                                                    string result1 = abbObj.Abbrevated != null ? Regex.Replace(abbObj.Abbrevated, @"\s+", "") : "";
        //                                                    if (regex.IsMatch(result1))
        //                                                    {

        //                                                        tmpstr += result1.TrimStart().TrimEnd() + ',';
        //                                                    }
        //                                                    else
        //                                                    {
        //                                                        tmpstr += abbObj.Abbrevated.TrimStart().TrimEnd() + ',';
        //                                                    }

        //                                                }

        //                                                else tmpstr += str.TrimStart().TrimEnd() + ',';
        //                                            }
        //                                        }
        //                                        tmpstr = tmpstr.TrimEnd(',');
        //                                        if (UOMSet.Short_space == "with space")
        //                                        {
        //                                            if (chM.UOM != null && chM.UOM != "")
        //                                                strValue += tmpstr + " " + chM.UOM + sq.Separator;
        //                                            else strValue += tmpstr + sq.Separator;
        //                                        }
        //                                        else
        //                                        {
        //                                            if (chM.UOM != null && chM.UOM != "")
        //                                                strValue += tmpstr + chM.UOM + sq.Separator;
        //                                            else strValue += tmpstr + sq.Separator;
        //                                        }
        //                                        frmMdl.values = strValue;
        //                                    }
        //                                    else
        //                                    {
        //                                        var abbObj = (from Abb in AbbrList where Abb.Value.Equals(chM.Value, StringComparison.OrdinalIgnoreCase) select Abb).FirstOrDefault();
        //                                        if (abbObj != null && (abbObj.Abbrevated != null && abbObj.Abbrevated != ""))
        //                                        {
        //                                            // Abbreivated
        //                                            if (UOMSet.Short_space == "with space")
        //                                            {
        //                                                if (chM.UOM != null && chM.UOM != "")
        //                                                {
        //                                                    string result1 = abbObj.Abbrevated != null ? Regex.Replace(abbObj.Abbrevated, @"\s+", "") : "";
        //                                                    if (regex.IsMatch(result1))
        //                                                    {
        //                                                        strValue += result1.TrimStart().TrimEnd() + " " + chM.UOM + sq.Separator;


        //                                                    }
        //                                                    else
        //                                                    {
        //                                                        strValue += abbObj.Abbrevated.TrimStart().TrimEnd() + " " + chM.UOM + sq.Separator;

        //                                                    }

        //                                                }
        //                                                else
        //                                                {
        //                                                    string result1 = abbObj.Abbrevated != null ? Regex.Replace(abbObj.Abbrevated, @"\s+", "") : "";
        //                                                    if (regex.IsMatch(result1))
        //                                                    {
        //                                                        strValue += result1.TrimStart().TrimEnd() + sq.Separator;


        //                                                    }
        //                                                    else
        //                                                    {
        //                                                        strValue += abbObj.Abbrevated.TrimStart().TrimEnd() + sq.Separator;

        //                                                    }

        //                                                }

        //                                            }
        //                                            else
        //                                            {
        //                                                if (chM.UOM != null && chM.UOM != "")
        //                                                {
        //                                                    string result1 = abbObj.Abbrevated != null ? Regex.Replace(abbObj.Abbrevated, @"\s+", "") : "";
        //                                                    if (regex.IsMatch(result1))
        //                                                    {
        //                                                        strValue += result1.TrimStart().TrimEnd() + chM.UOM + sq.Separator;


        //                                                    }
        //                                                    else
        //                                                    {
        //                                                        strValue += abbObj.Abbrevated.TrimStart().TrimEnd() + chM.UOM + sq.Separator;

        //                                                    }

        //                                                }

        //                                                else
        //                                                {
        //                                                    string result1 = abbObj.Abbrevated != null ? Regex.Replace(abbObj.Abbrevated, @"\s+", "") : "";
        //                                                    if (regex.IsMatch(result1))
        //                                                    {

        //                                                        strValue += result1.TrimStart().TrimEnd() + sq.Separator;
        //                                                    }
        //                                                    else
        //                                                    {
        //                                                        strValue += abbObj.Abbrevated.TrimStart().TrimEnd() + sq.Separator;

        //                                                    }


        //                                                }
        //                                            }
        //                                            frmMdl.values = strValue;
        //                                        }
        //                                        else
        //                                        {
        //                                            // Abbreivated not exist

        //                                            if (UOMSet.Short_space == "with space")
        //                                            {
        //                                                if (chM.UOM != null && chM.UOM != "")
        //                                                    strValue += chM.Value.TrimStart().TrimEnd() + " " + chM.UOM + sq.Separator;
        //                                                else strValue += chM.Value.TrimStart().TrimEnd() + sq.Separator;
        //                                            }
        //                                            else
        //                                            {
        //                                                if (chM.UOM != null && chM.UOM != "")
        //                                                    strValue += chM.Value.TrimStart().TrimEnd() + chM.UOM + sq.Separator;
        //                                                else strValue += chM.Value.TrimStart().TrimEnd() + sq.Separator;
        //                                            }
        //                                            frmMdl.values = strValue;
        //                                        }
        //                                    }

        //                                    lst.Add(frmMdl);

        //                                    ShortStr = strNM;
        //                                    string pattern = " X ";
        //                                    foreach (shortFrame sMdl in lst)
        //                                    {
        //                                        if (regex.IsMatch(sMdl.values))
        //                                        {
        //                                        foreach (Match match in Regex.Matches(sMdl.values, pattern))
        //                                        {
        //                                            sMdl.values = Regex.Replace(sMdl.values, pattern, match.Value.TrimEnd().TrimStart());
        //                                        }
        //                                        // ShortStr += sMdl.values;
        //                                        string pattern1 = " x ";
        //                                        foreach (Match match in Regex.Matches(sMdl.values, pattern1))
        //                                        {
        //                                            sMdl.values = Regex.Replace(sMdl.values, pattern1, match.Value.TrimEnd().TrimStart());
        //                                        }
        //                                    }
        //                                        ShortStr += sMdl.values;
        //                                    }

        //                                    if (!checkLength(ShortStr, seqList[0].ShortLength))
        //                                    {
        //                                        ShortStr = ShortStr.Trim();
        //                                        char[] chr = sq.Separator.ToCharArray();
        //                                        ShortStr = ShortStr.TrimEnd(chr[0]);
        //                                        while (ShortStr.Length > seqList[0].ShortLength)
        //                                        {
        //                                            int lstIndx = ShortStr.LastIndexOf(chr[0]);
        //                                            if (lstIndx > -1)
        //                                            {
        //                                                if (lst.Count > 0)
        //                                                {

        //                                                    if (ShortStr.Substring(lstIndx).Length > 1)
        //                                                    {
        //                                                        if (ShortStr.Substring(lstIndx).TrimStart(chr[0]) == lst[lst.Count - 1].values.TrimEnd(chr[0]))
        //                                                        {
        //                                                            lst.RemoveAt(lst.Count - 1);
        //                                                        }
        //                                                        else
        //                                                        {
        //                                                            int indx = lst[lst.Count - 1].values.TrimEnd(chr[0]).LastIndexOf(chr[0]);
        //                                                            lst[lst.Count - 1].values = lst[lst.Count - 1].values.Remove(indx) + chr[0];
        //                                                        }
        //                                                    }
        //                                                }
        //                                                ShortStr = ShortStr.Remove(lstIndx);

        //                                            }
        //                                            else
        //                                            {
        //                                                lstIndx = ShortStr.LastIndexOf(' ');
        //                                                ShortStr = ShortStr.Remove(lstIndx);
        //                                                if (lst.Count > 0)
        //                                                {
        //                                                    int indx = lst[lst.Count - 1].values.LastIndexOf(' ');
        //                                                    lst[lst.Count - 1].values = lst[lst.Count - 1].values.Remove(indx);
        //                                                }
        //                                            }

        //                                        }
        //                                        ShortStr = ShortStr + chr[0];
        //                                    }
        //                                    i++;
        //                                }
        //                            }
        //                            else flg = 1;
        //                        }
        //                        ShortStr = strNM;
        //                        foreach (shortFrame sMdl in lst.OrderBy(x => x.position))
        //                        {
        //                            ShortStr += sMdl.values;
        //                        }
        //                    }

        //                    break;

        //                case 104:

        //                    foreach (Vendorsuppliers vs in cat.Vendorsuppliers)
        //                    {
        //                        if (vs.s == 1)
        //                        {
        //                            if (vs.Name != null && vs.Name != "")
        //                            {
        //                                var querry = Query.EQ("Name", vs.Name);
        //                                var shtmfr = _VendorRepository.FindOne(querry);
        //                                if (shtmfr != null)
        //                                {
        //                                    if (shtmfr.ShortDescName != null && shtmfr.ShortDescName != "")
        //                                    {
        //                                        vs.shortmfr = shtmfr.ShortDescName;
        //                                    }
        //                                }
        //                            }
        //                            else
        //                            {
        //                                vs.shortmfr = vs.Name;
        //                            }

        //                            if (vs.shortmfr != null && vs.shortmfr != "" && vs.shortmfr != "undefined")
        //                            {
        //                                mfrref = vs.Name;
        //                                var frmMdl = new shortFrame();
        //                                frmMdl.position = 101;
        //                                frmMdl.values = vs.shortmfr + sq.Separator;
        //                                lst.Add(frmMdl);
        //                                ShortStr += vs.shortmfr + sq.Separator;
        //                                if (!checkLength(ShortStr, seqList[0].ShortLength))
        //                                {
        //                                    ShortStr = ShortStr.Trim();
        //                                    char[] chr = sq.Separator.ToCharArray();
        //                                    ShortStr = ShortStr.TrimEnd(chr[0]);
        //                                    while (ShortStr.Length > seqList[0].ShortLength)
        //                                    {
        //                                        int lstIndx = ShortStr.LastIndexOf(chr[0]);
        //                                        if (lstIndx > -1)
        //                                        {
        //                                            if (lst.Count > 0)
        //                                            {
        //                                                if (ShortStr.Substring(lstIndx).Length > 1)
        //                                                    lst.RemoveAt(lst.Count - 1);
        //                                            }
        //                                            ShortStr = ShortStr.Remove(lstIndx);

        //                                        }
        //                                        else
        //                                        {
        //                                            lstIndx = ShortStr.LastIndexOf(' ');
        //                                            ShortStr = ShortStr.Remove(lstIndx);
        //                                            if (lst.Count > 0)
        //                                            {
        //                                                int indx = lst[lst.Count - 1].values.LastIndexOf(' ');
        //                                                lst[lst.Count - 1].values = lst[lst.Count - 1].values.Remove(indx);
        //                                            }
        //                                        }
        //                                    }
        //                                    ShortStr = ShortStr + chr[0];
        //                                }
        //                                break;
        //                            }

        //                        }
        //                    }
        //                    break;
        //                case 105:

        //                    foreach (Vendorsuppliers vs in cat.Vendorsuppliers)
        //                    {
        //                        if (vs.s == 1 && vs.RefNo != "" && vs.RefNo != null && vs.RefNo != "undefined")
        //                        {
        //                            string prefix = "";
        //                            if (vs.Refflag != null)
        //                            {

        //                                var flag = Query.EQ("Type", vs.Refflag);

        //                                var code = _ReftypeRepository.FindOne(flag);

        //                                prefix =code.Code + ":";
        //                            }


        //                            var frmMdl = new shortFrame();
        //                            frmMdl.position = 100;
        //                            frmMdl.values = prefix + vs.RefNo.Trim() + sq.Separator;
        //                            lst.Add(frmMdl);

        //                            ShortStr += prefix + vs.RefNo.Trim() + sq.Separator;
        //                        }
        //                    }
        //                        if (!checkLength(ShortStr, seqList[0].ShortLength))
        //                            {
        //                                ShortStr = ShortStr.Trim();
        //                                char[] chr = sq.Separator.ToCharArray();
        //                                ShortStr = ShortStr.TrimEnd(chr[0]);
        //                                while (ShortStr.Length > seqList[0].ShortLength)
        //                                {
        //                                    int lstIndx = ShortStr.LastIndexOf(chr[0]);
        //                                    if (lstIndx > -1)
        //                                    {
        //                                        if (lst.Count > 0)
        //                                        {
        //                                            if (ShortStr.Substring(lstIndx).Length > 1)
        //                                                lst.RemoveAt(lst.Count - 1);
        //                                        }
        //                                        ShortStr = ShortStr.Remove(lstIndx);

        //                                    }
        //                                    else
        //                                    {
        //                                        lstIndx = ShortStr.LastIndexOf(' ');
        //                                        ShortStr = ShortStr.Remove(lstIndx);
        //                                        if (lst.Count > 0)
        //                                        {
        //                                            int indx = lst[lst.Count - 1].values.LastIndexOf(' ');
        //                                            lst[lst.Count - 1].values = lst[lst.Count - 1].values.Remove(indx);
        //                                        }
        //                                    }

        //                                }
        //                                ShortStr = ShortStr + chr[0];
        //                            }
        //                            break;



        //                case 106:
        //                    if (cat.Application != null && cat.Application != "")
        //                        ShortStr += cat.Application + sq.Separator;
        //                    break;
        //                case 107:


        //                    foreach (Vendorsuppliers vs in cat.Vendorsuppliers)
        //                    {
        //                        if (vs.Refflag.ToUpper() == "DRAWING & POSITION NUMBER" && vs.RefNo != "" && vs.RefNo != null && vs.RefNo != "undefined" && vs.Name == mfrref && vs.Name != "" && vs.Name != null)
        //                        {
        //                            ShortStr += vs.RefNo.Trim() + sq.Separator;
        //                            break;
        //                        }
        //                    }
        //                    break;
        //                case 108:

        //                    if (cat.Equipment != null && cat.Equipment.Name != null && cat.Equipment.Name != "" && cat.Equipment.ENS == 1)
        //                    {
        //                        var abbObj = (from Abb in AbbrList where Abb.Value.Equals(cat.Equipment.Name, StringComparison.OrdinalIgnoreCase) select Abb).FirstOrDefault();
        //                        if (abbObj != null && (abbObj.Abbrevated != null && abbObj.Abbrevated != ""))
        //                        {
        //                            ShortStr += "F/" + abbObj.Abbrevated + sq.Separator;
        //                        }
        //                        else
        //                            ShortStr += "F/" + cat.Equipment.Name + sq.Separator;
        //                    }


        //                    break;
        //                case 109:
        //                    if (cat.Equipment != null && cat.Equipment.Manufacturer != null && cat.Equipment.Manufacturer != "")
        //                        ShortStr += cat.Equipment.Manufacturer + sq.Separator;
        //                    break;
        //                case 110:
        //                    if (cat.Equipment != null && cat.Equipment.Modelno != null && cat.Equipment.Modelno != "" && cat.Equipment.EMS == 1)
        //                        ShortStr += cat.Equipment.Modelno + sq.Separator;
        //                    break;
        //                case 111:
        //                    if (cat.Equipment != null && cat.Equipment.Tagno != null && cat.Equipment.Tagno != "")
        //                        ShortStr += cat.Equipment.Tagno + sq.Separator;
        //                    break;
        //                case 112:
        //                    if (cat.Equipment != null && cat.Equipment.Serialno != null && cat.Equipment.Serialno != "")
        //                        ShortStr += cat.Equipment.Serialno + sq.Separator;
        //                    break;

        //                case 113:
        //                    if (cat.Referenceno != null && cat.Referenceno != "")
        //                        ShortStr += cat.Referenceno + sq.Separator;
        //                    break;
        //                case 114:
        //                    if (cat.Additionalinfo != null && cat.Additionalinfo != "")
        //                        ShortStr += cat.Additionalinfo + sq.Separator;
        //                    break;
        //                case 115:
        //                    if (cat.Equipment != null && cat.Equipment.Additionalinfo != null && cat.Equipment.Additionalinfo != "")
        //                        ShortStr += cat.Equipment.Additionalinfo + sq.Separator;
        //                    break;


        //            }
        //            if (!checkLength(ShortStr, seqList[0].ShortLength))
        //            {
        //                ShortStr = ShortStr.Trim();
        //                char[] chr = sq.Separator.ToCharArray();
        //                ShortStr = ShortStr.TrimEnd(chr[0]);
        //                while (ShortStr.Length > seqList[0].ShortLength)
        //                {
        //                    int lstIndx = ShortStr.LastIndexOf(chr[0]);
        //                    ShortStr = ShortStr.Remove(lstIndx);
        //                }
        //                break;
        //            }
        //        }
        //    }
        //    if (ShortStr.Length != seqList[0].ShortLength)
        //    {
        //        ShortStr = ShortStr.Trim();
        //        int lsIndx = ShortStr.Length;
        //        string str = ShortStr.Substring(lsIndx - 1, 1);
        //        if (str == seqList[0].Separator.Trim())
        //        {
        //            ShortStr = ShortStr.Remove(lsIndx - 1);
        //        }
        //    }
        //    return ShortStr.ToUpper();
        //}
        //private string ShortDesc(Prosol_Datamaster cat)
        //{
        //    var FormattedQuery = Query.And(Query.EQ("Noun", cat.Noun), Query.EQ("Modifier", cat.Modifier));
        //    var NMList = _nounModifierRepository.FindAll(FormattedQuery).ToList();
        //    var attList = _CharacteristicRepository.FindAll(FormattedQuery).ToList();

        //    foreach (Prosol_AttributeList ml in cat.Characteristics)
        //    {
        //        var sLst = attList.Where(x => x.Characteristic == ml.Characteristic).ToList();
        //        if (sLst.Count > 0)
        //        {
        //            ml.ShortSquence = sLst[0].ShortSquence;
        //            ml.Squence = sLst[0].Squence;
        //        }
        //    }

        //    var sort = SortBy.Ascending("Seq").Ascending("Description");
        //    var query = Query.EQ("Description", "Short_Generic");
        //    string ShortStr = "", strNM = "";
        //    if (cat.Partno != null)
        //        query = Query.EQ("Description", "Short_OEM");
        //    var seqList = _SequenceRepository.FindAll(query, sort).ToList();
        //    var UOMSet = _UOMRepository.FindOne();
        //    ;
        //    var AbbrList = _abbreivateRepository.FindAll();
        //    //Short_Generic
        //    foreach (Prosol_Sequence sq in seqList)
        //    {
        //        if (sq.Required == "Yes")
        //        {
        //            switch (sq.CatId)
        //            {
        //                case 101:

        //                    if (NMList.Formatted == 1)
        //                    {
        //                        var abbObj = (from Abb in AbbrList where Abb.Value.Equals(cat.Noun, StringComparison.OrdinalIgnoreCase) select Abb).FirstOrDefault();
        //                        if (abbObj != null && (abbObj.Abbrevated != null && abbObj.Abbrevated != ""))
        //                            ShortStr += abbObj.Abbrevated + sq.Separator;
        //                        else ShortStr += cat.Noun + sq.Separator;
        //                    }
        //                    else
        //                    {
        //                        var sObj = cat.Characteristics.OrderBy(x => x.Squence).FirstOrDefault();
        //                        var abbObj = (from Abb in AbbrList where Abb.Value.Equals(sObj.Value, StringComparison.OrdinalIgnoreCase) select Abb).FirstOrDefault();
        //                        if (abbObj != null && (abbObj.Abbrevated != null && abbObj.Abbrevated != ""))
        //                            ShortStr += abbObj.Abbrevated + sq.Separator;
        //                        else ShortStr += sObj.Value + sq.Separator;
        //                    }
        //                    strNM = ShortStr;
        //                    //var nounabbr = (from Abb in AbbrList where Abb.Value.Equals(cat.Noun, StringComparison.OrdinalIgnoreCase) select Abb).FirstOrDefault();
        //                    //if (nounabbr != null && (nounabbr.Abbrevated != null && nounabbr.Abbrevated != ""))
        //                    //{
        //                    //    ShortStr += nounabbr.Abbrevated + sq.Separator;
        //                    //}
        //                    //else ShortStr += cat.Noun + sq.Separator;

        //                    break;
        //                case 102:
        //                    if (cat.Modifier != "NO DEFINER" && cat.Modifier != "NO MODIFIER")
        //                    {
        //                        if (NMList.Formatted == 1)
        //                        {
        //                            // var NMObj = (from nm in NMList where nm.Noun == cat.Noun && nm.Modifier == cat.Modifier select nm).FirstOrDefault();
        //                            // if (NMObj != null && (NMObj.Modifierabv != null && NMObj.Modifierabv != ""))
        //                            //ShortStr += NMObj.Modifierabv + sq.Separator;
        //                            var abbObj = (from Abb in AbbrList where Abb.Value.Equals(cat.Modifier, StringComparison.OrdinalIgnoreCase) select Abb).FirstOrDefault();
        //                            if (abbObj != null && (abbObj.Abbrevated != null && abbObj.Abbrevated != ""))
        //                                ShortStr += abbObj.Abbrevated + sq.Separator;
        //                            else ShortStr += cat.Modifier + sq.Separator;
        //                            strNM = ShortStr;
        //                        }
        //                    }
        //                    break;
        //                case 103:
        //                    int flg = 0;
        //                    string beforeShort = "";
        //                    List<shortFrame> lst = new List<shortFrame>();
        //                    int[] arrPos = new int[cat.Characteristics.Count];
        //                    string[] arrVal = new string[cat.Characteristics.Count];
        //                    int i = 0;

        //                    foreach (Prosol_AttributeList chM in cat.Characteristics.OrderBy(x => x.ShortSquence))
        //                    {
        //                        if (NMList.Formatted == 1 || flg == 1)
        //                        {

        //                            if (chM.Value != null && chM.Value != "")
        //                            {
        //                                string strValue = "";
        //                                var frmMdl = new shortFrame();
        //                                frmMdl.position = chM.Squence;

        //                                beforeShort = ShortStr;


        //                                if (chM.Value.Contains(','))
        //                                {
        //                                    string tmpstr = "";
        //                                    string[] strsplt = chM.Value.Split(',');
        //                                    foreach (string str in strsplt)
        //                                    {
        //                                        var abbObj = (from Abb in AbbrList where Abb.Value.Equals(str, StringComparison.OrdinalIgnoreCase) select Abb).FirstOrDefault();
        //                                        if (abbObj != null && (abbObj.Abbrevated != null && abbObj.Abbrevated != ""))
        //                                            tmpstr += abbObj.Abbrevated.TrimStart().TrimEnd() + ',';
        //                                        else tmpstr += str.TrimStart().TrimEnd() + ',';
        //                                    }
        //                                    tmpstr = tmpstr.TrimEnd(',');
        //                                    if (UOMSet.Short_space == "with space")
        //                                    {
        //                                        if (chM.UOM != null && chM.UOM != "")
        //                                            strValue += tmpstr + " " + chM.UOM + sq.Separator;
        //                                        else strValue += tmpstr + sq.Separator;
        //                                    }
        //                                    else
        //                                    {
        //                                        if (chM.UOM != null && chM.UOM != "")
        //                                            strValue += tmpstr + chM.UOM + sq.Separator;
        //                                        else strValue += tmpstr + sq.Separator;
        //                                    }
        //                                    frmMdl.values = strValue;
        //                                }
        //                                else
        //                                {
        //                                    var abbObj = (from Abb in AbbrList where Abb.Value.Equals(chM.Value, StringComparison.OrdinalIgnoreCase) select Abb).FirstOrDefault();
        //                                    if (abbObj != null && (abbObj.Abbrevated != null && abbObj.Abbrevated != ""))
        //                                    {
        //                                        // Abbreivated
        //                                        if (UOMSet.Short_space == "with space")
        //                                        {
        //                                            if (chM.UOM != null && chM.UOM != "")
        //                                                strValue += abbObj.Abbrevated.TrimStart().TrimEnd() + " " + chM.UOM + sq.Separator;
        //                                            else strValue += abbObj.Abbrevated.TrimStart().TrimEnd() + sq.Separator;
        //                                        }
        //                                        else
        //                                        {
        //                                            if (chM.UOM != null && chM.UOM != "")
        //                                                strValue += abbObj.Abbrevated.TrimStart().TrimEnd() + chM.UOM + sq.Separator;
        //                                            else strValue += abbObj.Abbrevated.TrimStart().TrimEnd() + sq.Separator;
        //                                        }
        //                                        frmMdl.values = strValue;
        //                                    }
        //                                    else
        //                                    {
        //                                        // Abbreivated not exist

        //                                        if (UOMSet.Short_space == "with space")
        //                                        {
        //                                            if (chM.UOM != null && chM.UOM != "")
        //                                                strValue += chM.Value.TrimStart().TrimEnd() + " " + chM.UOM + sq.Separator;
        //                                            else strValue += chM.Value.TrimStart().TrimEnd() + sq.Separator;
        //                                        }
        //                                        else
        //                                        {
        //                                            if (chM.UOM != null && chM.UOM != "")
        //                                                strValue += chM.Value.TrimStart().TrimEnd() + chM.UOM + sq.Separator;
        //                                            else strValue += chM.Value.TrimStart().TrimEnd() + sq.Separator;
        //                                        }
        //                                        frmMdl.values = strValue;
        //                                    }
        //                                }

        //                                lst.Add(frmMdl);
        //                                ShortStr = strNM;
        //                                string pattern = @"\d ";
        //                                foreach (shortFrame sMdl in lst)
        //                                {
        //                                    foreach (Match match in Regex.Matches(sMdl.values, pattern))
        //                                    {
        //                                        sMdl.values = Regex.Replace(sMdl.values, pattern, match.Value.TrimEnd());
        //                                    }
        //                                    ShortStr += sMdl.values;
        //                                    string pattern1 = @" \d";
        //                                    foreach (Match match in Regex.Matches(sMdl.values, pattern1))
        //                                    {
        //                                        sMdl.values = Regex.Replace(sMdl.values, pattern1, match.Value.TrimStart());
        //                                    }
        //                                    ShortStr += sMdl.values;
        //                                }

        //                                if (!checkLength(ShortStr, seqList[0].ShortLength))
        //                                {
        //                                    ShortStr = ShortStr.Trim();
        //                                    char[] chr = sq.Separator.ToCharArray();
        //                                    ShortStr = ShortStr.TrimEnd(chr[0]);
        //                                    while (ShortStr.Length > seqList[0].ShortLength)
        //                                    {
        //                                        int lstIndx = ShortStr.LastIndexOf(chr[0]);
        //                                        if (lstIndx > -1)
        //                                            ShortStr = ShortStr.Remove(lstIndx);
        //                                        else
        //                                        {
        //                                            lstIndx = ShortStr.LastIndexOf(' ');
        //                                            ShortStr = ShortStr.Remove(lstIndx);
        //                                        }

        //                                    }
        //                                    ShortStr = ShortStr + chr[0];
        //                                }
        //                                if (beforeShort == ShortStr)
        //                                {
        //                                    lst.RemoveAt(lst.Count - 1);
        //                                }
        //                                i++;
        //                            }
        //                        }
        //                        else flg = 1;
        //                    }
        //                    ShortStr = strNM;
        //                    foreach (shortFrame sMdl in lst.OrderBy(x => x.position))
        //                    {
        //                        ShortStr += sMdl.values;
        //                    }
        //                    break;

        //                case 104:
        //                    if (cat.Manufacturer != null && cat.Manufacturer != "")
        //                    {


        //                        ShortStr += cat.Manufacturer + sq.Separator;
        //                        strNM = ShortStr;
        //                    }
        //                    break;
        //                case 105:
        //                    if (cat.Partno != null && cat.Partno != "")
        //                    {
        //                        ShortStr += cat.Partno + sq.Separator;
        //                        strNM = ShortStr;
        //                    }
        //                    break;
        //                case 106:
        //                    if (cat.Application != null && cat.Application != "")
        //                        ShortStr += cat.Application + sq.Separator;
        //                    break;
        //                case 107:
        //                    if (cat.Drawingno != null && cat.Drawingno != "")
        //                        ShortStr += cat.Drawingno + sq.Separator;
        //                    break;
        //                case 108:
        //                    if (cat.Equipment != null && cat.Equipment.Name != null && cat.Equipment.Name != "")
        //                        ShortStr += cat.Equipment.Name + sq.Separator;
        //                    break;
        //                case 109:
        //                    if (cat.Equipment != null && cat.Equipment.Manufacturer != null && cat.Equipment.Manufacturer != "")
        //                        ShortStr += cat.Equipment.Manufacturer + sq.Separator;
        //                    break;
        //                case 110:
        //                    if (cat.Equipment != null && cat.Equipment.Modelno != null && cat.Equipment.Modelno != "")
        //                        ShortStr += cat.Equipment.Modelno + sq.Separator;
        //                    break;
        //                case 111:
        //                    if (cat.Equipment != null && cat.Equipment.Tagno != null && cat.Equipment.Tagno != "")
        //                        ShortStr += cat.Equipment.Tagno + sq.Separator;
        //                    break;
        //                case 112:
        //                    if (cat.Equipment != null && cat.Equipment.Serialno != null && cat.Equipment.Serialno != "")
        //                        ShortStr += cat.Equipment.Serialno + sq.Separator;
        //                    break;
        //                case 113:
        //                    if (cat.Referenceno != null && cat.Referenceno != "")
        //                        ShortStr += cat.Referenceno + sq.Separator;
        //                    break;
        //                case 114:
        //                    if (cat.Additionalinfo != null && cat.Additionalinfo != "")
        //                        ShortStr += cat.Additionalinfo + sq.Separator;
        //                    break;
        //                case 115:
        //                    if (cat.Equipment != null && cat.Equipment.Additionalinfo != null && cat.Equipment.Additionalinfo != "")
        //                        ShortStr += cat.Equipment.Additionalinfo + sq.Separator;
        //                    break;


        //            }
        //            if (!checkLength(ShortStr, seqList[0].ShortLength))
        //            {
        //                ShortStr = ShortStr.Trim();
        //                char[] chr = sq.Separator.ToCharArray();
        //                ShortStr = ShortStr.TrimEnd(chr[0]);
        //                while (ShortStr.Length > seqList[0].ShortLength)
        //                {
        //                    int lstIndx = ShortStr.LastIndexOf(chr[0]);
        //                    ShortStr = ShortStr.Remove(lstIndx);
        //                }
        //                break;
        //            }
        //        }
        //    }
        //    if (ShortStr.Length != seqList[0].ShortLength)
        //    {
        //        ShortStr = ShortStr.Trim();
        //        int lsIndx = ShortStr.Length;
        //        string str = ShortStr.Substring(lsIndx - 1, 1);
        //        if (str == seqList[0].Separator.Trim())
        //        {
        //            ShortStr = ShortStr.Remove(lsIndx - 1);
        //        }
        //    }
        //    return ShortStr.ToUpper();
        //}

        public string bulkShortDesc(Prosol_Datamaster cat, List<Prosol_Sequence> seqList, Prosol_UOMSettings UOMSet, List<Prosol_Abbrevate> AbbrList)
        {

            string mfrref = "";

            var FormattedQuery = Query.And(Query.EQ("Noun", cat.Noun), Query.EQ("Modifier", cat.Modifier));
            var NMList = _nounModifierRepository.FindOne(FormattedQuery);

            string ShortStr = "", strNM = "";



            List<shortFrame> lst = new List<shortFrame>();
            foreach (Prosol_Sequence sq in seqList)
            {
                if (sq.Required == "Yes")
                {
                    switch (sq.CatId)
                    {
                        case 101:

                            //if (NMList != null && !string.IsNullOrEmpty(NMList.Nounabv))
                            //    ShortStr += NMList.Nounabv + sq.Separator;
                            //else
                            //{


                            //    if (cat.Modifier != "NO MODIFIER" && cat.Modifier != "NO QUALIFIER")
                            //    {
                            //        ShortStr += cat.Noun + " " + cat.Modifier + sq.Separator;

                            //        //if (NMList != null && !string.IsNullOrEmpty(NMList.Modifierabv))
                            //        //    ShortStr += NMList.Modifierabv + sq.Separator;
                            //        //else
                            //        //    ShortStr += cat.Modifier + sq.Separator;
                            //    }
                            //    else ShortStr += cat.Noun + sq.Separator;
                            //}

                            if (NMList.Formatted == 1 || NMList.Formatted == 2)
                            {

                                if (NMList != null && !string.IsNullOrEmpty(NMList.Nounabv))
                                    ShortStr += NMList.Nounabv + sq.Separator;
                                else
                                {
                                    if (cat.Modifier != "NO MODIFIER" && cat.Modifier != "NO QUALIFIER")
                                    {
                                        ShortStr += cat.Noun + " " + cat.Modifier + sq.Separator;


                                    }
                                    else ShortStr += cat.Noun + sq.Separator;
                                }
                            }
                            else
                            {
                                if (cat.Characteristics != null)
                                {

                                    var sObj = cat.Characteristics.OrderBy(x => x.Squence).FirstOrDefault();

                                    string tmpstr = "";

                                    //var abbObj = (from Abb in AbbrList where Abb.Value.Equals(sObj.Value, StringComparison.OrdinalIgnoreCase) select Abb).FirstOrDefault();
                                    //if (abbObj != null && (abbObj.Abbrevated != null && abbObj.Abbrevated != ""))
                                    //{
                                    //    // Abbreivated
                                    //    if (UOMSet.Short_space == "with space")
                                    //    {
                                    //        if (sObj.UOM != null && sObj.UOM != "")
                                    //            ShortStr += abbObj.Abbrevated.TrimStart().TrimEnd() + " " + sObj.UOM + sq.Separator;
                                    //        else ShortStr += abbObj.Abbrevated.TrimStart().TrimEnd() + sq.Separator;
                                    //    }
                                    //    else
                                    //    {
                                    //        if (sObj.UOM != null && sObj.UOM != "")
                                    //            ShortStr += abbObj.Abbrevated.TrimStart().TrimEnd() + sObj.UOM + sq.Separator;
                                    //        else ShortStr += abbObj.Abbrevated.TrimStart().TrimEnd() + sq.Separator;
                                    //    }
                                    //    //frmMdl.values = strValue;
                                    //}
                                    //else
                                    //{
                                    // Abbreivated not exist

                                    if (UOMSet.Short_space == "with space")
                                    {
                                        if (sObj.UOM != null && sObj.UOM != "")
                                            ShortStr += sObj.Value.TrimStart().TrimEnd() + " " + sObj.UOM + sq.Separator;
                                        else ShortStr += sObj.Value.TrimStart().TrimEnd() + sq.Separator;
                                    }
                                    else
                                    {
                                        if (sObj.UOM != null && sObj.UOM != "")
                                            ShortStr += sObj.Value.TrimStart().TrimEnd() + sObj.UOM + sq.Separator;
                                        else ShortStr += sObj.Value.TrimStart().TrimEnd() + sq.Separator;
                                    }
                                    //frmMdl.values = strValue;
                                    //}


                                    //ShortStr += tmpstr;
                                }
                            }

                            strNM = ShortStr;


                            break;

                        case 103:

                            int flg = 0;
                            int i = 0;
                            if (cat.Characteristics != null)
                            {
                                foreach (Prosol_AttributeList chM in cat.Characteristics.OrderBy(x => x.ShortSquence))
                                {
                                    if (NMList.Formatted == 1 || flg == 1 || NMList.Formatted == 2)
                                    {

                                        if (chM.Value != null && chM.Value != "")
                                        {
                                            string strValue = "";
                                            var frmMdl = new shortFrame();
                                            frmMdl.position = chM.Squence;


                                            if (chM.Value.Contains(','))
                                            {
                                                string tmpstr = "";
                                                var abbObj = (from Abb in AbbrList where Abb.Value.Equals(chM.Value, StringComparison.OrdinalIgnoreCase) select Abb).FirstOrDefault();
                                                if (abbObj != null && (abbObj.Abbrevated != null && abbObj.Abbrevated != ""))
                                                {
                                                    tmpstr += abbObj.Abbrevated.TrimStart().TrimEnd() + ',';
                                                }
                                                else
                                                {
                                                    string[] strsplt = chM.Value.Split(',');
                                                    foreach (string str in strsplt)
                                                    {
                                                        //for space split


                                                        abbObj = (from Abb in AbbrList where Abb.Value.Equals(str, StringComparison.OrdinalIgnoreCase) select Abb).FirstOrDefault();
                                                        if (abbObj != null && (abbObj.Abbrevated != null && abbObj.Abbrevated != ""))
                                                            tmpstr += abbObj.Abbrevated.TrimStart().TrimEnd() + ',';
                                                        else tmpstr += str.TrimStart().TrimEnd() + ',';

                                                    }
                                                }
                                                tmpstr = tmpstr.TrimEnd(',');
                                                if (UOMSet.Short_space == "with space")
                                                {
                                                    if (chM.UOM != null && chM.UOM != "")
                                                        strValue += tmpstr + " " + chM.UOM + sq.Separator;
                                                    else strValue += tmpstr + sq.Separator;
                                                }
                                                else
                                                {
                                                    if (chM.UOM != null && chM.UOM != "")
                                                        strValue += tmpstr + chM.UOM + sq.Separator;
                                                    else strValue += tmpstr + sq.Separator;
                                                }
                                                frmMdl.values = strValue;
                                            }
                                            else
                                            {
                                                string tmpstr = "";

                                                var abbObj = (from Abb in AbbrList where Abb.Value.Equals(chM.Value, StringComparison.OrdinalIgnoreCase) select Abb).FirstOrDefault();
                                                if (abbObj != null && (abbObj.Abbrevated != null && abbObj.Abbrevated != ""))
                                                {
                                                    // Abbreivated
                                                    if (UOMSet.Short_space == "with space")
                                                    {
                                                        if (chM.UOM != null && chM.UOM != "")
                                                            strValue += abbObj.Abbrevated.TrimStart().TrimEnd() + " " + chM.UOM + sq.Separator;
                                                        else strValue += abbObj.Abbrevated.TrimStart().TrimEnd() + sq.Separator;
                                                    }
                                                    else
                                                    {
                                                        if (chM.UOM != null && chM.UOM != "")
                                                            strValue += abbObj.Abbrevated.TrimStart().TrimEnd() + chM.UOM + sq.Separator;
                                                        else strValue += abbObj.Abbrevated.TrimStart().TrimEnd() + sq.Separator;
                                                    }
                                                    frmMdl.values = strValue;
                                                }
                                                else
                                                {
                                                    // Abbreivated not exist

                                                    if (UOMSet.Short_space == "with space")
                                                    {
                                                        if (chM.UOM != null && chM.UOM != "")
                                                            strValue += chM.Value.TrimStart().TrimEnd() + " " + chM.UOM + sq.Separator;
                                                        else strValue += chM.Value.TrimStart().TrimEnd() + sq.Separator;
                                                    }
                                                    else
                                                    {
                                                        if (chM.UOM != null && chM.UOM != "")
                                                            strValue += chM.Value.TrimStart().TrimEnd() + chM.UOM + sq.Separator;
                                                        else strValue += chM.Value.TrimStart().TrimEnd() + sq.Separator;
                                                    }
                                                    frmMdl.values = strValue;
                                                }


                                            }

                                            lst.Add(frmMdl);

                                            ShortStr = strNM;
                                            string pattern = " X ";
                                            foreach (shortFrame sMdl in lst)
                                            {
                                                string[] strtmp = { " X " };
                                                var x = sMdl.values.Split(strtmp, StringSplitOptions.RemoveEmptyEntries);
                                                if (Regex.IsMatch(x[0], "^[0-9]+$", RegexOptions.Compiled))
                                                {
                                                    foreach (Match match in Regex.Matches(sMdl.values, pattern))
                                                    {
                                                        sMdl.values = Regex.Replace(sMdl.values, pattern, match.Value.TrimEnd().TrimStart());
                                                    }
                                                    // ShortStr += sMdl.values;
                                                    string pattern1 = " x ";
                                                    foreach (Match match in Regex.Matches(sMdl.values, pattern1))
                                                    {
                                                        sMdl.values = Regex.Replace(sMdl.values, pattern1, match.Value.TrimEnd().TrimStart());
                                                    }
                                                }
                                                ShortStr += sMdl.values;
                                            }

                                            if (!checkLength(ShortStr, seqList[0].ShortLength))
                                            {
                                                ShortStr = ShortStr.Trim();
                                                char[] chr = sq.Separator.ToCharArray();
                                                ShortStr = ShortStr.TrimEnd(chr[0]);
                                                while (ShortStr.Length > seqList[0].ShortLength)
                                                {
                                                    int lstIndx = ShortStr.LastIndexOf(chr[0]);
                                                    if (lstIndx > -1)
                                                    {
                                                        if (lst.Count > 0)
                                                        {

                                                            if (ShortStr.Substring(lstIndx).Length > 1)
                                                            {
                                                                if (ShortStr.Substring(lstIndx).TrimStart(chr[0]) == lst[lst.Count - 1].values.TrimEnd(chr[0]))
                                                                {
                                                                    lst.RemoveAt(lst.Count - 1);
                                                                }
                                                                else
                                                                {
                                                                    int indx = lst[lst.Count - 1].values.TrimEnd(chr[0]).LastIndexOf(chr[0]);
                                                                    lst[lst.Count - 1].values = lst[lst.Count - 1].values.Remove(indx) + chr[0];
                                                                }
                                                            }
                                                        }
                                                        ShortStr = ShortStr.Remove(lstIndx);

                                                    }
                                                    else
                                                    {
                                                        lstIndx = ShortStr.LastIndexOf(' ');
                                                        ShortStr = ShortStr.Remove(lstIndx);
                                                        if (lst.Count > 0)
                                                        {
                                                            int indx = lst[lst.Count - 1].values.LastIndexOf(' ');
                                                            lst[lst.Count - 1].values = lst[lst.Count - 1].values.Remove(indx);
                                                        }
                                                    }

                                                }
                                                ShortStr = ShortStr + chr[0];
                                            }
                                            i++;
                                        }
                                    }
                                    else flg = 1;

                                    //if (chM.Value != null && chM.Value != "")
                                    //{
                                    //    string strValue = "";
                                    //    var frmMdl = new shortFrame();
                                    //    frmMdl.position = chM.Squence;


                                    //    if (chM.Value.Contains(','))
                                    //    {
                                    //        string tmpstr = "";
                                    //        var abbObj = (from Abb in AbbrList where Abb.Value.Equals(chM.Value, StringComparison.OrdinalIgnoreCase) select Abb).FirstOrDefault();
                                    //        if (abbObj != null && (abbObj.Abbrevated != null && abbObj.Abbrevated != ""))
                                    //        {
                                    //            tmpstr += abbObj.Abbrevated.TrimStart().TrimEnd() + ',';
                                    //        }
                                    //        else
                                    //        {
                                    //            string[] strsplt = chM.Value.Split(',');
                                    //            foreach (string str in strsplt)
                                    //            {
                                    //                //for space split
                                    //                if (str.Contains(' '))
                                    //                {
                                    //                    abbObj = (from Abb in AbbrList where Abb.Value.Equals(str, StringComparison.OrdinalIgnoreCase) select Abb).FirstOrDefault();
                                    //                    if (abbObj != null && (abbObj.Abbrevated != null && abbObj.Abbrevated != ""))
                                    //                        tmpstr += abbObj.Abbrevated.TrimStart().TrimEnd() + ',';
                                    //                    else
                                    //                    {
                                    //                        string[] spaceSpt = str.Split(' ');
                                    //                        foreach (string spceStr in spaceSpt)
                                    //                        {
                                    //                            abbObj = (from Abb in AbbrList where Abb.Value.Equals(spceStr, StringComparison.OrdinalIgnoreCase) select Abb).FirstOrDefault();
                                    //                            if (abbObj != null && (abbObj.Abbrevated != null && abbObj.Abbrevated != ""))
                                    //                                tmpstr += abbObj.Abbrevated.TrimStart().TrimEnd() + ' ';
                                    //                            else
                                    //                                tmpstr += spceStr.TrimStart().TrimEnd() + ' ';

                                    //                        }
                                    //                        tmpstr = tmpstr.TrimEnd(' ');
                                    //                    }


                                    //                }
                                    //                else
                                    //                {

                                    //                    abbObj = (from Abb in AbbrList where Abb.Value.Equals(str, StringComparison.OrdinalIgnoreCase) select Abb).FirstOrDefault();
                                    //                    if (abbObj != null && (abbObj.Abbrevated != null && abbObj.Abbrevated != ""))
                                    //                        tmpstr += abbObj.Abbrevated.TrimStart().TrimEnd() + ',';
                                    //                    else tmpstr += str.TrimStart().TrimEnd() + ',';
                                    //                }
                                    //            }
                                    //        }
                                    //        tmpstr = tmpstr.TrimEnd(',');
                                    //        if (UOMSet.Short_space == "with space")
                                    //        {
                                    //            if (chM.UOM != null && chM.UOM != "")
                                    //                strValue += tmpstr + " " + chM.UOM + sq.Separator;
                                    //            else strValue += tmpstr + sq.Separator;
                                    //        }
                                    //        else
                                    //        {
                                    //            if (chM.UOM != null && chM.UOM != "")
                                    //                strValue += tmpstr + chM.UOM + sq.Separator;
                                    //            else strValue += tmpstr + sq.Separator;
                                    //        }
                                    //        frmMdl.values = strValue;
                                    //    }
                                    //    else
                                    //    {
                                    //        string tmpstr = "";
                                    //        if (chM.Value.Contains(' '))
                                    //        {
                                    //            //fore space split

                                    //            var abbObj = (from Abb in AbbrList where Abb.Value.Equals(chM.Value, StringComparison.OrdinalIgnoreCase) select Abb).FirstOrDefault();
                                    //            if (abbObj != null && (abbObj.Abbrevated != null && abbObj.Abbrevated != ""))
                                    //                tmpstr += abbObj.Abbrevated.TrimStart().TrimEnd() + ',';
                                    //            else
                                    //            {
                                    //                string[] spaceSpt = chM.Value.Split(' ');
                                    //                foreach (string spceStr in spaceSpt)
                                    //                {
                                    //                    abbObj = (from Abb in AbbrList where Abb.Value.Equals(spceStr, StringComparison.OrdinalIgnoreCase) select Abb).FirstOrDefault();
                                    //                    if (abbObj != null && (abbObj.Abbrevated != null && abbObj.Abbrevated != ""))
                                    //                        tmpstr += abbObj.Abbrevated.TrimStart().TrimEnd() + ' ';
                                    //                    else
                                    //                        tmpstr += spceStr.TrimStart().TrimEnd() + ' ';

                                    //                }
                                    //                tmpstr = tmpstr.TrimEnd(' ');
                                    //            }
                                    //            tmpstr = tmpstr.Trim(',');
                                    //            if (UOMSet.Short_space == "with space")
                                    //            {
                                    //                if (chM.UOM != null && chM.UOM != "")
                                    //                    strValue += tmpstr.TrimStart().TrimEnd() + " " + chM.UOM + sq.Separator;
                                    //                else strValue += tmpstr.TrimStart().TrimEnd() + sq.Separator;
                                    //            }
                                    //            else
                                    //            {
                                    //                if (chM.UOM != null && chM.UOM != "")
                                    //                    strValue += tmpstr.TrimStart().TrimEnd() + chM.UOM + sq.Separator;
                                    //                else strValue += tmpstr.TrimStart().TrimEnd() + sq.Separator;
                                    //            }
                                    //            frmMdl.values = strValue;

                                    //        }
                                    //        else
                                    //        {
                                    //            var abbObj = (from Abb in AbbrList where Abb.Value.Equals(chM.Value, StringComparison.OrdinalIgnoreCase) select Abb).FirstOrDefault();
                                    //            if (abbObj != null && (abbObj.Abbrevated != null && abbObj.Abbrevated != ""))
                                    //            {
                                    //                // Abbreivated
                                    //                if (UOMSet.Short_space == "with space")
                                    //                {
                                    //                    if (chM.UOM != null && chM.UOM != "")
                                    //                        strValue += abbObj.Abbrevated.TrimStart().TrimEnd() + " " + chM.UOM + sq.Separator;
                                    //                    else strValue += abbObj.Abbrevated.TrimStart().TrimEnd() + sq.Separator;
                                    //                }
                                    //                else
                                    //                {
                                    //                    if (chM.UOM != null && chM.UOM != "")
                                    //                        strValue += abbObj.Abbrevated.TrimStart().TrimEnd() + chM.UOM + sq.Separator;
                                    //                    else strValue += abbObj.Abbrevated.TrimStart().TrimEnd() + sq.Separator;
                                    //                }
                                    //                frmMdl.values = strValue;
                                    //            }
                                    //            else
                                    //            {
                                    //                // Abbreivated not exist

                                    //                if (UOMSet.Short_space == "with space")
                                    //                {
                                    //                    if (chM.UOM != null && chM.UOM != "")
                                    //                        strValue += chM.Value.TrimStart().TrimEnd() + " " + chM.UOM + sq.Separator;
                                    //                    else strValue += chM.Value.TrimStart().TrimEnd() + sq.Separator;
                                    //                }
                                    //                else
                                    //                {
                                    //                    if (chM.UOM != null && chM.UOM != "")
                                    //                        strValue += chM.Value.TrimStart().TrimEnd() + chM.UOM + sq.Separator;
                                    //                    else strValue += chM.Value.TrimStart().TrimEnd() + sq.Separator;
                                    //                }
                                    //                frmMdl.values = strValue;
                                    //            }
                                    //        }

                                    //    }

                                    //    lst.Add(frmMdl);

                                    //    ShortStr = strNM;
                                    //    string pattern = " X ";
                                    //    foreach (shortFrame sMdl in lst)
                                    //    {
                                    //        string[] strtmp = { " X " };
                                    //        var x = sMdl.values.Split(strtmp, StringSplitOptions.RemoveEmptyEntries);
                                    //        if (Regex.IsMatch(x[0], "^[0-9]+$", RegexOptions.Compiled))
                                    //        {
                                    //            foreach (Match match in Regex.Matches(sMdl.values, pattern))
                                    //            {
                                    //                sMdl.values = Regex.Replace(sMdl.values, pattern, match.Value.TrimEnd().TrimStart());
                                    //            }
                                    //            // ShortStr += sMdl.values;
                                    //            string pattern1 = " x ";
                                    //            foreach (Match match in Regex.Matches(sMdl.values, pattern1))
                                    //            {
                                    //                sMdl.values = Regex.Replace(sMdl.values, pattern1, match.Value.TrimEnd().TrimStart());
                                    //            }
                                    //        }
                                    //        ShortStr += sMdl.values;
                                    //    }

                                    //    if (!checkLength(ShortStr, seqList[0].ShortLength))
                                    //    {
                                    //        ShortStr = ShortStr.Trim();
                                    //        char[] chr = sq.Separator.ToCharArray();
                                    //        ShortStr = ShortStr.TrimEnd(chr[0]);
                                    //        while (ShortStr.Length > seqList[0].ShortLength)
                                    //        {
                                    //            int lstIndx = ShortStr.LastIndexOf(chr[0]);
                                    //            if (lstIndx > -1)
                                    //            {
                                    //                if (lst.Count > 0)
                                    //                {

                                    //                    if (ShortStr.Substring(lstIndx).Length > 1)
                                    //                    {
                                    //                        if (ShortStr.Substring(lstIndx).TrimStart(chr[0]) == lst[lst.Count - 1].values.TrimEnd(chr[0]))
                                    //                        {
                                    //                            lst.RemoveAt(lst.Count - 1);
                                    //                        }
                                    //                        else
                                    //                        {
                                    //                            int indx = lst[lst.Count - 1].values.TrimEnd(chr[0]).LastIndexOf(chr[0]);
                                    //                            lst[lst.Count - 1].values = lst[lst.Count - 1].values.Remove(indx) + chr[0];
                                    //                        }
                                    //                    }
                                    //                }
                                    //                ShortStr = ShortStr.Remove(lstIndx);

                                    //            }
                                    //            else
                                    //            {
                                    //                lstIndx = ShortStr.LastIndexOf(' ');
                                    //                ShortStr = ShortStr.Remove(lstIndx);
                                    //                if (lst.Count > 0)
                                    //                {
                                    //                    int indx = lst[lst.Count - 1].values.LastIndexOf(' ');
                                    //                    lst[lst.Count - 1].values = lst[lst.Count - 1].values.Remove(indx);
                                    //                }
                                    //            }

                                    //        }
                                    //        ShortStr = ShortStr + chr[0];
                                    //    }
                                    //    i++;
                                    //}

                                }
                                ShortStr = strNM;
                                foreach (shortFrame sMdl in lst.OrderBy(x => x.position))
                                {
                                    ShortStr += sMdl.values;
                                }

                            }


                            break;

                        case 104:
                            if (cat.Vendorsuppliers != null)
                            {
                                foreach (Vendorsuppliers vs in cat.Vendorsuppliers)
                                {
                                    if (vs.s == 1)
                                    {
                                        if (vs.Name != null && vs.Name != "")
                                        {
                                            var querry = Query.EQ("Name", vs.Name);
                                            var shtmfr = _VendorRepository.FindOne(querry);
                                            if (shtmfr != null)
                                            {
                                                if (shtmfr.ShortDescName != null && shtmfr.ShortDescName != "")
                                                {
                                                    vs.shortmfr = shtmfr.ShortDescName;
                                                }
                                            }
                                            else
                                            {
                                                vs.shortmfr = vs.Name;
                                            }
                                        }
                                        //else
                                        //{
                                        //    vs.shortmfr = vs.Name;
                                        //}

                                        if (vs.shortmfr != null && vs.shortmfr != "" && vs.shortmfr != "undefined")
                                        {
                                            mfrref = vs.Name;
                                            var frmMdl = new shortFrame();
                                            frmMdl.position = 101;
                                            frmMdl.values = vs.shortmfr + sq.Separator;
                                            lst.Add(frmMdl);
                                            ShortStr += vs.shortmfr + sq.Separator;
                                            if (!checkLength(ShortStr, seqList[0].ShortLength))
                                            {
                                                ShortStr = ShortStr.Trim();
                                                char[] chr = sq.Separator.ToCharArray();
                                                ShortStr = ShortStr.TrimEnd(chr[0]);
                                                while (ShortStr.Length > seqList[0].ShortLength)
                                                {
                                                    int lstIndx = ShortStr.LastIndexOf(chr[0]);
                                                    if (lstIndx > -1)
                                                    {
                                                        if (lst.Count > 0)
                                                        {
                                                            if (ShortStr.Substring(lstIndx).Length > 1)
                                                                lst.RemoveAt(lst.Count - 1);
                                                        }
                                                        ShortStr = ShortStr.Remove(lstIndx);

                                                    }
                                                    else
                                                    {
                                                        lstIndx = ShortStr.LastIndexOf(' ');
                                                        ShortStr = ShortStr.Remove(lstIndx);
                                                        if (lst.Count > 0)
                                                        {
                                                            int indx = lst[lst.Count - 1].values.LastIndexOf(' ');
                                                            lst[lst.Count - 1].values = lst[lst.Count - 1].values.Remove(indx);
                                                        }
                                                    }
                                                }
                                                ShortStr = ShortStr + chr[0];
                                            }
                                            break;
                                        }

                                    }
                                }
                            }
                            break;
                        case 105:
                            if (cat.Vendorsuppliers != null)
                            {
                                foreach (Vendorsuppliers vs in cat.Vendorsuppliers)
                                {
                                    if (vs.s == 1 && vs.RefNo != "" && vs.RefNo != null && vs.RefNo != "undefined")
                                    {
                                        string prefix = "";
                                        if (vs.Refflag != null)
                                        {
                                            var flag = Query.EQ("Type", vs.Refflag);
                                            var code = _ReftypeRepository.FindOne(flag);
                                            if (code != null)
                                            {
                                                prefix = code.Code + ":";
                                            }
                                        }
                                        var frmMdl = new shortFrame();
                                        frmMdl.position = 100;
                                        frmMdl.values = vs.RefNo.Trim() + sq.Separator;
                                        lst.Add(frmMdl);
                                        // ShortStr = strNM;

                                        ShortStr += vs.RefNo.Trim() + sq.Separator;
                                        if (!checkLength(ShortStr, seqList[0].ShortLength))
                                        {
                                            ShortStr = ShortStr.Trim();
                                            char[] chr = sq.Separator.ToCharArray();
                                            ShortStr = ShortStr.TrimEnd(chr[0]);
                                            while (ShortStr.Length > seqList[0].ShortLength)
                                            {
                                                int lstIndx = ShortStr.LastIndexOf(chr[0]);
                                                if (lstIndx > -1)
                                                {
                                                    if (lst.Count > 0)
                                                    {
                                                        if (ShortStr.Substring(lstIndx).Length > 1)
                                                            lst.RemoveAt(lst.Count - 1);
                                                    }
                                                    ShortStr = ShortStr.Remove(lstIndx);

                                                }
                                                else
                                                {
                                                    lstIndx = ShortStr.LastIndexOf(' ');
                                                    ShortStr = ShortStr.Remove(lstIndx);
                                                    if (lst.Count > 0)
                                                    {
                                                        int indx = lst[lst.Count - 1].values.LastIndexOf(' ');
                                                        lst[lst.Count - 1].values = lst[lst.Count - 1].values.Remove(indx);
                                                    }
                                                }

                                            }
                                            ShortStr = ShortStr + chr[0];
                                        }
                                        break;
                                    }

                                }
                            }

                            break;
                        case 106:
                            if (cat.Application != null && cat.Application != "")
                                ShortStr += cat.Application + sq.Separator;
                            break;
                        case 107:
                            //if (cat.Drawingno != null && cat.Drawingno != "")
                            //    ShortStr += cat.Drawingno + sq.Separator;


                            foreach (Vendorsuppliers vs in cat.Vendorsuppliers)
                            {
                                if (vs.Refflag.ToUpper() == "DRAWING & POSITION NUMBER" && vs.RefNo != "" && vs.RefNo != null && vs.RefNo != "undefined" && vs.Name == mfrref && vs.Name != "" && vs.Name != null)
                                {
                                    ShortStr += vs.RefNo.Trim() + sq.Separator;
                                    break;
                                }
                            }
                            break;
                        case 108:

                            if (cat.Equipment != null && cat.Equipment.Name != null && cat.Equipment.Name != "" && NMList.Formatted != 0)
                            {
                                var abbObj = (from Abb in AbbrList where Abb.Value.Equals(cat.Equipment.Name, StringComparison.OrdinalIgnoreCase) select Abb).FirstOrDefault();
                                if (abbObj != null && (abbObj.Abbrevated != null && abbObj.Abbrevated != ""))
                                {
                                    ShortStr += "F/" + abbObj.Abbrevated + sq.Separator;
                                }
                                else
                                {
                                    if (cat.Equipment.Name.Contains(' '))
                                    {
                                        string tmpstr = "";

                                        string[] strsplt = cat.Equipment.Name.Split(' ');
                                        foreach (string str in strsplt)
                                        {
                                            abbObj = (from Abb in AbbrList where Abb.Value.Equals(str, StringComparison.OrdinalIgnoreCase) select Abb).FirstOrDefault();
                                            if (abbObj != null && (abbObj.Abbrevated != null && abbObj.Abbrevated != ""))
                                                tmpstr += abbObj.Abbrevated.TrimStart().TrimEnd() + ' ';
                                            else tmpstr += str.TrimStart().TrimEnd() + ' ';
                                        }

                                        tmpstr = tmpstr.TrimEnd(' ');
                                        ShortStr += "F/" + tmpstr + sq.Separator;
                                    }
                                    else
                                    {
                                        ShortStr += "F/" + cat.Equipment.Name + sq.Separator;
                                    }

                                }
                                if (!checkLength(ShortStr, seqList[0].ShortLength))
                                {
                                    ShortStr = ShortStr.Trim();
                                    char[] chr = sq.Separator.ToCharArray();
                                    ShortStr = ShortStr.TrimEnd(chr[0]);
                                    while (ShortStr.Length > seqList[0].ShortLength)
                                    {
                                        int lstIndx = ShortStr.LastIndexOf(chr[0]);
                                        ShortStr = ShortStr.Remove(lstIndx);
                                    }
                                    ShortStr += sq.Separator;
                                    break;
                                }
                            }
                            //ShortStr += "F/" + cat.Equipment.Name + sq.Separator;

                            break;
                        //case 108:

                        //    if (cat.Equipment != null && cat.Equipment.Name != null && cat.Equipment.Name != "" && cat.Equipment.ENS == 1)
                        //    {
                        //        var abbObj = (from Abb in AbbrList where Abb.Value.Equals(cat.Equipment.Name, StringComparison.OrdinalIgnoreCase) select Abb).FirstOrDefault();
                        //        if (abbObj != null && (abbObj.Abbrevated != null && abbObj.Abbrevated != ""))
                        //        {
                        //            ShortStr += "F/" + abbObj.Abbrevated + sq.Separator;
                        //        }
                        //        else
                        //            ShortStr += "F/" + cat.Equipment.Name + sq.Separator;
                        //    }
                        //    //ShortStr += "F/" + cat.Equipment.Name + sq.Separator;

                        //    break;
                        case 109:
                            if (cat.Equipment != null && cat.Equipment.Manufacturer != null && cat.Equipment.Manufacturer != "")
                                ShortStr += cat.Equipment.Manufacturer + sq.Separator;
                            break;
                        case 110:
                            if (cat.Equipment != null && cat.Equipment.Modelno != null && cat.Equipment.Modelno != "")
                                ShortStr += cat.Equipment.Modelno + sq.Separator;
                            break;
                        case 111:
                            if (cat.Equipment != null && cat.Equipment.Tagno != null && cat.Equipment.Tagno != "")
                                ShortStr += cat.Equipment.Tagno + sq.Separator;
                            break;
                        case 112:
                            if (cat.Equipment != null && cat.Equipment.Serialno != null && cat.Equipment.Serialno != "")
                                ShortStr += cat.Equipment.Serialno + sq.Separator;
                            break;
                        //case 108:
                        //    if (cat.Equipment != null && cat.Equipment.Name != null && cat.Equipment.Name != "")
                        //        ShortStr += cat.Equipment.Name + sq.Separator;
                        //    break;
                        //case 109:
                        //    if (cat.Equipment != null && cat.Equipment.Manufacturer != null && cat.Equipment.Manufacturer != "")
                        //        ShortStr += cat.Equipment.Manufacturer + sq.Separator;
                        //    break;
                        //case 110:
                        //    if (cat.Equipment != null && cat.Equipment.Modelno != null && cat.Equipment.Modelno != "")
                        //        ShortStr += cat.Equipment.Modelno + sq.Separator;
                        //    break;
                        //case 111:
                        //    if (cat.Equipment != null && cat.Equipment.Tagno != null && cat.Equipment.Tagno != "")
                        //        ShortStr += cat.Equipment.Tagno + sq.Separator;
                        //    break;
                        //case 112:
                        //    if (cat.Equipment != null && cat.Equipment.Serialno != null && cat.Equipment.Serialno != "")
                        //        ShortStr += cat.Equipment.Serialno + sq.Separator;
                        //    break;
                        case 113:
                            if (cat.Referenceno != null && cat.Referenceno != "")
                                ShortStr += cat.Referenceno + sq.Separator;
                            break;
                        case 114:
                            if (cat.Additionalinfo != null && cat.Additionalinfo != "")
                                ShortStr += cat.Additionalinfo + sq.Separator;
                            break;
                        case 115:
                            if (cat.Equipment != null && cat.Equipment.Additionalinfo != null && cat.Equipment.Additionalinfo != "")
                                ShortStr += cat.Equipment.Additionalinfo + sq.Separator;
                            break;


                    }
                    if (!checkLength(ShortStr, seqList[0].ShortLength))
                    {
                        ShortStr = ShortStr.Trim();
                        char[] chr = sq.Separator.ToCharArray();
                        ShortStr = ShortStr.TrimEnd(chr[0]);
                        while (ShortStr.Length > seqList[0].ShortLength)
                        {
                            int lstIndx = ShortStr.LastIndexOf(chr[0]);
                            ShortStr = ShortStr.Remove(lstIndx);
                        }
                        break;
                    }
                }
            }
            if (ShortStr.Length != seqList[0].ShortLength)
            {
                ShortStr = ShortStr.Trim();
                int lsIndx = ShortStr.Length;
                string str = ShortStr.Substring(lsIndx - 1, 1);
                if (str == seqList[0].Separator.Trim())
                {
                    ShortStr = ShortStr.Remove(lsIndx - 1);
                }
            }
            return ShortStr;


        }
        //public string ShortDesc(Prosol_Datamaster cat)
        //{

        //    string mfrref = "";

        //    var FormattedQuery = Query.And(Query.EQ("Noun", cat.Noun), Query.EQ("Modifier", cat.Modifier));
        //    var NMList = _nounModifierRepository.FindOne(FormattedQuery);
        //    var sort = SortBy.Ascending("Seq").Ascending("Description");

        //    var query = (NMList != null && NMList.Formatted == 1) ? Query.EQ("Description", "Short_Generic") : Query.EQ("Description", "Short_OEM");
        //    string ShortStr = "", strNM = "";

        //    var seqList = _SequenceRepository.FindAll(query, sort).ToList();
        //    var UOMSet = _UOMRepository.FindOne();

        //    var AbbrList = _abbreivateRepository.FindAll();
        //    //Short_Generic
        //    List<shortFrame> lst = new List<shortFrame>();
        //    foreach (Prosol_Sequence sq in seqList)
        //    {
        //        if (sq.Required == "Yes")
        //        {
        //            switch (sq.CatId)
        //            {
        //                case 101:


        //                    if (NMList.Formatted == 1 || NMList.Formatted == 2)
        //                    {
        //                        //var abbObj = (from Abb in AbbrList where Abb.Value.Equals(cat.Noun, StringComparison.OrdinalIgnoreCase) select Abb).FirstOrDefault();
        //                        //if (abbObj != null && (abbObj.Abbrevated != null && abbObj.Abbrevated != ""))
        //                        //    ShortStr += abbObj.Abbrevated + sq.Separator;
        //                        //else ShortStr += cat.Noun + sq.Separator;


        //                        if (NMList.Nounabv != null && NMList.Nounabv != "")
        //                            ShortStr += NMList.Nounabv + sq.Separator;
        //                        else ShortStr += cat.Noun + sq.Separator;
        //                    }
        //                    else
        //                    {
        //                        if (cat.Characteristics != null)
        //                        {
        //                            var sObj = cat.Characteristics.OrderBy(x => x.Squence).FirstOrDefault();


        //                            //var abbObj = (from Abb in AbbrList where Abb.Value.Equals(sObj.Value, StringComparison.OrdinalIgnoreCase) select Abb).FirstOrDefault();
        //                            //if (abbObj != null && (abbObj.Abbrevated != null && abbObj.Abbrevated != ""))
        //                            //    ShortStr += abbObj.Abbrevated + sq.Separator;
        //                            //else ShortStr += sObj.Value + sq.Separator;

        //                            string tmpstr = "";
        //                            if (sObj.Value.Contains(' '))
        //                            {
        //                                //fore space split

        //                                var abbObj = (from Abb in AbbrList where Abb.Value.Equals(sObj.Value, StringComparison.OrdinalIgnoreCase) select Abb).FirstOrDefault();
        //                                if (abbObj != null && (abbObj.Abbrevated != null && abbObj.Abbrevated != ""))
        //                                    ShortStr += abbObj.Abbrevated.TrimStart().TrimEnd() + ',';
        //                                else
        //                                {
        //                                    string[] spaceSpt = sObj.Value.Split(' ');
        //                                    foreach (string spceStr in spaceSpt)
        //                                    {
        //                                        abbObj = (from Abb in AbbrList where Abb.Value.Equals(spceStr, StringComparison.OrdinalIgnoreCase) select Abb).FirstOrDefault();
        //                                        if (abbObj != null && (abbObj.Abbrevated != null && abbObj.Abbrevated != ""))
        //                                            ShortStr += abbObj.Abbrevated.TrimStart().TrimEnd() + ' ';
        //                                        else
        //                                            ShortStr += spceStr.TrimStart().TrimEnd() + ' ';

        //                                    }
        //                                    ShortStr = ShortStr.TrimEnd(' ');
        //                                }
        //                                ShortStr = ShortStr.TrimEnd(',');
        //                                if (UOMSet.Short_space == "with space")
        //                                {
        //                                    if (sObj.UOM != null && sObj.UOM != "")
        //                                        ShortStr += tmpstr.TrimStart().TrimEnd() + " " + sObj.UOM + sq.Separator;
        //                                    else ShortStr += tmpstr.TrimStart().TrimEnd() + sq.Separator;
        //                                }
        //                                else
        //                                {
        //                                    if (sObj.UOM != null && sObj.UOM != "")
        //                                        ShortStr += tmpstr.TrimStart().TrimEnd() + sObj.UOM + sq.Separator;
        //                                    else ShortStr += tmpstr.TrimStart().TrimEnd() + sq.Separator;
        //                                }
        //                                // frmMdl.values = tmpstr;

        //                            }
        //                            else
        //                            {
        //                                var abbObj = (from Abb in AbbrList where Abb.Value.Equals(sObj.Value, StringComparison.OrdinalIgnoreCase) select Abb).FirstOrDefault();
        //                                if (abbObj != null && (abbObj.Abbrevated != null && abbObj.Abbrevated != ""))
        //                                {
        //                                    // Abbreivated
        //                                    if (UOMSet.Short_space == "with space")
        //                                    {
        //                                        if (sObj.UOM != null && sObj.UOM != "")
        //                                            ShortStr += abbObj.Abbrevated.TrimStart().TrimEnd() + " " + sObj.UOM + sq.Separator;
        //                                        else ShortStr += abbObj.Abbrevated.TrimStart().TrimEnd() + sq.Separator;
        //                                    }
        //                                    else
        //                                    {
        //                                        if (sObj.UOM != null && sObj.UOM != "")
        //                                            ShortStr += abbObj.Abbrevated.TrimStart().TrimEnd() + sObj.UOM + sq.Separator;
        //                                        else ShortStr += abbObj.Abbrevated.TrimStart().TrimEnd() + sq.Separator;
        //                                    }
        //                                    //frmMdl.values = strValue;
        //                                }
        //                                else
        //                                {
        //                                    // Abbreivated not exist

        //                                    if (UOMSet.Short_space == "with space")
        //                                    {
        //                                        if (sObj.UOM != null && sObj.UOM != "")
        //                                            ShortStr += sObj.Value.TrimStart().TrimEnd() + " " + sObj.UOM + sq.Separator;
        //                                        else ShortStr += sObj.Value.TrimStart().TrimEnd() + sq.Separator;
        //                                    }
        //                                    else
        //                                    {
        //                                        if (sObj.UOM != null && sObj.UOM != "")
        //                                            ShortStr += sObj.Value.TrimStart().TrimEnd() + sObj.UOM + sq.Separator;
        //                                        else ShortStr += sObj.Value.TrimStart().TrimEnd() + sq.Separator;
        //                                    }
        //                                    //frmMdl.values = strValue;
        //                                }
        //                            }

        //                            //ShortStr += tmpstr;
        //                        }
        //                    }
        //                    strNM = ShortStr;
        //                    //var nounabbr = (from Abb in AbbrList where Abb.Value.Equals(cat.Noun, StringComparison.OrdinalIgnoreCase) select Abb).FirstOrDefault();
        //                    //if (nounabbr != null && (nounabbr.Abbrevated != null && nounabbr.Abbrevated != ""))
        //                    //{
        //                    //    ShortStr += nounabbr.Abbrevated + sq.Separator;
        //                    //}
        //                    //else ShortStr += cat.Noun + sq.Separator;

        //                    break;
        //                //case 102:
        //                //    if (cat.Modifier != "NO DEFINER" && cat.Modifier != "NO MODIFIER")
        //                //    {
        //                //        if (NMList.Formatted == 1)
        //                //        {

        //                //            if (NMList.Modifierabv != null && NMList.Modifierabv != "")
        //                //                ShortStr += NMList.Modifierabv + sq.Separator;
        //                //            else ShortStr += cat.Modifier + sq.Separator;



        //                //            strNM = ShortStr;
        //                //        }
        //                //    }
        //                //    break;
        //                case 103:
        //                    int flg = 0;


        //                    //  int[] arrPos= new int[cat.Characteristics.Count];
        //                    //  string[] arrVal = new string[cat.Characteristics.Count];
        //                    int i = 0;
        //                    if (cat.Characteristics != null)
        //                    {
        //                        foreach (Prosol_AttributeList chM in cat.Characteristics.OrderBy(x => x.ShortSquence))
        //                        {
        //                            if (NMList.Formatted == 1 || flg == 1 || NMList.Formatted == 2)
        //                            {

        //                                if (chM.Value != null && chM.Value != "")
        //                                {
        //                                    string strValue = "";
        //                                    var frmMdl = new shortFrame();
        //                                    frmMdl.position = chM.Squence;


        //                                    if (chM.Value.Contains(','))
        //                                    {
        //                                        string tmpstr = "";
        //                                        var abbObj = (from Abb in AbbrList where Abb.Value.Equals(chM.Value, StringComparison.OrdinalIgnoreCase) select Abb).FirstOrDefault();
        //                                        if (abbObj != null && (abbObj.Abbrevated != null && abbObj.Abbrevated != ""))
        //                                        {
        //                                            tmpstr += abbObj.Abbrevated.TrimStart().TrimEnd() + ',';
        //                                        }
        //                                        else
        //                                        {
        //                                            string[] strsplt = chM.Value.Split(',');
        //                                            foreach (string str in strsplt)
        //                                            {
        //                                                //for space split
        //                                                if (str.Contains(' '))
        //                                                {
        //                                                    abbObj = (from Abb in AbbrList where Abb.Value.Equals(str, StringComparison.OrdinalIgnoreCase) select Abb).FirstOrDefault();
        //                                                    if (abbObj != null && (abbObj.Abbrevated != null && abbObj.Abbrevated != ""))
        //                                                        tmpstr += abbObj.Abbrevated.TrimStart().TrimEnd() + ',';
        //                                                    else
        //                                                    {
        //                                                        string[] spaceSpt = str.Split(' ');
        //                                                        foreach (string spceStr in spaceSpt)
        //                                                        {
        //                                                            abbObj = (from Abb in AbbrList where Abb.Value.Equals(spceStr, StringComparison.OrdinalIgnoreCase) select Abb).FirstOrDefault();
        //                                                            if (abbObj != null && (abbObj.Abbrevated != null && abbObj.Abbrevated != ""))
        //                                                                tmpstr += abbObj.Abbrevated.TrimStart().TrimEnd() + ' ';
        //                                                            else
        //                                                                tmpstr += spceStr.TrimStart().TrimEnd() + ' ';

        //                                                        }
        //                                                        tmpstr = tmpstr.TrimEnd(' ');
        //                                                    }


        //                                                }
        //                                                else
        //                                                {

        //                                                    abbObj = (from Abb in AbbrList where Abb.Value.Equals(str, StringComparison.OrdinalIgnoreCase) select Abb).FirstOrDefault();
        //                                                    if (abbObj != null && (abbObj.Abbrevated != null && abbObj.Abbrevated != ""))
        //                                                        tmpstr += abbObj.Abbrevated.TrimStart().TrimEnd() + ',';
        //                                                    else tmpstr += str.TrimStart().TrimEnd() + ',';
        //                                                }
        //                                            }
        //                                        }
        //                                        tmpstr = tmpstr.TrimEnd(',');
        //                                        if (UOMSet.Short_space == "with space")
        //                                        {
        //                                            if (chM.UOM != null && chM.UOM != "")
        //                                                strValue += tmpstr + " " + chM.UOM + sq.Separator;
        //                                            else strValue += tmpstr + sq.Separator;
        //                                        }
        //                                        else
        //                                        {
        //                                            if (chM.UOM != null && chM.UOM != "")
        //                                                strValue += tmpstr + chM.UOM + sq.Separator;
        //                                            else strValue += tmpstr + sq.Separator;
        //                                        }
        //                                        frmMdl.values = strValue;
        //                                    }
        //                                    else
        //                                    {
        //                                        string tmpstr = "";
        //                                        if (chM.Value.Contains(' '))
        //                                        {
        //                                            //fore space split

        //                                            var abbObj = (from Abb in AbbrList where Abb.Value.Equals(chM.Value, StringComparison.OrdinalIgnoreCase) select Abb).FirstOrDefault();
        //                                            if (abbObj != null && (abbObj.Abbrevated != null && abbObj.Abbrevated != ""))
        //                                                tmpstr += abbObj.Abbrevated.TrimStart().TrimEnd() + ',';
        //                                            else
        //                                            {
        //                                                string[] spaceSpt = chM.Value.Split(' ');
        //                                                foreach (string spceStr in spaceSpt)
        //                                                {
        //                                                    abbObj = (from Abb in AbbrList where Abb.Value.Equals(spceStr, StringComparison.OrdinalIgnoreCase) select Abb).FirstOrDefault();
        //                                                    if (abbObj != null && (abbObj.Abbrevated != null && abbObj.Abbrevated != ""))
        //                                                        tmpstr += abbObj.Abbrevated.TrimStart().TrimEnd() + ' ';
        //                                                    else
        //                                                        tmpstr += spceStr.TrimStart().TrimEnd() + ' ';

        //                                                }
        //                                                tmpstr = tmpstr.TrimEnd(' ');
        //                                            }
        //                                            tmpstr = tmpstr.Trim(',');
        //                                            if (UOMSet.Short_space == "with space")
        //                                            {
        //                                                if (chM.UOM != null && chM.UOM != "")
        //                                                    strValue += tmpstr.TrimStart().TrimEnd() + " " + chM.UOM + sq.Separator;
        //                                                else strValue += tmpstr.TrimStart().TrimEnd() + sq.Separator;
        //                                            }
        //                                            else
        //                                            {
        //                                                if (chM.UOM != null && chM.UOM != "")
        //                                                    strValue += tmpstr.TrimStart().TrimEnd() + chM.UOM + sq.Separator;
        //                                                else strValue += tmpstr.TrimStart().TrimEnd() + sq.Separator;
        //                                            }
        //                                            frmMdl.values = strValue;

        //                                        }
        //                                        else
        //                                        {
        //                                            var abbObj = (from Abb in AbbrList where Abb.Value.Equals(chM.Value, StringComparison.OrdinalIgnoreCase) select Abb).FirstOrDefault();
        //                                            if (abbObj != null && (abbObj.Abbrevated != null && abbObj.Abbrevated != ""))
        //                                            {
        //                                                // Abbreivated
        //                                                if (UOMSet.Short_space == "with space")
        //                                                {
        //                                                    if (chM.UOM != null && chM.UOM != "")
        //                                                        strValue += abbObj.Abbrevated.TrimStart().TrimEnd() + " " + chM.UOM + sq.Separator;
        //                                                    else strValue += abbObj.Abbrevated.TrimStart().TrimEnd() + sq.Separator;
        //                                                }
        //                                                else
        //                                                {
        //                                                    if (chM.UOM != null && chM.UOM != "")
        //                                                        strValue += abbObj.Abbrevated.TrimStart().TrimEnd() + chM.UOM + sq.Separator;
        //                                                    else strValue += abbObj.Abbrevated.TrimStart().TrimEnd() + sq.Separator;
        //                                                }
        //                                                frmMdl.values = strValue;
        //                                            }
        //                                            else
        //                                            {
        //                                                // Abbreivated not exist

        //                                                if (UOMSet.Short_space == "with space")
        //                                                {
        //                                                    if (chM.UOM != null && chM.UOM != "")
        //                                                        strValue += chM.Value.TrimStart().TrimEnd() + " " + chM.UOM + sq.Separator;
        //                                                    else strValue += chM.Value.TrimStart().TrimEnd() + sq.Separator;
        //                                                }
        //                                                else
        //                                                {
        //                                                    if (chM.UOM != null && chM.UOM != "")
        //                                                        strValue += chM.Value.TrimStart().TrimEnd() + chM.UOM + sq.Separator;
        //                                                    else strValue += chM.Value.TrimStart().TrimEnd() + sq.Separator;
        //                                                }
        //                                                frmMdl.values = strValue;
        //                                            }
        //                                        }

        //                                    }

        //                                    lst.Add(frmMdl);

        //                                    ShortStr = strNM;
        //                                    string pattern = " X ";
        //                                    foreach (shortFrame sMdl in lst)
        //                                    {
        //                                        string[] strtmp = { " X " };
        //                                        var x = sMdl.values.Split(strtmp, StringSplitOptions.RemoveEmptyEntries);
        //                                        if (Regex.IsMatch(x[0], "^[0-9]+$", RegexOptions.Compiled))
        //                                        {
        //                                            foreach (Match match in Regex.Matches(sMdl.values, pattern))
        //                                            {
        //                                                sMdl.values = Regex.Replace(sMdl.values, pattern, match.Value.TrimEnd().TrimStart());
        //                                            }
        //                                            // ShortStr += sMdl.values;
        //                                            string pattern1 = " x ";
        //                                            foreach (Match match in Regex.Matches(sMdl.values, pattern1))
        //                                            {
        //                                                sMdl.values = Regex.Replace(sMdl.values, pattern1, match.Value.TrimEnd().TrimStart());
        //                                            }
        //                                        }
        //                                        ShortStr += sMdl.values;
        //                                    }

        //                                    if (!checkLength(ShortStr, seqList[0].ShortLength))
        //                                    {
        //                                        ShortStr = ShortStr.Trim();
        //                                        char[] chr = sq.Separator.ToCharArray();
        //                                        ShortStr = ShortStr.TrimEnd(chr[0]);
        //                                        while (ShortStr.Length > seqList[0].ShortLength)
        //                                        {
        //                                            int lstIndx = ShortStr.LastIndexOf(chr[0]);
        //                                            if (lstIndx > -1)
        //                                            {
        //                                                if (lst.Count > 0)
        //                                                {

        //                                                    if (ShortStr.Substring(lstIndx).Length > 1)
        //                                                    {
        //                                                        if (ShortStr.Substring(lstIndx).TrimStart(chr[0]) == lst[lst.Count - 1].values.TrimEnd(chr[0]))
        //                                                        {
        //                                                            lst.RemoveAt(lst.Count - 1);
        //                                                        }
        //                                                        else
        //                                                        {
        //                                                            int indx = lst[lst.Count - 1].values.TrimEnd(chr[0]).LastIndexOf(chr[0]);
        //                                                            lst[lst.Count - 1].values = lst[lst.Count - 1].values.Remove(indx) + chr[0];
        //                                                        }
        //                                                    }
        //                                                }
        //                                                ShortStr = ShortStr.Remove(lstIndx);

        //                                            }
        //                                            else
        //                                            {
        //                                                lstIndx = ShortStr.LastIndexOf(' ');
        //                                                ShortStr = ShortStr.Remove(lstIndx);
        //                                                if (lst.Count > 0)
        //                                                {
        //                                                    int indx = lst[lst.Count - 1].values.LastIndexOf(' ');
        //                                                    lst[lst.Count - 1].values = lst[lst.Count - 1].values.Remove(indx);
        //                                                }
        //                                            }

        //                                        }
        //                                        ShortStr = ShortStr + chr[0];
        //                                    }
        //                                    i++;
        //                                }
        //                            }
        //                            else flg = 1;
        //                        }
        //                        ShortStr = strNM;
        //                        foreach (shortFrame sMdl in lst.OrderBy(x => x.position))
        //                        {
        //                            ShortStr += sMdl.values;
        //                        }
        //                    }

        //                    break;

        //                case 104:
        //                    if (cat.Vendorsuppliers != null)
        //                    {
        //                        foreach (Vendorsuppliers vs in cat.Vendorsuppliers)
        //                        {
        //                            if (vs.s == 1)
        //                            {
        //                                if (vs.Name != null && vs.Name != "")
        //                                {
        //                                    var querry = Query.EQ("Name", vs.Name);
        //                                    var shtmfr = _VendorRepository.FindOne(querry);
        //                                    if (shtmfr != null)
        //                                    {
        //                                        if (shtmfr.ShortDescName != null && shtmfr.ShortDescName != "")
        //                                        {
        //                                            vs.shortmfr = shtmfr.ShortDescName;
        //                                        }
        //                                    }
        //                                    else
        //                                    {
        //                                        vs.shortmfr = vs.Name;
        //                                    }
        //                                }
        //                                //else
        //                                //{
        //                                //    vs.shortmfr = vs.Name;
        //                                //}

        //                                if (vs.shortmfr != null && vs.shortmfr != "" && vs.shortmfr != "undefined")
        //                                {
        //                                    mfrref = vs.Name;
        //                                    var frmMdl = new shortFrame();
        //                                    frmMdl.position = 101;
        //                                    frmMdl.values = vs.shortmfr + sq.Separator;
        //                                    lst.Add(frmMdl);
        //                                    ShortStr += vs.shortmfr + sq.Separator;
        //                                    if (!checkLength(ShortStr, seqList[0].ShortLength))
        //                                    {
        //                                        ShortStr = ShortStr.Trim();
        //                                        char[] chr = sq.Separator.ToCharArray();
        //                                        ShortStr = ShortStr.TrimEnd(chr[0]);
        //                                        while (ShortStr.Length > seqList[0].ShortLength)
        //                                        {
        //                                            int lstIndx = ShortStr.LastIndexOf(chr[0]);
        //                                            if (lstIndx > -1)
        //                                            {
        //                                                if (lst.Count > 0)
        //                                                {
        //                                                    if (ShortStr.Substring(lstIndx).Length > 1)
        //                                                        lst.RemoveAt(lst.Count - 1);
        //                                                }
        //                                                ShortStr = ShortStr.Remove(lstIndx);

        //                                            }
        //                                            else
        //                                            {
        //                                                lstIndx = ShortStr.LastIndexOf(' ');
        //                                                ShortStr = ShortStr.Remove(lstIndx);
        //                                                if (lst.Count > 0)
        //                                                {
        //                                                    int indx = lst[lst.Count - 1].values.LastIndexOf(' ');
        //                                                    lst[lst.Count - 1].values = lst[lst.Count - 1].values.Remove(indx);
        //                                                }
        //                                            }
        //                                        }
        //                                        ShortStr = ShortStr + chr[0];
        //                                    }
        //                                    break;
        //                                }

        //                            }
        //                        }
        //                    }
        //                    break;
        //                case 105:
        //                    if (cat.Vendorsuppliers != null)
        //                    {
        //                        foreach (Vendorsuppliers vs in cat.Vendorsuppliers)
        //                        {
        //                            if (vs.s == 1 && vs.RefNo != "" && vs.RefNo != null && vs.RefNo != "undefined")
        //                            {
        //                                string prefix = "";
        //                                if (vs.Refflag != null)
        //                                {
        //                                    var flag = Query.EQ("Type", vs.Refflag);
        //                                    var code = _ReftypeRepository.FindOne(flag);
        //                                    if (code != null)
        //                                    {
        //                                        prefix = code.Code + ":";
        //                                    }
        //                                }
        //                                var frmMdl = new shortFrame();
        //                                frmMdl.position = 100;
        //                                frmMdl.values = prefix + vs.RefNo.Trim() + sq.Separator;
        //                                lst.Add(frmMdl);
        //                                // ShortStr = strNM;

        //                                ShortStr += prefix + vs.RefNo.Trim() + sq.Separator;
        //                                if (!checkLength(ShortStr, seqList[0].ShortLength))
        //                                {
        //                                    ShortStr = ShortStr.Trim();
        //                                    char[] chr = sq.Separator.ToCharArray();
        //                                    ShortStr = ShortStr.TrimEnd(chr[0]);
        //                                    while (ShortStr.Length > seqList[0].ShortLength)
        //                                    {
        //                                        int lstIndx = ShortStr.LastIndexOf(chr[0]);
        //                                        if (lstIndx > -1)
        //                                        {
        //                                            if (lst.Count > 0)
        //                                            {
        //                                                if (ShortStr.Substring(lstIndx).Length > 1)
        //                                                    lst.RemoveAt(lst.Count - 1);
        //                                            }
        //                                            ShortStr = ShortStr.Remove(lstIndx);

        //                                        }
        //                                        else
        //                                        {
        //                                            lstIndx = ShortStr.LastIndexOf(' ');
        //                                            ShortStr = ShortStr.Remove(lstIndx);
        //                                            if (lst.Count > 0)
        //                                            {
        //                                                int indx = lst[lst.Count - 1].values.LastIndexOf(' ');
        //                                                lst[lst.Count - 1].values = lst[lst.Count - 1].values.Remove(indx);
        //                                            }
        //                                        }

        //                                    }
        //                                    ShortStr = ShortStr + chr[0];
        //                                }
        //                                break;
        //                            }

        //                        }
        //                    }
        //                    //foreach (Vendorsuppliers vs in cat.Vendorsuppliers)
        //                    //{
        //                    //    if (vs.s == 1 && vs.RefNo != "" && vs.RefNo != null && vs.RefNo != "undefined")
        //                    //    {
        //                    //        var frmMdl = new shortFrame();
        //                    //        frmMdl.position = 100;
        //                    //        frmMdl.values = vs.RefNo.Trim() + sq.Separator;
        //                    //        lst.Add(frmMdl);
        //                    //        // ShortStr = strNM;

        //                    //        ShortStr += vs.RefNo.Trim() + sq.Separator;
        //                    //        if (!checkLength(ShortStr, seqList[0].ShortLength))
        //                    //        {
        //                    //            ShortStr = ShortStr.Trim();
        //                    //            char[] chr = sq.Separator.ToCharArray();
        //                    //            ShortStr = ShortStr.TrimEnd(chr[0]);
        //                    //            while (ShortStr.Length > seqList[0].ShortLength)
        //                    //            {
        //                    //                int lstIndx = ShortStr.LastIndexOf(chr[0]);
        //                    //                if (lstIndx > -1)
        //                    //                {
        //                    //                    if (lst.Count > 0)
        //                    //                    {
        //                    //                        if (ShortStr.Substring(lstIndx).Length > 1)
        //                    //                            lst.RemoveAt(lst.Count - 1);
        //                    //                    }
        //                    //                    ShortStr = ShortStr.Remove(lstIndx);

        //                    //                }
        //                    //                else
        //                    //                {
        //                    //                    lstIndx = ShortStr.LastIndexOf(' ');
        //                    //                    ShortStr = ShortStr.Remove(lstIndx);
        //                    //                    if (lst.Count > 0)
        //                    //                    {
        //                    //                        int indx = lst[lst.Count - 1].values.LastIndexOf(' ');
        //                    //                        lst[lst.Count - 1].values = lst[lst.Count - 1].values.Remove(indx);
        //                    //                    }
        //                    //                }

        //                    //            }
        //                    //            ShortStr = ShortStr + chr[0];
        //                    //        }
        //                    //        break;
        //                    //    }

        //                    //}
        //                    break;
        //                case 106:
        //                    if (cat.Application != null && cat.Application != "")
        //                        ShortStr += cat.Application + sq.Separator;
        //                    break;
        //                case 107:
        //                    //if (cat.Drawingno != null && cat.Drawingno != "")
        //                    //    ShortStr += cat.Drawingno + sq.Separator;


        //                    foreach (Vendorsuppliers vs in cat.Vendorsuppliers)
        //                    {
        //                        if (vs.Refflag.ToUpper() == "DRAWING & POSITION NUMBER" && vs.RefNo != "" && vs.RefNo != null && vs.RefNo != "undefined" && vs.Name == mfrref && vs.Name != "" && vs.Name != null)
        //                        {
        //                            ShortStr += vs.RefNo.Trim() + sq.Separator;
        //                            break;
        //                        }
        //                    }
        //                    break;
        //                case 108:

        //                    if (cat.Equipment != null && cat.Equipment.Name != null && cat.Equipment.Name != "" && (cat.Equipment.ENS == 1 || NMList.Formatted == 0))
        //                    {
        //                        var abbObj = (from Abb in AbbrList where Abb.Value.Equals(cat.Equipment.Name, StringComparison.OrdinalIgnoreCase) select Abb).FirstOrDefault();
        //                        if (abbObj != null && (abbObj.Abbrevated != null && abbObj.Abbrevated != ""))
        //                        {
        //                            ShortStr += "F/" + abbObj.Abbrevated + sq.Separator;
        //                        }
        //                        else
        //                        {
        //                            if (cat.Equipment.Name.Contains(' '))
        //                            {
        //                                string tmpstr = "";

        //                                string[] strsplt = cat.Equipment.Name.Split(' ');
        //                                foreach (string str in strsplt)
        //                                {
        //                                    abbObj = (from Abb in AbbrList where Abb.Value.Equals(str, StringComparison.OrdinalIgnoreCase) select Abb).FirstOrDefault();
        //                                    if (abbObj != null && (abbObj.Abbrevated != null && abbObj.Abbrevated != ""))
        //                                        tmpstr += abbObj.Abbrevated.TrimStart().TrimEnd() + ' ';
        //                                    else tmpstr += str.TrimStart().TrimEnd() + ' ';
        //                                }

        //                                tmpstr = tmpstr.TrimEnd(' ');
        //                                ShortStr += "F/" + tmpstr + sq.Separator;
        //                            }
        //                            else
        //                            {
        //                                ShortStr += "F/" + cat.Equipment.Name + sq.Separator;
        //                            }

        //                        }
        //                    }
        //                    //ShortStr += "F/" + cat.Equipment.Name + sq.Separator;

        //                    break;
        //                //case 108:

        //                //    if (cat.Equipment != null && cat.Equipment.Name != null && cat.Equipment.Name != "" && cat.Equipment.ENS == 1)
        //                //    {
        //                //        var abbObj = (from Abb in AbbrList where Abb.Value.Equals(cat.Equipment.Name, StringComparison.OrdinalIgnoreCase) select Abb).FirstOrDefault();
        //                //        if (abbObj != null && (abbObj.Abbrevated != null && abbObj.Abbrevated != ""))
        //                //        {
        //                //            ShortStr += "F/" + abbObj.Abbrevated + sq.Separator;
        //                //        }
        //                //        else
        //                //            ShortStr += "F/" + cat.Equipment.Name + sq.Separator;
        //                //    }
        //                //    //ShortStr += "F/" + cat.Equipment.Name + sq.Separator;

        //                //    break;
        //                case 109:
        //                    if (cat.Equipment != null && cat.Equipment.Manufacturer != null && cat.Equipment.Manufacturer != "")
        //                        ShortStr += cat.Equipment.Manufacturer + sq.Separator;
        //                    break;
        //                case 110:
        //                    if (cat.Equipment != null && cat.Equipment.Modelno != null && cat.Equipment.Modelno != "" && (cat.Equipment.EMS == 1 || NMList.Formatted == 0))
        //                        ShortStr += cat.Equipment.Modelno + sq.Separator;
        //                    break;
        //                case 111:
        //                    if (cat.Equipment != null && cat.Equipment.Tagno != null && cat.Equipment.Tagno != "")
        //                        ShortStr += cat.Equipment.Tagno + sq.Separator;
        //                    break;
        //                case 112:
        //                    if (cat.Equipment != null && cat.Equipment.Serialno != null && cat.Equipment.Serialno != "")
        //                        ShortStr += cat.Equipment.Serialno + sq.Separator;
        //                    break;
        //                //case 108:
        //                //    if (cat.Equipment != null && cat.Equipment.Name != null && cat.Equipment.Name != "")
        //                //        ShortStr += cat.Equipment.Name + sq.Separator;
        //                //    break;
        //                //case 109:
        //                //    if (cat.Equipment != null && cat.Equipment.Manufacturer != null && cat.Equipment.Manufacturer != "")
        //                //        ShortStr += cat.Equipment.Manufacturer + sq.Separator;
        //                //    break;
        //                //case 110:
        //                //    if (cat.Equipment != null && cat.Equipment.Modelno != null && cat.Equipment.Modelno != "")
        //                //        ShortStr += cat.Equipment.Modelno + sq.Separator;
        //                //    break;
        //                //case 111:
        //                //    if (cat.Equipment != null && cat.Equipment.Tagno != null && cat.Equipment.Tagno != "")
        //                //        ShortStr += cat.Equipment.Tagno + sq.Separator;
        //                //    break;
        //                //case 112:
        //                //    if (cat.Equipment != null && cat.Equipment.Serialno != null && cat.Equipment.Serialno != "")
        //                //        ShortStr += cat.Equipment.Serialno + sq.Separator;
        //                //    break;
        //                case 113:
        //                    if (cat.Referenceno != null && cat.Referenceno != "")
        //                        ShortStr += cat.Referenceno + sq.Separator;
        //                    break;
        //                case 114:
        //                    if (cat.Additionalinfo != null && cat.Additionalinfo != "")
        //                        ShortStr += cat.Additionalinfo + sq.Separator;
        //                    break;
        //                case 115:
        //                    if (cat.Equipment != null && cat.Equipment.Additionalinfo != null && cat.Equipment.Additionalinfo != "")
        //                        ShortStr += cat.Equipment.Additionalinfo + sq.Separator;
        //                    break;


        //            }
        //            if (!checkLength(ShortStr, seqList[0].ShortLength))
        //            {
        //                ShortStr = ShortStr.Trim();
        //                char[] chr = sq.Separator.ToCharArray();
        //                ShortStr = ShortStr.TrimEnd(chr[0]);
        //                while (ShortStr.Length > seqList[0].ShortLength)
        //                {
        //                    int lstIndx = ShortStr.LastIndexOf(chr[0]);
        //                    ShortStr = ShortStr.Remove(lstIndx);
        //                }
        //                break;
        //            }
        //        }
        //    }
        //    if (ShortStr.Length != seqList[0].ShortLength)
        //    {
        //        ShortStr = ShortStr.Trim();
        //        int lsIndx = ShortStr.Length;
        //        string str = ShortStr.Substring(lsIndx - 1, 1);
        //        if (str == seqList[0].Separator.Trim())
        //        {
        //            ShortStr = ShortStr.Remove(lsIndx - 1);
        //        }
        //    }
        //    return ShortStr;


        //}


        public string ShortDesc(Prosol_Datamaster cat)
        {

            string mfrref = "";

            var FormattedQuery = Query.And(Query.EQ("Noun", cat.Noun), Query.EQ("Modifier", cat.Modifier));
            var NMList = _nounModifierRepository.FindOne(FormattedQuery);
            var cSort = SortBy.Descending("Mandatory");
            var CharList = _CharacteristicRepository.FindAll(FormattedQuery, cSort).ToList();

            var sort = SortBy.Ascending("Seq").Ascending("Description");

            var query = (NMList != null && NMList.Formatted == 1) ? Query.EQ("Description", "Short_Generic") : Query.EQ("Description", "Short_OEM");
            string ShortStr = "", strNM = "";

            var seqList = _SequenceRepository.FindAll(query, sort).ToList();
            var UOMSet = _UOMRepository.FindOne();

            var AbbrList = _abbreivateRepository.FindAll();
            bool isRP = NMList.RP == "MM" ? true : false;
            List<shortFrame> lst = new List<shortFrame>();
            foreach (Prosol_Sequence sq in seqList)
            {
                if (sq.Required == "Yes")
                {
                    switch (sq.CatId)
                    {
                        case 101:

                            //if (NMList != null && !string.IsNullOrEmpty(NMList.Nounabv))
                            //    ShortStr += NMList.Nounabv + sq.Separator;
                            //else
                            //{


                            //    if (cat.Modifier != "NO MODIFIER" && cat.Modifier != "NO QUALIFIER")
                            //    {
                            //        ShortStr += cat.Noun + " " + cat.Modifier + sq.Separator;

                            //        //if (NMList != null && !string.IsNullOrEmpty(NMList.Modifierabv))
                            //        //    ShortStr += NMList.Modifierabv + sq.Separator;
                            //        //else
                            //        //    ShortStr += cat.Modifier + sq.Separator;
                            //    }
                            //    else ShortStr += cat.Noun + sq.Separator;
                            //}

                            if (NMList.Formatted == 1 || NMList.Formatted == 2)
                            {

                                if (NMList != null && !string.IsNullOrEmpty(NMList.Nounabv))
                                    ShortStr += NMList.Nounabv + sq.Separator;
                                else
                                {
                                    if (cat.Modifier != "NO MODIFIER" && cat.Modifier != "NO QUALIFIER" && cat.Modifier != "--")
                                    {
                                        ShortStr += cat.Noun + "," + cat.Modifier + sq.Separator;


                                    }
                                    else ShortStr += cat.Noun + sq.Separator;
                                }
                            }
                            else
                            {
                                //if (cat.Characteristics != null)
                                //{

                                //    var sObj = cat.Characteristics.OrderBy(x => x.Squence).FirstOrDefault();

                                //    string tmpstr = "";

                                //    //var abbObj = (from Abb in AbbrList where Abb.Value.Equals(sObj.Value, StringComparison.OrdinalIgnoreCase) select Abb).FirstOrDefault();
                                //    //if (abbObj != null && (abbObj.Abbrevated != null && abbObj.Abbrevated != ""))
                                //    //{
                                //    //    // Abbreivated
                                //    //    if (UOMSet.Short_space == "with space")
                                //    //    {
                                //    //        if (sObj.UOM != null && sObj.UOM != "")
                                //    //            ShortStr += abbObj.Abbrevated.TrimStart().TrimEnd() + " " + sObj.UOM + sq.Separator;
                                //    //        else ShortStr += abbObj.Abbrevated.TrimStart().TrimEnd() + sq.Separator;
                                //    //    }
                                //    //    else
                                //    //    {
                                //    //        if (sObj.UOM != null && sObj.UOM != "")
                                //    //            ShortStr += abbObj.Abbrevated.TrimStart().TrimEnd() + sObj.UOM + sq.Separator;
                                //    //        else ShortStr += abbObj.Abbrevated.TrimStart().TrimEnd() + sq.Separator;
                                //    //    }
                                //    //    //frmMdl.values = strValue;
                                //    //}
                                //    //else
                                //    //{
                                //        // Abbreivated not exist

                                //        if (UOMSet.Short_space == "with space")
                                //            {
                                //                if (sObj.UOM != null && sObj.UOM != "")
                                //                    ShortStr += sObj.Value.TrimStart().TrimEnd() + " " + sObj.UOM + sq.Separator;
                                //                else ShortStr += sObj.Value.TrimStart().TrimEnd() + sq.Separator;
                                //            }
                                //            else
                                //            {
                                //                if (sObj.UOM != null && sObj.UOM != "")
                                //                    ShortStr += sObj.Value.TrimStart().TrimEnd() + sObj.UOM + sq.Separator;
                                //                else ShortStr += sObj.Value.TrimStart().TrimEnd() + sq.Separator;
                                //            }
                                //            //frmMdl.values = strValue;
                                //        //}


                                //    //ShortStr += tmpstr;
                                //}
                            }

                            strNM = ShortStr;


                            break;



                        case 103:
                            int flg = 0;
                            int i = 0;
                            if (cat.Characteristics != null)
                            {
                                var seq = 1;
                                var dumbCharacteristics = new List<Prosol_AttributeList>();
                                //foreach (var ch in CharList)
                                //{
                                //    foreach (var cha in cat.Characteristics)
                                //    {
                                //        if (ch.Characteristic == cha.Characteristic)
                                //        {
                                //            var dumbCha = new Prosol_AttributeList
                                //            {
                                //                Characteristic = cha.Characteristic,
                                //                Value = cha.Value,
                                //                UOM = cha.UOM,
                                //                ShortSquence = cha.ShortSquence,
                                //                Source = cha.Source,
                                //                SourceUrl = cha.SourceUrl,
                                //                Squence = seq,

                                //                Combine = cha.Combine
                                //            };
                                //            dumbCharacteristics.Add(dumbCha);
                                //            seq++;
                                //        }
                                //    }
                                //}
                                foreach (var cha in cat.Characteristics)
                                {
                                    var matchedChar = CharList.Find(c => c.Characteristic == cha.Characteristic);
                                    var dumbCha = new Prosol_AttributeList
                                    {
                                        Characteristic = cha.Characteristic,
                                        Value = (isRP && matchedChar.Mandatory == "No") ? "" : cha.Value,
                                        UOM = cha.UOM,
                                        ShortSquence = matchedChar.ShortSquence,
                                        Source = cha.Source,
                                        SourceUrl = cha.SourceUrl,
                                        Squence = matchedChar.Squence,
                                        Combine = cha.Combine
                                    };
                                    dumbCharacteristics.Add(dumbCha);
                                }

                                string comdValue = "";
                                string comUOM = "";
                                var combChars = dumbCharacteristics.FindAll(c => c.Combine == 1).ToList();


                                bool isSameUOM = combChars.All(c => c.UOM == combChars[0].UOM);

                                // Combine values for combined characteristics
                                foreach (var comb in combChars)
                                {
                                    var abbObj = (from Abb in AbbrList where Abb.Value.Equals(comb.Value, StringComparison.OrdinalIgnoreCase) select Abb).FirstOrDefault();

                                    comdValue += abbObj.Abbrevated;
                                    if (!isSameUOM)
                                    {
                                        comdValue += comb.UOM;
                                    }

                                    comdValue += "X";

                                    // If UOM is the same, store it once to append later
                                    if (isSameUOM && string.IsNullOrEmpty(comUOM))
                                    {
                                        comUOM = comb.UOM;
                                    }
                                }

                                // Remove the trailing 'X' if it exists
                                if (comdValue.EndsWith("X"))
                                {
                                    comdValue = comdValue.TrimEnd('X');
                                }

                                //// If UOM is the same for all, append it once to the combined value
                                if (isSameUOM)
                                {
                                    comdValue += comUOM;
                                }

                                // Update characteristic values, keeping only the first combined value
                                int rmvFlg = 0;
                                foreach (var attrComb in dumbCharacteristics)
                                {
                                    if (attrComb.Combine == 1)
                                    {
                                        if (rmvFlg == 0)
                                        {
                                            attrComb.Value = comdValue;
                                            attrComb.UOM = "";
                                            rmvFlg++;
                                        }
                                        else
                                        {
                                            attrComb.Value = "";
                                            attrComb.UOM = "";
                                        }
                                    }
                                }

                                //// Example output formatting: BEARING, 10MMX120IN, 12MM
                                //var formattedResult = string.Join(", ", dumbCharacteristics
                                //    .Where(c => !string.IsNullOrEmpty(c.Value))
                                //    .Select(c => $"{c.Characteristic}{c.Value}")
                                //);

                                //// Output the final result
                                //Console.WriteLine(formattedResult);


                                var d = ShortStr;
                                foreach (var chM in dumbCharacteristics.OrderBy(x => x.ShortSquence))
                                //foreach (var chM in dumbCharacteristics)
                                {
                                    if (NMList.Formatted == 1 || flg == 1 || NMList.Formatted == 2)//&& NMList.Formatted != 0
                                    {

                                        if (chM.Value != null && chM.Value != "")
                                        {
                                            string strValue = "";
                                            var frmMdl = new shortFrame();
                                            frmMdl.position = chM.Squence;


                                            if (chM.Value.Contains(','))
                                            {
                                                string tmpstr = "";
                                                var abbObj = (from Abb in AbbrList where Abb.Value.Equals(chM.Value, StringComparison.OrdinalIgnoreCase) select Abb).FirstOrDefault();
                                                if (abbObj != null && (abbObj.Abbrevated != null && abbObj.Abbrevated != ""))
                                                {
                                                    tmpstr += abbObj.Abbrevated.TrimStart().TrimEnd() + ',';
                                                }
                                                else
                                                {
                                                    string[] strsplt = chM.Value.Split(',');
                                                    foreach (string str in strsplt)
                                                    {


                                                        abbObj = (from Abb in AbbrList where Abb.Value.Equals(str, StringComparison.OrdinalIgnoreCase) select Abb).FirstOrDefault();
                                                        if (abbObj != null && (abbObj.Abbrevated != null && abbObj.Abbrevated != ""))
                                                            tmpstr += abbObj.Abbrevated.TrimStart().TrimEnd() + ',';
                                                        else tmpstr += str.TrimStart().TrimEnd() + ',';

                                                    }
                                                }
                                                tmpstr = tmpstr.TrimEnd(',');
                                                if (UOMSet.Short_space == "with space")
                                                {
                                                    if (chM.UOM != null && chM.UOM != "")
                                                        strValue += tmpstr + " " + chM.UOM + sq.Separator;
                                                    else strValue += tmpstr + sq.Separator;
                                                }
                                                else
                                                {
                                                    if (chM.UOM != null && chM.UOM != "")
                                                        strValue += tmpstr + chM.UOM + sq.Separator;
                                                    else strValue += tmpstr + sq.Separator;
                                                }
                                                frmMdl.values = strValue;
                                            }
                                            else
                                            {
                                                string tmpstr = "";

                                                var abbObj = (from Abb in AbbrList where Abb.Value.Equals(chM.Value, StringComparison.OrdinalIgnoreCase) select Abb).FirstOrDefault();
                                                if (abbObj != null && (abbObj.Abbrevated != null && abbObj.Abbrevated != ""))
                                                {
                                                    // Abbreivated
                                                    if (UOMSet.Short_space == "with space")
                                                    {
                                                        if (chM.UOM != null && chM.UOM != "")
                                                            strValue += abbObj.Abbrevated.TrimStart().TrimEnd() + " " + chM.UOM + sq.Separator;
                                                        else strValue += abbObj.Abbrevated.TrimStart().TrimEnd() + sq.Separator;
                                                    }
                                                    else
                                                    {
                                                        if (chM.UOM != null && chM.UOM != "")
                                                            strValue += abbObj.Abbrevated.TrimStart().TrimEnd() + chM.UOM + sq.Separator;
                                                        else strValue += abbObj.Abbrevated.TrimStart().TrimEnd() + sq.Separator;
                                                    }
                                                    frmMdl.values = strValue;
                                                }
                                                else
                                                {
                                                    // Abbreivated not exist

                                                    if (UOMSet.Short_space == "with space")
                                                    {
                                                        if (chM.UOM != null && chM.UOM != "")
                                                            strValue += chM.Value.TrimStart().TrimEnd() + " " + chM.UOM + sq.Separator;
                                                        else strValue += chM.Value.TrimStart().TrimEnd() + sq.Separator;
                                                    }
                                                    else
                                                    {
                                                        if (chM.UOM != null && chM.UOM != "")
                                                            strValue += chM.Value.TrimStart().TrimEnd() + chM.UOM + sq.Separator;
                                                        else strValue += chM.Value.TrimStart().TrimEnd() + sq.Separator;
                                                    }
                                                    frmMdl.values = strValue;
                                                }


                                            }

                                            lst.Add(frmMdl);

                                            ShortStr = strNM;
                                            string pattern = " X ";
                                            foreach (shortFrame sMdl in lst)
                                            {
                                                string[] strtmp = { " X " };
                                                var x = sMdl.values.Split(strtmp, StringSplitOptions.RemoveEmptyEntries);
                                                if (Regex.IsMatch(x[0], "^[0-9]+$", RegexOptions.Compiled))
                                                {
                                                    foreach (Match match in Regex.Matches(sMdl.values, pattern))
                                                    {
                                                        sMdl.values = Regex.Replace(sMdl.values, pattern, match.Value.TrimEnd().TrimStart());
                                                    }
                                                    // ShortStr += sMdl.values;
                                                    string pattern1 = " x ";
                                                    foreach (Match match in Regex.Matches(sMdl.values, pattern1))
                                                    {
                                                        sMdl.values = Regex.Replace(sMdl.values, pattern1, match.Value.TrimEnd().TrimStart());
                                                    }
                                                }
                                                ShortStr += sMdl.values;
                                            }

                                            if (!checkLength(ShortStr, seqList[0].ShortLength))
                                            {
                                                ShortStr = ShortStr.Trim();
                                                char[] chr = sq.Separator.ToCharArray();
                                                ShortStr = ShortStr.TrimEnd(chr[0]);
                                                while (ShortStr.Length > seqList[0].ShortLength)
                                                {
                                                    int lstIndx = ShortStr.LastIndexOf(chr[0]);
                                                    if (lstIndx > -1)
                                                    {
                                                        if (lst.Count > 0)
                                                        {

                                                            if (ShortStr.Substring(lstIndx).Length > 1)
                                                            {
                                                                if (ShortStr.Substring(lstIndx).TrimStart(chr[0]) == lst[lst.Count - 1].values.TrimEnd(chr[0]))
                                                                {
                                                                    lst.RemoveAt(lst.Count - 1);
                                                                }
                                                                else
                                                                {
                                                                    int indx = lst[lst.Count - 1].values.TrimEnd(chr[0]).LastIndexOf(chr[0]);
                                                                    lst[lst.Count - 1].values = lst[lst.Count - 1].values.Remove(indx) + chr[0];
                                                                }
                                                            }
                                                        }
                                                        ShortStr = ShortStr.Remove(lstIndx);

                                                    }
                                                    else
                                                    {
                                                        lstIndx = ShortStr.LastIndexOf(' ');
                                                        ShortStr = ShortStr.Remove(lstIndx);
                                                        if (lst.Count > 0)
                                                        {
                                                            int indx = lst[lst.Count - 1].values.LastIndexOf(' ');
                                                            lst[lst.Count - 1].values = lst[lst.Count - 1].values.Remove(indx);
                                                        }
                                                    }

                                                }
                                                ShortStr = ShortStr + chr[0];
                                            }
                                            i++;
                                        }
                                    }
                                    else flg = 1;

                                    //if (chM.Value != null && chM.Value != "")
                                    //{
                                    //    string strValue = "";
                                    //    var frmMdl = new shortFrame();
                                    //    frmMdl.position = chM.Squence;


                                    //    if (chM.Value.Contains(','))
                                    //    {
                                    //        string tmpstr = "";
                                    //        var abbObj = (from Abb in AbbrList where Abb.Value.Equals(chM.Value, StringComparison.OrdinalIgnoreCase) select Abb).FirstOrDefault();
                                    //        if (abbObj != null && (abbObj.Abbrevated != null && abbObj.Abbrevated != ""))
                                    //        {
                                    //            tmpstr += abbObj.Abbrevated.TrimStart().TrimEnd() + ',';
                                    //        }
                                    //        else
                                    //        {
                                    //            string[] strsplt = chM.Value.Split(',');
                                    //            foreach (string str in strsplt)
                                    //            {
                                    //                //for space split
                                    //                if (str.Contains(' '))
                                    //                {
                                    //                    abbObj = (from Abb in AbbrList where Abb.Value.Equals(str, StringComparison.OrdinalIgnoreCase) select Abb).FirstOrDefault();
                                    //                    if (abbObj != null && (abbObj.Abbrevated != null && abbObj.Abbrevated != ""))
                                    //                        tmpstr += abbObj.Abbrevated.TrimStart().TrimEnd() + ',';
                                    //                    else
                                    //                    {
                                    //                        string[] spaceSpt = str.Split(' ');
                                    //                        foreach (string spceStr in spaceSpt)
                                    //                        {
                                    //                            abbObj = (from Abb in AbbrList where Abb.Value.Equals(spceStr, StringComparison.OrdinalIgnoreCase) select Abb).FirstOrDefault();
                                    //                            if (abbObj != null && (abbObj.Abbrevated != null && abbObj.Abbrevated != ""))
                                    //                                tmpstr += abbObj.Abbrevated.TrimStart().TrimEnd() + ' ';
                                    //                            else
                                    //                                tmpstr += spceStr.TrimStart().TrimEnd() + ' ';

                                    //                        }
                                    //                        tmpstr = tmpstr.TrimEnd(' ');
                                    //                    }


                                    //                }
                                    //                else
                                    //                {

                                    //                    abbObj = (from Abb in AbbrList where Abb.Value.Equals(str, StringComparison.OrdinalIgnoreCase) select Abb).FirstOrDefault();
                                    //                    if (abbObj != null && (abbObj.Abbrevated != null && abbObj.Abbrevated != ""))
                                    //                        tmpstr += abbObj.Abbrevated.TrimStart().TrimEnd() + ',';
                                    //                    else tmpstr += str.TrimStart().TrimEnd() + ',';
                                    //                }
                                    //            }
                                    //        }
                                    //        tmpstr = tmpstr.TrimEnd(',');
                                    //        if (UOMSet.Short_space == "with space")
                                    //        {
                                    //            if (chM.UOM != null && chM.UOM != "")
                                    //                strValue += tmpstr + " " + chM.UOM + sq.Separator;
                                    //            else strValue += tmpstr + sq.Separator;
                                    //        }
                                    //        else
                                    //        {
                                    //            if (chM.UOM != null && chM.UOM != "")
                                    //                strValue += tmpstr + chM.UOM + sq.Separator;
                                    //            else strValue += tmpstr + sq.Separator;
                                    //        }
                                    //        frmMdl.values = strValue;
                                    //    }
                                    //    else
                                    //    {
                                    //        string tmpstr = "";
                                    //        if (chM.Value.Contains(' '))
                                    //        {
                                    //            //fore space split

                                    //            var abbObj = (from Abb in AbbrList where Abb.Value.Equals(chM.Value, StringComparison.OrdinalIgnoreCase) select Abb).FirstOrDefault();
                                    //            if (abbObj != null && (abbObj.Abbrevated != null && abbObj.Abbrevated != ""))
                                    //                tmpstr += abbObj.Abbrevated.TrimStart().TrimEnd() + ',';
                                    //            else
                                    //            {
                                    //                string[] spaceSpt = chM.Value.Split(' ');
                                    //                foreach (string spceStr in spaceSpt)
                                    //                {
                                    //                    abbObj = (from Abb in AbbrList where Abb.Value.Equals(spceStr, StringComparison.OrdinalIgnoreCase) select Abb).FirstOrDefault();
                                    //                    if (abbObj != null && (abbObj.Abbrevated != null && abbObj.Abbrevated != ""))
                                    //                        tmpstr += abbObj.Abbrevated.TrimStart().TrimEnd() + ' ';
                                    //                    else
                                    //                        tmpstr += spceStr.TrimStart().TrimEnd() + ' ';

                                    //                }
                                    //                tmpstr = tmpstr.TrimEnd(' ');
                                    //            }
                                    //            tmpstr = tmpstr.Trim(',');
                                    //            if (UOMSet.Short_space == "with space")
                                    //            {
                                    //                if (chM.UOM != null && chM.UOM != "")
                                    //                    strValue += tmpstr.TrimStart().TrimEnd() + " " + chM.UOM + sq.Separator;
                                    //                else strValue += tmpstr.TrimStart().TrimEnd() + sq.Separator;
                                    //            }
                                    //            else
                                    //            {
                                    //                if (chM.UOM != null && chM.UOM != "")
                                    //                    strValue += tmpstr.TrimStart().TrimEnd() + chM.UOM + sq.Separator;
                                    //                else strValue += tmpstr.TrimStart().TrimEnd() + sq.Separator;
                                    //            }
                                    //            frmMdl.values = strValue;

                                    //        }
                                    //        else
                                    //        {
                                    //            var abbObj = (from Abb in AbbrList where Abb.Value.Equals(chM.Value, StringComparison.OrdinalIgnoreCase) select Abb).FirstOrDefault();
                                    //            if (abbObj != null && (abbObj.Abbrevated != null && abbObj.Abbrevated != ""))
                                    //            {
                                    //                // Abbreivated
                                    //                if (UOMSet.Short_space == "with space")
                                    //                {
                                    //                    if (chM.UOM != null && chM.UOM != "")
                                    //                        strValue += abbObj.Abbrevated.TrimStart().TrimEnd() + " " + chM.UOM + sq.Separator;
                                    //                    else strValue += abbObj.Abbrevated.TrimStart().TrimEnd() + sq.Separator;
                                    //                }
                                    //                else
                                    //                {
                                    //                    if (chM.UOM != null && chM.UOM != "")
                                    //                        strValue += abbObj.Abbrevated.TrimStart().TrimEnd() + chM.UOM + sq.Separator;
                                    //                    else strValue += abbObj.Abbrevated.TrimStart().TrimEnd() + sq.Separator;
                                    //                }
                                    //                frmMdl.values = strValue;
                                    //            }
                                    //            else
                                    //            {
                                    //                // Abbreivated not exist

                                    //                if (UOMSet.Short_space == "with space")
                                    //                {
                                    //                    if (chM.UOM != null && chM.UOM != "")
                                    //                        strValue += chM.Value.TrimStart().TrimEnd() + " " + chM.UOM + sq.Separator;
                                    //                    else strValue += chM.Value.TrimStart().TrimEnd() + sq.Separator;
                                    //                }
                                    //                else
                                    //                {
                                    //                    if (chM.UOM != null && chM.UOM != "")
                                    //                        strValue += chM.Value.TrimStart().TrimEnd() + chM.UOM + sq.Separator;
                                    //                    else strValue += chM.Value.TrimStart().TrimEnd() + sq.Separator;
                                    //                }
                                    //                frmMdl.values = strValue;
                                    //            }
                                    //        }

                                    //    }

                                    //    lst.Add(frmMdl);

                                    //    ShortStr = strNM;
                                    //    string pattern = " X ";
                                    //    foreach (shortFrame sMdl in lst)
                                    //    {
                                    //        string[] strtmp = { " X " };
                                    //        var x = sMdl.values.Split(strtmp, StringSplitOptions.RemoveEmptyEntries);
                                    //        if (Regex.IsMatch(x[0], "^[0-9]+$", RegexOptions.Compiled))
                                    //        {
                                    //            foreach (Match match in Regex.Matches(sMdl.values, pattern))
                                    //            {
                                    //                sMdl.values = Regex.Replace(sMdl.values, pattern, match.Value.TrimEnd().TrimStart());
                                    //            }
                                    //            // ShortStr += sMdl.values;
                                    //            string pattern1 = " x ";
                                    //            foreach (Match match in Regex.Matches(sMdl.values, pattern1))
                                    //            {
                                    //                sMdl.values = Regex.Replace(sMdl.values, pattern1, match.Value.TrimEnd().TrimStart());
                                    //            }
                                    //        }
                                    //        ShortStr += sMdl.values;
                                    //    }

                                    //    if (!checkLength(ShortStr, seqList[0].ShortLength))
                                    //    {
                                    //        ShortStr = ShortStr.Trim();
                                    //        char[] chr = sq.Separator.ToCharArray();
                                    //        ShortStr = ShortStr.TrimEnd(chr[0]);
                                    //        while (ShortStr.Length > seqList[0].ShortLength)
                                    //        {
                                    //            int lstIndx = ShortStr.LastIndexOf(chr[0]);
                                    //            if (lstIndx > -1)
                                    //            {
                                    //                if (lst.Count > 0)
                                    //                {

                                    //                    if (ShortStr.Substring(lstIndx).Length > 1)
                                    //                    {
                                    //                        if (ShortStr.Substring(lstIndx).TrimStart(chr[0]) == lst[lst.Count - 1].values.TrimEnd(chr[0]))
                                    //                        {
                                    //                            lst.RemoveAt(lst.Count - 1);
                                    //                        }
                                    //                        else
                                    //                        {
                                    //                            int indx = lst[lst.Count - 1].values.TrimEnd(chr[0]).LastIndexOf(chr[0]);
                                    //                            lst[lst.Count - 1].values = lst[lst.Count - 1].values.Remove(indx) + chr[0];
                                    //                        }
                                    //                    }
                                    //                }
                                    //                ShortStr = ShortStr.Remove(lstIndx);

                                    //            }
                                    //            else
                                    //            {
                                    //                lstIndx = ShortStr.LastIndexOf(' ');
                                    //                ShortStr = ShortStr.Remove(lstIndx);
                                    //                if (lst.Count > 0)
                                    //                {
                                    //                    int indx = lst[lst.Count - 1].values.LastIndexOf(' ');
                                    //                    lst[lst.Count - 1].values = lst[lst.Count - 1].values.Remove(indx);
                                    //                }
                                    //            }

                                    //        }
                                    //        ShortStr = ShortStr + chr[0];
                                    //    }
                                    //    i++;
                                    //}

                                }
                                ShortStr = strNM;
                                foreach (shortFrame sMdl in lst.OrderBy(x => x.position))
                                {
                                    ShortStr += sMdl.values;
                                }

                            }

                            break;


                        case 104:
                            if (cat.Vendorsuppliers != null)
                            {
                                foreach (Vendorsuppliers vs in cat.Vendorsuppliers)
                                {
                                    if (vs.s == 1)
                                    {
                                        if (vs.Name != null && vs.Name != "")
                                        {
                                            var querry = Query.EQ("Name", vs.Name);
                                            var shtmfr = _VendorRepository.FindOne(querry);
                                            if (shtmfr != null)
                                            {
                                                if (shtmfr.ShortDescName != null && shtmfr.ShortDescName != "")
                                                {
                                                    vs.shortmfr = shtmfr.ShortDescName;
                                                }
                                            }
                                            else
                                            {
                                                vs.shortmfr = vs.Name;
                                            }
                                        }
                                        //else
                                        //{
                                        //    vs.shortmfr = vs.Name;
                                        //}

                                        if (vs.shortmfr != null && vs.shortmfr != "" && vs.shortmfr != "undefined")
                                        {
                                            mfrref = vs.Name;
                                            var frmMdl = new shortFrame();
                                            frmMdl.position = 101;
                                            frmMdl.values = vs.shortmfr + sq.Separator;
                                            lst.Add(frmMdl);
                                            ShortStr += vs.shortmfr + sq.Separator;
                                            if (!checkLength(ShortStr, seqList[0].ShortLength))
                                            {
                                                ShortStr = ShortStr.Trim();
                                                char[] chr = sq.Separator.ToCharArray();
                                                ShortStr = ShortStr.TrimEnd(chr[0]);
                                                while (ShortStr.Length > seqList[0].ShortLength)
                                                {
                                                    int lstIndx = ShortStr.LastIndexOf(chr[0]);
                                                    if (lstIndx > -1)
                                                    {
                                                        if (lst.Count > 0)
                                                        {
                                                            if (ShortStr.Substring(lstIndx).Length > 1)
                                                                lst.RemoveAt(lst.Count - 1);
                                                        }
                                                        ShortStr = ShortStr.Remove(lstIndx);

                                                    }
                                                    else
                                                    {
                                                        lstIndx = ShortStr.LastIndexOf(' ');
                                                        ShortStr = ShortStr.Remove(lstIndx);
                                                        if (lst.Count > 0)
                                                        {
                                                            int indx = lst[lst.Count - 1].values.LastIndexOf(' ');
                                                            lst[lst.Count - 1].values = lst[lst.Count - 1].values.Remove(indx);
                                                        }
                                                    }
                                                }
                                                ShortStr = ShortStr + chr[0];
                                            }
                                            break;
                                        }

                                    }
                                }
                            }
                            break;
                        case 105:
                            if (cat.Vendorsuppliers != null)
                            {
                                foreach (Vendorsuppliers vs in cat.Vendorsuppliers)
                                {
                                    if (vs.s == 1 && vs.RefNo != "" && vs.RefNo != null && vs.RefNo != "undefined")
                                    {
                                        string prefix = "";
                                        if (vs.Refflag != null)
                                        {
                                            var flag = Query.EQ("Type", vs.Refflag);
                                            var code = _ReftypeRepository.FindOne(flag);
                                            if (code != null)
                                            {
                                                prefix = code.Code + ":";
                                            }
                                        }
                                        // ShortStr = strNM;
                                        if (vs.Refflag == "DRAWING NUMBER")
                                        {
                                            ShortStr += prefix + vs.RefNo.Trim() + sq.Separator;
                                            var frmMdl = new shortFrame();
                                            frmMdl.position = 100;
                                            frmMdl.values = prefix + vs.RefNo.Trim() + sq.Separator;
                                            lst.Add(frmMdl);
                                        }
                                        else
                                        {
                                            ShortStr += vs.RefNo.Trim() + sq.Separator;
                                            var frmMdl = new shortFrame();
                                            frmMdl.position = 100;
                                            frmMdl.values = vs.RefNo.Trim() + sq.Separator;
                                            lst.Add(frmMdl);
                                        }
                                        if (!checkLength(ShortStr, seqList[0].ShortLength))
                                        {
                                            ShortStr = ShortStr.Trim();
                                            char[] chr = sq.Separator.ToCharArray();
                                            ShortStr = ShortStr.TrimEnd(chr[0]);
                                            while (ShortStr.Length > seqList[0].ShortLength)
                                            {
                                                int lstIndx = ShortStr.LastIndexOf(chr[0]);
                                                if (lstIndx > -1)
                                                {
                                                    if (lst.Count > 0)
                                                    {
                                                        if (ShortStr.Substring(lstIndx).Length > 1)
                                                            lst.RemoveAt(lst.Count - 1);
                                                    }
                                                    ShortStr = ShortStr.Remove(lstIndx);

                                                }
                                                else
                                                {
                                                    lstIndx = ShortStr.LastIndexOf(' ');
                                                    ShortStr = ShortStr.Remove(lstIndx);
                                                    if (lst.Count > 0)
                                                    {
                                                        int indx = lst[lst.Count - 1].values.LastIndexOf(' ');
                                                        lst[lst.Count - 1].values = lst[lst.Count - 1].values.Remove(indx);
                                                    }
                                                }

                                            }
                                            ShortStr = ShortStr + chr[0];
                                        }
                                        break;
                                    }

                                }
                            }

                            break;
                        case 106:
                            if (cat.Application != null && cat.Application != "")
                                ShortStr += cat.Application + sq.Separator;
                            break;
                        case 107:
                            //if (cat.Drawingno != null && cat.Drawingno != "")
                            //    ShortStr += cat.Drawingno + sq.Separator;


                            foreach (Vendorsuppliers vs in cat.Vendorsuppliers)
                            {
                                if (vs.Refflag.ToUpper() == "DRAWING & POSITION NUMBER" && vs.RefNo != "" && vs.RefNo != null && vs.RefNo != "undefined" && vs.Name == mfrref && vs.Name != "" && vs.Name != null)
                                {
                                    ShortStr += vs.RefNo.Trim() + sq.Separator;
                                    break;
                                }
                            }
                            break;
                        //case 108:

                        //    if (cat.Equipment != null && cat.Equipment.Name != null && cat.Equipment.Name != "" && NMList.Formatted != 0)
                        //    {
                        //        var abbObj = (from Abb in AbbrList where Abb.Value.Equals(cat.Equipment.Name, StringComparison.OrdinalIgnoreCase) select Abb).FirstOrDefault();
                        //        if (abbObj != null && (abbObj.Abbrevated != null && abbObj.Abbrevated != ""))
                        //        {
                        //            ShortStr += "F/" + abbObj.Abbrevated + sq.Separator;
                        //        }
                        //        else
                        //        {
                        //            if (cat.Equipment.Name.Contains(' '))
                        //            {
                        //                string tmpstr = "";

                        //                string[] strsplt = cat.Equipment.Name.Split(' ');
                        //                foreach (string str in strsplt)
                        //                {
                        //                    abbObj = (from Abb in AbbrList where Abb.Value.Equals(str, StringComparison.OrdinalIgnoreCase) select Abb).FirstOrDefault();
                        //                    if (abbObj != null && (abbObj.Abbrevated != null && abbObj.Abbrevated != ""))
                        //                        tmpstr += abbObj.Abbrevated.TrimStart().TrimEnd() + ' ';
                        //                    else tmpstr += str.TrimStart().TrimEnd() + ' ';
                        //                }

                        //                tmpstr = tmpstr.TrimEnd(' ');
                        //                ShortStr += "F/" + tmpstr + sq.Separator;
                        //            }
                        //            else
                        //            {
                        //                ShortStr += "F/" + cat.Equipment.Name + sq.Separator;
                        //            }

                        //        }
                        //        if (!checkLength(ShortStr, seqList[0].ShortLength))
                        //        {
                        //            ShortStr = ShortStr.Trim();
                        //            char[] chr = sq.Separator.ToCharArray();
                        //            ShortStr = ShortStr.TrimEnd(chr[0]);
                        //            while (ShortStr.Length > seqList[0].ShortLength)
                        //            {
                        //                int lstIndx = ShortStr.LastIndexOf(chr[0]);
                        //                ShortStr = ShortStr.Remove(lstIndx);
                        //            }
                        //            ShortStr += sq.Separator;
                        //            break;
                        //        }
                        //    }
                        //    //ShortStr += "F/" + cat.Equipment.Name + sq.Separator;

                        //    break;
                        case 108:

                            if (cat.Equipment != null && cat.Equipment.Name != null && cat.Equipment.Name != "" && cat.Equipment.ENS == 1)
                            {
                                var abbObj = (from Abb in AbbrList where Abb.Value.Equals(cat.Equipment.Name, StringComparison.OrdinalIgnoreCase) select Abb).FirstOrDefault();
                                if (abbObj != null && (abbObj.Abbrevated != null && abbObj.Abbrevated != ""))
                                {
                                    ShortStr += "F/" + abbObj.Abbrevated + sq.Separator;
                                }
                                else
                                    ShortStr += "F/" + cat.Equipment.Name + sq.Separator;
                            }
                            //ShortStr += "F/" + cat.Equipment.Name + sq.Separator;

                            break;
                        case 109:
                            if (cat.Equipment != null && cat.Equipment.Manufacturer != null && cat.Equipment.Manufacturer != "" && NMList.Formatted != 0)
                                ShortStr += cat.Equipment.Manufacturer + sq.Separator;
                            break;
                        case 110:
                            if (cat.Equipment != null && cat.Equipment.Modelno != null && cat.Equipment.Modelno != "" && NMList.Formatted != 0)
                                ShortStr += cat.Equipment.Modelno + sq.Separator;
                            break;
                        case 111:
                            if (cat.Equipment != null && cat.Equipment.Tagno != null && cat.Equipment.Tagno != "" && NMList.Formatted != 0)
                                ShortStr += cat.Equipment.Tagno + sq.Separator;
                            break;
                        case 112:
                            if (cat.Equipment != null && cat.Equipment.Serialno != null && cat.Equipment.Serialno != "" && NMList.Formatted != 0)
                                ShortStr += cat.Equipment.Serialno + sq.Separator;
                            break;
                        //case 108:
                        //    if (cat.Equipment != null && cat.Equipment.Name != null && cat.Equipment.Name != "")
                        //        ShortStr += cat.Equipment.Name + sq.Separator;
                        //    break;
                        //case 109:
                        //    if (cat.Equipment != null && cat.Equipment.Manufacturer != null && cat.Equipment.Manufacturer != "")
                        //        ShortStr += cat.Equipment.Manufacturer + sq.Separator;
                        //    break;
                        //case 110:
                        //    if (cat.Equipment != null && cat.Equipment.Modelno != null && cat.Equipment.Modelno != "")
                        //        ShortStr += cat.Equipment.Modelno + sq.Separator;
                        //    break;
                        //case 111:
                        //    if (cat.Equipment != null && cat.Equipment.Tagno != null && cat.Equipment.Tagno != "")
                        //        ShortStr += cat.Equipment.Tagno + sq.Separator;
                        //    break;
                        //case 112:
                        //    if (cat.Equipment != null && cat.Equipment.Serialno != null && cat.Equipment.Serialno != "")
                        //        ShortStr += cat.Equipment.Serialno + sq.Separator;
                        //    break;
                        case 113:
                            if (cat.Referenceno != null && cat.Referenceno != "" && NMList.Formatted != 0)
                                ShortStr += cat.Referenceno + sq.Separator;
                            break;
                        case 114:
                            if (cat.Additionalinfo != null && cat.Additionalinfo != "" && NMList.Formatted != 0)
                                ShortStr += cat.Additionalinfo + sq.Separator;
                            break;
                        case 115:
                            if (cat.Equipment != null && cat.Equipment.Additionalinfo != null && cat.Equipment.Additionalinfo != "" && NMList.Formatted != 0)
                                ShortStr += cat.Equipment.Additionalinfo + sq.Separator;
                            break;


                    }
                    if (!checkLength(ShortStr, seqList[0].ShortLength))
                    {
                        ShortStr = ShortStr.Trim();
                        char[] chr = sq.Separator.ToCharArray();
                        ShortStr = ShortStr.TrimEnd(chr[0]);
                        while (ShortStr.Length > seqList[0].ShortLength)
                        {
                            int lstIndx = ShortStr.LastIndexOf(chr[0]);
                            ShortStr = ShortStr.Remove(lstIndx);
                        }
                        break;
                    }
                }
            }
            if (ShortStr.Length != seqList[0].ShortLength)
            {
                ShortStr = ShortStr.Trim();
                int lsIndx = ShortStr.Length;
                string str = ShortStr.Substring(lsIndx - 1, 1);
                if (str == seqList[0].Separator.Trim())
                {
                    ShortStr = ShortStr.Remove(lsIndx - 1);
                }
            }

            //string[] parts = ShortStr.Split(',');

            //parts[1] = $"{parts[1].Replace("MM", "")}X{parts[2]}";
            //string result = string.Join(",", parts[0], parts[1], parts[3], parts[4]);

            //Console.WriteLine(result);
            //ShortStr = result;
            return ShortStr;

        }
        protected bool checkLength(string str, int len)
        {
            str = str.Trim();
            // int lstIndx = str.Length;
            //str = str.Remove(lstIndx - 1, 1);
            if (str.Length < len)
            {
                return true;
            }
            else return false;

        }
        public string bulkLongDesc(Prosol_Datamaster cat, List<Prosol_Sequence> seqList)
        {

            // var vendortype = _VendortypeRepository.FindAll().ToList();

            string LongStr = "";

            var UOMSet = _UOMRepository.FindOne();
            //Short_Generic
            foreach (Prosol_Sequence sq in seqList)
            {
                if (sq.Required == "Yes")
                {
                    switch (sq.CatId)
                    {
                        case 101:
                            //if (NMList.Formatted == 1 || NMList.Formatted == 2)
                            LongStr += cat.Noun + sq.Separator;
                            // else LongStr += cat.Noun + " ";
                            break;
                        case 102:
                            //if (NMList.Formatted == 1 || NMList.Formatted == 2)
                            if (cat.Modifier != "NO QUALIFIER" && cat.Modifier != "NO MODIFIER")
                                LongStr += cat.Modifier + sq.Separator;
                            break;
                        case 103:
                            if (cat.Characteristics != null)
                            {
                                int flg = 0;
                                foreach (Prosol_AttributeList chM in cat.Characteristics.OrderBy(x => x.Squence))
                                {

                                    if (chM.Value != null && chM.Value != "" && chM.Characteristic != "ADDITIONAL INFORMATION")
                                    {
                                        if (UOMSet.Long_space == "with space")
                                        {
                                            if (chM.UOM != null && chM.UOM != "")
                                            {
                                                LongStr += chM.Characteristic + ":" + chM.Value + " " + chM.UOM + sq.Separator;
                                            }
                                            else
                                            {
                                                if (flg == 0 && chM.Characteristic == "PART NAME")
                                                    LongStr += chM.Value + sq.Separator;
                                                else LongStr += chM.Characteristic + ":" + chM.Value + sq.Separator;
                                            }
                                        }
                                        else
                                        {
                                            if (chM.UOM != null && chM.UOM != "")
                                            {
                                                LongStr += chM.Characteristic + ":" + chM.Value + chM.UOM + sq.Separator;
                                            }
                                            else
                                            {
                                                if (flg == 0 && chM.Characteristic == "PART NAME")
                                                    LongStr += chM.Value + sq.Separator;
                                                else LongStr += chM.Characteristic + ":" + chM.Value + sq.Separator;
                                            }
                                        }

                                    }
                                    flg = 1;
                                }
                            }
                            break;

                        case 104:
                            //if (cat.Manufacturer != null && cat.Manufacturer != "")
                            //    LongStr += "Manufacturer:" + cat.Manufacturer + sq.Separator;
                            //break;
                            if (cat.Vendorsuppliers != null)
                            {

                                int g = 0;
                                foreach (Vendorsuppliers vs in cat.Vendorsuppliers)
                                {

                                    if (vs.l == 1 && vs.Name != null && vs.Name != "")
                                    {
                                        LongStr += vs.Type + ":" + vs.Name + sq.Separator;

                                    }
                                    if (vs.l == 1 && vs.RefNo != null && vs.RefNo != "")
                                    {
                                        LongStr += vs.Refflag + ":" + vs.RefNo + sq.Separator;
                                    }
                                    //else
                                    //{
                                    //    if (vs.l == 1 && vs.RefNo != null && vs.RefNo != "")
                                    //    {
                                    //        LongStr += vs.Refflag + ":" + vs.RefNo + sq.Separator;
                                    //    }
                                    //}
                                }


                                //string[] mfrnames = new string[cat.Vendorsuppliers.Count];
                                //int iii = 0;
                                //foreach (Vendorsuppliers vs in cat.Vendorsuppliers)
                                //{
                                //    if (!mfrnames.Contains(vs.Name))
                                //    {
                                //        mfrnames[iii] = vs.Name;
                                //        iii++;
                                //    }
                                //}
                                //foreach (string names in mfrnames)
                                //{
                                //    int g = 0;
                                //    foreach (Vendorsuppliers vs in cat.Vendorsuppliers)
                                //    {

                                //        if (vs.l == 1 && g == 0 && vs.Name == names && vs.Name != null && vs.Name != "")
                                //        {
                                //            LongStr += vs.Type + ":" + vs.Name + sq.Separator;
                                //            g = 1;
                                //        }
                                //        if (vs.l == 1 && vs.Name == names && vs.RefNo != null && vs.RefNo != "")
                                //        {
                                //            LongStr += vs.Refflag + ":" + vs.RefNo + sq.Separator;
                                //        }
                                //    }

                            }
                            break;

                        case 105:
                            //if (cat.Partno != null && cat.Partno != "")
                            //    LongStr += "Partno:" + cat.Partno + sq.Separator;
                            //break;


                            //foreach (Vendorsuppliers vs in cat.Vendorsuppliers)
                            //{




                            //    if (vs.l == '1' && vs.Refflag == "PART NUMBER")
                            //    {
                            //        LongStr += vs.Type.ToUpper()+" "+ "PART NUMBER" + ":" + vs.RefNo + sq.Separator;

                            //    }


                            //}
                            break;

                        case 106:
                            if (cat.Application != null && cat.Application != "")
                                LongStr += "APPLICATION:" + cat.Application + sq.Separator;
                            break;
                        case 107:
                            //if (cat.Drawingno != null && cat.Drawingno != "")
                            //    LongStr += "Drawing NO.:" + cat.Drawingno + sq.Separator;
                            //break;


                            //foreach (Vendorsuppliers vs in cat.Vendorsuppliers)
                            //{
                            //    if (vs.l == '1' && vs.Refflag == "DRAWING & POSITION NUMBER")
                            //    {
                            //        LongStr += vs.Type.ToUpper() + " DRAWING & POSITION NUMBER:" + vs.RefNo + sq.Separator;

                            //    }
                            //    if (vs.l == '1' && vs.Refflag == "MODEL NUMBER")
                            //    {
                            //        LongStr += vs.Type.ToUpper() + " MODEL NUMBER:" + vs.RefNo + sq.Separator;

                            //    }
                            //    if (vs.l == '1' && vs.Refflag == "REFERENCE NUMBER")
                            //    {
                            //        LongStr += vs.Type.ToUpper() + " REFERENCE NUMBER:" + vs.RefNo + sq.Separator;

                            //    }
                            //}

                            break;


                        case 108:
                            if (cat.Equipment != null && cat.Equipment.Name != null && cat.Equipment.Name != "")
                                LongStr += "EQUIPMENT NAME:" + cat.Equipment.Name + sq.Separator;
                            break;
                        case 109:
                            if (cat.Equipment != null && cat.Equipment.Manufacturer != null && cat.Equipment.Manufacturer != "")
                                LongStr += "EQUIPMENT MANUFACTURER:" + cat.Equipment.Manufacturer + sq.Separator;
                            break;
                        case 110:
                            if (cat.Equipment != null && cat.Equipment.Modelno != null && cat.Equipment.Modelno != "")
                                LongStr += "EQUIPMENT MODELNO:" + cat.Equipment.Modelno + sq.Separator;
                            break;
                        case 111:
                            if (cat.Equipment != null && cat.Equipment.Tagno != null && cat.Equipment.Tagno != "")
                                LongStr += "EQUIPMENT TAGNO:" + cat.Equipment.Tagno + sq.Separator;
                            break;
                        case 112:
                            if (cat.Equipment != null && cat.Equipment.Serialno != null && cat.Equipment.Serialno != "")
                                LongStr += "EQUIPMENT SERIALNO:" + cat.Equipment.Serialno + sq.Separator;
                            break;
                        case 113:
                            if (cat.Referenceno != null && cat.Referenceno != "")
                                LongStr += "POSITION NO." + cat.Referenceno + sq.Separator;
                            break;
                        case 114:
                            var add = cat.Characteristics.Where(x => x.Characteristic == "ADDITIONAL INFORMATION").ToList();
                            if (!string.IsNullOrEmpty(cat.Additionalinfo) && add.Count > 0 && !string.IsNullOrEmpty(add[0].Value))
                            {
                                LongStr += "ADDITIONAL INFORMATION:" + add[0].Value + "," + cat.Additionalinfo + sq.Separator;
                            }
                            else if (add.Count > 0 && !string.IsNullOrEmpty(add[0].Value))
                            {
                                LongStr += "ADDITIONAL INFORMATION:" + add[0].Value + sq.Separator;
                            }
                            else if (!string.IsNullOrEmpty(cat.Additionalinfo))
                            {
                                LongStr += "ADDITIONAL INFORMATION:" + cat.Additionalinfo + sq.Separator;
                            }
                            break;
                        case 115:
                            if (cat.Equipment != null && cat.Equipment.Additionalinfo != null && cat.Equipment.Additionalinfo != "")
                                LongStr += "ADDITIONAL INFORMATION(EQUIPMENT):" + cat.Equipment.Additionalinfo + sq.Separator;
                            break;


                    }
                }
            }
            LongStr = LongStr.Trim();
            int lstIndx = LongStr.Length;
            LongStr = LongStr.Remove(lstIndx - 1, 1);
            return LongStr;
        }
        public string LongDesc(Prosol_Datamaster cat)
        {

            // var vendortype = _VendortypeRepository.FindAll().ToList();
            var FormattedQuery = Query.And(Query.EQ("Noun", cat.Noun), Query.EQ("Modifier", cat.Modifier));
            var NMList = _nounModifierRepository.FindOne(FormattedQuery);
            var sort = SortBy.Ascending("Seq").Ascending("Description");
            var query = Query.EQ("Description", "Long");
            string LongStr = "";
            var seqList = _SequenceRepository.FindAll(query, sort).ToList();
            var UOMSet = _UOMRepository.FindOne();
            //Short_Generic
            foreach (Prosol_Sequence sq in seqList)
            {
                if (sq.Required == "Yes")
                {
                    switch (sq.CatId)
                    {
                        case 101:
                            //if (NMList.Formatted == 1 || NMList.Formatted == 2)
                            LongStr += cat.Noun + sq.Separator;
                            // else LongStr += cat.Noun + " ";
                            break;
                        case 102:
                            //if (NMList.Formatted == 1 || NMList.Formatted == 2)
                            if (cat.Modifier != "NO QUALIFIER" && cat.Modifier != "NO MODIFIER" && cat.Modifier != "--")
                                LongStr += cat.Modifier + sq.Separator;
                            break;
                        case 103:
                            if (cat.Characteristics != null)
                            {
                                int flg = 0;
                                foreach (Prosol_AttributeList chM in cat.Characteristics.OrderBy(x => x.Squence))
                                {

                                    if (chM.Value != null && chM.Value != "" && chM.Characteristic != "ADDITIONAL INFORMATION")
                                    {
                                        if (UOMSet.Long_space == "with space")
                                        {
                                            if (chM.UOM != null && chM.UOM != "")
                                            {
                                                LongStr += chM.Characteristic + ":" + chM.Value + " " + chM.UOM + sq.Separator;
                                            }
                                            else
                                            {
                                                if (flg == 0 && chM.Characteristic == "PART NAME")
                                                    LongStr += chM.Value + sq.Separator;
                                                else LongStr += chM.Characteristic + ":" + chM.Value + sq.Separator;
                                            }
                                        }
                                        else
                                        {
                                            if (chM.UOM != null && chM.UOM != "")
                                            {
                                                LongStr += chM.Characteristic + ":" + chM.Value + chM.UOM + sq.Separator;
                                            }
                                            else
                                            {
                                                if (flg == 0 && chM.Characteristic == "PART NAME")
                                                    LongStr += chM.Value + sq.Separator;
                                                else LongStr += chM.Characteristic + ":" + chM.Value + sq.Separator;
                                            }
                                        }

                                    }
                                    flg = 1;
                                }
                            }
                            break;

                        case 104:
                            //if (cat.Manufacturer != null && cat.Manufacturer != "")
                            //    LongStr += "Manufacturer:" + cat.Manufacturer + sq.Separator;
                            //break;
                            if (cat.Vendorsuppliers != null)
                            {

                                int g = 0;
                                foreach (Vendorsuppliers vs in cat.Vendorsuppliers)
                                {
                                    if (vs.l == 1 && vs.RefNo != null && vs.RefNo != "")
                                    {
                                        LongStr += vs.Refflag + ":" + vs.RefNo + sq.Separator;
                                    }

                                    if (vs.l == 1 && vs.Name != null && vs.Name != "")
                                    {
                                        LongStr += vs.Type + ":" + vs.Name + sq.Separator;

                                    }

                                    //else
                                    //{
                                    //    if (vs.l == 1 && vs.RefNo != null && vs.RefNo != "")
                                    //    {
                                    //        LongStr += vs.Refflag + ":" + vs.RefNo + sq.Separator;
                                    //    }
                                    //}
                                }


                                //string[] mfrnames = new string[cat.Vendorsuppliers.Count];
                                //int iii = 0;
                                //foreach (Vendorsuppliers vs in cat.Vendorsuppliers)
                                //{
                                //    if (!mfrnames.Contains(vs.Name))
                                //    {
                                //        mfrnames[iii] = vs.Name;
                                //        iii++;
                                //    }
                                //}
                                //foreach (string names in mfrnames)
                                //{
                                //    int g = 0;
                                //    foreach (Vendorsuppliers vs in cat.Vendorsuppliers)
                                //    {

                                //        if (vs.l == 1 && g == 0 && vs.Name == names && vs.Name != null && vs.Name != "")
                                //        {
                                //            LongStr += vs.Type + ":" + vs.Name + sq.Separator;
                                //            g = 1;
                                //        }
                                //        if (vs.l == 1 && vs.Name == names && vs.RefNo != null && vs.RefNo != "")
                                //        {
                                //            LongStr += vs.Refflag + ":" + vs.RefNo + sq.Separator;
                                //        }
                                //    }

                            }
                            break;

                        case 105:
                            //if (cat.Partno != null && cat.Partno != "")
                            //    LongStr += "Partno:" + cat.Partno + sq.Separator;
                            //break;


                            //foreach (Vendorsuppliers vs in cat.Vendorsuppliers)
                            //{




                            //    if (vs.l == '1' && vs.Refflag == "PART NUMBER")
                            //    {
                            //        LongStr += vs.Type.ToUpper()+" "+ "PART NUMBER" + ":" + vs.RefNo + sq.Separator;

                            //    }


                            //}
                            break;

                        case 106:
                            if (cat.Application != null && cat.Application != "")
                                LongStr += "APPLICATION:" + cat.Application + sq.Separator;
                            break;
                        case 107:
                            //if (cat.Drawingno != null && cat.Drawingno != "")
                            //    LongStr += "Drawing NO.:" + cat.Drawingno + sq.Separator;
                            //break;


                            //foreach (Vendorsuppliers vs in cat.Vendorsuppliers)
                            //{
                            //    if (vs.l == '1' && vs.Refflag == "DRAWING & POSITION NUMBER")
                            //    {
                            //        LongStr += vs.Type.ToUpper() + " DRAWING & POSITION NUMBER:" + vs.RefNo + sq.Separator;

                            //    }
                            //    if (vs.l == '1' && vs.Refflag == "MODEL NUMBER")
                            //    {
                            //        LongStr += vs.Type.ToUpper() + " MODEL NUMBER:" + vs.RefNo + sq.Separator;

                            //    }
                            //    if (vs.l == '1' && vs.Refflag == "REFERENCE NUMBER")
                            //    {
                            //        LongStr += vs.Type.ToUpper() + " REFERENCE NUMBER:" + vs.RefNo + sq.Separator;

                            //    }
                            //}

                            break;


                        case 108:
                            if (cat.Equipment != null && cat.Equipment.Name != null && cat.Equipment.Name != "")
                                LongStr += "EQUIPMENT NAME:" + cat.Equipment.Name + sq.Separator;
                            break;
                        case 109:
                            if (cat.Equipment != null && cat.Equipment.Manufacturer != null && cat.Equipment.Manufacturer != "")
                                LongStr += "EQUIPMENT MANUFACTURER:" + cat.Equipment.Manufacturer + sq.Separator;
                            break;
                        case 110:
                            if (cat.Equipment != null && cat.Equipment.Modelno != null && cat.Equipment.Modelno != "")
                                LongStr += "EQUIPMENT MODELNO:" + cat.Equipment.Modelno + sq.Separator;
                            break;
                        case 111:
                            if (cat.Equipment != null && cat.Equipment.Tagno != null && cat.Equipment.Tagno != "")
                                LongStr += "EQUIPMENT TAGNO:" + cat.Equipment.Tagno + sq.Separator;
                            break;
                        case 112:
                            if (cat.Equipment != null && cat.Equipment.Serialno != null && cat.Equipment.Serialno != "")
                                LongStr += "EQUIPMENT SERIALNO:" + cat.Equipment.Serialno + sq.Separator;
                            break;
                        case 113:
                            if (cat.Referenceno != null && cat.Referenceno != "")
                                LongStr += "POSITION NO." + cat.Referenceno + sq.Separator;
                            break;
                        case 114:
                            var add = cat.Characteristics.Where(x => x.Characteristic == "ADDITIONAL INFORMATION").ToList();
                            if (!string.IsNullOrEmpty(cat.Additionalinfo) && add.Count > 0 && !string.IsNullOrEmpty(add[0].Value))
                            {
                                LongStr += "ADDITIONAL INFORMATION:" + add[0].Value + "," + cat.Additionalinfo + sq.Separator;
                            }
                            else if (add.Count > 0 && !string.IsNullOrEmpty(add[0].Value))
                            {
                                LongStr += "ADDITIONAL INFORMATION:" + add[0].Value + sq.Separator;
                            }
                            else if (!string.IsNullOrEmpty(cat.Additionalinfo))
                            {
                                LongStr += "ADDITIONAL INFORMATION:" + cat.Additionalinfo + sq.Separator;
                            }
                            break;
                        case 115:
                            if (cat.Equipment != null && cat.Equipment.Additionalinfo != null && cat.Equipment.Additionalinfo != "")
                                LongStr += "ADDITIONAL INFORMATION(EQUIPMENT):" + cat.Equipment.Additionalinfo + sq.Separator;
                            break;


                    }
                }
            }
            LongStr = LongStr.Trim();
            int lstIndx = LongStr.Length;
            LongStr = LongStr.Remove(lstIndx - 1, 1);
            return LongStr;
        }

        //private string LongDesc(Prosol_Datamaster cat)
        //{
        //    var FormattedQuery = Query.And(Query.EQ("Noun", cat.Noun), Query.EQ("Modifier", cat.Modifier));
        //    var NMList = _nounModifierRepository.FindAll(FormattedQuery).ToList();
        //    var sort = SortBy.Ascending("Seq").Ascending("Description");
        //    var query = Query.EQ("Description", "Long");
        //    string LongStr = "";
        //    var seqList = _SequenceRepository.FindAll(query, sort).ToList();
        //    var UOMSet = _UOMRepository.FindOne();
        //    //Short_Generic
        //    foreach (Prosol_Sequence sq in seqList)
        //    {
        //        if (sq.Required == "Yes")
        //        {
        //            switch (sq.CatId)
        //            {
        //                case 101:
        //                    if (NMList.Formatted == 1)
        //                        LongStr += cat.Noun + sq.Separator;
        //                    else LongStr += cat.Noun + " ";
        //                    break;
        //                case 102:
        //                    if (cat.Modifier != "NO DEFINER" && cat.Modifier != "NO MODIFIER")
        //                        LongStr += cat.Modifier + sq.Separator;
        //                    break;
        //                case 103:
        //                    foreach (Prosol_AttributeList chM in cat.Characteristics.OrderBy(x => x.Squence))
        //                    {
        //                        if (chM.Value != null && chM.Value != "")
        //                        {
        //                            if (UOMSet.Long_space == "with space")
        //                            {
        //                                if (chM.UOM != null && chM.UOM != "")
        //                                    LongStr += chM.Characteristic + ":" + chM.Value + " " + chM.UOM + sq.Separator;
        //                                else LongStr += chM.Characteristic + ":" + chM.Value + sq.Separator;
        //                            }
        //                            else
        //                            {
        //                                if (chM.UOM != null && chM.UOM != "")
        //                                    LongStr += chM.Characteristic + ":" + chM.Value + chM.UOM + sq.Separator;
        //                                else LongStr += chM.Characteristic + ":" + chM.Value + sq.Separator;
        //                            }

        //                        }
        //                    }
        //                    break;

        //                case 104:
        //                    if (cat.Manufacturer != null && cat.Manufacturer != "")
        //                        LongStr += "Manufacturer:" + cat.Manufacturer + sq.Separator;
        //                    break;
        //                case 105:
        //                    if (cat.Partno != null && cat.Partno != "")
        //                        LongStr += "Partno:" + cat.Partno + sq.Separator;
        //                    break;
        //                case 106:
        //                    if (cat.Application != null && cat.Application != "")
        //                        LongStr += "Application:" + cat.Application + sq.Separator;
        //                    break;
        //                case 107:
        //                    if (cat.Drawingno != null && cat.Drawingno != "")
        //                        LongStr += "Drawingno:" + cat.Drawingno + sq.Separator;
        //                    break;
        //                case 108:
        //                    if (cat.Equipment != null && cat.Equipment.Name != null && cat.Equipment.Name != "")
        //                        LongStr += "Equipment Name:" + cat.Equipment.Name + sq.Separator;
        //                    break;
        //                case 109:
        //                    if (cat.Equipment != null && cat.Equipment.Manufacturer != null && cat.Equipment.Manufacturer != "")
        //                        LongStr += "Equipment Manufacturer:" + cat.Equipment.Manufacturer + sq.Separator;
        //                    break;
        //                case 110:
        //                    if (cat.Equipment != null && cat.Equipment.Modelno != null && cat.Equipment.Modelno != "")
        //                        LongStr += "Equipment Modelno:" + cat.Equipment.Modelno + sq.Separator;
        //                    break;
        //                case 111:
        //                    if (cat.Equipment != null && cat.Equipment.Tagno != null && cat.Equipment.Tagno != "")
        //                        LongStr += "Equipment Tagno:" + cat.Equipment.Tagno + sq.Separator;
        //                    break;
        //                case 112:
        //                    if (cat.Equipment != null && cat.Equipment.Serialno != null && cat.Equipment.Serialno != "")
        //                        LongStr += "Equipment Serialno:" + cat.Equipment.Serialno + sq.Separator;
        //                    break;
        //                case 113:
        //                    if (cat.Referenceno != null && cat.Referenceno != "")
        //                        LongStr += "Referenceno:" + cat.Referenceno + sq.Separator;
        //                    break;
        //                case 114:
        //                    if (cat.Additionalinfo != null && cat.Additionalinfo != "")
        //                        LongStr += "Additional Information:" + cat.Additionalinfo + sq.Separator;
        //                    break;
        //                case 115:
        //                    if (cat.Equipment != null && cat.Equipment.Additionalinfo != null && cat.Equipment.Additionalinfo != "")
        //                        LongStr += "Additional Information(Equipment):" + cat.Equipment.Additionalinfo + sq.Separator;
        //                    break;


        //            }
        //        }
        //    }
        //    LongStr = LongStr.Trim();
        //    int lstIndx = LongStr.Length;
        //    LongStr = LongStr.Remove(lstIndx - 1, 1);
        //    return LongStr.ToUpper();
        //}

        public int WriteData(Prosol_Datamaster cat, string stus)
        {
            var res = 0;
            foreach (Vendorsuppliers vs in cat.Vendorsuppliers)
            {
                if (vs.RefNo != null && vs.RefNo != "")
                    vs.RefNoDup = Regex.Replace(vs.RefNo, @"[^\w\d]", "");

                if (vs.Name != null && vs.Name != "")
                    vs.Name = vs.Name.Replace(",", "");
                else vs.shortmfr = "";
            }
            cat.Shortdesc = ShortDesc(cat);
            var proCat = new Prosol_Datamaster();
            var LstVendors = new List<Vendorsuppliers>();
            if (cat.Vendorsuppliers != null && cat.Vendorsuppliers.Count > 0)
            {
                foreach (Vendorsuppliers LstAtt in cat.Vendorsuppliers)
                {
                    if ((LstAtt.Name != null && LstAtt.Name != "") || (LstAtt.RefNo != "" && LstAtt.RefNo != null))
                    {

                        var vndMdl = new Vendorsuppliers();
                        vndMdl.slno = LstAtt.slno;
                        vndMdl.Code = LstAtt.Code;
                        vndMdl.Name = LstAtt.Name;
                        vndMdl.Type = LstAtt.Type;
                        vndMdl.RefNo = LstAtt.RefNo;
                        vndMdl.Refflag = LstAtt.Refflag;
                        vndMdl.s = LstAtt.s;
                        vndMdl.l = LstAtt.l;
                        vndMdl.shortmfr = LstAtt.shortmfr;

                        LstVendors.Add(vndMdl);
                    }


                }
            }


            //Attribute

            var lstCharateristics = new List<Prosol_AttributeList>();
            if (cat.Characteristics != null)
            {

                foreach (Prosol_AttributeList LstAtt in cat.Characteristics)
                {
                    var AttrMdl = new Prosol_AttributeList();
                    AttrMdl.Characteristic = LstAtt.Characteristic;
                    AttrMdl.Value = LstAtt.Value;
                    AttrMdl.UOM = LstAtt.UOM;
                    AttrMdl.Squence = LstAtt.Squence;
                    AttrMdl.ShortSquence = LstAtt.ShortSquence;
                    AttrMdl.Source = LstAtt.Source;

                    lstCharateristics.Add(AttrMdl);

                }
            }
            proCat._id = cat._id;
            proCat.Itemcode = cat.Itemcode;
            proCat.Noun = cat.Noun;
            proCat.Modifier = cat.Modifier;
            proCat.Partno = cat.Partno;
            proCat.Characteristics = lstCharateristics;
            proCat.Vendorsuppliers = LstVendors;


            //Equipment

            if (cat.Equipment != null)
            {
                var Equi_mdl = new Equipments();
                Equi_mdl.Name = cat.Equipment.Name;
                Equi_mdl.Manufacturer = cat.Equipment.Manufacturer;
                Equi_mdl.Modelno = cat.Equipment.Modelno;
                Equi_mdl.Tagno = cat.Equipment.Tagno;
                Equi_mdl.Serialno = cat.Equipment.Serialno;
                Equi_mdl.Additionalinfo = cat.Equipment.Additionalinfo;
                Equi_mdl.EMS = cat.Equipment.EMS;
                Equi_mdl.ENS = cat.Equipment.ENS;

                proCat.Equipment = Equi_mdl;

            }

        gan:
            var Qry = Query.And(Query.NE("Itemcode", cat.Itemcode), Query.EQ("Shortdesc", cat.Shortdesc), Query.GT("ItemStatus", 0));

            var DaList = _DatamasterRepository.FindAll(Qry).ToList();
            if (DaList != null && DaList.Count > 0)
            {

                foreach (Prosol_Datamaster dm in DaList)
                {
                    if (dm.Characteristics != null && proCat.Characteristics != null)
                    {
                        foreach (Prosol_AttributeList mdol in dm.Characteristics)
                        {
                            int lnx = 0;
                            foreach (Prosol_AttributeList mdl in proCat.Characteristics)
                            {
                                if (mdl.Characteristic == mdol.Characteristic)
                                {
                                    if (mdl.Value == null)
                                        mdl.Value = "";
                                    if (mdol.Value == null)
                                        mdol.Value = "";
                                    if (mdl.Value != mdol.Value && !string.IsNullOrEmpty(mdl.Value) && !string.IsNullOrEmpty(mdol.Value))
                                    {
                                        if (lnx > 1)
                                        {
                                            int gfl = 0;
                                            for (int dx = lnx; dx <= lnx; dx--)
                                            {
                                                if (dx == 0)
                                                    break;
                                                if (!string.IsNullOrEmpty(proCat.Characteristics[dx - 1].Value))
                                                {
                                                    proCat.Characteristics[dx - 1].Value = "";
                                                    gfl = 1;
                                                    break;
                                                }
                                            }
                                            if (gfl == 1)
                                            {
                                                cat.Shortdesc = ShortDesc(proCat);
                                                goto gan;
                                            }
                                            else break;

                                        }


                                    }

                                }
                                lnx++;
                            }
                        }


                    }
                }

            }
            // cat.Shortdesc = ShortDesc(cat);
            cat.Longdesc = LongDesc(cat);
            cat.EnrichedValue = PapulatedValue(cat);
            cat.MissingValue = MissingValue(cat);
            var query = Query.EQ("Itemcode", cat.Itemcode);
            var vn = _DatamasterRepository.FindAll(query).ToList();
            if (vn != null && vn.Count > 0)
            {


                cat.Catalogue = vn[0].Catalogue;

                cat.Release = vn[0].Release;

                if (cat.Catalogue != null && cat.ItemStatus == 1)
                {
                    cat.Catalogue.UpdatedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
                }


                if (cat.ItemStatus == 2 || cat.ItemStatus == 3)
                {
                    var review = new Prosol_UpdatedBy();
                    review.UserId = cat.Review.UserId;
                    review.Name = cat.Review.Name;
                    review.UpdatedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
                    cat.Review = review;
                }

                if (cat.Release != null && cat.ItemStatus == 5)
                {
                    cat.Release.UpdatedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
                }

                cat.Rework = vn[0].Rework;
                cat.Reworkcat = vn[0].ItemStatus == 0 ? null : vn[0].Reworkcat;
                cat.Junk = vn[0].Junk;
                cat.CreatedOn = vn[0].CreatedOn;
                cat.UpdatedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);

                cat.Duplicates = vn[0].Duplicates;
                //if (cat.ItemStatus == 0 || cat.ItemStatus == 1)
                //{
                //    cat.Materialcode = null;
                //    cat.Duplicates = null;
                //}
                //else
                //{
                //    cat.Materialcode = vn[0].Materialcode;
                //    if (vn[0].Materialcode != null)
                //    {
                //        cat.Duplicates = "Yes";
                //    }

                //}
                _DatamasterRepository.Add(cat);
            }

            return res;


        }

        public bool WriteERPInfo(Prosol_ERPInfo erp)
        {
            var erplist = erp as IList;
            var Qrymat = Query.And(Query.EQ("Itemcode", erp.Itemcode), Query.EQ("ItemStatus", 6));
            var resmat = _DatamasterRepository.FindOne(Qrymat);
            if (resmat != null)
            {
                var get = Query.EQ("Itemcode", erp.Itemcode);
                var getexisterp = _erpRepository.FindOne(get);

                var x = AreObjectsEqual(erp, getexisterp, erp.Itemcode, "QA", "Material Master");
                var res = _erplogRepository.Add(x);
            }


            var Qry = Query.EQ("Itemcode", erp.Itemcode);
            var resmdl = _erpRepository.FindAll(Qry).ToList();
            if (resmdl != null && resmdl.Count > 0)
            {
                erp._id = resmdl[0]._id;
                var res = _erpRepository.Add(erp);
                return res;

            }
            else
            {
                var res = _erpRepository.Add(erp);
                return res;

            }


        }
        public static List<Prosol_ERPLog> AreObjectsEqual(object objectA, object objectB, string itemcode, string page, string module, params string[] ignoreList)
        {
            var res = new List<Prosol_ERPLog>();

            if (objectA != null && objectB != null)
            {
                Type objectType;

                objectType = objectA.GetType();


                foreach (PropertyInfo propertyInfo in objectType.GetProperties(BindingFlags.Public | BindingFlags.Instance).Where(p => p.CanRead && !ignoreList.Contains(p.Name)))
                {
                    object valueA;
                    object valueB;

                    valueA = propertyInfo.GetValue(objectA, null);
                    valueB = propertyInfo.GetValue(objectB, null);
                    if (valueA != null && valueB != null && valueA != "" && valueB != "")
                        if (CanDirectlyCompare(propertyInfo.PropertyType))
                        {
                            if (!AreValuesEqual(valueA, valueB))
                            {
                                if (propertyInfo.Name.Contains("_"))
                                {
                                    var x = new Prosol_ERPLog();
                                    x.Itemcode = itemcode;
                                    x.fieldname = propertyInfo.Name;
                                    x.newvalue = valueA.ToString();
                                    x.oldValue = valueB.ToString();
                                    x.page = page;
                                    x.module = module;
                                    x.CreatedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
                                    res.Add(x);
                                }
                            }
                        }

                }

            }


            return res;
        }

        private static bool CanDirectlyCompare(Type type)
        {
            return typeof(IComparable).IsAssignableFrom(type) || type.IsPrimitive || type.IsValueType;
        }
        private static bool AreValuesEqual(object valueA, object valueB)
        {
            bool result;
            IComparable selfValueComparer;

            selfValueComparer = valueA as IComparable;

            if (valueA == null && valueB != null || valueA != null && valueB == null)
                result = false; // one of the values is null
            else if (selfValueComparer != null && selfValueComparer.CompareTo(valueB) != 0)
                result = false; // the comparison using IComparable failed
            else if (!object.Equals(valueA, valueB))
                result = false; // the comparison using Equals failed
            else
                result = true; // match

            return result;
        }

        public int WriteAttachment(List<Prosol_Attachment> lisAttachment, HttpFileCollectionBase files)
        {
            int i = 0;
            foreach (Prosol_Attachment atmnt in lisAttachment)
            {
                if (atmnt.FileName != null)
                {
                    if (files[i] != null && files[i].ContentLength > 0)
                    {
                        atmnt.ContentType = files[i].ContentType;
                        atmnt.FileId = _attchmentRepository.GridFsUpload(files[i].InputStream, atmnt.FileName);
                        i++;
                    }

                }
            }
            int res = _attchmentRepository.Add(lisAttachment);
            return res;
        }
        public int WriteDataList(List<Prosol_Datamaster> catList)
        {
            int cont = 0;
            bool res = false;
            foreach (Prosol_Datamaster mdl in catList)
            {
                var query = Query.And(Query.EQ("Itemcode", mdl.Itemcode), Query.EQ("Noun", mdl.Noun), Query.EQ("Modifier", mdl.Modifier));
                var oneResult = _DatamasterRepository.FindOne(query);

                var cataloguer = new Prosol_UpdatedBy();
                cataloguer.UserId = oneResult.Catalogue.UserId;
                cataloguer.Name = oneResult.Catalogue.Name;
                cataloguer.UpdatedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);


                oneResult.Catalogue = cataloguer;
                oneResult.Review = mdl.Review;
                oneResult.UpdatedOn = mdl.UpdatedOn;
                oneResult.ItemStatus = mdl.ItemStatus;

                res = _DatamasterRepository.Add(oneResult);

                if (res) cont++;
                //var query1 = Query.EQ("itemId", mdl.Itemcode);
                //var rejcde = _ProsolRequest.FindAll(query1).ToList();
                //if (rejcde != null)
                //{
                //    var qryUser = Query.EQ("Userid", rejcde[0].requester);
                //    var UsrRes = _usersRepository.FindOne(qryUser);
                //    string subjectt = "Material code created for Request: " + rejcde[0].itemId;
                //    string body = "<html><body><table><tr><td style='padding-left: 50px;padding-top: 10px;'>Request Id</td><td style='padding-left: 50px;padding-top: 10px;'>" + mdl.Itemcode + "</td></tr><tr><td style='padding-left: 50px;padding-top: 10px;'>Material code</td><td style='padding-left: 50px;padding-top: 10px;'>" + mdl.Materialcode + "</td></tr></table></body></html>";
                //    var x = _Emailservc.sendmail(UsrRes.EmailId, subjectt, body);
                //}
                //BasicHttpBinding binding = new BasicHttpBinding();
                //binding.Security.Mode = BasicHttpSecurityMode.TransportCredentialOnly;
                //binding.Security.Transport.ClientCredentialType = HttpClientCredentialType.Basic;

                //EndpointAddress endpoint = new EndpointAddress("http://chqerpqas.chq.nnpcgroup.local:8000/sap/bc/srt/scs/sap/zsf_material_master?sap-client=310");
                //ZMATERIAL_CREATEEXTEND_RFCClient client = new ZMATERIAL_CREATEEXTEND_RFCClient(binding, endpoint);
                //client.ClientCredentials.UserName.UserName = "TECH1";
                //client.ClientCredentials.UserName.Password = "India@123";

                //// var x1 = new ZMATERIAL_CREATEEXTEND_RFC();
                //ZMATERIAL_INPUT[] mulMaterial = new ZMATERIAL_INPUT[1];
                //var sapfileds = new ZMATERIAL_INPUT();


                ////  mulMaterial[0] = sapfileds;
                //x1.ZMATERIALINPUT = sapfileds;
                //var SapResponse = client.ZMATERIAL_CREATEEXTEND_RFC(x1);

                //var response = SapResponse.ZRETURN;


            }
            return cont;
        }
        public int WriteRDataList(List<Prosol_Datamaster> catList, DataTable tbl)
        {
            int cont = 0;
            bool res = false;

            foreach (Prosol_Datamaster mdl in catList)
            {
                //string subjectt = "";
                var query = Query.EQ("Itemcode", mdl.Itemcode);
                var oneResult = _DatamasterRepository.FindOne(query);


                var Review = new Prosol_UpdatedBy();
                Review.UserId = oneResult.Review.UserId;
                Review.Name = oneResult.Review.Name;
                Review.UpdatedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);


                oneResult.Review = Review;

                oneResult.Release = mdl.Release;
                oneResult.UpdatedOn = mdl.UpdatedOn;
                oneResult.ItemStatus = mdl.ItemStatus;
                if (!string.IsNullOrEmpty(oneResult.Materialcode))
                {
                    oneResult.Materialcode = mdl.Itemcode;

                }

                res = _DatamasterRepository.Add(oneResult);
                if (res) cont++;


                //if(!string.IsNullOrEmpty(oneResult.Materialcode))
                //{
                //    var query1 = Query.EQ("itemId", mdl.Itemcode);
                //    var rejcde = _ProsolRequest.FindOne(query1);
                //    rejcde.itemStatus = "Released";
                //    rejcde.group = oneResult.Materialcode;
                //    _ProsolRequest.Add(rejcde);

                //}



                //if (rejcde != null)
                //{

                //    var qryUser = Query.EQ("Userid", rejcde.requester);
                //    var UsrRes = _usersRepository.FindOne(qryUser);
                //    subjectt = "Material code created for Request: " + rejcde.itemId;
                //    var x = _Emailservc.sendmail(UsrRes.EmailId, subjectt, _Emailservc.getmailbody(tbl));

                //}

            }


            return cont;
        }
        public string WriteReleaseDataList(List<Prosol_Datamaster> catList, DataTable tbl)
        {
            try
            {
                int cont = 0; string error = "";
                bool res = false;
                string subjectt = "";

                foreach (Prosol_Datamaster mdl in catList)
                {

                    var Qry = Query.EQ("Itemcode", mdl.Itemcode);
                    var erp = _erpRepository.FindOne(Qry);
                    //BasicHttpBinding binding = new BasicHttpBinding();
                    //binding.Security.Mode = BasicHttpSecurityMode.TransportCredentialOnly;
                    //binding.Security.Transport.ClientCredentialType = HttpClientCredentialType.Basic;
                    ////   EndpointAddress endpoint = new EndpointAddress("http://s4hana1909.training.com:8701/sap/bc/srt/rfc/sap/zzmaterial_master_creation_srv/800/zzmaterial_master/zzmat_com");
                    //EndpointAddress endpoint = new EndpointAddress("http://s4hana1909.training.com:8005/sap/bc/srt/rfc/sap/zmaterial_create_rfc_service/800/zmaterial_create_rfc_service_tst/zzmat_com");
                    //ZMATERIAL_CREATE_RFC_ServiceClient client = new ZMATERIAL_CREATE_RFC_ServiceClient(binding, endpoint);

                    //client.ClientCredentials.UserName.UserName = "TEST4";
                    //client.ClientCredentials.UserName.Password = "Vline@123";

                    //var x1 = new ZMATERIAL_CREATE_RFC();
                    //ZMATERIAL_INPUT[] mulMaterial = new ZMATERIAL_INPUT[1];
                    //var inputfileds = new ZMATERIAL_INPUT();
                    //var plantfileds = new ZMATPLANT_INPUT();
                    //var salesfileds = new ZMATSALES_INPUT();
                    //var TaxFields = new BAPI_MLAN();
                    //var descfileds = new BAPI_MAKT();
                    //var sapdescfileds1 = new BAPI_MAKT[1];
                    //var sapdescfileds2 = new BAPI_MLAN[2];
                    //var mapfileds2 = new BAPIMATINR[1];

                    //inputfileds.MATERIAL = "";
                    //inputfileds.IND_SECTOR = erp.Industrysector != null ? erp.Industrysector : ""; //M
                    //inputfileds.MATL_TYPE = erp.Materialtype != null ? erp.Materialtype : "";
                    //inputfileds.BASIC_VIEW = "X";
                    //inputfileds.BASE_UOM = mdl.UOM != null ? mdl.UOM : "";
                    //// inputfileds.SIZE_DIM = erp.LOTSize != null ? erp.LOTSize : "";
                    //inputfileds.MATL_GROUP = erp.MaterialStrategicGroup != null ? erp.MaterialStrategicGroup : "";
                    //inputfileds.DIVISION = erp.Division != null ? erp.Division : "";
                    //inputfileds.TRANS_GRP = erp.TransportationGroup != null ? erp.TransportationGroup : "";
                    //inputfileds.ZPO_TEXT = mdl.Longdesc != null ? mdl.Longdesc : "";
                    //inputfileds.ZSALES_TXT = erp.SalesText != null ? erp.SalesText : "";

                    //plantfileds.PLANT = erp.Plant != null ? erp.Plant : "";
                    //plantfileds.AVAILCHECK = erp.AvailCheck != null ? erp.AvailCheck : "";
                    //plantfileds.LOADINGGRP = erp.LoadingGroup != null ? erp.LoadingGroup : "";
                    //plantfileds.PROFIT_CTR = erp.ProfitCenter != null ? erp.ProfitCenter : "";
                    //plantfileds.PUR_GROUP = erp.PurchasingGroup != null ? erp.PurchasingGroup : "";
                    //// plantfileds.AUTO_P_ORD = "Y";
                    //// plantfileds.GR_PR_TIME = Convert.ToDecimal(erp.GoodsReceptprocessingTime_) != null ? Convert.ToDecimal(erp.GoodsReceptprocessingTime_) : 0;
                    //plantfileds.GR_PR_TIME = 0;
                    //plantfileds.MRP_TYPE = erp.MRPType != null ? erp.MRPType : "";
                    //plantfileds.MRP_CTRLER = erp.MRPController != null ? erp.MRPController : "";
                    //plantfileds.LOTSIZEKEY = erp.LOTSize != null ? erp.LOTSize : "";
                    //plantfileds.PROC_TYPE = erp.ProcurementType != null ? erp.ProcurementType : "";
                    //plantfileds.PLND_DELRY = 0;
                    //plantfileds.STGE_LOC = erp.StorageLocation != null ? erp.StorageLocation : "";
                    //plantfileds.STGE_BIN = erp.StorageBin != null ? erp.StorageBin : "";



                    //salesfileds.ITEM_CAT = erp.ItemCategoryGroup != null ? erp.ItemCategoryGroup : "";
                    //salesfileds.SALES_ORG = erp.SalesOrganization != null ? erp.SalesOrganization : "";
                    //salesfileds.DISTR_CHAN = erp.DistributionChannel != null ? erp.DistributionChannel : "";
                    //salesfileds.PRICE_CTRL = erp.PriceControl != null ? erp.PriceControl : "";
                    //salesfileds.VAL_CLASS = erp.ValuationClass != null ? erp.ValuationClass : "";
                    //salesfileds.DELYG_PLNT = erp.DeliveringPlant != null ? erp.DeliveringPlant : "";
                    ////  salesfileds.STD_PRICE = Convert.ToDecimal(erp.StandardPrice_);
                    ////  salesfileds.SALES_UNIT = erp.Salesunit != null ? erp.Salesunit : "";

                    //TaxFields.DEPCOUNTRY = erp.TaxClassificationDep != null ? erp.TaxClassificationDep : "";
                    //TaxFields.TAX_TYPE_1 = erp.TaxClassificationType != null ? erp.TaxClassificationType : "";
                    //TaxFields.TAXCLASS_1 = erp.TaxClassificationGroup != null ? erp.TaxClassificationGroup : "";

                    //sapdescfileds2[0] = TaxFields;

                    //TaxFields = new BAPI_MLAN();

                    //TaxFields.DEPCOUNTRY = erp.TaxClassificationDep1 != null ? erp.TaxClassificationDep1 : "";
                    //TaxFields.TAX_TYPE_1 = erp.TaxClassificationType1 != null ? erp.TaxClassificationType1 : "";
                    //TaxFields.TAXCLASS_1 = erp.TaxClassificationGroup1 != null ? erp.TaxClassificationGroup1 : "";

                    //sapdescfileds2[1] = TaxFields;

                    //descfileds.LANGU = "E";
                    //descfileds.MATL_DESC = mdl.Shortdesc;

                    ////inputfileds.MATERIAL = "";
                    ////inputfileds.IND_SECTOR = "M";
                    ////inputfileds.MATL_TYPE = "FERT";
                    ////inputfileds.BASE_UOM = "EA";
                    ////inputfileds.MATL_GROUP = "CIVIL";
                    ////  inputfileds.DIVISION = "20";

                    ////plantfileds.PLANT = "1000";
                    ////plantfileds.AVAILCHECK = "01";
                    ////plantfileds.LOADINGGRP = "0001";
                    ////plantfileds.PROFIT_CTR = "PROD";
                    ////plantfileds.PUR_GROUP = "001";
                    ////// plantfileds.AUTO_P_ORD = "Y";
                    ////plantfileds.GR_PR_TIME = 0;
                    ////plantfileds.MRP_TYPE = "ND";
                    ////plantfileds.MRP_CTRLER = "001";
                    ////plantfileds.LOTSIZEKEY = "DY";
                    ////plantfileds.PROC_TYPE = "E";
                    ////plantfileds.PLND_DELRY = 0;
                    ////plantfileds.STGE_LOC = "0001";
                    ////plantfileds.STGE_BIN = "006";

                    ////salesfileds.SALES_ORG = "1000";
                    ////salesfileds.DISTR_CHAN = "10";
                    ////salesfileds.DELYG_PLNT = "1000";
                    ////salesfileds.ITEM_CAT = "NORM";
                    //////salesfileds.SALES_UNIT = "BG";
                    ////// salesfileds.STD_PRICE = 0;
                    ////salesfileds.PRICE_CTRL = "S";
                    ////salesfileds.VAL_CLASS = "7920";

                    ////TaxFields.DEPCOUNTRY = "IN";
                    ////TaxFields.TAX_TYPE_1 = "JTX1";
                    ////TaxFields.TAXCLASS_1 = "0";

                    ////descfileds.LANGU = "E";
                    ////descfileds.MATL_DESC = "Test-O27082020";
                    ////sapdescfileds2[0] = TaxFields;


                    //sapdescfileds1[0] = descfileds;

                    //x1.ZMATERIALINPUT = inputfileds;
                    //x1.ZMATPLANTINPUT = plantfileds;
                    //x1.ZMATSALESINPUT = salesfileds;
                    //x1.TAXCLASSIFICATIONS = sapdescfileds2;
                    //x1.ZMATDESC = sapdescfileds1;
                    // x1.ZUOM = sapdescfileds2;
                    // var SapResponse = client.ZMATERIAL_CREATE_RFC(x1);

                    // if (SapResponse.ZMATNR != "" && SapResponse != null)
                    // {



                    var query = Query.And(Query.EQ("Itemcode", mdl.Itemcode), Query.EQ("Noun", mdl.Noun), Query.EQ("Modifier", mdl.Modifier));
                    var oneResult = _DatamasterRepository.FindOne(query);

                    var Release = new Prosol_UpdatedBy();
                    Release.UserId = oneResult.Release.UserId;
                    Release.Name = oneResult.Release.Name;
                    Release.UpdatedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);

                    oneResult.Release = Release;

                    oneResult.UpdatedOn = mdl.UpdatedOn;
                    oneResult.ItemStatus = mdl.ItemStatus;
                    //   oneResult.Materialcode = mdl.Materialcode;
                    //  oneResult.Materialcode = SapResponse.ZMATNR;

                    res = _DatamasterRepository.Add(oneResult);
                    var query1 = Query.EQ("itemId", mdl.Itemcode);
                    var rejcde = _ProsolRequest.FindOne(query1);

                    if (rejcde != null)
                    {

                        var qryUser = Query.EQ("Userid", rejcde.requester);
                        var UsrRes = _usersRepository.FindOne(qryUser);
                        subjectt = "Material code created for Request: " + rejcde.itemId;
                        var x = _Emailservc.sendmail(UsrRes.EmailId, subjectt, _Emailservc.getmailbody(tbl));
                        //}
                        //else
                        //{
                        //    error = SapResponse.ZRETURN2.MESSAGE + " " + SapResponse.ZRETURN2.MESSAGE_V1 + " " + SapResponse.ZRETURN2.MESSAGE_V2 + " " + SapResponse.ZRETURN2.MESSAGE_V3;
                        //}


                        //var request = (HttpWebRequest)WebRequest.Create("https://kanaiyazhi.com/API/single_indexing_API/index_api.php");
                        //var postData = "itemcode=" + Uri.EscapeDataString(mdl.Itemcode);
                        //postData += "&materialcode=" + Uri.EscapeDataString(mdl.Materialcode);
                        //postData += "&short_desc=" + Uri.EscapeDataString(mdl.Shortdesc);
                        //postData += "&long_desc=" + Uri.EscapeDataString(mdl.Longdesc);
                        //postData += "&noun=" + Uri.EscapeDataString(mdl.Noun);
                        //postData += "&modifier=" + Uri.EscapeDataString(mdl.Modifier);
                        //var data = Encoding.ASCII.GetBytes(postData);
                        //request.Method = "POST";
                        //request.ContentType = "application/x-www-form-urlencoded";
                        //request.ContentLength = data.Length;
                        //using (var stream = request.GetRequestStream())
                        //{
                        //    stream.Write(data, 0, data.Length);
                        //}
                        //var response1 = (HttpWebResponse)request.GetResponse();
                        //var responseString = new StreamReader(response1.GetResponseStream()).ReadToEnd();
                    }

                }



                if (res) error = "Success";

                return error;
            }
            catch (Exception e)
            {
                return e.Message;
            }
        }
        public bool UpdateData(List<Prosol_Datamaster> Listcat)
        {
            var res = false;

            var qryList = new List<IMongoQuery>();
            foreach (Prosol_Datamaster cat in Listcat)
            {
                if (cat.Characteristics.Count > 0)
                {
                    var query = Query.And(Query.EQ("Itemcode", cat.Itemcode), Query.EQ("Noun", cat.Noun), Query.EQ("Modifier", cat.Modifier));
                    var vn = _DatamasterRepository.FindAll(query).ToList();
                    if (vn != null)
                    {
                        if (vn.Count == 1)
                        {
                            vn[0].Characteristics = cat.Characteristics;
                            res = _DatamasterRepository.Add(vn[0]);
                        }
                    }
                }
            }
            return res;
        }

        public IEnumerable<Prosol_Datamaster> GetDataList(int sts, int sts1, string uId)
        {
            var sort = SortBy.Ascending("ItemStatus").Descending("UpdatedOn");
            var query = Query.And(Query.EQ("Catalogue.UserId", uId), Query.Or(Query.EQ("ItemStatus", sts), Query.EQ("ItemStatus", 13), Query.EQ("ItemStatus", sts1)));
            // var query = Query.And(Query.EQ("Catalogue.UserId", uId), Query.Or(Query.EQ("ItemStatus", sts),Query.EQ("ItemStatus", sts1)));
            var arrResult = _DatamasterRepository.FindAll(query, sort);
            return arrResult;

        }
        public IEnumerable<Prosol_Datamaster> GetRDataList(int sts, int sts1, string uId)
        {
            var DataLst = _DatamasterRepository.FindAll().ToList();
            //var firstqry = Query.And(Query.EQ("ItemStatus", sts1), Query.EQ("Review.UserId", uId));
            //var firstqry = Query.Or(Query.EQ("ItemStatus", sts), Query.And(Query.EQ("ItemStatus", sts1), Query.EQ("Review.UserId", uId)));
            var firstqry = Query.And(Query.EQ("Review.UserId", uId), Query.Or(Query.EQ("ItemStatus", sts1), Query.EQ("ItemStatus", sts)));
            var newresult = _DatamasterRepository.FindAll(firstqry).ToList();
            //if (newresult.Count > 0)
            //{
            //    //var Secondqry = Query.And(Query.EQ("ItemStatus", sts));
            //    //var newresult1 = _DatamasterRepository.FindAll(Secondqry).ToList();
            //    var newresult1 = DataLst.FindAll(i => i.ItemStatus == sts).ToList();
            //    newresult.AddRange(newresult1);
            //    return newresult;
            //}
            //else
            //{
            //    //var qry = Query.EQ("ItemStatus", sts);
            //    //var arrResult1 = _DatamasterRepository.FindAll(qry);
            //    var arrResult1 = DataLst.FindAll(i => i.ItemStatus == sts).ToList();
            //    return arrResult1;
            //}

            //var firstqry = Query.And(Query.Or(Query.EQ("ItemStatus", sts), Query.EQ("ItemStatus", sts1)), Query.EQ("Review.UserId", uId));
            //var newresult = _DatamasterRepository.FindAll(firstqry).ToList();
            //return newresult;

            return newresult;
        }
        public IEnumerable<Prosol_Datamaster> GetReleaseDataList(int sts, int sts1, string uId)
        {
            var sort = SortBy.Ascending("ItemStatus").Descending("UpdatedOn");
            var query = Query.And(Query.EQ("Release.UserId", uId), Query.Or(Query.EQ("ItemStatus", sts), Query.EQ("ItemStatus", sts1)));
            var arrResult = _DatamasterRepository.FindAll(query, sort);
            return arrResult;

        }
        //pvuser
        public IEnumerable<Prosol_Datamaster> GetDataListpv(string Pending, string uId)
        {
            var sort = SortBy.Ascending("PVstatus").Descending("UpdatedOn");
            var query = Query.And(Query.EQ("PVuser.UserId", uId), Query.EQ("PVstatus", Pending));
            var arrResult = _DatamasterRepository.FindAll(query, sort);
            return arrResult;

        }
        public IEnumerable<Prosol_Datamaster> GetTotalItem()
        {
            var query = Query.And(Query.NE("Noun", BsonNull.Value), Query.NE("Noun", ""));
            var arrResult = _DatamasterRepository.FindAll(query);
            return arrResult;

        }
        public Prosol_Datamaster GetSingleItem(string Itemcode)
        {

            //****   vendor    ***//

            //var resven = _VendorRepository.FindAll();

            //foreach(Prosol_Vendor pv in resven)
            //{
            //    if(pv.ShortDescName != null)
            //    pv.ShortDescName = pv.ShortDescName.Trim();
            //    if (pv.Name != null)
            //        pv.Name = pv.Name.Trim();

            //    _VendorRepository.Add(pv);
            //}



            //****   Datamaster    ***//

            //var qry = Query.Or(Query.EQ("Noun", "BOLT"), Query.EQ("Modifier","HEXAGON HEAD"));
            //var resu = _DatamasterRepository.FindAll(qry);


            //foreach (Prosol_Datamaster pe in resu)
            //{
            //    //var qry1 = Query.EQ("Itemcode", pe.Itemcode);
            //    //_DatamasterRepository.Delete(qry1);
            //    //_erpRepository.Delete(qry1);
            //    //pe.ItemStatus = 6;
            //    //pe.UpdatedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
            //    pe.Additionalinfo = "";
            //    _DatamasterRepository.Add(pe);
            //}
            // _DatamasterRepository.add

            // var query = Query.And(Query.EQ("Itemcode", Itemcode), Query.EQ("Catalogue.UserId", uId), Query.Or(Query.EQ("ItemStatus", sts), Query.EQ("ItemStatus", sts1)));
            var query = Query.EQ("Itemcode", Itemcode);
            var arrResult = _DatamasterRepository.FindOne(query);
            return arrResult;

        }
        public Prosol_Datamaster GetRSingleItem(string Itemcode)
        {
            var query = Query.EQ("Itemcode", Itemcode);
            var arrResult = _DatamasterRepository.FindOne(query);
            return arrResult;

        }
        public Prosol_Datamaster GetReleaseSingleItem(string Itemcode)
        {
            var query = Query.EQ("Itemcode", Itemcode);
            var arrResult = _DatamasterRepository.FindOne(query);
            return arrResult;

        }

        public Prosol_ERPInfo GetERPInfo(string Itemcode)
        {
            var query = Query.EQ("Itemcode", Itemcode);
            var genRes = _erpRepository.FindOne(query);
            return genRes;

        }
        public List<Prosol_Datamaster> GetEquip(string EName)
        {
            string[] strArr = { "Equipment.Name" };
            var fields = Fields.Include(strArr).Exclude("_id");

            //  var query = Query.And(Query.EQ("Noun", Noun), Query.EQ("Modifier", Modifier), Query.EQ("Characteristic", Attribute));
            //  var query = Query.Matches("Equipment.Name", EName);
            var Lstobj = _DatamasterRepository.FindAll(fields).Distinct().ToList();

            return Lstobj;
        }

        //public Prosol_Generalinfo GetGeneralinfo(string Itemcode)
        //{
        //    var query = Query.EQ("Itemcode", Itemcode);
        //    var genRes = _generalinfoRepository.FindOne(query);
        //    return genRes;

        //}
        //public Prosol_Plantinfo GetPlantinfo(string Itemcode)
        //{
        //    var query = Query.EQ("Itemcode", Itemcode);
        //    var plantRes = _plantinfoRepository.FindOne(query);
        //    return plantRes;

        //}
        //public Prosol_MRPdata GetMRPdata(string Itemcode)
        //{
        //    var query = Query.EQ("Itemcode", Itemcode);
        //    var mrpRes = _mrpdataRepository.FindOne(query);
        //    return mrpRes;

        //}
        //public Prosol_Salesinfo GetSalesinfo(string Itemcode)
        //{
        //    var query = Query.EQ("Itemcode", Itemcode);
        //    var salesRes = _salesinfoRepository.FindOne(query);
        //    return salesRes;

        //}
        public IEnumerable<Prosol_Attachment> GetAttachment(string Itemcode)
        {
            var query = Query.EQ("Itemcode", Itemcode);
            var attres = _attchmentRepository.FindAll(query);
            return attres;

        }
        public IEnumerable<Prosol_Users> getReviewerList()
        {
            var query = Query.And(Query.EQ("Islive", "Active"), Query.EQ("Usertype", "Reviewer"));
            var shwusr = _usersRepository.FindAll(query);
            return shwusr;
        }
        public IEnumerable<Prosol_Users> getReleaserList()
        {
            var query = Query.And(Query.EQ("Islive", "Active"), Query.EQ("Usertype", "Releaser"));
            var shwusr = _usersRepository.FindAll(query);
            return shwusr;
        }
        public bool Deletefile(string id, string imgId)
        {


            if (imgId != null)
                _attchmentRepository.GridFsDel(Query.EQ("_id", new ObjectId(imgId)));
            var query = Query.EQ("_id", new ObjectId(id));
            var res = _attchmentRepository.Delete(query);
            return res;

        }

        // getting file name to delete file from folder // bellsha
        public string GetDeletefile(string id)
        {
            var query = Query.EQ("_id", new ObjectId(id));
            var res = _attchmentRepository.FindOne(query);
            return res.FileName;

        }

        //  var query = Query.Matches("Materialcode", BsonRegularExpression.Create(new Regex(string.Format("^{0}", LogicCode.TrimStart().TrimEnd()), RegexOptions.IgnoreCase)));

        public string getlastinsertedfilename(string Itemcode)
        {
            var sort = SortBy.Descending("Date_ts");
            var query = Query.And(Query.EQ("Itemcode", Itemcode), Query.Or(Query.EQ("ContentType", "image/jpeg"), Query.EQ("ContentType", "image/png"), Query.EQ("ContentType", "image/JPG"), Query.EQ("ContentType", "image/JPEG"), Query.EQ("ContentType", "image/PNG")));
            var res = _attchmentRepository.FindAll(query, sort).ToList();
            // var ressss = res;
            string ddd = "";
            foreach (Prosol_Attachment pa in res)
            {
                if (pa.FileName.Contains(".jpeg") || pa.FileName.Contains(".JPEG") || pa.FileName.Contains(".JPG") || pa.FileName.Contains(".jpg") || pa.FileName.Contains(".png") || pa.FileName.Contains(".PNG"))
                {
                    ddd = pa.FileName;
                    break;
                }
            }

            if (ddd != "")
                return ddd;
            else
                return "1";

        }

        public string getlastinsertedpdfname(string Itemcode)
        {
            var sort = SortBy.Descending("Date_ts");
            var query = Query.EQ("Itemcode", Itemcode);
            var res = _attchmentRepository.FindAll(query, sort).ToList();
            // var ressss = res;
            string ddd = "";
            foreach (Prosol_Attachment pa in res)
            {
                if (pa.FileName.Contains(".pdf") || pa.FileName.Contains(".PDF"))
                {
                    ddd = pa.FileName;
                    break;
                }
            }

            if (ddd != "")
                return ddd;
            else
                return "1";

        }




        public string getsm_value(string value1)
        {
            string resval = "";

            var qwe = Query.EQ("Value", value1);
            var value = _abbreivateRepository.FindOne(qwe);

            if (value != null)
            {
                if (value.Abbrevated == "" || value.Abbrevated == null)
                    resval = value1;
                else
                    resval = value.Abbrevated;

            }
            else
            {

                if (value1.Contains(" "))
                {
                    string[] strArr = null;
                    char[] splitchar = { ' ' };
                    strArr = value1.Split(splitchar);


                    foreach (string strrr in strArr)
                    {
                        qwe = Query.EQ("Value", strrr);

                        value = _abbreivateRepository.FindOne(qwe);

                        if (value != null)
                        {
                            if (value.Abbrevated == "")
                                resval = resval + " " + strrr;
                            else
                                resval = resval + " " + value.Abbrevated;
                        }
                        else
                        {
                            resval = resval + " " + strrr;
                        }

                    }
                }
                else
                {
                    qwe = Query.EQ("Value", value1);
                    value = _abbreivateRepository.FindOne(qwe);

                    if (value != null)
                    {
                        if (value.Abbrevated == "")
                            resval = value1;
                        else
                            resval = resval + " " + value.Abbrevated;

                        //  resval = value.Abbrevated;
                    }
                    else
                    {
                        resval = value1;
                    }

                }
            }

            return resval;
        }


        public byte[] Downloadfile(string imgId)
        {
            if (imgId != null)
            {
                var query1 = Query.EQ("_id", new ObjectId(imgId));
                byte[] byt = _attchmentRepository.GridFsFindOne(query1);
                return byt;
                // if (byt != null)
                // String.Format("data:image/jpg;base64,{0}", Convert.ToBase64String(byt));              
            }
            else return null;
        }

        public List<Prosol_Attachment> findattachmentss(string str)
        {
            var queryyy = Query.EQ("Itemcode", str);
            return _attchmentRepository.FindAll(queryyy).ToList();
        }

        //public List<Prosol_Datamaster> checkPartno(string Partno, string icode)
        //{
        //    string result = Partno != null ? Regex.Replace(Partno, @"[^\w\d]", "") : "";
        //    var query = Query.And(Query.And(Query.EQ("Partnodup", result), Query.NE("Partnodup", "")), Query.NE("Itemcode", icode));
        //    var vn = _DatamasterRepository.FindAll(query).ToList();
        //    if (vn != null)
        //    {
        //        if (vn.Count > 0)
        //        {
        //            return vn;
        //        }
        //        else return null;
        //    }
        //    else return null;checkDuplicate
        //}

        public List<Prosol_Datamaster> checkPartno(string Partno, string icode, string Flag)
        {
            var q = (Query.EQ("Type", Flag));
            var v = _ReftypeRepository.FindOne(q);
            if (v.Islive == true)
            {
                string result = Partno != null ? Regex.Replace(Partno, @"[^\w\d]", "") : "";
                var query = Query.And(Query.And(Query.Or(Query.EQ("Vendorsuppliers.RefNoDup", result), Query.EQ("Vendorsuppliers.RefNo", Partno)), Query.NE("Vendorsuppliers.RefNo", "")), Query.NE("Itemcode", icode), Query.NE("Duplicates", "Yes"));
                var vn = _DatamasterRepository.FindAll(query).ToList();
                if (vn != null)
                {
                    if (vn.Count > 0)
                    {
                        return vn;
                    }
                    else return null;
                }
                else return null;
            }
            else return null;
        }

        public List<Prosol_Datamaster> checkDuplicate(Prosol_Datamaster cat)
        {
            if (cat.Vendorsuppliers != null)
            {
                foreach (Vendorsuppliers vs in cat.Vendorsuppliers)
                {
                    if (vs.RefNo != null && vs.RefNo != "")
                        vs.RefNoDup = Regex.Replace(vs.RefNo, @"[^\w\d]", "");

                    if (vs.Name != null && vs.Name != "")
                        vs.Name = vs.Name.Replace(",", "");
                }
            }
            var nmType = _NounModifiService.Getformat(cat.Noun, cat.Modifier);
            cat.Shortdesc = ShortDesc(cat);
            var proCat = new Prosol_Datamaster();
            var LstVendors = new List<Vendorsuppliers>();
            if (cat.Vendorsuppliers != null && cat.Vendorsuppliers.Count > 0)
            {
                foreach (Vendorsuppliers LstAtt in cat.Vendorsuppliers)
                {
                    if ((LstAtt.Name != null && LstAtt.Name != "") || (LstAtt.RefNo != "" && LstAtt.RefNo != null))
                    {

                        var vndMdl = new Vendorsuppliers();
                        vndMdl.slno = LstAtt.slno;
                        vndMdl.Code = LstAtt.Code;
                        vndMdl.Name = LstAtt.Name;
                        vndMdl.Type = LstAtt.Type;
                        vndMdl.RefNo = LstAtt.RefNo;
                        vndMdl.Refflag = LstAtt.Refflag;
                        vndMdl.s = LstAtt.s;
                        vndMdl.l = LstAtt.l;
                        vndMdl.shortmfr = LstAtt.shortmfr;

                        LstVendors.Add(vndMdl);
                    }


                }
            }


            //Attribute

            var lstCharateristics = new List<Prosol_AttributeList>();
            if (cat.Characteristics != null)
            {

                foreach (Prosol_AttributeList LstAtt in cat.Characteristics)
                {
                    var AttrMdl = new Prosol_AttributeList();
                    AttrMdl.Characteristic = LstAtt.Characteristic;
                    AttrMdl.Value = LstAtt.Value;
                    AttrMdl.UOM = LstAtt.UOM;
                    AttrMdl.Squence = LstAtt.Squence;
                    AttrMdl.ShortSquence = LstAtt.ShortSquence;
                    AttrMdl.Source = LstAtt.Source;

                    lstCharateristics.Add(AttrMdl);

                }
            }






            proCat._id = cat._id;
            proCat.Itemcode = cat.Itemcode;
            proCat.Noun = cat.Noun;
            proCat.Modifier = cat.Modifier;
            proCat.Partno = cat.Partno;
            proCat.Characteristics = lstCharateristics;
            proCat.Vendorsuppliers = LstVendors;


            //Equipment

            if (cat.Equipment != null)
            {
                var Equi_mdl = new Equipments();
                Equi_mdl.Name = cat.Equipment.Name;
                Equi_mdl.Manufacturer = cat.Equipment.Manufacturer;
                Equi_mdl.Modelno = cat.Equipment.Modelno;
                Equi_mdl.Tagno = cat.Equipment.Tagno;
                Equi_mdl.Serialno = cat.Equipment.Serialno;
                Equi_mdl.Additionalinfo = cat.Equipment.Additionalinfo;
                Equi_mdl.EMS = cat.Equipment.EMS;
                Equi_mdl.ENS = cat.Equipment.ENS;

                proCat.Equipment = Equi_mdl;

            }
        gan:
            var Qry = Query.And(Query.NE("Itemcode", cat.Itemcode), Query.EQ("Shortdesc", cat.Shortdesc), Query.GT("ItemStatus", 0));

            var DaList = _DatamasterRepository.FindAll(Qry).ToList();
            if (DaList != null && DaList.Count > 0)
            {

                foreach (Prosol_Datamaster dm in DaList)
                {
                    if (dm.Characteristics != null && proCat.Characteristics != null)
                    {

                        foreach (Prosol_AttributeList mdol in dm.Characteristics)
                        {
                            int lnx = 0;
                            foreach (Prosol_AttributeList mdl in proCat.Characteristics)
                            {
                                if (mdl.Characteristic == mdol.Characteristic)
                                {
                                    if (mdl.Value == null)
                                        mdl.Value = "";
                                    if (mdol.Value == null)
                                        mdol.Value = "";
                                    if (mdl.Value != mdol.Value && !string.IsNullOrEmpty(mdl.Value) && !string.IsNullOrEmpty(mdol.Value))
                                    {
                                        if (lnx > 1)
                                        {
                                            int gfl = 0;
                                            for (int dx = lnx; dx <= lnx; dx--)
                                            {
                                                if (dx == 0)
                                                    break;
                                                if (!string.IsNullOrEmpty(proCat.Characteristics[dx - 1].Value))
                                                {
                                                    proCat.Characteristics[dx - 1].Value = "";
                                                    gfl = 1;
                                                    break;
                                                }
                                            }
                                            if (gfl == 1)
                                            {
                                                cat.Shortdesc = ShortDesc(proCat);
                                                goto gan;
                                            }
                                            else break;

                                        }


                                    }

                                }
                                lnx++;
                            }
                        }


                    }
                }

            }

            int flg = 0;
            var dupList = new List<Prosol_Datamaster>();
            //Part Number and other number checking

            if (cat.Vendorsuppliers != null)
            {
                foreach (Vendorsuppliers vsup in cat.Vendorsuppliers)
                {

                    if (!string.IsNullOrEmpty(vsup.Refflag) && vsup.Refflag != "DRAWING NUMBER" && vsup.Refflag != "POSITION NUMBER" && vsup.s != 0)

                    {
                        if (!string.IsNullOrEmpty(vsup.Refflag) && (vsup.Refflag == "REFERENCE NUMBER") && vsup.s != 0)
                        {

                            if (!string.IsNullOrEmpty(vsup.RefNo) && !string.IsNullOrEmpty(vsup.Refflag) && vsup.s == 1)
                            {
                                flg = 1;

                                var query = Query.And(Query.EQ("Vendorsuppliers.RefNo", vsup.RefNo), Query.GT("ItemStatus", 0), Query.NE("Itemcode", cat.Itemcode));
                                var vn = _DatamasterRepository.FindAll(query).ToList();
                                if (vn != null && vn.Count > 0)
                                {
                                    foreach (Prosol_Datamaster dm in vn)
                                    {
                                        if (dm.Itemcode != cat.Itemcode && -1 == dupList.FindIndex(f => f.Itemcode.Equals(dm.Itemcode)))
                                        {

                                            dm.batch = "90";
                                            dupList.Add(dm);

                                        }


                                    }

                                }

                            }
                        }
                        else
                        {
                            if (!string.IsNullOrEmpty(vsup.RefNo) && !string.IsNullOrEmpty(vsup.Refflag) && vsup.s == 1)
                            {

                                flg = 1;

                                var query = Query.And(Query.EQ("Vendorsuppliers.RefNo", vsup.RefNo), Query.GT("ItemStatus", 0), Query.NE("Itemcode", cat.Itemcode), Query.EQ("Noun", cat.Noun));
                                var vn = _DatamasterRepository.FindAll(query).ToList();
                                if (vn != null && vn.Count > 0)
                                {
                                    foreach (Prosol_Datamaster dm in vn)
                                    {
                                        if (dm.Itemcode != cat.Itemcode && -1 == dupList.FindIndex(f => f.Itemcode.Equals(dm.Itemcode)))
                                        {

                                            dm.batch = "100";
                                            dupList.Add(dm);

                                        }


                                    }

                                }

                            }

                        }

                    }

                }
            }
            //exact short check
            var shortcheck = Query.And(Query.NE("Itemcode", cat.Itemcode), Query.EQ("Shortdesc", cat.Shortdesc), Query.GT("ItemStatus", 0));
            var exactshortduplist = _DatamasterRepository.FindAll(shortcheck).ToList();
            if (exactshortduplist.Count > 0)
            {
                flg = 1;
                foreach (Prosol_Datamaster dm in exactshortduplist)
                {
                    if (dm.Itemcode != cat.Itemcode && -1 == dupList.FindIndex(f => f.Itemcode.Equals(dm.Itemcode)))
                    {
                        dm.batch = "100";
                        dupList.Add(dm);

                    }


                }

            }
            if (dupList != null && dupList.Count > 0)
            {

                var newduplist = new List<Prosol_Datamaster>();
                foreach (var d in dupList)
                {
                    if (d.Duplicates != "Yes")
                    {
                        newduplist.Add(d);
                    }

                }
                return newduplist;
            }
            else return null;
        }




        public bool Reworkreview(string itemcode, string RevRemarks)
        {
            var res = false;
            var query = Query.EQ("Itemcode", itemcode);
            var vn = _DatamasterRepository.FindOne(query);
            if (vn != null)
            {
                vn.ItemStatus = 0;
                vn.Reworkcat = "rev";
                vn.RevRemarks = RevRemarks;
                // vn.Review = null;               
                res = _DatamasterRepository.Add(vn);

            }
            return res;

        }
        public bool Reworkrelease(string itemcode, string RelRemarks)
        {
            var res = false;
            var query = Query.EQ("Itemcode", itemcode);
            var vn = _DatamasterRepository.FindOne(query);
            if (vn != null)
            {
                vn.ItemStatus = 2;
                vn.Rework = "rel";
                vn.RelRemarks = RelRemarks;
                //  vn.Release = null;
                res = _DatamasterRepository.Add(vn);

            }
            return res;

        }

        public List<string> GetValuesList(string Noun, string Modifier, string Characteristic)
        {
            var Lst = new List<string>();
            string[] strArr = { "Characteristics.Characteristic", "Characteristics.Value" };
            var fields = Fields.Include(strArr).Exclude("_id");

            var query = Query.And(Query.EQ("Noun", Noun), Query.EQ("Modifier", Modifier), Query.EQ("Characteristics.Characteristic", Characteristic));
            var arrResult = _DatamasterRepository.FindAll(fields, query);
            foreach (Prosol_Datamaster mdl in arrResult)
            {
                foreach (Prosol_AttributeList att in mdl.Characteristics)
                {
                    if (att.Characteristic == Characteristic)
                    {
                        if (!Lst.Contains(att.Value) && att.Value != null)
                            Lst.Add(att.Value);
                    }
                }
            }
            return Lst;
        }

        public List<string> GetValues(string Noun, string Modifier, string Attribute)
        {
            var Lst1 = new List<string>();

            //var Qry = Query.EQ("Attribute", Attribute);
            //var AttributeList = _attributeRepository.FindOne(Qry);

            //if (AttributeList != null && AttributeList.ValueList != null)
            //{
            //    var Lst = new List<ObjectId>();
            //    string[] strArr = { "Value" };
            //    var fields = Fields.Include(strArr).Exclude("_id");
            //    foreach (string str in AttributeList.ValueList)
            //    {
            //        Lst.Add(new ObjectId(str));
            //    }
            //    var query = Query.In("_id", new BsonArray(Lst));
            //    var arrResult = _abbreivateRepository.FindAll(fields, query);
            //    foreach (Prosol_Abbrevate mdl in arrResult)
            //    {
            //        Lst1.Add(mdl.Value);

            //    }
            //}
            if (Attribute != null)
            {

                string[] strArr = { "Values" };
                var fields = Fields.Include(strArr).Exclude("_id");

                var query = Query.And(Query.EQ("Noun", Noun), Query.EQ("Modifier", Modifier), Query.EQ("Characteristic", Attribute));
                var Lstobj = _CharacteristicRepository.FindAll(fields, query).ToList();

                if (Lstobj != null && Lstobj.Count > 0 && Lstobj[0].Values != null)
                {

                    var Lst = new List<ObjectId>();
                    foreach (string str in Lstobj[0].Values)
                    {
                        Lst.Add(new ObjectId(str));
                    }
                    query = Query.In("_id", new BsonArray(Lst));
                    var arrResult = _abbreivateRepository.FindAll(query);
                    foreach (Prosol_Abbrevate mdl in arrResult)
                    {
                        Lst1.Add(mdl.Value);

                    }
                }
            }

            return Lst1;
        }

        public string CheckValue(string Noun, string Modifier, string Attribute, string Value)
        {
            var condit = ""; string pattern = " X ", pattern1 = " x ";
            if (Value.Contains(','))
            {
                var Qry = Query.EQ("Value", Value);
                var mobj = _abbreivateRepository.FindOne(Qry);
                if (mobj != null && !string.IsNullOrEmpty(mobj.Abbrevated))
                {
                    condit = condit + mobj.Abbrevated;
                }
                else
                {
                    string[] val = Value.Split(',');

                    foreach (string str in val)
                    {
                        var mCol = Regex.Matches(str, pattern);
                        if (mCol.Count == 0)
                            mCol = Regex.Matches(str, pattern1);

                        if (mCol.Count == 0 && str.Contains(' '))
                        {
                            var query = Query.EQ("Value", str);
                            var obj = _abbreivateRepository.FindOne(query);
                            if (obj != null && !string.IsNullOrEmpty(obj.Abbrevated))
                            {
                                condit = condit + obj.Abbrevated;
                            }
                            else
                            {
                                string[] valsp = str.Split(' ');
                                foreach (string strsp in valsp)
                                {
                                    query = Query.EQ("Value", strsp);
                                    obj = _abbreivateRepository.FindOne(query);
                                    if (obj != null)
                                        condit = obj != null && !string.IsNullOrEmpty(obj.Abbrevated) ? condit + obj.Abbrevated + " " : condit + obj.Value + " ";
                                }
                                condit = condit.TrimEnd(' ');
                            }


                        }
                        else
                        {
                            var query = Query.EQ("Value", str);
                            var obj = _abbreivateRepository.FindOne(query);
                            if (obj != null && !string.IsNullOrEmpty(obj.Abbrevated))
                            {
                                condit = condit + obj.Abbrevated;
                            }
                            //else
                            //{
                            //    condit = condit + obj.Value;
                            //}
                        }
                        condit = condit + ',';
                    }
                    condit = condit.TrimEnd(',');
                }
            }
            else if (Value.Contains(' '))
            {
                var mCol = Regex.Matches(Value, pattern);
                if (mCol.Count == 0)
                    mCol = Regex.Matches(Value, pattern1);
                if (mCol.Count == 0)
                {
                    var query = Query.EQ("Value", Value);
                    var obj = _abbreivateRepository.FindOne(query);
                    if (obj != null && !string.IsNullOrEmpty(obj.Abbrevated))
                    {
                        condit = condit + obj.Abbrevated;
                    }
                    else
                    {
                        string[] valsp = Value.Split(' ');
                        foreach (string strsp in valsp)
                        {
                            query = Query.EQ("Value", strsp);
                            obj = _abbreivateRepository.FindOne(query);
                            if (obj != null)
                                condit = !string.IsNullOrEmpty(obj.Abbrevated) ? condit + obj.Abbrevated + " " : condit + obj.Value + " ";
                        }
                        condit = condit.TrimEnd(' ');
                    }
                }
                else
                {
                    string B = "false";
                    var query = Query.EQ("Value", Value);
                    var obj = _abbreivateRepository.FindOne(query);
                    if (obj != null)
                    {

                        return obj.Abbrevated;

                    }
                    return B;
                }

            }
            else
            {
                string B = "false";
                var query = Query.EQ("Value", Value);
                var obj = _abbreivateRepository.FindOne(query);
                if (obj != null)
                {

                    return obj.Abbrevated;

                }
                return B;
            }

            return condit;
        }
        public IEnumerable<Prosol_HSNModel> getHSNList(string sKey)
        {

            string[] str = { "HSNID", "Desc" };
            var fields = Fields.Include(str);
            var qry1 = Query.Or(Query.Matches("HSNID", BsonRegularExpression.Create(new Regex(sKey.TrimStart().TrimEnd(), RegexOptions.IgnoreCase))),

                Query.Matches("Desc", BsonRegularExpression.Create(new Regex(sKey.TrimStart().TrimEnd(), RegexOptions.IgnoreCase))));

            var Result = _HSNlistRepository.FindAll(fields, qry1).ToList();
            return Result;
        }
        public string valValidate(string Noun, string Modifier, string Attribute, string Value)
        {
            var condit = ""; string pattern = " X ", pattern1 = " x ";
            if (Value.Contains(','))
            {
                var Qry = Query.EQ("Value", Value);
                var mobj = _abbreivateRepository.FindOne(Qry);
                if (mobj != null && !string.IsNullOrEmpty(mobj.Abbrevated))
                {
                    condit = "";
                }
                else
                {
                    string[] val = Value.Split(',');

                    foreach (string str in val)
                    {
                        var mCol = Regex.Matches(str, pattern);
                        if (mCol.Count == 0)
                            mCol = Regex.Matches(str, pattern1);

                        if (mCol.Count == 0 && str.Contains(' '))
                        {
                            var query = Query.EQ("Value", str);
                            var obj = _abbreivateRepository.FindOne(query);
                            if (obj != null && !string.IsNullOrEmpty(obj.Abbrevated))
                            {
                                condit = "";
                            }
                            else
                            {
                                string[] valsp = str.Split(' ');
                                foreach (string strsp in valsp)
                                {
                                    query = Query.EQ("Value", strsp);
                                    obj = _abbreivateRepository.FindOne(query);
                                    if (obj != null)
                                        condit = "";
                                    else
                                    {
                                        condit = "false";
                                        break;
                                    }
                                }
                                if (condit == "false")
                                    break;
                            }


                        }
                        else
                        {
                            var query = Query.EQ("Value", str);
                            var obj = _abbreivateRepository.FindOne(query);
                            if (obj != null && !string.IsNullOrEmpty(obj.Abbrevated))
                                condit = "";
                            else
                            {
                                condit = "false";
                                break;
                            }

                        }

                    }
                }

            }
            else if (Value.Contains(' '))
            {
                var mCol = Regex.Matches(Value, pattern);
                if (mCol.Count == 0)
                    mCol = Regex.Matches(Value, pattern1);
                if (mCol.Count == 0)
                {
                    var query = Query.EQ("Value", Value);
                    var obj = _abbreivateRepository.FindOne(query);
                    if (obj != null && !string.IsNullOrEmpty(obj.Abbrevated))
                    {
                        condit = "";
                    }
                    else
                    {
                        string[] valsp = Value.Split(' ');
                        foreach (string strsp in valsp)
                        {
                            query = Query.EQ("Value", strsp);
                            obj = _abbreivateRepository.FindOne(query);
                            if (obj != null)
                                condit = "";
                            else
                            {
                                condit = "false";
                                break;
                            }
                        }

                    }
                }
                else
                {

                    var query = Query.EQ("Value", Value);
                    var obj = _abbreivateRepository.FindOne(query);
                    if (obj != null)
                        condit = "";
                    else
                    {
                        condit = "false";

                    }

                }

            }
            else
            {

                var query = Query.EQ("Value", Value);
                var obj = _abbreivateRepository.FindOne(query);
                if (obj != null)
                    condit = "";
                else
                {
                    condit = "false";

                }

            }

            return condit;
        }

        public string CheckValApprove(string Value)
        {
            var condit = "";
            //var condit = ""; string pattern = " X ", pattern1 = " x ";
            //if (Value.Contains(','))
            //{
            //    var Qry = Query.EQ("Value", Value);
            //    var mobj = _abbreivateRepository.FindOne(Qry);
            //    if (mobj != null && !string.IsNullOrEmpty(mobj.Abbrevated))
            //    {
            //        if (mobj.Approved == "Yes")
            //            condit = mobj.Approved;
            //        else
            //        {
            //            condit = "false";

            //        }
            //    }
            //    else
            //    {
            //        string[] val = Value.Split(',');

            //        foreach (string str in val)
            //        {
            //            var mCol = Regex.Matches(str, pattern);
            //            if (mCol.Count == 0)
            //                mCol = Regex.Matches(str, pattern1);

            //            if (mCol.Count == 0 && str.Contains(' '))
            //            {
            //                var query = Query.EQ("Value", str);
            //                var obj = _abbreivateRepository.FindOne(query);
            //                if (obj != null)
            //                {
            //                    if (obj.Approved == "Yes")
            //                        condit = obj.Approved;
            //                    else
            //                    {
            //                        condit = "false";
            //                        break;
            //                    }
            //                }
            //                else
            //                {
            //                    string[] valsp = str.Split(' ');
            //                    foreach (string strsp in valsp)
            //                    {
            //                        query = Query.EQ("Value", strsp);
            //                        obj = _abbreivateRepository.FindOne(query);
            //                        if (obj != null)
            //                            condit = obj.Value;
            //                        else
            //                        {
            //                            condit = "false";
            //                            break;
            //                        }
            //                    }
            //                    if (condit == "false")
            //                        break;
            //                }


            //            }
            //            else
            //            {
            //                var query = Query.EQ("Value", str);
            //                var obj = _abbreivateRepository.FindOne(query);
            //                if (obj != null)
            //                {
            //                    if (obj.Approved == "Yes")
            //                        condit = obj.Approved;
            //                    else
            //                    {
            //                        condit = "false";
            //                        break;
            //                    }
            //                }
            //                else condit = "";

            //            }

            //        }
            //    }

            //}
            //else if (Value.Contains(' '))
            //{
            //    var mCol = Regex.Matches(Value, pattern);
            //    if (mCol.Count == 0)
            //        mCol = Regex.Matches(Value, pattern1);
            //    if (mCol.Count == 0)
            //    {
            //        var query = Query.EQ("Value", Value);
            //        var obj = _abbreivateRepository.FindOne(query);
            //        if (obj != null)
            //        {
            //            if (obj.Approved == "Yes")
            //                condit = obj.Approved;
            //            else
            //            {
            //                condit = "false";

            //            }
            //        }
            //        else
            //        {

            //            string[] valsp = Value.Split(' ');
            //            foreach (string strsp in valsp)
            //            {
            //                query = Query.EQ("Value", strsp);
            //                obj = _abbreivateRepository.FindOne(query);
            //                if (obj != null)
            //                {
            //                    if (obj.Approved == "Yes")
            //                        condit = obj.Approved;
            //                    else
            //                    {
            //                        condit = "false";
            //                        break;
            //                    }
            //                }
            //                else condit = "";
            //            }
            //        }
            //    }
            //    else
            //    {

            //        var query = Query.EQ("Value", Value);
            //        var obj = _abbreivateRepository.FindOne(query);
            //        if (obj != null)
            //        {
            //            if (obj.Approved == "Yes")
            //                condit = obj.Approved;
            //            else
            //            {
            //                condit = "false";
            //            }
            //        }
            //        else condit = "";

            //    }

            //}
            //else
            //{

            var query = Query.EQ("Value", Value);
            var obj = _abbreivateRepository.FindOne(query);
            if (obj != null)
            {
                if (obj.Approved == "Yes")
                    condit = obj.Approved;
                else
                {
                    condit = "false";
                }
            }
            else condit = "";

            // }

            return condit;


        }
        public string CheckValue1(string Noun, string Modifier, string Attribute, string Value)
        {

            string B = "false";
            var query = Query.EQ("Value", Value);
            var obj = _abbreivateRepository.FindOne(query);
            if (obj != null)
            {
                int flg = 0;
                string[] sAr = { obj._id.ToString() };
                var Qry1 = Query.And(Query.EQ("Noun", Noun), Query.EQ("Modifier", Modifier), Query.EQ("Characteristic", Attribute), Query.In("Values", new BsonArray(sAr)));
                var TemplateMaster = _CharacteristicRepository.FindOne(Qry1);
                if (TemplateMaster != null)
                {
                    return "true";
                }
                else
                    return "false";

            }
            else return B;


        }
        public bool AddValue(string Noun, string Modifier, string Attribute, string Value, string abb, string user, string role)
        {
            // var query = Query.And(Query.EQ("Value", Value), Query.EQ("Abbrevated", abb));
            var query = Query.EQ("Value", Value);
            var obj = _abbreivateRepository.FindOne(query);
            if (obj != null)
            {

                string[] sAr = { obj._id.ToString() };
                var Qry = Query.EQ("Attribute", Attribute);
                var AttributeMaster = _attributeRepository.FindOne(Qry);
                if (AttributeMaster != null && AttributeMaster.ValueList != null && AttributeMaster.ValueList.Length > 0)
                {
                    var lstobj = AttributeMaster.ValueList.ToList();
                    lstobj.Add(obj._id.ToString());
                    AttributeMaster.ValueList = lstobj.ToArray();
                    _attributeRepository.Add(AttributeMaster);

                }
                var Qry1 = Query.And(Query.EQ("Noun", Noun), Query.EQ("Modifier", Modifier), Query.EQ("Characteristic", Attribute));
                var TemplateMaster = _CharacteristicRepository.FindOne(Qry1);
                if (TemplateMaster != null && TemplateMaster.Values != null)
                {
                    var lstobj = TemplateMaster.Values.ToList();
                    lstobj.Add(obj._id.ToString());
                    TemplateMaster.Values = lstobj.ToArray();
                    _CharacteristicRepository.Add(TemplateMaster);
                }
                else
                {
                    var str = new string[1];
                    str[0] = obj._id.ToString();
                    TemplateMaster.Values = str;
                    _CharacteristicRepository.Add(TemplateMaster);

                }

            }
            else
            {
                var newobj = new Prosol_Abbrevate();
                if (abb == null || abb == "null")
                {
                    newobj.Abbrevated = "";
                }
                else newobj.Abbrevated = abb;
                newobj.Value = Value;
                newobj.Approved = "Yes";
                //if(role == "Yes")
                //{
                //  newobj.Approved = role;
                //}
                //else               
                //{
                //    newobj.Approved = "No";
                //}

                newobj.User = user;

                _abbreivateRepository.Add(newobj);
                query = Query.And(Query.EQ("Value", Value), Query.EQ("Abbrevated", abb));
                obj = _abbreivateRepository.FindOne(query);
                if (obj != null)
                {

                    string[] sAr = { obj._id.ToString() };
                    var Qry = Query.EQ("Attribute", Attribute);
                    var AttributeMaster = _attributeRepository.FindOne(Qry);
                    if (AttributeMaster != null && AttributeMaster.ValueList != null && AttributeMaster.ValueList.Length > 0)
                    {
                        var lstobj = AttributeMaster.ValueList.ToList();
                        lstobj.Add(obj._id.ToString());
                        AttributeMaster.ValueList = lstobj.ToArray();
                        _attributeRepository.Add(AttributeMaster);

                    }
                    var Qry1 = Query.And(Query.EQ("Noun", Noun), Query.EQ("Modifier", Modifier), Query.EQ("Characteristic", Attribute));
                    var TemplateMaster = _CharacteristicRepository.FindOne(Qry1);
                    if (TemplateMaster != null && TemplateMaster.Values != null)
                    {
                        var lstobj = TemplateMaster.Values.ToList();
                        lstobj.Add(obj._id.ToString());
                        TemplateMaster.Values = lstobj.ToArray();
                        _CharacteristicRepository.Add(TemplateMaster);
                    }
                    else
                    {
                        var str = new string[1];
                        str[0] = obj._id.ToString();
                        TemplateMaster.Values = str;
                        _CharacteristicRepository.Add(TemplateMaster);

                    }
                }

            }
            var x = CheckValue(Noun, Modifier, Attribute, Value);
            return true;


        }
        public bool ApproveVal(string Noun, string Modifier, string Attribute, string Value, string abb, string user)
        {
            var query = Query.And(Query.EQ("Value", Value), Query.EQ("Abbrevated", abb));
            var obj = _abbreivateRepository.FindOne(query);
            if (obj != null)
            {
                obj.Approved = "Yes";
                obj.ApprovedBy = user;
                obj.ApprovedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
                _abbreivateRepository.Add(obj);


                string[] sAr = { obj._id.ToString() };
                var Qry = Query.EQ("Attribute", Attribute);
                var AttributeMaster = _attributeRepository.FindOne(Qry);
                if (AttributeMaster != null && AttributeMaster.ValueList != null && AttributeMaster.ValueList.Length > 0)
                {
                    var lstobj = AttributeMaster.ValueList.ToList();
                    lstobj.Add(obj._id.ToString());
                    AttributeMaster.ValueList = lstobj.ToArray();
                    _attributeRepository.Add(AttributeMaster);

                }
                var Qry1 = Query.And(Query.EQ("Noun", Noun), Query.EQ("Modifier", Modifier), Query.EQ("Characteristic", Attribute));
                var TemplateMaster = _CharacteristicRepository.FindOne(Qry1);
                if (TemplateMaster != null && TemplateMaster.Values != null)
                {
                    var lstobj = TemplateMaster.Values.ToList();
                    lstobj.Add(obj._id.ToString());
                    TemplateMaster.Values = lstobj.ToArray();
                    _CharacteristicRepository.Add(TemplateMaster);
                }
                else
                {
                    var str = new string[1];
                    str[0] = obj._id.ToString();
                    TemplateMaster.Values = str;
                    _CharacteristicRepository.Add(TemplateMaster);

                }

            }
            else
            {
                var newobj = new Prosol_Abbrevate();
                if (abb == null || abb == "null")
                {
                    newobj.Abbrevated = "";
                }
                else newobj.Abbrevated = abb;
                newobj.Value = Value;
                newobj.Approved = "Yes";
                newobj.User = user;
                newobj.ApprovedBy = user;
                newobj.ApprovedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
                newobj.UpdatedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);

                _abbreivateRepository.Add(newobj);
                query = Query.And(Query.EQ("Value", Value), Query.EQ("Abbrevated", abb));
                obj = _abbreivateRepository.FindOne(query);
                if (obj != null)
                {

                    string[] sAr = { obj._id.ToString() };
                    var Qry = Query.EQ("Attribute", Attribute);
                    var AttributeMaster = _attributeRepository.FindOne(Qry);
                    if (AttributeMaster != null && AttributeMaster.ValueList != null && AttributeMaster.ValueList.Length > 0)
                    {
                        var lstobj = AttributeMaster.ValueList.ToList();
                        lstobj.Add(obj._id.ToString());
                        AttributeMaster.ValueList = lstobj.ToArray();
                        _attributeRepository.Add(AttributeMaster);

                    }
                    var Qry1 = Query.And(Query.EQ("Noun", Noun), Query.EQ("Modifier", Modifier), Query.EQ("Characteristic", Attribute));
                    var TemplateMaster = _CharacteristicRepository.FindOne(Qry1);
                    if (TemplateMaster != null && TemplateMaster.Values != null)
                    {
                        var lstobj = TemplateMaster.Values.ToList();
                        lstobj.Add(obj._id.ToString());
                        TemplateMaster.Values = lstobj.ToArray();
                        _CharacteristicRepository.Add(TemplateMaster);
                    }
                    else
                    {
                        var str = new string[1];
                        str[0] = obj._id.ToString();
                        TemplateMaster.Values = str;
                        _CharacteristicRepository.Add(TemplateMaster);

                    }
                }

            }

            return true;


        }
        public List<Prosol_Attribute> GetUnits()
        {


            // var Qry = Query.EQ("Attribute", Attribute);
            var AttributeList = _attributeRepository.FindAll().ToList();

            if (AttributeList.Count > 0)
            {
                foreach (Prosol_Attribute md in AttributeList)
                {
                    var Lst1 = new List<string>();
                    var Lst = new List<ObjectId>();
                    string[] strArr = { "Unitname" };
                    var fields = Fields.Include(strArr).Exclude("_id");
                    if (md.UOMList != null && md.UOMList.Length > 0)
                    {
                        foreach (string str in md.UOMList)
                        {
                            Lst.Add(new ObjectId(str));
                        }
                    }
                    var query = Query.In("_id", new BsonArray(Lst));
                    var arrResult = _uomRepository.FindAll(fields, query);
                    foreach (Prosol_UOM mdl in arrResult)
                    {
                        Lst1.Add(mdl.Unitname);

                    }
                    md.UOMList = Lst1.ToArray();
                }

            }

            return AttributeList;
        }
        public int checkValidate(string Attribute)
        {
            var Qry = Query.EQ("Attribute", Attribute);
            var AttributeList = _attributeRepository.FindOne(Qry);
            if (AttributeList != null)
                return AttributeList.Validation;
            else
                return 0;
        }
        public List<Prosol_Datamaster> GetsimItemsList(string Noun, string Modifier)
        {
            string[] strArr = { "Itemcode", "Shortdesc", "Characteristics" };
            var fields = Fields.Include(strArr).Exclude("_id");
            List<Prosol_Datamaster> lst = new List<Prosol_Datamaster>();
            var query = Query.And(Query.EQ("Noun", Noun), Query.EQ("Modifier", Modifier), Query.NE("Characteristics", BsonNull.Value), Query.GTE("ItemStatus", 1));
            var arrResult = _DatamasterRepository.FindAll(fields, query).ToList();
            foreach (Prosol_Datamaster mdl in arrResult)
            {
                // int totChar = mdl.Characteristics.Count;
                var totVal = (from i in mdl.Characteristics where i.Value != null && i.Value != "" select i).ToList().Count;
                //  mdl.ItemStatus = ((totVal * 100) / totChar);
                mdl.ItemStatus = 0;
                if (totVal > 0)
                    lst.Add(mdl);
            }
            return lst;
        }
        public IEnumerable<Prosol_Plants> getplantCode_Name()
        {
            var query = Query.EQ("Islive", true);
            var plantdetails = _PlanttRepository.FindAll(query).ToList();
            return plantdetails;
        }
        public IEnumerable<Prosol_UOMMODEL> getuomlist()
        {

            //var query = Query.EQ("UOMNAME", UOMNAME);
            var vn = _uomlistRepository.FindAll().ToList();
            return vn;
        }
        //public IEnumerable<Prosol_UOM> getuomlist()
        //{


        //    var vn = _uomRepository.FindAll().ToList();
        //    return vn;
        //}

        public IEnumerable<Prosol_UNSPSC> getCOMMCOMMList(string sKey)
        {

            string[] str = { "Class", "ClassTitle", "Commodity", "CommodityTitle" };
            var fields = Fields.Include(str);
            var qry1 = Query.Or(Query.Matches("CommodityTitle", BsonRegularExpression.Create(new Regex(sKey.TrimStart().TrimEnd(), RegexOptions.IgnoreCase))),
                 Query.Matches("ClassTitle", BsonRegularExpression.Create(new Regex(sKey.TrimStart().TrimEnd(), RegexOptions.IgnoreCase))));

            var Result = _unspsclistRepository.FindAll(fields, qry1).ToList();
            return Result;
        }

        public string getItem()
        {
            string code = "";
            var sort = SortBy.Descending("_id");

            var query = Query.Matches("Itemcode", new BsonRegularExpression("^[0-9]*$"));
            //  var query = Query.Matches("Itemcode", Regex.Matches(Itemcode, @"\d{1,2}")
            var Itmcode = _DatamasterRepository.FindAll(query, sort).ToList();
            if (Itmcode != null && Itmcode.Count > 0)
            {
                code = Itmcode[0].Itemcode;
            }
            return code;
        }
        public string getMaterialCode(string LogicCode)
        {
            string code = "";
            var sort = SortBy.Descending("_id");
            var query = Query.Matches("Materialcode", BsonRegularExpression.Create(new Regex(LogicCode)));
            var Materialcode = _DatamasterRepository.FindAll(query, sort).ToList();
            if (Materialcode != null && Materialcode.Count > 0)
            {
                code = Materialcode[0].Materialcode;
            }
            return code;

        }
        //Logic

        public List<Prosol_Logic> checkLogic(string Attribute)
        {
            var query = Query.Or(Query.EQ("AttributeName1", Attribute), Query.EQ("AttributeName2", Attribute), Query.EQ("AttributeName3", Attribute), Query.EQ("AttributeName4", Attribute));
            var LogicRes = _logicRepository.FindAll(query).ToList();
            return LogicRes;
        }

        public string getunitforvalue(string Value)
        {
            var qureyyy = Query.EQ("Value", Value);
            var res = _abbreivateRepository.FindAll(qureyyy).ToList();
            if (res.Count > 0)
                return res[0].vunit;
            else
                return null;
        }

        //reject

        public bool GetCodeForRejectedItems(Prosol_Datamaster cat, string userid, string username, DataTable tbl)
        {
            var query = Query.EQ("Itemcode", cat.Itemcode);
            var vn = _DatamasterRepository.FindAll(query).ToList();

            Prosol_UpdatedBy userobj = new Prosol_UpdatedBy();
            Prosol_Datamaster pd = vn[0];
            pd.ItemStatus = -1;
            pd.Remarks = cat.Remarks;
            pd.Junk = "CLF";
            pd.Noun = cat.Noun;
            pd.Modifier = cat.Modifier;
            pd.Characteristics = cat.Characteristics;
            pd.Vendorsuppliers = cat.Vendorsuppliers;
            pd.Additionalinfo = cat.Additionalinfo;
            pd.Equipment = cat.Equipment;
            userobj.UserId = userid;
            userobj.Name = username;
            userobj.UpdatedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
            pd.Catalogue = userobj;
            pd.Review = null;
            pd.Release = null;
            //   pd.Materialcode = null;

            //Prosol_UpdatedBy pu = new Prosol_UpdatedBy();
            //pu.Name = username;
            //pu.UserId = userid;
            //pu.UpdatedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
            //pd.RejectedBy = pu;

            _DatamasterRepository.Add(pd);

            var q = Query.EQ("itemId", vn[0].Itemcode);
            var up = Update.Set("reason_rejection", vn[0].Remarks).Set("itemStatus", "clarification").Set("CLF_Date", DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc));
            var flg = UpdateFlags.Upsert;
            _ProsolRequest.Update(q, up, flg);

            var query1 = Query.EQ("itemId", vn[0].Itemcode);
            var rejcde = _ProsolRequest.FindAll(query1).ToList();
            if (!string.IsNullOrEmpty(rejcde[0].requester))
            {
                var qryUser = Query.EQ("Userid", rejcde[0].requester);
                var UsrRes = _usersRepository.FindOne(qryUser);
                string subjectt = "Item Need Clarification";

                //string body = "<html><body><table><tr><td style='padding-left: 50px;padding-top: 10px;'>Request Id</td><td style='padding-left: 50px;padding-top: 10px;'>" + vn[0].Itemcode + "</td></tr><tr><td style='padding-left: 50px;padding-top: 10px;'>Clarification remarks</td><td style='padding-left: 50px;padding-top: 10px;'>" + vn[0].Remarks + "</td></tr></table></body></html>";
                //    string body = vn[0].Itemcode + " requested by you has been Need Clarification";
                var x = _Emailservc.sendmail(UsrRes.EmailId, subjectt, _Emailservc.getmailbody(tbl));
            }
            //var query1 = Query.EQ("itemId", Itemcode);

            //var rejcde = _ProsolRequest.FindAll(query1).ToList();

            //if (rejcde != null && rejcde.Count > 0)
            //{
            //    //string str = DateTime.Parse(rejcde[0].rejectedOn.ToString()).ToString("dd/MM/yyyy");
            //    rejcde[0].rejectedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
            //    rejcde[0].itemStatus = "rejected";
            //    _ProsolRequest.Add(rejcde[0]);

            // //   var qryUser = Query.EQ("Userid", rejcde[0].requester);
            // //   var UsrRes = _usersRepository.FindOne(qryUser);

            //  //  qryUser = Query.EQ("Userid", rejcde[0].approver);
            // //   var Usrapp = _usersRepository.FindOne(qryUser);

            //  ///  _Emailservc.sendmail(UsrRes.EmailId, "Item rejection", Itemcode + " requested by you has been rejected");


            // //   _Emailservc.sendmail(Usrapp.EmailId, "Item rejection", Itemcode + " approved by you has been rejected");


            //}



            return true;
        }

        public int GetCodeForRejectedItems(List<Prosol_Datamaster> lpdm)
        {
            foreach (Prosol_Datamaster pd in lpdm)
            {
                var qry = Query.EQ("Itemcode", pd.Itemcode);
                _erpRepository.Delete(qry);
                _DatamasterRepository.Delete(qry);
            }
            return lpdm.Count();
        }


        public bool GetCodeForRejectedItems1(string Itemcode, string RevRemarks, string userid, string username)
        {
            var query = Query.EQ("Itemcode", Itemcode);
            var vn = _DatamasterRepository.FindAll(query).ToList();
            Prosol_Datamaster pd = vn[0];
            pd.ItemStatus = -1;
            pd.RevRemarks = RevRemarks;
            pd.Junk = "CLF";
            Prosol_UpdatedBy pu = new Prosol_UpdatedBy();
            pu.Name = username;
            pu.UserId = userid;
            pu.UpdatedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
            pd.RejectedBy = pu;
            //   pd.Materialcode = null;

            _DatamasterRepository.Add(pd);
            var tbl = new DataTable();
            tbl.Columns.Add("Item Code");
            tbl.Columns.Add("Legacy");
            tbl.Columns.Add("Clarification Remarks");
            var row = tbl.NewRow();
            row["Item Code"] = Itemcode;


            row["Legacy"] = pd.Legacy;
            row["Clarification Remarks"] = pd.RevRemarks;
            tbl.Rows.Add(row);

            var q = Query.EQ("itemId", vn[0].Itemcode);
            var up = Update.Set("reason_rejection", vn[0].RevRemarks).Set("itemStatus", "clarification").Set("rejectedOn", DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc));
            var flg = UpdateFlags.Upsert;
            _ProsolRequest.Update(q, up, flg);
            var query1 = Query.EQ("itemId", vn[0].Itemcode);
            var rejcde = _ProsolRequest.FindAll(query1).ToList();
            var qryUser = Query.EQ("Userid", rejcde[0].requester);
            var UsrRes = _usersRepository.FindOne(qryUser);
            string subjectt = "Item Need Clarification";
            var x = _Emailservc.sendmail(UsrRes.EmailId, subjectt, _Emailservc.getmailbody(tbl));
            return true;
        }
        public bool GetCodeForRejectedItems2(string Itemcode, string RelRemarks, string userid, string username)
        {
            var query = Query.EQ("Itemcode", Itemcode);
            var vn = _DatamasterRepository.FindAll(query).ToList();
            Prosol_Datamaster pd = vn[0];
            pd.ItemStatus = -1;

            pd.RelRemarks = RelRemarks;
            Prosol_UpdatedBy pu = new Prosol_UpdatedBy();
            pu.Name = username;
            pu.UserId = userid;
            pu.UpdatedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
            pd.RejectedBy = pu;

            _DatamasterRepository.Add(pd);
            var tbl = new DataTable();
            tbl.Columns.Add("Item Code");
            tbl.Columns.Add("Legacy");
            tbl.Columns.Add("Clarification Remarks");
            var row = tbl.NewRow();
            row["Item Code"] = Itemcode;


            row["Legacy"] = pd.Legacy;
            row["Clarification Remarks"] = pd.RelRemarks;
            tbl.Rows.Add(row);
            var q = Query.EQ("itemId", vn[0].Itemcode);
            var query1 = Query.EQ("itemId", vn[0].Itemcode);
            var rejcde = _ProsolRequest.FindAll(query1).ToList();
            var qryUser = Query.EQ("Userid", rejcde[0].requester);
            string subjectt = "Item Need Clarification";
            var UsrRes = _usersRepository.FindOne(qryUser);
            var up = Update.Set("reason_rejection", vn[0].RelRemarks).Set("itemStatus", "clarification").Set("rejectedOn", DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc));
            var flg = UpdateFlags.Upsert;
            _ProsolRequest.Update(q, up, flg);
            var x = _Emailservc.sendmail(UsrRes.EmailId, subjectt, _Emailservc.getmailbody(tbl));
            return true;
        }
        public List<Prosol_Datamaster> searchMaster(string sCode, string sSource, string sShort, string sLong, string sNoun, string sModifier, string sUser, string sType, string sStatus)
        {
            string[] strArr = { "Itemcode", "Materialcode", "Legacy", "Noun", "Modifier", "Shortdesc", "Longdesc", "ItemStatus", "Catalogue", "Review", "Release", "Rework", "Reworkcat", "Junk" };
            List<searchObj> LstObj = new List<searchObj>();
            searchObj sObj = new searchObj();
            sObj.SearchColumn = "Itemcode";
            sObj.SearchKey = sCode;
            LstObj.Add(sObj);
            sObj = new searchObj();
            sObj.SearchColumn = "Legacy";
            sObj.SearchKey = sSource;
            LstObj.Add(sObj);
            sObj = new searchObj();
            sObj.SearchColumn = "Shortdesc";
            sObj.SearchKey = sShort;
            LstObj.Add(sObj);
            sObj = new searchObj();
            sObj.SearchColumn = "Longdesc";
            sObj.SearchKey = sLong;
            LstObj.Add(sObj);

            sObj = new searchObj();
            sObj.SearchColumn = "Noun";
            sObj.SearchKey = sNoun;
            LstObj.Add(sObj);

            sObj = new searchObj();
            sObj.SearchColumn = "Modifier";
            sObj.SearchKey = sModifier;
            LstObj.Add(sObj);

            sObj = new searchObj();
            sObj.SearchColumn = "sUser";
            sObj.SearchKey = sUser;
            LstObj.Add(sObj);

            sObj = new searchObj();
            sObj.SearchColumn = "Junk";
            sObj.SearchKey = sType;

            LstObj.Add(sObj);
            sObj = new searchObj();
            sObj.SearchColumn = "sStatus";
            sObj.SearchKey = sStatus;
            LstObj.Add(sObj);

            List<Prosol_Datamaster> newResultList = new List<Prosol_Datamaster>();
            //  List<Prosol_Datamaster> RemoveResultList = new List<Prosol_Datamaster>();
            int flg = 0;
            foreach (searchObj mdl in LstObj)
            {
                if (mdl.SearchKey != "" && mdl.SearchKey != null && mdl.SearchKey != "null" && mdl.SearchKey != "undefined")
                {
                    if (flg == 0)
                    {
                        List<Prosol_Datamaster> sResult = new List<Prosol_Datamaster>();
                        if (mdl.SearchColumn == "sUser")
                        {
                            sResult = UserSearch(strArr, mdl.SearchKey);

                        }
                        else if (mdl.SearchColumn == "sStatus")
                        {
                            sResult = StatusSearch(strArr, mdl.SearchKey);
                        }
                        else
                        {
                            sResult = SearchFn(strArr, mdl.SearchColumn, mdl.SearchKey);
                        }
                        if (sResult != null && sResult.Count > 0)
                        {

                            foreach (Prosol_Datamaster pmdl in sResult)
                            {
                                newResultList.Add(pmdl);
                                flg = 1;
                                //  RemoveResultList.Add(pmdl);
                            }

                        }
                        else break;
                    }
                    else
                    {
                        //  var sResult = SearchFn(strArr, mdl.SearchColumn, mdl.SearchKey);
                        if (mdl.SearchKey.Contains("*"))
                        {
                            string[] splt = mdl.SearchKey.Split('*');
                            if (splt.Length > 2)
                            {
                                //contains                              
                                foreach (string str in splt)
                                {
                                    if (str != "")
                                    {
                                        int flgg = 0;
                                        var query1 = new List<Prosol_Datamaster>();
                                        if (mdl.SearchColumn == "Itemcode")
                                        {
                                            if (flgg == 0)
                                            {
                                                query1 = (from x in newResultList where x.Materialcode.Contains(str) select x).ToList();
                                            }
                                            if (flgg == 1)
                                            {
                                                query1 = query1.Where(x => x.Materialcode.Contains(str)).ToList();

                                            }
                                        }
                                        if (mdl.SearchColumn == "Legacy")
                                        {
                                            if (flgg == 0)
                                            {
                                                query1 = (from x in newResultList where x.Legacy.Contains(str) select x).ToList();
                                            }
                                            if (flgg == 1)
                                            {
                                                query1 = query1.Where(x => x.Legacy.Contains(str)).ToList();

                                            }

                                            // newResultList = (from x in newResultList where x.Legacy.Contains(str) select x).ToList();
                                        }
                                        if (mdl.SearchColumn == "Shortdesc")
                                        {
                                            if (flgg == 0)
                                            {
                                                query1 = (from x in newResultList where x.Shortdesc.Contains(str) select x).ToList();
                                            }
                                            if (flgg == 1)
                                            {
                                                query1 = query1.Where(x => x.Shortdesc.Contains(str)).ToList();

                                            }
                                            // newResultList = (from x in newResultList where x.Shortdesc.Contains(str) select x).ToList();
                                        }
                                        if (mdl.SearchColumn == "Longdesc")
                                        {
                                            if (flgg == 0)
                                            {
                                                query1 = (from x in newResultList where x.Longdesc.Contains(str) select x).ToList();
                                            }
                                            if (flgg == 1)
                                            {
                                                query1 = query1.Where(x => x.Longdesc.Contains(str)).ToList();

                                            }
                                            // newResultList = (from x in newResultList where x.Longdesc.Contains(str) select x).ToList();
                                        }
                                        newResultList = query1;
                                        flgg = 1;
                                    }
                                }

                            }
                            else
                            {
                                if (mdl.SearchKey != "" && mdl.SearchKey != null && mdl.SearchKey != "null" && mdl.SearchKey != "undefined")
                                {
                                    if (sCode.IndexOf('*') > 0)
                                    {

                                        //Start with

                                        if (mdl.SearchColumn == "Materialcode")
                                            newResultList = (from x in newResultList where x.Materialcode.StartsWith(mdl.SearchKey.TrimEnd('*')) select x).ToList();
                                        if (mdl.SearchColumn == "Legacy")
                                            newResultList = (from x in newResultList where x.Legacy.StartsWith(mdl.SearchKey.TrimEnd('*')) select x).ToList();
                                        if (mdl.SearchColumn == "Shortdesc")
                                            newResultList = (from x in newResultList where x.Shortdesc.StartsWith(mdl.SearchKey.TrimEnd('*')) select x).ToList();
                                        if (mdl.SearchColumn == "Longdesc")
                                            newResultList = (from x in newResultList where x.Longdesc.StartsWith(mdl.SearchKey.TrimEnd('*')) select x).ToList();

                                    }
                                    else
                                    {
                                        //End with

                                        if (mdl.SearchColumn == "Materialcode")
                                            newResultList = (from x in newResultList where x.Materialcode.EndsWith(mdl.SearchKey.TrimStart('*')) select x).ToList();
                                        if (mdl.SearchColumn == "Legacy")
                                            newResultList = (from x in newResultList where x.Legacy.EndsWith(mdl.SearchKey.TrimStart('*')) select x).ToList();
                                        if (mdl.SearchColumn == "Shortdesc")
                                            newResultList = (from x in newResultList where x.Shortdesc.EndsWith(mdl.SearchKey.TrimStart('*')) select x).ToList();
                                        if (mdl.SearchColumn == "Longdesc")
                                            newResultList = (from x in newResultList where x.Longdesc.EndsWith(mdl.SearchKey.TrimStart('*')) select x).ToList();


                                    }
                                }

                            }

                        }
                        else
                        {
                            if (mdl.SearchKey != "" && mdl.SearchKey != null && mdl.SearchKey != "null" && mdl.SearchKey != "undefined")
                            {
                                if (mdl.SearchColumn == "Materialcode")
                                    newResultList = (from x in newResultList where x.Materialcode != null && x.Itemcode.Equals(mdl.SearchKey) select x).ToList();
                                if (mdl.SearchColumn == "Legacy")
                                    newResultList = (from x in newResultList where x.Legacy != null && x.Legacy.Equals(mdl.SearchKey) select x).ToList();
                                if (mdl.SearchColumn == "Shortdesc")
                                    newResultList = (from x in newResultList where x.Shortdesc != null && x.Shortdesc.Equals(mdl.SearchKey) select x).ToList();
                                if (mdl.SearchColumn == "Longdesc")
                                    newResultList = (from x in newResultList where x.Longdesc != null && x.Longdesc.Equals(mdl.SearchKey) select x).ToList();
                                if (mdl.SearchColumn == "Noun")
                                    newResultList = (from x in newResultList where x.Noun != null && x.Noun.Equals(mdl.SearchKey) select x).ToList();
                                if (mdl.SearchColumn == "Modifier")
                                    newResultList = (from x in newResultList where x.Modifier != null && x.Modifier.Equals(mdl.SearchKey) select x).ToList();
                                if (mdl.SearchColumn == "sUser")
                                    newResultList = (from x in newResultList where x.Catalogue != null && (x.Catalogue.Name.Equals(mdl.SearchKey) || (x.Review != null && x.Review.Name.Equals(mdl.SearchKey)) || (x.Release != null && x.Release.Name.Equals(mdl.SearchKey))) select x).ToList();
                                if (mdl.SearchColumn == "Junk")
                                    newResultList = (from x in newResultList where x.Junk != null && x.Junk.Equals(mdl.SearchKey) select x).ToList();
                                if (mdl.SearchColumn == "sStatus")
                                {
                                    int sta = 0, sta1 = 1;
                                    if (sStatus == "Catalogue")
                                    {
                                        sta = 0; sta1 = 1;
                                    }
                                    else if (sStatus == "Clarification")
                                    {
                                        sta = -1; sta1 = -1;
                                    }
                                    else if (sStatus == "QC")
                                    {
                                        sta = 2; sta1 = 3;
                                    }
                                    else if (sStatus == "QA")
                                    {
                                        sta = 4; sta1 = 5;
                                    }
                                    else
                                    {
                                        sta = 6; sta1 = 6;
                                    }
                                    if (sStatus == "Catalogue Rework")
                                    {
                                        newResultList = (from x in newResultList where (x.Reworkcat != null && (x.ItemStatus == 0 || x.ItemStatus == 1)) select x).ToList();
                                    }
                                    else if (sStatus == "QC Rework")
                                    {
                                        newResultList = (from x in newResultList where (x.Rework != null && (x.ItemStatus == 2 || x.ItemStatus == 3)) select x).ToList();
                                    }
                                    else
                                    {
                                        newResultList = (from x in newResultList where (x.ItemStatus == sta || x.ItemStatus == sta1) select x).ToList();
                                    }

                                }
                            }

                        }
                    }
                }
            }
            return newResultList;
        }
        //PV DATA
        public List<Prosol_Datamaster> searchmasterpv(string sCode, string Plant, string StorageLocation, string storagebin, string sNoun, string sModifier)
        {
            string[] strArr = { "Itemcode", "Materialcode", "Legacy", "Noun", "Modifier", "Shortdesc", "Longdesc", "ItemStatus", "Catalogue", "Review", "Release", "Rework", "Reworkcat", "Junk", "Storage_Location1", "Storage_Bin1", "Plant" };
            List<searchObj> LstObj = new List<searchObj>();

            searchObj sObj = new searchObj();
            sObj.SearchColumn = "Itemcode";
            sObj.SearchKey = sCode;
            LstObj.Add(sObj);



            sObj = new searchObj();
            sObj.SearchColumn = "Plant";
            sObj.SearchKey = Plant;
            LstObj.Add(sObj);

            sObj = new searchObj();
            sObj.SearchColumn = "Storage_Location1";
            sObj.SearchKey = StorageLocation;
            LstObj.Add(sObj);

            sObj = new searchObj();
            sObj.SearchColumn = "Storage_Bin1";
            sObj.SearchKey = storagebin;
            LstObj.Add(sObj);

            sObj = new searchObj();
            sObj.SearchColumn = "Noun";
            sObj.SearchKey = sNoun;
            LstObj.Add(sObj);

            sObj = new searchObj();
            sObj.SearchColumn = "Modifier";
            sObj.SearchKey = sModifier;
            LstObj.Add(sObj);

            //sObj = new searchObj();
            //sObj.SearchColumn = "sUser";
            //sObj.SearchKey = sUser;
            //LstObj.Add(sObj);

            //sObj = new searchObj();
            //sObj.SearchColumn = "Junk";
            //sObj.SearchKey = sType;
            //LstObj.Add(sObj);

            //sObj = new searchObj();
            //sObj.SearchColumn = "sStatus";
            //sObj.SearchKey = sStatus;
            //LstObj.Add(sObj);

            List<Prosol_Datamaster> newResultList = new List<Prosol_Datamaster>();
            //  List<Prosol_Datamaster> RemoveResultList = new List<Prosol_Datamaster>();
            int flg = 0;
            foreach (searchObj mdl in LstObj)
            {
                if (mdl.SearchKey != "" && mdl.SearchKey != null && mdl.SearchKey != "null" && mdl.SearchKey != "undefined")
                {
                    if (flg == 0)
                    {
                        List<Prosol_Datamaster> sResult = new List<Prosol_Datamaster>();
                        if (mdl.SearchColumn == "sUser")
                        {
                            sResult = UserSearch(strArr, mdl.SearchKey);

                        }
                        else if (mdl.SearchColumn == "sStatus")
                        {
                            sResult = StatusSearch(strArr, mdl.SearchKey);
                        }
                        else
                        {
                            sResult = SearchFn(strArr, mdl.SearchColumn, mdl.SearchKey);
                        }
                        if (sResult != null && sResult.Count > 0)
                        {

                            foreach (Prosol_Datamaster pmdl in sResult)
                            {
                                newResultList.Add(pmdl);
                                flg = 1;
                                //  RemoveResultList.Add(pmdl);
                            }

                        }
                        else break;
                    }
                    else
                    {
                        //  var sResult = SearchFn(strArr, mdl.SearchColumn, mdl.SearchKey);
                        if (mdl.SearchKey.Contains("*"))
                        {
                            string[] splt = mdl.SearchKey.Split('*');
                            if (splt.Length > 2)
                            {
                                //contains                              
                                foreach (string str in splt)
                                {
                                    if (str != "")
                                    {
                                        int flgg = 0;
                                        var query1 = new List<Prosol_Datamaster>();
                                        if (mdl.SearchColumn == "Itemcode")
                                        {
                                            if (flgg == 0)
                                            {
                                                query1 = (from x in newResultList where x.Itemcode.Contains(str) select x).ToList();
                                            }
                                            if (flgg == 1)
                                            {
                                                query1 = query1.Where(x => x.Itemcode.Contains(str)).ToList();

                                            }
                                        }
                                        if (mdl.SearchColumn == "Storage_Location1")
                                        {
                                            if (flgg == 0)
                                            {
                                                query1 = (from x in newResultList where x.Legacy.Contains(str) select x).ToList();
                                            }
                                            if (flgg == 1)
                                            {
                                                query1 = query1.Where(x => x.Legacy.Contains(str)).ToList();

                                            }

                                            // newResultList = (from x in newResultList where x.Legacy.Contains(str) select x).ToList();
                                        }
                                        if (mdl.SearchColumn == "Storage_Bin1")
                                        {
                                            if (flgg == 0)
                                            {
                                                query1 = (from x in newResultList where x.Shortdesc.Contains(str) select x).ToList();
                                            }
                                            if (flgg == 1)
                                            {
                                                query1 = query1.Where(x => x.Shortdesc.Contains(str)).ToList();

                                            }
                                            // newResultList = (from x in newResultList where x.Shortdesc.Contains(str) select x).ToList();
                                        }
                                        if (mdl.SearchColumn == "Noun")
                                        {
                                            if (flgg == 0)
                                            {
                                                query1 = (from x in newResultList where x.Legacy.Contains(str) select x).ToList();
                                            }
                                            if (flgg == 1)
                                            {
                                                query1 = query1.Where(x => x.Legacy.Contains(str)).ToList();

                                            }

                                            // newResultList = (from x in newResultList where x.Legacy.Contains(str) select x).ToList();
                                        }
                                        if (mdl.SearchColumn == "Modifier")
                                        {
                                            if (flgg == 0)
                                            {
                                                query1 = (from x in newResultList where x.Shortdesc.Contains(str) select x).ToList();
                                            }
                                            if (flgg == 1)
                                            {
                                                query1 = query1.Where(x => x.Shortdesc.Contains(str)).ToList();

                                            }
                                            // newResultList = (from x in newResultList where x.Shortdesc.Contains(str) select x).ToList();
                                        }

                                        newResultList = query1;
                                        flgg = 1;
                                    }
                                }

                            }
                            else
                            {
                                if (mdl.SearchKey != "" && mdl.SearchKey != null && mdl.SearchKey != "null" && mdl.SearchKey != "undefined")
                                {
                                    if (sCode.IndexOf('*') > 0)
                                    {

                                        //Start with



                                        if (mdl.SearchColumn == "Itemcode")
                                            newResultList = (from x in newResultList where x.Materialcode.StartsWith(mdl.SearchKey.TrimEnd('*')) select x).ToList();
                                        //if (mdl.SearchColumn == "Noun")
                                        //    newResultList = (from x in newResultList where x.Legacy.StartsWith(mdl.SearchKey.TrimEnd('*')) select x).ToList();
                                        //if (mdl.SearchColumn == "Modifier")
                                        //    newResultList = (from x in newResultList where x.Shortdesc.StartsWith(mdl.SearchKey.TrimEnd('*')) select x).ToList();


                                    }
                                    else
                                    {
                                        //End with



                                        if (mdl.SearchColumn == "Itemcode")
                                            newResultList = (from x in newResultList where x.Materialcode.EndsWith(mdl.SearchKey.TrimStart('*')) select x).ToList();
                                        //if (mdl.SearchColumn == "Noun")
                                        //    newResultList = (from x in newResultList where x.Legacy.EndsWith(mdl.SearchKey.TrimStart('*')) select x).ToList();
                                        //if (mdl.SearchColumn == "Modifier")
                                        //    newResultList = (from x in newResultList where x.Shortdesc.EndsWith(mdl.SearchKey.TrimStart('*')) select x).ToList();



                                    }
                                }

                            }

                        }
                        else
                        {
                            if (mdl.SearchKey != "" && mdl.SearchKey != null && mdl.SearchKey != "null" && mdl.SearchKey != "undefined")
                            {


                                if (mdl.SearchColumn == "Itemcode")
                                    newResultList = (from x in newResultList where x.Materialcode != null && x.Itemcode.Equals(mdl.SearchKey) select x).ToList();
                                if (mdl.SearchColumn == "Storage_Location1")
                                    newResultList = (from x in newResultList where x.Storage_Location1 != null && x.Storage_Location1.Equals(mdl.SearchKey) select x).ToList();
                                if (mdl.SearchColumn == "Storage_Bin1")
                                    newResultList = (from x in newResultList where x.Storage_Bin1 != null && x.Storage_Bin1.Equals(mdl.SearchKey) select x).ToList();
                                if (mdl.SearchColumn == "Noun")
                                    newResultList = (from x in newResultList where x.Noun != null && x.Noun.Equals(mdl.SearchKey) select x).ToList();
                                if (mdl.SearchColumn == "Modifier")
                                    newResultList = (from x in newResultList where x.Modifier != null && x.Modifier.Equals(mdl.SearchKey) select x).ToList();

                                //if (mdl.SearchColumn == "sUser")
                                //    newResultList = (from x in newResultList where x.Catalogue != null && (x.Catalogue.Name.Equals(mdl.SearchKey) || (x.Review != null && x.Review.Name.Equals(mdl.SearchKey)) || (x.Release != null && x.Release.Name.Equals(mdl.SearchKey))) select x).ToList();
                                //if (mdl.SearchColumn == "Junk")
                                //    newResultList = (from x in newResultList where x.Junk != null && x.Junk.Equals(mdl.SearchKey) select x).ToList();
                                //if (mdl.SearchColumn == "sStatus")
                                //{
                                //    int sta = 0, sta1 = 1;
                                //    if (sStatus == "Catalogue")
                                //    {
                                //        sta = 0; sta1 = 1;
                                //    }
                                //    else if (sStatus == "Clarification")
                                //    {
                                //        sta = -1; sta1 = -1;
                                //    }
                                //    else if (sStatus == "QC")
                                //    {
                                //        sta = 2; sta1 = 3;
                                //    }
                                //    else if (sStatus == "QA")
                                //    {
                                //        sta = 4; sta1 = 5;
                                //    }
                                //    else
                                //    {
                                //        sta = 6; sta1 = 6;
                                //    }
                                //    if (sStatus == "Catalogue Rework")
                                //    {
                                //        newResultList = (from x in newResultList where (x.Reworkcat != null && (x.ItemStatus == 0 || x.ItemStatus == 1)) select x).ToList();
                                //    }
                                //    else if (sStatus == "QC Rework")
                                //    {
                                //        newResultList = (from x in newResultList where (x.Rework != null && (x.ItemStatus == 2 || x.ItemStatus == 3)) select x).ToList();
                                //    }
                                //    else
                                //    {
                                //        newResultList = (from x in newResultList where (x.ItemStatus == sta || x.ItemStatus == sta1) select x).ToList();
                                //    }

                                //}
                            }

                        }
                    }
                }
            }
            return newResultList;
        }

        //private List<Prosol_Datamaster> SearchFn(string[] strArr, string ColumnName, string sCode)
        //{
        //    var fields = Fields.Include(strArr);
        //    if (sCode.Contains('*'))
        //    {


        //        var QryLst = new List<IMongoQuery>();
        //        var QryLst1 = new List<IMongoQuery>();
        //        string[] sepArr = sCode.Split('*');
        //        if (sepArr.Length > 2)
        //        {
        //            foreach (string str in sepArr)
        //            {
        //                if (str != "")
        //                {
        //                    var Qry1 = Query.Matches(ColumnName, BsonRegularExpression.Create(new Regex(str.TrimStart().TrimEnd(), RegexOptions.IgnoreCase)));
        //                    QryLst.Add(Qry1);

        //                }
        //            }
        //        }
        //        else
        //        {
        //            foreach (string str in sepArr)
        //            {
        //                if (str != "")
        //                {
        //                    if (sCode.IndexOf('*') > 0)
        //                    {
        //                        //Start with
        //                        var Qry1 = Query.Matches(ColumnName, BsonRegularExpression.Create(new Regex(string.Format("^{0}", str.TrimStart().TrimEnd()), RegexOptions.IgnoreCase)));
        //                        QryLst.Add(Qry1);

        //                    }
        //                    else
        //                    {
        //                        //End with

        //                        var Qry1 = Query.Matches(ColumnName, BsonRegularExpression.Create(new Regex(str.TrimStart().TrimEnd() + "$", RegexOptions.IgnoreCase)));
        //                        QryLst.Add(Qry1);


        //                    }

        //                }
        //            }


        //        }
        //        var query = Query.And(QryLst);
        //        var arrResult = _DatamasterRepository.FindAll(fields, query).ToList();
        //        return arrResult;
        //    }
        //    else
        //    {
        //        var Qry1 = Query.EQ(ColumnName,sCode.TrimStart().TrimEnd());
        //        var arrResult = _DatamasterRepository.FindAll(fields, Qry1).ToList();
        //        return arrResult;

        //    }

        //}

        private List<Prosol_Datamaster> SearchFn(string[] strArr, string ColumnName, string sCode)
        {
            var fields = Fields.Include(strArr);
            if (sCode.Contains('*'))
            {


                var QryLst = new List<IMongoQuery>();
                var QryLst1 = new List<IMongoQuery>();
                string[] sepArr = sCode.Split('*');
                if (sepArr.Length > 2)
                {
                    foreach (string str in sepArr)
                    {
                        if (str != "")
                        {
                            var Qry1 = Query.Matches(ColumnName, BsonRegularExpression.Create(new Regex(str.TrimStart().TrimEnd(), RegexOptions.IgnoreCase)));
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
                            if (sCode.IndexOf('*') > 0)
                            {
                                //Start with
                                var Qry1 = Query.Matches(ColumnName, BsonRegularExpression.Create(new Regex(string.Format("^{0}", str.TrimStart().TrimEnd()), RegexOptions.IgnoreCase)));
                                QryLst.Add(Qry1);

                            }
                            else
                            {
                                //End with

                                var Qry1 = Query.Matches(ColumnName, BsonRegularExpression.Create(new Regex(str.TrimStart().TrimEnd() + "$", RegexOptions.IgnoreCase)));
                                QryLst.Add(Qry1);


                            }

                        }
                    }


                }
                var query = Query.Or(QryLst);


                var arrResult = _DatamasterRepository.FindAll(fields, query).ToList();
                return arrResult;
            }
            else
            {
                if (sCode.Contains("/"))
                {
                    string[] splt = sCode.Split('/');
                    sCode = splt[1] + "/" + splt[0] + "/" + splt[2];
                    var date = DateTime.Parse(sCode, new CultureInfo("en-US", true));
                    date = DateTime.SpecifyKind(date, DateTimeKind.Utc);
                    var date1 = date.AddDays(1);
                    var Qry1 = Query.And(Query.GTE("CreatedOn", BsonDateTime.Create(date)), Query.LT("CreatedOn", BsonDateTime.Create(date1)));
                    var arrResult = _DatamasterRepository.FindAll(fields, Qry1).ToList();
                    return arrResult;
                }
                else
                {
                    var Qry1 = Query.EQ(ColumnName, sCode.TrimStart().TrimEnd());
                    var arrResult = _DatamasterRepository.FindAll(fields, Qry1).ToList();
                    return arrResult;
                }

            }

        }
        private List<Prosol_Datamaster> UserSearch(string[] strArr, string sUser)
        {
            var fields = Fields.Include(strArr);
            var Qry1 = Query.Or(Query.EQ("Catalogue.Name", sUser), Query.EQ("Review.Name", sUser), Query.EQ("Release.Name", sUser));
            var arrResult = _DatamasterRepository.FindAll(fields, Qry1).ToList();
            return arrResult;
        }
        private List<Prosol_Datamaster> StatusSearch(string[] strArr, string sStatus)
        {
            int sta = 0, sta1 = 1;
            if (sStatus == "Catalogue")
            {
                sta = 0; sta1 = 1;
            }
            else if (sStatus == "Clarification")
            {
                sta = -1; sta1 = -1;
            }
            else if (sStatus == "QC")
            {
                sta = 2; sta1 = 3;
            }
            else if (sStatus == "QA")
            {
                sta = 4; sta1 = 5;
            }
            else
            {
                sta = 6; sta1 = 6;
            }
            var fields = Fields.Include(strArr);
            var Qry1 = Query.Or(Query.EQ("ItemStatus", sta), Query.EQ("ItemStatus", sta1));
            if (sStatus == "Catalogue Rework")
            {
                Qry1 = Query.And(Query.NE("Reworkcat", BsonNull.Value), Query.Or(Query.EQ("ItemStatus", 0), Query.EQ("ItemStatus", 1)));
            }
            else if (sStatus == "QC Rework")
            {
                Qry1 = Query.And(Query.NE("Rework", BsonNull.Value), Query.Or(Query.EQ("ItemStatus", 2), Query.EQ("ItemStatus", 3)));
            }

            var arrResult = _DatamasterRepository.FindAll(fields, Qry1).ToList();
            return arrResult;
        }

        public string[] showall_user()
        {
            var res = _usersRepository.AutoSearch1("UserName");
            return res;
        }

        public virtual Tuple<int, string> BulkUrl(HttpPostedFileBase file)
        {
            int count = 0;
            string failedItemCode = null;

            Stream stream = file.InputStream;
            IExcelDataReader reader = null;

            if (file.FileName.EndsWith(".xls"))
            {
                reader = ExcelReaderFactory.CreateBinaryReader(stream);
            }
            else if (file.FileName.EndsWith(".xlsx"))
            {
                reader = ExcelReaderFactory.CreateOpenXmlReader(stream);
            }

            reader.IsFirstRowAsColumnNames = true;
            var res = reader.AsDataSet();
            reader.Close();
            DataTable dt = res.Tables[0];

            foreach (DataRow drw in dt.Rows)
            {
                try
                {
                    var query1 = Query.Or(Query.EQ("Itemcode", drw[0].ToString()), Query.EQ("Materialcode", drw[0].ToString()));
                    var mdl1 = _DatamasterRepository.FindOne(query1);
                    if (mdl1 != null)
                    {
                        mdl1.Junk = null;
                        if (!string.IsNullOrEmpty(drw[1].ToString()))
                        {
                            mdl1.Specification = drw[1].ToString();
                        }
                        if (!string.IsNullOrEmpty(drw[2].ToString()))
                        {
                            mdl1.Maincode = drw[2].ToString();
                        }
                        if (!string.IsNullOrEmpty(drw[3].ToString()))
                        {
                            mdl1.Soureurl = drw[3].ToString();
                        }
                        if (!string.IsNullOrEmpty(drw[4].ToString()))
                        {
                            if (!string.IsNullOrEmpty(drw[5].ToString()))
                            {
                                var usrQry = Query.EQ("UserName", drw[5].ToString());
                                var usrInfo = _usersRepository.FindOne(usrQry);
                                var usr = new Prosol_UpdatedBy();
                                usr.Name = usrInfo.UserName;
                                usr.UserId = usrInfo.Userid;
                                usr.UpdatedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
                                if (drw[4].ToString() == "Catalogue Saved")
                                {
                                    mdl1.ItemStatus = 1;
                                    mdl1.Catalogue = usr;
                                }
                                else if (drw[4].ToString() == "QC Pending")
                                {
                                    mdl1.ItemStatus = 2;
                                    mdl1.Review = usr;
                                }
                                else if (drw[4].ToString() == "QC Saved")
                                {
                                    mdl1.ItemStatus = 3;
                                    mdl1.Review = usr;
                                }
                                else if (drw[4].ToString() == "Released")
                                {
                                    mdl1.ItemStatus = 6;
                                    mdl1.Release = usr;
                                }
                                else
                                {
                                    mdl1.ItemStatus = 0;
                                    mdl1.Catalogue = usr;
                                }
                            }
                        }
                        _DatamasterRepository.Add(mdl1);
                        count++;
                    }
                    else
                    {
                        failedItemCode = drw[0].ToString();
                    }
                }
                catch (Exception ex)
                {
                    failedItemCode = drw[0].ToString();
                    return new Tuple<int, string>(count, failedItemCode);
                }
            }

            return new Tuple<int, string>(count, failedItemCode);
        }

        //1st Try

        //public virtual string BulkDuplicates()
        //{
        //    int setCount = 1;
        //    var query = Query.And(
        //                    Query.NE("Shortdesc", BsonNull.Value),
        //                    Query.NE("Shortdesc", "")
        //                );
        //    var DataLst = _DatamasterRepository.FindAll(query).ToList();

        //    var grouped = DataLst
        //        .GroupBy(d => d.Shortdesc)
        //        .Where(g => g.Count() > 1)
        //        .ToList();

        //    foreach (var group in grouped)
        //    {
        //        string setName = $"SET{setCount}";
        //        foreach (var item in group)
        //        {
        //            item.Unmap = setName;
        //        }
        //        setCount++;
        //    }

        //    return "Duplicate groups updated successfully.";
        //}

        //2nd Try

        //public virtual string BulkDuplicates()
        //{
        //    int setCount = 1;
        //    var query = Query.And(
        //                    Query.NE("Shortdesc", BsonNull.Value),
        //                    Query.NE("Shortdesc", "")
        //                );

        //    var DataLst = _DatamasterRepository.FindAll(query).ToList();

        //    var grouped = DataLst
        //                    .Where(d => d.Vendorsuppliers != null)
        //                    .GroupBy(d => new
        //                    {
        //                        d.Shortdesc,
        //                        RefNos = string.Join(",", d.Vendorsuppliers
        //                                        .Where(v => v != null && !string.IsNullOrEmpty(v.RefNo))
        //                                        .Select(v => v.RefNo)
        //                                        .OrderBy(r => r))
        //                    })
        //                    .Where(g => g.Count() > 1)
        //                    .ToList();

        //    foreach (var group in grouped)
        //    {
        //        string setName = $"SET{setCount}";
        //        foreach (var item in group)
        //        {
        //            item.Unmap = setName;
        //        }
        //        setCount++;
        //    }

        //    return "Duplicate groups updated successfully.";
        //}

        //3rd Try

        public virtual List<Dictionary<string, object>> BulkDuplicates()
        {
            List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();

            int setCount = 1;

            var query = Query.And(
                Query.NE("Shortdesc", BsonNull.Value),
                Query.NE("Shortdesc", "")
            );

            var DataLst = _DatamasterRepository.FindAll(query).ToList();

            // Step 1: Items with normalized RefNo
            var withRefNo = DataLst
                .Where(d => d.Vendorsuppliers != null &&
                            d.Vendorsuppliers.Any(v => v != null && !string.IsNullOrEmpty(NormalizeRefNo(v.RefNo))))
                .ToList();

            var groupedByRefNo = withRefNo
                .GroupBy(d =>
                {
                    var refNos = d.Vendorsuppliers
                        .Where(v => v != null && !string.IsNullOrEmpty(v.RefNo))
                        .Select(v => NormalizeRefNo(v.RefNo))
                        .OrderBy(r => r);

                    return string.Join(",", refNos);
                })
                .Where(g => g.Count() > 1)
                .ToList();

            var alreadyGrouped = new HashSet<string>();

            foreach (var group in groupedByRefNo)
            {
                string setName = "SET" + (setCount++).ToString();

                foreach (var item in group)
                {
                    item.Unmap = setName;
                    item.batch = "100";
                    alreadyGrouped.Add(item.Itemcode);

                    string refNoString = string.Join(",", item.Vendorsuppliers
                        .Where(v => v != null && !string.IsNullOrEmpty(v.RefNo))
                        .Select(v => v.RefNo));
                    string refFlgString = string.Join(",", item.Vendorsuppliers
                        .Where(v => v != null && !string.IsNullOrEmpty(v.Refflag))
                        .Select(v => v.Refflag));

                    rows.Add(new Dictionary<string, object>
                    {
                        { "GROUP", setName },
                        { "ITEM CODE", item.Itemcode },
                        { "SHORT DESC", item.Shortdesc },
                        { "LONG DESC", item.Longdesc },
                        { "REF TYPE", refFlgString },
                        { "REF NUMBER", refNoString },
                        { "MATCH %", "100.0%" }
                    });
                }
            }

            // Step 2: Without RefNo
            var withoutRefNo = DataLst
                .Where(d => !alreadyGrouped.Contains(d.Itemcode) &&
                           (d.Vendorsuppliers == null ||
                            !d.Vendorsuppliers.Any(v => v != null && !string.IsNullOrEmpty(v.RefNo))))
                .ToList();

            List<List<MatchItem>> matchedShortdescGroups = new List<List<MatchItem>>();
            HashSet<string> visitedItemcodes = new HashSet<string>();

            for (int i = 0; i < withoutRefNo.Count; i++)
            {
                var baseItem = withoutRefNo[i];
                if (visitedItemcodes.Contains(baseItem.Itemcode)) continue;

                string baseDesc = (baseItem.Shortdesc ?? "").Trim().ToUpperInvariant();
                var group = new List<MatchItem> { new MatchItem { Item = baseItem, Similarity = 100.0 } };
                visitedItemcodes.Add(baseItem.Itemcode);

                for (int j = i + 1; j < withoutRefNo.Count; j++)
                {
                    var compareItem = withoutRefNo[j];
                    if (visitedItemcodes.Contains(compareItem.Itemcode)) continue;

                    string compareDesc = (compareItem.Shortdesc ?? "").Trim().ToUpperInvariant();
                    if (Math.Abs(baseDesc.Length - compareDesc.Length) > 10) continue;

                    double similarity = JaccardSimilarity(baseDesc, compareDesc);
                    if (similarity >= 90.0)
                    {
                        group.Add(new MatchItem { Item = compareItem, Similarity = similarity });
                        visitedItemcodes.Add(compareItem.Itemcode);
                    }
                }

                if (group.Count > 1)
                {
                    matchedShortdescGroups.Add(group);
                }
            }

            foreach (var group in matchedShortdescGroups)
            {
                string setName = "SET" + (setCount++).ToString();

                foreach (var match in group)
                {
                    match.Item.Unmap = setName;
                    match.Item.batch = Math.Round(match.Similarity).ToString();

                    rows.Add(new Dictionary<string, object>
                    {
                        { "GROUP", setName },
                        { "ITEM CODE", match.Item.Itemcode },
                        { "SHORT DESC", match.Item.Shortdesc },
                        { "LONG DESC", match.Item.Longdesc },
                        { "REF TYPE", "" },
                        { "REF NUMBER", "" },
                        { "MATCH %", Math.Round(match.Similarity, 1).ToString("0.0") + "%" }
                    });
                }
            }

            return rows;
        }


        string NormalizeRefNo(string refNo)
        {
            return string.IsNullOrEmpty(refNo) ? "" : Regex.Replace(refNo, "[^a-zA-Z0-9]", "");
        }

        double JaccardSimilarity(string a, string b)
        {
            var tokensA = a.ToUpperInvariant()
                .Split(new[] { ' ', ',', '-', '_', '/' }, StringSplitOptions.RemoveEmptyEntries)
                .Distinct();

            var tokensB = b.ToUpperInvariant()
                .Split(new[] { ' ', ',', '-', '_', '/' }, StringSplitOptions.RemoveEmptyEntries)
                .Distinct();

            var intersection = tokensA.Intersect(tokensB).Count();
            var union = tokensA.Union(tokensB).Count();

            return union == 0 ? 0 : (intersection / (double)union) * 100;
        }


    }
    public class searchObj
    {
        public string SearchKey { set; get; }
        public string SearchColumn { set; get; }
    }
    public class MatchItem
    {
        public Prosol_Datamaster Item { get; set; }
        public double Similarity { get; set; }
    }

}
