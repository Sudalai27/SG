using Prosol.Core.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Prosol.Core.DashboardService;

namespace Prosol.Core.Interface
{
    public interface IDashboard
    {
        List<Prosol_Dashboard> BindTotalItem(string[] plants);
        List<Prosol_Dashboard> BindReleaser(string[] plants, List<TargetExn> UserRole, string userId);
        List<Prosol_Dashboard> BindReview(string[] plants, List<TargetExn> UserRole, string userId);
        List<Prosol_Dashboard> BindCatalogue(string[] plants, List<TargetExn> UserRole, string userId);
        //    List<Prosol_Dashboard> BindApprove(string[] plants, List<TargetExn> UserRole, string userId);
        //   List<Prosol_Dashboard> BindRequest(string[] plants, List<TargetExn> UserRole, string userId);

        List<Prosol_Dashboard> bindReviewTarget(string[] plants, string userId);
        List<Prosol_Dashboard> bindCatalogueTarget(string[] plants, string userId);
        //   List<Prosol_Dashboard> bindApproveTarget(string[] plants, string userId);
        //    List<Prosol_Dashboard> bindRequestTarget(string[] plants, string userId);

        List<Prosol_ActionHistory> BindItemHistory(string[] plants);

        //List<Prosol_ActionHistory> BindItemHistory1(string[] plants);

        ////ItemHistoryGO
        //wrote by saikat chowdhury 07/01/2019

        List<Prosol_Request> BindRequest(DateTime dte, DateTime dte1, string UserId);
        List<Prosol_Request> BindItemtime(string Requestid);
        List<Prosol_ActionHistory> BindItemHistory2(DateTime dte, DateTime dte1, string role);
        List<Prosol_ActionHistory> BindItemHistory3(DateTime dte, DateTime dte1, string role);
        List<list_details> BindOverAll(DateTime dte, DateTime dte1);
        List<list_details> BindOverAllcat(DateTime dte, DateTime dte1);
        List<list_details> BindOverAllQC(DateTime dte, DateTime dte1);
        List<list_details> BindOverAll_qc(DateTime dte, DateTime dte1);
        list_details Bindoverallinfo();
        List<Showpro> BindPerform();
        List<list_details> getBatches();
        List<Prosol_Performence> ShowUserdata(string user, string role);

        // New Dashboard

        List<Prosol_Request> BindRequstDate(DateTime dte, string Uid);
        List<Prosol_Request> BindRequst(DateTime dte, DateTime dte1, string Uid);
        List<Prosol_ActionHistory> BindItemHistory(DateTime dte, DateTime dte1);
        List<Prosol_ActionHistory> BindItemHistory1(DateTime dte);
        //overall list
        List<list_detail> BindAll(DateTime dte, DateTime dte1);
        List<Prosol_ActionHistory> BindRequestHistory(DateTime dte, DateTime dte1);
    }
}
