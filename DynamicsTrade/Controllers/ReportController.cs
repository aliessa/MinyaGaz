using DynamicsTrade.Models;
using Microsoft.Reporting.WebForms;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Data.Entity.Core.Common.CommandTrees.ExpressionBuilder;
using System.Data.Entity.Core.Objects;
using System.Data.Entity.Migrations;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace DynamicsTrade.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ReportController : Controller
    {
        private DynamicsTradeEntities db = new DynamicsTradeEntities();
        // GET: Report
        public ActionResult Index()
        {
            return RedirectToAction("Reporter");
            ViewBag.Customer = new MultiSelectList(db.TBL_CUSTOMER, "ID", "Customer");
            return View();
        }
        public ActionResult Reporter()
        {

            SelectList selectLists = new SelectList(new List<SelectListItem>
            {
                new SelectListItem { Text = "بيانات المتعدين", Value = "1"},
                new SelectListItem { Text = "إجمالى إيداعات المتعهدين", Value = "2"},
                new SelectListItem { Text = "تفصيلى إيداعات المتعهدين", Value = "5"},
                new SelectListItem { Text = "  أجمالى مشحون المتعهدين   ", Value = "3"},
                new SelectListItem { Text = "  تفصيلى مشحون المتعهدين   ", Value = "4"},
                new SelectListItem { Text = "  إجمالى وارد الغاز   ", Value = "9"},
                new SelectListItem { Text = "  تفصيلى وارد الغاز   ", Value = "10"},
                new SelectListItem { Text = "  كشف حساب تفصيليى  ", Value = "11"},
                new SelectListItem { Text = "  كشف حساب إجمالى  ", Value = "12"},
                new SelectListItem { Text = "  رصيد المتعهدين فى  ", Value = "13"},
                new SelectListItem { Text = "   إجمالى المسؤولية المدنية   ", Value = "14"},
                new SelectListItem { Text = "  أجمالى رسوم المحافظة  ", Value = "15"},
                new SelectListItem { Text = "  اجمالى الضرائب  ", Value = "16"},
                new SelectListItem { Text = "  كشف حساب  ", Value = "17"},
                new SelectListItem { Text = "  الشاشة الرئيسية  ", Value = "19"},
                new SelectListItem { Text = "  وارد الغاز بتاريخ الفاتورة  ", Value = "20"},
                new SelectListItem { Text = "  مقارنة بين المخطط والمنفذ للمتعهدين لشهر  ", Value = "21"},
                new SelectListItem { Text = "  بيان بوتاجاسكو  ", Value = "22" },
                new SelectListItem { Text = "  ملخص إنتاج المصنع  ", Value = "23"},
                new SelectListItem { Text = "  مقارنة المنفذ الفعلى للمحطه والحصه الشهرية  ", Value = "24"},
                new SelectListItem { Text = "  مطالبة شركة بوتاجاسكو  ", Value = "25"},
                new SelectListItem { Text = "  بيان الغاز الوارد  ", Value = "26"},
                new SelectListItem { Text = "  بيان المعبأ الشهرى  ", Value = "27"},
                new SelectListItem { Text = "  بيان المنصرف للمتعهدين  ", Value = "28"},
                new SelectListItem { Text = "  حركة الغاز الصب والمعبأ والمشحون  ", Value = "29"},
                //new SelectListItem { Text = "  رسوم محافظة اجمالى  ", Value = "18"},
            }, "Value", "Text");

            ViewBag.Customer = new MultiSelectList(db.TBL_CUSTOMER, "ID", "Customer");
            ViewBag.ReportID = new SelectList(selectLists, "Value", "Text");
            //CreateReport createReport = new CreateReport() { Countries= db.TBL_CUSTOMER };
            return View();
        }
        [HttpPost]
        public ActionResult Reporter([Bind(Include = "to,from,Customer,ReportID")] CreateReport CreateReport)
        {
            if (CreateReport.ReportID == 1)
            {
                TempData["customersList"] = CreateReport.Customer;
                return RedirectToAction("CustomersData");
            }
            if (CreateReport.ReportID == 2)
            {
                TempData["customersList"] = CreateReport.Customer;
                return RedirectToAction("CustomersPaymentTotal", new { from = CreateReport.from.ToString("dd/MM/yyyy"), to = CreateReport.to.ToString("dd/MM/yyyy"), type = "pdf" });
            }
            if (CreateReport.ReportID == 5)
            {
                TempData["customersList"] = CreateReport.Customer;
                return RedirectToAction("CustomersPayment", new { from = CreateReport.from.ToString("dd/MM/yyyy"), to = CreateReport.to.ToString("dd/MM/yyyy"), type = "pdf" });
            }
            if (CreateReport.ReportID == 3)
            {
                TempData["customersList"] = CreateReport.Customer;
                return RedirectToAction("CustomersShipmentTotal", new { from = CreateReport.from.ToString("dd/MM/yyyy"), to = CreateReport.to.ToString("dd/MM/yyyy") });
            }
            if (CreateReport.ReportID == 4)
            {
                TempData["customersList"] = CreateReport.Customer;
                return RedirectToAction("CustomersShipmentDetails", new { from = CreateReport.from.ToString("dd/MM/yyyy"), to = CreateReport.to.ToString("dd/MM/yyyy") });
            }

            if (CreateReport.ReportID == 9)
            {
                TempData["customersList"] = CreateReport.Customer;
                return RedirectToAction("GazIncomeTotal", new { from = CreateReport.from.ToString("dd/MM/yyyy"), to = CreateReport.to.ToString("dd/MM/yyyy") });
            }
            if (CreateReport.ReportID == 10)
            {
                TempData["customersList"] = CreateReport.Customer;
                return RedirectToAction("GazIncomeDetails", new { from = CreateReport.from.ToString("dd/MM/yyyy"), to = CreateReport.to.ToString("dd/MM/yyyy") });
            }
            if (CreateReport.ReportID == 11)
            {
                TempData["customersList"] = CreateReport.Customer;
                return RedirectToAction("CustomerAccountDetailsNew", new { from = CreateReport.from.ToString("dd/MM/yyyy"), to = CreateReport.to.ToString("dd/MM/yyyy") });
            }
            if (CreateReport.ReportID == 12)
            {
                TempData["customersList"] = CreateReport.Customer;
                return RedirectToAction("CustomerAccountTotalNew", new { from = CreateReport.from.ToString("dd/MM/yyyy"), to = CreateReport.to.ToString("dd/MM/yyyy"), type = "pdf" });
            }
            if (CreateReport.ReportID == 13)
            {
                TempData["customersList"] = CreateReport.Customer;
                return RedirectToAction("CustomerCash", new { from = CreateReport.from.ToString("dd/MM/yyyy"), type = "pdf" });
            }
            if (CreateReport.ReportID == 14)
            {
                TempData["customersList"] = CreateReport.Customer;
                return RedirectToAction("CustomersTaxnew", new { from = CreateReport.from.ToString("dd/MM/yyyy"), to = CreateReport.to.ToString("dd/MM/yyyy"), ttype = 1 });
            }
            if (CreateReport.ReportID == 15)
            {
                TempData["customersList"] = CreateReport.Customer;
                return RedirectToAction("CustomersTaxnew", new { from = CreateReport.from.ToString("dd/MM/yyyy"), to = CreateReport.to.ToString("dd/MM/yyyy"), ttype = 2 });
            }
            if (CreateReport.ReportID == 16)
            {
                TempData["customersList"] = CreateReport.Customer;
                return RedirectToAction("CustomersTaxnew", new { from = CreateReport.from.ToString("dd/MM/yyyy"), to = CreateReport.to.ToString("dd/MM/yyyy"), ttype = 0 });
            }
            if (CreateReport.ReportID == 17)
            {
                TempData["customersList"] = CreateReport.Customer;
                return RedirectToAction("CustomersAccountDetails", new { from = CreateReport.from.ToString("dd/MM/yyyy"), to = CreateReport.to.ToString("dd/MM/yyyy") });
            }
            if (CreateReport.ReportID == 18)
            {
                TempData["customersList"] = CreateReport.Customer;
                return RedirectToAction("CustomersTaxNew", new { from = CreateReport.from.ToString("dd/MM/yyyy"), to = CreateReport.to.ToString("dd/MM/yyyy"), ttype = 2 });
            }
            if (CreateReport.ReportID == 19)
            {
                TempData["customersList"] = CreateReport.Customer;
                return RedirectToAction("report", "Home", new { date = CreateReport.from.ToString("dd/MM/yyyy") });
            }
            if (CreateReport.ReportID == 20)
            {
                TempData["customersList"] = CreateReport.Customer;
                return RedirectToAction("GazIncomeTotalInvdate", new { from = CreateReport.from.ToString("dd/MM/yyyy"), to = CreateReport.to.ToString("dd/MM/yyyy") });
            }
            if (CreateReport.ReportID == 21)
            {
                TempData["customersList"] = CreateReport.Customer;
                return RedirectToAction("PlanVsShipmentMonthly", new { from = CreateReport.from.ToString("dd/MM/yyyy"), to = CreateReport.to.ToString("dd/MM/yyyy") });
            }
            if (CreateReport.ReportID == 22)
            {
                TempData["customersList"] = CreateReport.Customer;
                return RedirectToAction("ButagascoReport", new { from = CreateReport.from.ToString("dd/MM/yyyy"), to = CreateReport.to.ToString("dd/MM/yyyy") });
            }
            if (CreateReport.ReportID == 23)
            {
                TempData["customersList"] = CreateReport.Customer;
                return RedirectToAction("FactoryProductionSummary", new { month = CreateReport.from.Month, year = CreateReport.from.Year });
            }
            if (CreateReport.ReportID == 24)
            {
                TempData["customersList"] = CreateReport.Customer;
                return RedirectToAction("StationExecutionComparison", new { month = CreateReport.from.Month, year = CreateReport.from.Year });
            }
            if (CreateReport.ReportID == 25)
            {
                return RedirectToAction("ButagascoClaimReport", new { fromdate = CreateReport.from, todate = CreateReport.to });
            }
            if (CreateReport.ReportID == 26)
            {
                return RedirectToAction("IncomingGasReport", new { fromdate = CreateReport.from, todate = CreateReport.to });
            }
            if (CreateReport.ReportID == 27)
            {
                return RedirectToAction("MonthlyPackedReport", new { fromdate = CreateReport.from, todate = CreateReport.to });
            }
            if (CreateReport.ReportID == 28)
            {
                return RedirectToAction("TotalContractorsReport", new { fromdate = CreateReport.from, todate = CreateReport.to });
            }
            if (CreateReport.ReportID == 29)
            {
                return RedirectToAction("GasMovementReport", new { fromdate = CreateReport.from, todate = CreateReport.to });
            }
            return null;
        }
        public ActionResult CustomerAccount()
        {

            ViewBag.Countries = new MultiSelectList(db.TBL_CUSTOMER, "ID", "Customer");
            //CreateReport createReport = new CreateReport() { Countries= db.TBL_CUSTOMER };
            return View();
        }

        [HttpPost]
        public ActionResult CustomerAccount([Bind(Include = "to,from,Countries")] CreateReport CreateReport)
        {
            foreach (var country in CreateReport.Countries)
            {
                //string ss = country.Customer;
                //string ss2 = country.country;
            }
            return null;
        }
        public ActionResult CustomersData()
        {
            List<int> customersList = TempData["customersList"] as List<int>;
            string type = "pdf";
            LocalReport lr = new LocalReport();
            string path = Path.Combine(Server.MapPath("~/Reports"), "Customers.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
                lr.EnableHyperlinks = true;
            }
            else
            {
                return View("Index");
            }
            List<ReportModel> cm = new List<ReportModel>();
            List<TBL_CUSTOMER> tBL_CUSTOMERs = db.TBL_CUSTOMER.Include(x => x.TBL_CUSTOMERSHARE.Select(o => o.TBL_TRADEORDER)).ToList();
            foreach (TBL_CUSTOMER _CUSTOMER in tBL_CUSTOMERs)
            {
                if (customersList == null || customersList.Contains(int.Parse(_CUSTOMER.ID.ToString())))
                {
                    if (_CUSTOMER.TBL_CUSTOMERSHARE.Where(x => x.TBL_TRADEORDER.OrderType_ID == 1).Count() > 0)
                    {

                        cm.Add(new ReportModel()
                        {
                            ID = _CUSTOMER.ID.ToString(),
                            Date = DateTime.Now,
                            Data = _CUSTOMER.Customer,
                            Datal = _CUSTOMER.regionCity,
                            Datall = _CUSTOMER.TaxID,
                            Dec = _CUSTOMER.TBL_CUSTOMERSHARE.Where(x => x.TBL_TRADEORDER.OrderType_ID == 1).LastOrDefault().QuantityS,
                            Decl = _CUSTOMER.TBL_CUSTOMERSHARE.Where(x => x.TBL_TRADEORDER.OrderType_ID == 1).LastOrDefault().QuantityL,
                            Numberl = "",
                            Numberll = ""

                        });
                    }
                    else
                    {
                        cm.Add(new ReportModel()
                        {
                            ID = _CUSTOMER.ID.ToString(),
                            Date = DateTime.Now,
                            Data = _CUSTOMER.Customer,
                            Datal = _CUSTOMER.regionCity,
                            Datall = _CUSTOMER.TaxID,
                            Name = "0",
                            Number = "0",
                            Numberl = "",
                            Numberll = ""

                        });
                    }
                }
            }
            ReportDataSource rd = new ReportDataSource("DataSetReport", cm);
            lr.SetBasePermissionsForSandboxAppDomain(AppDomain.CurrentDomain.PermissionSet.Copy());
            //lr.DataSources
            lr.DataSources.Add(rd);
            //lr.SetParameters(new ReportParameter[] {num,name,date,rate,delivery,DeliveryPlace });
            lr.Refresh();

            string reportType = type;
            string mimeType;
            string encoding;
            string fileNameExtension;
            string deviceInfo =

            "<DeviceInfo>" +
            "  <OutputFormat>" + type + "</OutputFormat>" +
            //"  <PageWidth>8.5in</PageWidth>" +
            //"  <PageHeight>11in</PageHeight>" +
            // "  <MarginTop>0.5in</MarginTop>" +
            // "  <MarginLeft>0.5in</MarginLeft>" +
            // "  <MarginRight>0.5in</MarginRight>" +
            // "  <MarginBottom>0.5in</MarginBottom>" +
            "</DeviceInfo>";

            Warning[] warnings;
            string[] streams;
            byte[] renderedBytes;

            renderedBytes = lr.Render(
                reportType,
                deviceInfo,
                out mimeType,
                out encoding,
                out fileNameExtension,
                out streams,
                out warnings);
            return File(renderedBytes, "application/pdf");
        }


        public ActionResult CustomersPaymentTotal(string from, string to, string type)
        {
            List<int> customersList = TempData["customersList"] as List<int>;
            DateTime fromdate = DateTime.ParseExact(from, "dd/MM/yyyy", null);
            DateTime todate = DateTime.ParseExact(to, "dd/MM/yyyy", null);
            //string type = "pdf";
            LocalReport lr = new LocalReport();
            string path = Path.Combine(Server.MapPath("~/Reports"), "CustomersPaymentTotal.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
                lr.EnableHyperlinks = true;
            }
            else
            {
                return View("Index");
            }
            List<ReportModel> cm = new List<ReportModel>();
            List<TBL_CUSTOMER> tBL_CUSTOMERs = db.TBL_CUSTOMER.Include(x => x.TBL_PAYMENT.Select(o => o.TBL_ACCOUNTS)).Include(c => c.TBL_DAMAGE).ToList();
            var tBL_ACCOUNTS = db.TBL_ACCOUNTS.ToList();
            foreach (TBL_ACCOUNTS _ACCOUNTS in tBL_ACCOUNTS)
            {
                foreach (TBL_CUSTOMER tBL_CUSTOMER in tBL_CUSTOMERs)
                {
                    if (customersList == null || customersList.Contains(int.Parse(tBL_CUSTOMER.ID.ToString())))
                    {
                        List<TBL_PAYMENT> tBL_PAYMENTs = tBL_CUSTOMER.TBL_PAYMENT.Where(x => x.Date.Date >= fromdate.Date && x.Date.Date <= todate.Date && x.TBL_ACCOUNTS.ID == _ACCOUNTS.ID && x.Deleted == false).ToList();
                        decimal damage = 0;
                        if (_ACCOUNTS.ID == 1)
                        {
                            damage = tBL_CUSTOMER.TBL_DAMAGE.Where(x => x.CreateDate.Date >= fromdate.Date && x.CreateDate.Date <= todate.Date).Sum(c => c.Total);
                        }
                        if (damage > 0 || tBL_PAYMENTs.Sum(x => x.Amount) > 0)
                        {
                            cm.Add(new ReportModel()
                            {
                                ID = tBL_CUSTOMER.ID.ToString(),
                                Date = DateTime.Now,
                                Data = tBL_CUSTOMER.Customer,
                                Datal = tBL_CUSTOMER.regionCity,
                                //Datall = tBL_CUSTOMER.TBL_DAMAGE.Sum(x => x.Total).ToString(),
                                Num = tBL_PAYMENTs.Sum(x => x.Amount),
                                Numl = damage,
                                Numll = 0,
                                Number = _ACCOUNTS.Account,
                                Numberl = fromdate.ToString("d"),
                                Numberll = todate.ToString("d")

                            });
                        }

                    }
                }
            }
            ReportDataSource rd = new ReportDataSource("DataSetReport", cm);

            lr.SetBasePermissionsForSandboxAppDomain(AppDomain.CurrentDomain.PermissionSet.Copy());
            //lr.DataSources
            lr.DataSources.Add(rd);
            //lr.SetParameters(new ReportParameter[] {num,name,date,rate,delivery,DeliveryPlace });
            lr.Refresh();
            string reportType = type;
            string mimeType;
            string encoding;
            string fileNameExtension;
            string deviceInfo =

            "<DeviceInfo>" +
            "  <OutputFormat>" + type + "</OutputFormat>" +
            //"  <PageWidth>8.5in</PageWidth>" +
            //"  <PageHeight>11in</PageHeight>" +
            // "  <MarginTop>0.5in</MarginTop>" +
            // "  <MarginLeft>0.5in</MarginLeft>" +
            // "  <MarginRight>0.5in</MarginRight>" +
            // "  <MarginBottom>0.5in</MarginBottom>" +
            "</DeviceInfo>";

            Warning[] warnings;
            string[] streams;
            byte[] renderedBytes;

            renderedBytes = lr.Render(
                reportType,
                deviceInfo,
                out mimeType,
                out encoding,
                out fileNameExtension,
                out streams,
                out warnings);
            return File(renderedBytes, mimeType);
        }
        public ActionResult CustomersPaymentTotalUpdate()
        {
            List<TBL_CUSTOMER> tBL_CUSTOMERs = db.TBL_CUSTOMER.Include(x => x.TBL_PAYMENT.Select(o => o.TBL_ACCOUNTS)).Include(s => s.TBL_SHIPMENT).Include(c => c.TBL_DAMAGE).Include(d => d.TBL_CUSTOMERSHARE.Select(u => u.TBL_TRADEORDER)).ToList();

            foreach (TBL_CUSTOMER tBL_CUSTOMER in tBL_CUSTOMERs)
            {
                if (tBL_CUSTOMER.TBL_CUSTOMERSHARE.Where(x => x.Date.Value.Month == DateTime.Now.Month).Count() > 0)
                {
                    tBL_CUSTOMER.StockS = tBL_CUSTOMER.TBL_CUSTOMERSHARE.Where(x => x.Date.Value.Month == DateTime.Now.Month).FirstOrDefault().QuantityS - tBL_CUSTOMER.TBL_SHIPMENT.Where(x => x.Item_ID == 1).Sum(x => x.Quantity);
                    tBL_CUSTOMER.StockL = tBL_CUSTOMER.TBL_CUSTOMERSHARE.Where(x => x.Date.Value.Month == DateTime.Now.Month).FirstOrDefault().QuantityL - tBL_CUSTOMER.TBL_SHIPMENT.Where(x => x.Item_ID == 2).Sum(x => x.Quantity);
                    db.TBL_CUSTOMER.AddOrUpdate(tBL_CUSTOMER);
                }

            }

            db.SaveChanges();

            return RedirectToAction("Index", "Home");
        }

        public ActionResult CustomersShipmentTotal(string from, string to)
        {
            List<int> customersList = TempData["customersList"] as List<int>;
            DateTime fromdate = DateTime.ParseExact(from, "dd/MM/yyyy", null);
            DateTime todate = DateTime.ParseExact(to, "dd/MM/yyyy", null);
            string type = "pdf";
            LocalReport lr = new LocalReport();
            string path = Path.Combine(Server.MapPath("~/Reports"), "CustomersShipmentTotal.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
                lr.EnableHyperlinks = true;
            }
            else
            {
                return View("Index");
            }
            List<ReportModel> cm = new List<ReportModel>();
            List<TBL_CUSTOMER> tBL_CUSTOMERs = db.TBL_CUSTOMER.Include(x => x.TBL_PAYMENT.Select(o => o.TBL_ACCOUNTS)).Include(s => s.TBL_SHIPMENT).Include(c => c.TBL_DAMAGE).Include(d => d.TBL_CUSTOMERSHARE.Select(u => u.TBL_TRADEORDER)).ToList();

            foreach (TBL_CUSTOMER tBL_CUSTOMER in tBL_CUSTOMERs)
            {
                if (customersList == null || customersList.Contains(int.Parse(tBL_CUSTOMER.ID.ToString())))
                {
                    decimal wsrate = db.TBL_WS.FirstOrDefault().EquationRate.Value;

                    if (tBL_CUSTOMER.TBL_CUSTOMERSHARE.Where(x => x.TBL_TRADEORDER.OrderType_ID == 1 && x.Date.Value.Month == fromdate.Date.Month /*&& x.CreateDate.Date <= todate.Date*/).Count() > 0)
                    {
                        if (tBL_CUSTOMER.TBL_SHIPMENT.Where(c => c.Completed && c.Deleted == false && c.Date.Date >= fromdate.Date && c.Date.Date <= todate.Date).Sum(x => x.TotalAmount).Value > 0)
                        {


                            cm.Add(new ReportModel()
                            {
                                ID = tBL_CUSTOMER.ID.ToString(),
                                Date = DateTime.Now,
                                Data = tBL_CUSTOMER.Customer,
                                Datal = tBL_CUSTOMER.regionCity,
                                Datall = "",
                                Num = tBL_CUSTOMER.TBL_SHIPMENT.Where(c => c.Item_ID == 1 && c.Completed && c.Deleted == false && c.Date.Date >= fromdate.Date && c.Date.Date <= todate.Date).Sum(x => x.ActQuantity).GetValueOrDefault(),
                                Numl = tBL_CUSTOMER.TBL_SHIPMENT.Where(c => c.Item_ID == 2 && c.Completed && c.Deleted == false && c.Date.Date >= fromdate.Date && c.Date.Date <= todate.Date).Sum(x => x.ActQuantity).GetValueOrDefault(),
                                Numll = tBL_CUSTOMER.TBL_SHIPMENT.Where(c => c.Completed && c.Deleted == false && c.Date.Date >= fromdate.Date && c.Date.Date <= todate.Date).Sum(x => x.TotalAmount).Value,
                                Dec = tBL_CUSTOMER.TBL_CUSTOMERSHARE.Where(x => x.TBL_TRADEORDER.OrderType_ID == 1 && x.Date.Value.Month == fromdate.Date.Month && x.Date.Value.Year == fromdate.Date.Year /*&& x.CreateDate.Date <= todate.Date*/).LastOrDefault().QuantityS,
                                Decl = tBL_CUSTOMER.TBL_CUSTOMERSHARE.Where(x => x.TBL_TRADEORDER.OrderType_ID == 1 && x.Date.Value.Month == fromdate.Date.Month && x.Date.Value.Year == fromdate.Date.Year /*&& x.CreateDate.Date <= todate.Date*/).LastOrDefault().QuantityL,
                                Decll = ((tBL_CUSTOMER.TBL_SHIPMENT.Where(c => c.Item_ID == 1 && c.Completed && c.Deleted == false && c.Date.Date >= fromdate.Date && c.Date.Date <= todate.Date).Sum(x => x.Quantity) +
                                    (tBL_CUSTOMER.TBL_SHIPMENT.Where(c => c.Item_ID == 2 && c.Completed && c.Deleted == false && c.Date.Date >= fromdate.Date && c.Date.Date <= todate.Date).Sum(x => x.Quantity) * 2)) / wsrate),
                                Name = "",

                                Numberl = fromdate.ToString("d"),
                                Numberll = todate.ToString("d")

                            });
                        }
                    }
                    else
                    {
                        if (tBL_CUSTOMER.TBL_SHIPMENT.Where(c => c.Completed && c.Deleted == false && c.Date.Date >= fromdate.Date && c.Date.Date <= todate.Date).Sum(x => x.TotalAmount).Value > 0)
                        {
                            cm.Add(new ReportModel()
                            {
                                ID = tBL_CUSTOMER.ID.ToString(),
                                Date = DateTime.Now,
                                Data = tBL_CUSTOMER.Customer,
                                Datal = tBL_CUSTOMER.regionCity,
                                Datall = "",
                                Num = tBL_CUSTOMER.TBL_SHIPMENT.Where(c => c.Item_ID == 1 && c.Completed && c.Deleted == false && c.Date.Date >= fromdate.Date && c.Date.Date <= todate.Date).Sum(x => x.ActQuantity).GetValueOrDefault(),
                                Numl = tBL_CUSTOMER.TBL_SHIPMENT.Where(c => c.Item_ID == 2 && c.Completed && c.Deleted == false && c.Date.Date >= fromdate.Date && c.Date.Date <= todate.Date).Sum(x => x.ActQuantity).GetValueOrDefault(),
                                Numll = tBL_CUSTOMER.TBL_SHIPMENT.Where(c => c.Completed && c.Deleted == false && c.Date.Date >= fromdate.Date && c.Date.Date <= todate.Date).Sum(x => x.TotalAmount).Value,
                                Dec = 0,
                                Decl = 0,
                                Number = ((tBL_CUSTOMER.TBL_SHIPMENT.Where(c => c.Item_ID == 1 && c.Completed && c.Deleted == false && c.Date.Date >= fromdate.Date && c.Date.Date <= todate.Date).Sum(x => x.Quantity) +
                                            (tBL_CUSTOMER.TBL_SHIPMENT.Where(c => c.Item_ID == 2 && c.Completed && c.Deleted == false && c.Date.Date >= fromdate.Date && c.Date.Date <= todate.Date).Sum(x => x.Quantity) * 2)) / wsrate).ToString(),
                                Name = "",
                                Numberl = fromdate.ToString("d"),
                                Numberll = todate.ToString("d")

                            });
                        }
                    }
                }

            }





            ReportDataSource rd = new ReportDataSource("DataSetReport", cm);

            lr.SetBasePermissionsForSandboxAppDomain(AppDomain.CurrentDomain.PermissionSet.Copy());
            //lr.DataSources
            lr.DataSources.Add(rd);
            //lr.SetParameters(new ReportParameter[] {num,name,date,rate,delivery,DeliveryPlace });
            lr.Refresh();
            string reportType = type;
            string mimeType;
            string encoding;
            string fileNameExtension;



            string deviceInfo =

            "<DeviceInfo>" +
            "  <OutputFormat>" + type + "</OutputFormat>" +
            //"  <PageWidth>8.5in</PageWidth>" +
            //"  <PageHeight>11in</PageHeight>" +
            // "  <MarginTop>0.5in</MarginTop>" +
            // "  <MarginLeft>0.5in</MarginLeft>" +
            // "  <MarginRight>0.5in</MarginRight>" +
            // "  <MarginBottom>0.5in</MarginBottom>" +
            "</DeviceInfo>";

            Warning[] warnings;
            string[] streams;
            byte[] renderedBytes;

            renderedBytes = lr.Render(
                reportType,
                deviceInfo,
                out mimeType,
                out encoding,
                out fileNameExtension,
                out streams,
                out warnings);
            return File(renderedBytes, mimeType);
        }
        public ActionResult CustomersShipmentDetails(string from, string to)
        {
            List<int> customersList = TempData["customersList"] as List<int>;
            DateTime fromdate = DateTime.ParseExact(from, "dd/MM/yyyy", null);
            DateTime todate = DateTime.ParseExact(to, "dd/MM/yyyy", null);
            string type = "pdf";
            LocalReport lr = new LocalReport();
            string path = Path.Combine(Server.MapPath("~/Reports"), "CustomersShipmentDetails.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
                lr.EnableHyperlinks = true;
            }
            else
            {
                return View("Index");
            }

            List<ReportModel> cm = new List<ReportModel>();

            var shipments = db.TBL_SHIPMENT
                .Include(s => s.TBL_CUSTOMER)
                .Where(c => c.Completed && c.Deleted == false && DbFunctions.TruncateTime(c.Date) >= fromdate.Date && DbFunctions.TruncateTime(c.Date) <= todate.Date)
                .ToList();

            if (customersList != null && customersList.Count > 0)
            {
                shipments = shipments.Where(s => customersList.Contains((int)s.Customer_ID)).ToList();
            }

            foreach (var shipment in shipments.OrderBy(s => s.Date).ThenBy(s => s.ID))
            {
                cm.Add(new ReportModel()
                {
                    ID = shipment.Customer_ID.ToString(),
                    Data = shipment.TBL_CUSTOMER?.Customer ?? "",
                    Datal = shipment.TBL_CUSTOMER?.regionCity ?? "",
                    Datall = shipment.ID.ToString(),
                    Name = shipment.Invoice_ID?.ToString() ?? "",
                    Num = shipment.Item_ID == 1 ? shipment.ActQuantity.GetValueOrDefault() : 0,
                    Numl = shipment.Item_ID == 2 ? shipment.ActQuantity.GetValueOrDefault() : 0,
                    Numll = shipment.TotalAmount.GetValueOrDefault(),
                    Numberl = shipment.Date.ToString("yyyy/MM/dd"),
                    Numberll = todate.ToString("yyyy/MM/dd"),
                    Date = shipment.Date,
                    Dec = 0,
                    Decl = 0,
                    Decll = 0,
                    Number = fromdate.ToString("yyyy/MM/dd")
                });
            }

            ReportDataSource rd = new ReportDataSource("DataSetReport", cm);
            lr.SetBasePermissionsForSandboxAppDomain(AppDomain.CurrentDomain.PermissionSet.Copy());
            //lr.DataSources
            lr.DataSources.Add(rd);
            //lr.SetParameters(new ReportParameter[] {num,name,date,rate,delivery,DeliveryPlace });
            lr.Refresh();
            string reportType = type;
            string mimeType;
            string encoding;
            string fileNameExtension;
            string deviceInfo =
            "<DeviceInfo>" +
            "  <OutputFormat>" + type + "</OutputFormat>" +
            //"  <PageWidth>8.5in</PageWidth>" +
            //"  <PageHeight>11in</PageHeight>" +
            // "  <MarginTop>0.5in</MarginTop>" +
            // "  <MarginLeft>0.5in</MarginLeft>" +
            // "  <MarginRight>0.5in</MarginRight>" +
            // "  <MarginBottom>0.5in</MarginBottom>" +
            "</DeviceInfo>";
            Warning[] warnings;
            string[] streams;
            byte[] renderedBytes;
            renderedBytes = lr.Render(
                reportType,
                deviceInfo,
                out mimeType,
                out encoding,
                out fileNameExtension,
                out streams,
                out warnings);
            return File(renderedBytes, mimeType);
        }
        // 09
        public ActionResult GazIncomeTotal(string from, string to)
        {
            //List<int> customersList = TempData["customersList"] as List<int>;
            DateTime fromdate = DateTime.ParseExact(from, "dd/MM/yyyy", null);
            DateTime todate = DateTime.ParseExact(to, "dd/MM/yyyy", null);
            string type = "pdf";
            LocalReport lr = new LocalReport();
            string path = Path.Combine(Server.MapPath("~/Reports"), "GazIncomeTotal.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
                lr.EnableHyperlinks = true;
            }
            else
            {
                return View("Index");
            }
            List<ReportModel> cm = new List<ReportModel>();
            List<TBL_INCOMINGGAS> tBL_INCOMINGGAs = db.TBL_INCOMINGGAS.Where(x => DbFunctions.TruncateTime(x.CreateDate) >= fromdate.Date && DbFunctions.TruncateTime(x.CreateDate) <= todate.Date).ToList();

            foreach (TBL_INCOMINGGAS tBL_INCOMINGGAS in tBL_INCOMINGGAs)
            {

                cm.Add(new ReportModel()
                {
                    ID = tBL_INCOMINGGAS.ID.ToString(),
                    Date = tBL_INCOMINGGAS.CreateDate.Date,
                    Num = tBL_INCOMINGGAS.Quantity,
                    Numl = tBL_INCOMINGGAS.Total.GetValueOrDefault(),
                    Numberl = fromdate.ToString("d"),
                    Numberll = todate.ToString("d")

                });

            }





            ReportDataSource rd = new ReportDataSource("DataSetReport", cm);

            lr.SetBasePermissionsForSandboxAppDomain(AppDomain.CurrentDomain.PermissionSet.Copy());
            //lr.DataSources
            lr.DataSources.Add(rd);
            //lr.SetParameters(new ReportParameter[] {num,name,date,rate,delivery,DeliveryPlace });
            lr.Refresh();
            string reportType = type;
            string mimeType;
            string encoding;
            string fileNameExtension;



            string deviceInfo =

            "<DeviceInfo>" +
            "  <OutputFormat>" + type + "</OutputFormat>" +
            //"  <PageWidth>8.5in</PageWidth>" +
            //"  <PageHeight>11in</PageHeight>" +
            // "  <MarginTop>0.5in</MarginTop>" +
            // "  <MarginLeft>0.5in</MarginLeft>" +
            // "  <MarginRight>0.5in</MarginRight>" +
            // "  <MarginBottom>0.5in</MarginBottom>" +
            "</DeviceInfo>";

            Warning[] warnings;
            string[] streams;
            byte[] renderedBytes;

            renderedBytes = lr.Render(
                reportType,
                deviceInfo,
                out mimeType,
                out encoding,
                out fileNameExtension,
                out streams,
                out warnings);
            return File(renderedBytes, mimeType);
        }

        //10
        public ActionResult GazIncomeDetails(string from, string to)
        {
            //List<int> customersList = TempData["customersList"] as List<int>;
            DateTime fromdate = DateTime.ParseExact(from, "dd/MM/yyyy", null);
            DateTime todate = DateTime.ParseExact(to, "dd/MM/yyyy", null);
            string type = "pdf";
            LocalReport lr = new LocalReport();
            string path = Path.Combine(Server.MapPath("~/Reports"), "GazIncomeDetails.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
                lr.EnableHyperlinks = true;
            }
            else
            {
                return View("Index");
            }
            List<ReportModel> cm = new List<ReportModel>();
            List<TBL_INCOMINGGAS> tBL_INCOMINGGAs = db.TBL_INCOMINGGAS.Where(x => DbFunctions.TruncateTime(x.CreateDate) >= fromdate.Date && DbFunctions.TruncateTime(x.CreateDate) <= todate.Date).ToList();

            foreach (TBL_INCOMINGGAS tBL_INCOMINGGAS in tBL_INCOMINGGAs)
            {

                cm.Add(new ReportModel()
                {
                    ID = tBL_INCOMINGGAS.ID.ToString(),
                    Date = tBL_INCOMINGGAS.CreateDate.Date,
                    Data = tBL_INCOMINGGAS.ShipmentNumber.ToString(),
                    Datal = tBL_INCOMINGGAS.InvoiceNumber.ToString(),
                    Num = tBL_INCOMINGGAS.Quantity,
                    Numl = tBL_INCOMINGGAS.Total.GetValueOrDefault(),
                    Numberl = fromdate.ToString("d"),
                    Numberll = todate.ToString("d"),
                    Name = tBL_INCOMINGGAS.Name,

                });

            }

            ReportDataSource rd = new ReportDataSource("DataSetReport", cm);

            lr.SetBasePermissionsForSandboxAppDomain(AppDomain.CurrentDomain.PermissionSet.Copy());
            //lr.DataSources
            lr.DataSources.Add(rd);
            //lr.SetParameters(new ReportParameter[] {num,name,date,rate,delivery,DeliveryPlace });
            lr.Refresh();
            string reportType = type;
            string mimeType;
            string encoding;
            string fileNameExtension;



            string deviceInfo =

            "<DeviceInfo>" +
            "  <OutputFormat>" + type + "</OutputFormat>" +
            //"  <PageWidth>8.5in</PageWidth>" +
            //"  <PageHeight>11in</PageHeight>" +
            // "  <MarginTop>0.5in</MarginTop>" +
            // "  <MarginLeft>0.5in</MarginLeft>" +
            // "  <MarginRight>0.5in</MarginRight>" +
            // "  <MarginBottom>0.5in</MarginBottom>" +
            "</DeviceInfo>";

            Warning[] warnings;
            string[] streams;
            byte[] renderedBytes;

            renderedBytes = lr.Render(
                reportType,
                deviceInfo,
                out mimeType,
                out encoding,
                out fileNameExtension,
                out streams,
                out warnings);
            return File(renderedBytes, mimeType);
        }

        //11
        public ActionResult CustomerAccountDetails(string from, string to)
        {
            List<int> customersList = TempData["customersList"] as List<int>;
            DateTime fromdate = DateTime.ParseExact(from, "dd/MM/yyyy", null);
            DateTime todate = DateTime.ParseExact(to, "dd/MM/yyyy", null);
            string type = "pdf";
            LocalReport lr = new LocalReport();
            string path = Path.Combine(Server.MapPath("~/Reports"), "CustomerAccountDetails.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
                lr.EnableHyperlinks = true;
            }
            else
            {
                return View("Index");
            }
            List<ReportModel> cm = new List<ReportModel>();
            List<TBL_CUSTOMER> tBL_CUSTOMERs = db.TBL_CUSTOMER.Where(x => x.ID != 10001).Include(x => x.TBL_CUSTOMERTRANSACTION).ToList();
            foreach (TBL_CUSTOMER _CUSTOMER in tBL_CUSTOMERs)
            {
                List<TBL_CUSTOMERTRANSACTION> tBL_CUSTOMERTRANSACTIONs = _CUSTOMER.TBL_CUSTOMERTRANSACTION
                    .Where(x => x.Date >= fromdate.Date
                && x.Date <= todate.Date).OrderBy(x => x.ID).ToList();
                if (tBL_CUSTOMERTRANSACTIONs.Count() == 0)
                {
                    continue;
                }
                string creditb = tBL_CUSTOMERTRANSACTIONs.FirstOrDefault().QBefore.ToString();
                string credita = tBL_CUSTOMERTRANSACTIONs.LastOrDefault().QAfter.ToString();

                foreach (TBL_CUSTOMERTRANSACTION tBL_CUSTOMERTRANSACTION in tBL_CUSTOMERTRANSACTIONs)
                {
                    if (customersList == null || customersList.Contains(int.Parse(tBL_CUSTOMERTRANSACTION.Customer_ID.ToString())))
                    {
                        if (tBL_CUSTOMERTRANSACTION.ActionType)
                        {
                            cm.Add(new ReportModel()
                            {
                                ID = tBL_CUSTOMERTRANSACTION.ID.ToString(),
                                Date = tBL_CUSTOMERTRANSACTION.Date,
                                Data = tBL_CUSTOMERTRANSACTION.Note,
                                Datal = tBL_CUSTOMERTRANSACTION.TBL_CUSTOMER.Customer.ToString(),
                                Datall = tBL_CUSTOMERTRANSACTION.TBL_CUSTOMER.regionCity.ToString(),
                                Dec = tBL_CUSTOMERTRANSACTION.Quantity,
                                Decl = 0,
                                Name = creditb,
                                Number = credita,
                                Num = tBL_CUSTOMERTRANSACTION.Customer_ID,
                                Numberl = fromdate.ToString("d"),
                                Numberll = todate.ToString("d")

                            });
                        }
                        else
                        {
                            cm.Add(new ReportModel()
                            {
                                ID = tBL_CUSTOMERTRANSACTION.ID.ToString(),
                                Date = tBL_CUSTOMERTRANSACTION.CreateDate,
                                Data = tBL_CUSTOMERTRANSACTION.Note,
                                Datal = tBL_CUSTOMERTRANSACTION.TBL_CUSTOMER.Customer.ToString(),
                                Datall = tBL_CUSTOMERTRANSACTION.TBL_CUSTOMER.regionCity.ToString(),
                                Decl = tBL_CUSTOMERTRANSACTION.Quantity,
                                Dec = 0,
                                Name = creditb,
                                Number = credita,
                                Num = tBL_CUSTOMERTRANSACTION.Customer_ID,
                                Numberl = fromdate.ToString("d"),
                                Numberll = todate.ToString("d")

                            });
                        }
                    }
                }
            }
            ReportDataSource rd = new ReportDataSource("DataSetReport", cm);

            lr.SetBasePermissionsForSandboxAppDomain(AppDomain.CurrentDomain.PermissionSet.Copy());
            //lr.DataSources
            lr.DataSources.Add(rd);
            //lr.SetParameters(new ReportParameter[] {num,name,date,rate,delivery,DeliveryPlace });
            lr.Refresh();
            string reportType = type;
            string mimeType;
            string encoding;
            string fileNameExtension;
            string deviceInfo =

            "<DeviceInfo>" +
            "  <OutputFormat>" + type + "</OutputFormat>" +
            //"  <PageWidth>8.5in</PageWidth>" +
            //"  <PageHeight>11in</PageHeight>" +
            // "  <MarginTop>0.5in</MarginTop>" +
            // "  <MarginLeft>0.5in</MarginLeft>" +
            // "  <MarginRight>0.5in</MarginRight>" +
            // "  <MarginBottom>0.5in</MarginBottom>" +
            "</DeviceInfo>";

            Warning[] warnings;
            string[] streams;
            byte[] renderedBytes;

            renderedBytes = lr.Render(
                reportType,
                deviceInfo,
                out mimeType,
                out encoding,
                out fileNameExtension,
                out streams,
                out warnings);
            return File(renderedBytes, mimeType);
        }
        public ActionResult CustomerAccountDetailsNew(string from, string to)
        {
            List<int> customersList = TempData["customersList"] as List<int>;
            DateTime fromdate = DateTime.ParseExact(from, "dd/MM/yyyy", null);
            DateTime todate = DateTime.ParseExact(to, "dd/MM/yyyy", null);
            string type = "pdf";
            LocalReport lr = new LocalReport();
            string path = Path.Combine(Server.MapPath("~/Reports"), "CustomerAccountDetails.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
                lr.EnableHyperlinks = true;
            }
            else
            {
                return View("Index");
            }
            List<ReportModel> cm = new List<ReportModel>();
            var tBL_CUSTOMERs = db.TBL_CUSTOMER.Include(x => x.TBL_PAYMENT).Include(x => x.TBL_CUSTOMERTRANSACTION).Include(x => x.TBL_SHIPMENT);
            foreach (TBL_CUSTOMER _CUSTOMER in tBL_CUSTOMERs)
            {
                if (customersList == null || customersList.Contains(int.Parse(_CUSTOMER.ID.ToString())))
                {
                    List<TBL_CUSTOMERTRANSACTION> tBL_CUSTOMERTRANSACTIONs = _CUSTOMER.TBL_CUSTOMERTRANSACTION
                    .Where(x => x.Date >= fromdate.Date
                    && x.Date <= todate.Date).OrderBy(x => x.ID).ToList();
                    if (tBL_CUSTOMERTRANSACTIONs.Count() == 0)
                    {
                        continue;
                    }
                    string creditb = tBL_CUSTOMERTRANSACTIONs.FirstOrDefault().QBefore.ToString();
                    string credita = tBL_CUSTOMERTRANSACTIONs.LastOrDefault().QAfter.ToString();
                    foreach (TBL_PAYMENT tBL_PAYMENT in _CUSTOMER.TBL_PAYMENT.Where(x => x.Date.Date >= fromdate.Date
                        && x.Date.Date <= todate.Date && x.Deleted == false))
                    {
                        cm.Add(new ReportModel()
                        {
                            ID = tBL_PAYMENT.ID.ToString(),
                            Date = tBL_PAYMENT.CreateDate,
                            Data = _CUSTOMER.Customer + "  إيداع على حساب  " + tBL_PAYMENT.TBL_ACCOUNTS.Account,
                            Datal = _CUSTOMER.Customer.ToString(),
                            Datall = _CUSTOMER.regionCity.ToString(),
                            Dec = tBL_PAYMENT.Amount,
                            Decl = 0,
                            Num = _CUSTOMER.ID,
                            Numl = 0,
                            Name = creditb,
                            Number = credita,
                            Numberl = fromdate.ToString("d"),
                            Numberll = todate.ToString("d")

                        });
                    }
                    foreach (TBL_SHIPMENT tBL_SHIPMENT in _CUSTOMER.TBL_SHIPMENT.Where(x => x.CreateDate.Date >= fromdate.Date
                    && x.CreateDate.Date <= todate.Date && x.Deleted == false && x.Completed == true))
                    {
                        cm.Add(new ReportModel()
                        {
                            ID = tBL_SHIPMENT.ID.ToString(),
                            Date = tBL_SHIPMENT.CreateDate,
                            Data = _CUSTOMER.Customer + "  إذن شحن   " + tBL_SHIPMENT.TBL_ITEMS.Item,
                            Datal = _CUSTOMER.Customer.ToString(),
                            Datall = _CUSTOMER.regionCity.ToString(),
                            Decl = tBL_SHIPMENT.TotalAmount.Value,
                            Dec = 0,
                            Num = _CUSTOMER.ID,
                            Numl = 0,
                            Name = creditb,
                            Number = credita,
                            Numberl = fromdate.ToString("d"),
                            Numberll = todate.ToString("d")

                        });
                    }
                }
            }
            ReportDataSource rd = new ReportDataSource("DataSetReport", cm);

            lr.SetBasePermissionsForSandboxAppDomain(AppDomain.CurrentDomain.PermissionSet.Copy());
            //lr.DataSources
            lr.DataSources.Add(rd);
            //lr.SetParameters(new ReportParameter[] {num,name,date,rate,delivery,DeliveryPlace });
            lr.Refresh();
            string reportType = type;
            string mimeType;
            string encoding;
            string fileNameExtension;
            string deviceInfo =

            "<DeviceInfo>" +
            "  <OutputFormat>" + type + "</OutputFormat>" +
            //"  <PageWidth>8.5in</PageWidth>" +
            //"  <PageHeight>11in</PageHeight>" +
            // "  <MarginTop>0.5in</MarginTop>" +
            // "  <MarginLeft>0.5in</MarginLeft>" +
            // "  <MarginRight>0.5in</MarginRight>" +
            // "  <MarginBottom>0.5in</MarginBottom>" +
            "</DeviceInfo>";

            Warning[] warnings;
            string[] streams;
            byte[] renderedBytes;

            renderedBytes = lr.Render(
                reportType,
                deviceInfo,
                out mimeType,
                out encoding,
                out fileNameExtension,
                out streams,
                out warnings);
            return File(renderedBytes, mimeType);

        }
        //12
        public ActionResult CustomerAccountTotal(string from, string to)
        {
            List<int> customersList = TempData["customersList"] as List<int>;
            DateTime fromdate = DateTime.ParseExact(from, "dd/MM/yyyy", null);
            DateTime todate = DateTime.ParseExact(to, "dd/MM/yyyy", null);
            string type = "pdf";
            LocalReport lr = new LocalReport();
            string path = Path.Combine(Server.MapPath("~/Reports"), "CustomerAccountTotal.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
                lr.EnableHyperlinks = true;
            }
            else
            {
                return View("Index");
            }
            List<ReportModel> cm = new List<ReportModel>();
            List<TBL_CUSTOMERTRANSACTION> tBL_CUSTOMERTRANSACTIONs = db.TBL_CUSTOMERTRANSACTION
                .Where(x => DbFunctions.TruncateTime(x.CreateDate) >= fromdate.Date && DbFunctions.TruncateTime(x.CreateDate) <= todate.Date)
                .Include(x => x.TBL_CUSTOMER).ToList();
            var creditb = tBL_CUSTOMERTRANSACTIONs.FirstOrDefault().QBefore;
            var credita = tBL_CUSTOMERTRANSACTIONs.LastOrDefault().QAfter;

            foreach (TBL_CUSTOMERTRANSACTION tBL_CUSTOMERTRANSACTION in tBL_CUSTOMERTRANSACTIONs)
            {
                if (customersList == null || customersList.Contains(int.Parse(tBL_CUSTOMERTRANSACTION.Customer_ID.ToString())))
                {
                    if (tBL_CUSTOMERTRANSACTION.ActionType)
                    {
                        cm.Add(new ReportModel()
                        {
                            ID = tBL_CUSTOMERTRANSACTION.ID.ToString(),
                            Date = tBL_CUSTOMERTRANSACTION.CreateDate,
                            Data = tBL_CUSTOMERTRANSACTION.Customer_ID.ToString(),
                            Datal = tBL_CUSTOMERTRANSACTION.TBL_CUSTOMER.Customer.ToString(),
                            Datall = tBL_CUSTOMERTRANSACTION.TBL_CUSTOMER.regionCity.ToString(),
                            Dec = tBL_CUSTOMERTRANSACTION.Quantity,
                            Decl = 0,
                            Num = creditb,
                            Numl = credita,

                            Numberl = fromdate.ToString("d"),
                            Numberll = todate.ToString("d")

                        });
                    }
                    else
                    {
                        cm.Add(new ReportModel()
                        {
                            ID = tBL_CUSTOMERTRANSACTION.ID.ToString(),
                            Date = tBL_CUSTOMERTRANSACTION.CreateDate,
                            Data = tBL_CUSTOMERTRANSACTION.Customer_ID.ToString(),
                            Datal = tBL_CUSTOMERTRANSACTION.TBL_CUSTOMER.Customer.ToString(),
                            Datall = tBL_CUSTOMERTRANSACTION.TBL_CUSTOMER.regionCity.ToString(),
                            Decl = tBL_CUSTOMERTRANSACTION.Quantity,
                            Dec = 0,
                            Num = creditb,
                            Numl = credita,

                            Numberl = fromdate.ToString("d"),
                            Numberll = todate.ToString("d")

                        });
                    }
                }
            }
            ReportDataSource rd = new ReportDataSource("DataSetReport", cm);

            lr.SetBasePermissionsForSandboxAppDomain(AppDomain.CurrentDomain.PermissionSet.Copy());
            //lr.DataSources
            lr.DataSources.Add(rd);
            //lr.SetParameters(new ReportParameter[] {num,name,date,rate,delivery,DeliveryPlace });
            lr.Refresh();
            string reportType = type;
            string mimeType;
            string encoding;
            string fileNameExtension;
            string deviceInfo =

            "<DeviceInfo>" +
            "  <OutputFormat>" + type + "</OutputFormat>" +
            //"  <PageWidth>8.5in</PageWidth>" +
            //"  <PageHeight>11in</PageHeight>" +
            // "  <MarginTop>0.5in</MarginTop>" +
            // "  <MarginLeft>0.5in</MarginLeft>" +
            // "  <MarginRight>0.5in</MarginRight>" +
            // "  <MarginBottom>0.5in</MarginBottom>" +
            "</DeviceInfo>";

            Warning[] warnings;
            string[] streams;
            byte[] renderedBytes;

            renderedBytes = lr.Render(
                reportType,
                deviceInfo,
                out mimeType,
                out encoding,
                out fileNameExtension,
                out streams,
                out warnings);
            return File(renderedBytes, mimeType);
        }
        public ActionResult CustomerAccountTotalNew(string from, string to, string type)
        {
            List<int> customersList = TempData["customersList"] as List<int>;
            DateTime fromdate = DateTime.ParseExact(from, "dd/MM/yyyy", null);
            DateTime todate = DateTime.ParseExact(to, "dd/MM/yyyy", null);
            //string type = "pdf";
            LocalReport lr = new LocalReport();
            string path = Path.Combine(Server.MapPath("~/Reports"), "CustomerAccountTotal.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
                lr.EnableHyperlinks = true;
            }
            else
            {
                return View("Index");
            }
            List<ReportModel> cm = new List<ReportModel>();
            List<TBL_CUSTOMERTRANSACTION> tBL_CUSTOMERTRANSACTIONs = db.TBL_CUSTOMERTRANSACTION
                .Where(x => DbFunctions.TruncateTime(x.CreateDate) >= fromdate.Date && DbFunctions.TruncateTime(x.CreateDate) <= todate.Date)
                .Include(x => x.TBL_CUSTOMER).ToList();
            var _customers = db.TBL_CUSTOMER.Where(x => x.ID != 10001).Include(x => x.TBL_PAYMENT).Include(x => x.TBL_CUSTOMERTRANSACTION).Include(x => x.TBL_SHIPMENT);

            foreach (TBL_CUSTOMER tBL_CUSTOMER in _customers)
            {


                if (customersList == null || customersList.Contains(int.Parse(tBL_CUSTOMER.ID.ToString())))
                {
                    if (tBL_CUSTOMER.TBL_CUSTOMERTRANSACTION.
                    Where(x => x.Date.Date >= fromdate.Date
                    && x.Date.Date <= todate.Date).Count() == 0) { continue; }
                    var creditb = tBL_CUSTOMER.TBL_CUSTOMERTRANSACTION.
                    Where(x => x.Date.Date >= fromdate.Date
                    && x.Date.Date <= todate.Date).OrderBy(x => x.ID).FirstOrDefault().QBefore;
                    //var testtt = tBL_CUSTOMER.TBL_CUSTOMERTRANSACTION.
                    //Where(x => x.CreateDate.Date >= fromdate.Date
                    //&& x.CreateDate.Date <= todate.Date).OrderBy(x => x.ID).ToList();
                    //tBL_CUSTOMERTRANSACTIONs.FirstOrDefault().QBefore.ToString();
                    var credita = tBL_CUSTOMER.TBL_CUSTOMERTRANSACTION.
                        Where(x => x.Date.Date >= fromdate.Date
                        && x.Date.Date <= todate.Date).OrderBy(x => x.ID).LastOrDefault().QAfter;
                    //tBL_CUSTOMERTRANSACTIONs.LastOrDefault().QAfter.ToString();
                    foreach (TBL_PAYMENT tBL_PAYMENT in tBL_CUSTOMER.TBL_PAYMENT.Where(x => x.Date.Date >= fromdate.Date
                    && x.Date.Date <= todate.Date && x.Deleted == false))
                    {
                        cm.Add(new ReportModel()
                        {
                            ID = tBL_PAYMENT.ID.ToString(),
                            Date = tBL_PAYMENT.CreateDate,
                            Data = tBL_CUSTOMER.ID.ToString(),
                            Datal = tBL_CUSTOMER.Customer.ToString(),
                            Datall = tBL_CUSTOMER.regionCity.ToString(),
                            Dec = tBL_PAYMENT.Amount,
                            Decl = 0,
                            Num = 0,
                            Numl = 0,
                            Numberl = fromdate.ToString("d"),
                            Numberll = todate.ToString("d")

                        });
                    }
                    foreach (TBL_SHIPMENT tBL_SHIPMENT in tBL_CUSTOMER.TBL_SHIPMENT.Where(x => x.CreateDate.Date >= fromdate.Date
                    && x.CreateDate.Date <= todate.Date && x.Deleted == false && x.Completed == true))
                    {
                        cm.Add(new ReportModel()
                        {
                            ID = tBL_SHIPMENT.ID.ToString(),
                            Date = tBL_SHIPMENT.CreateDate,
                            Data = tBL_CUSTOMER.ID.ToString(),
                            Datal = tBL_CUSTOMER.Customer.ToString(),
                            Datall = tBL_CUSTOMER.regionCity.ToString(),
                            Decl = tBL_SHIPMENT.TotalAmount.Value,
                            Dec = 0,
                            Num = 0,
                            Numl = 0,
                            Numberl = fromdate.ToString("d"),
                            Numberll = todate.ToString("d")

                        });
                    }
                    if (cm.Where(x => x.Data == tBL_CUSTOMER.ID.ToString()).Count() > 0)
                    {
                        cm.Where(x => x.Data == tBL_CUSTOMER.ID.ToString()).FirstOrDefault().Num = creditb;
                        cm.Where(x => x.Data == tBL_CUSTOMER.ID.ToString()).FirstOrDefault().Numl = credita;
                    }
                    //else
                    //{
                    //    cm.Add(new ReportModel()
                    //    {
                    //        ID = "",
                    //        Date = DateTime.Now,
                    //        Data = tBL_CUSTOMER.ID.ToString(),
                    //        Datal = tBL_CUSTOMER.Customer.ToString(),
                    //        Datall = tBL_CUSTOMER.regionCity.ToString(),
                    //        Decl = 0,
                    //        Dec = 0,
                    //        Num = creditb,
                    //        Numl = credita,

                    //        Numberl = fromdate.ToString("d"),
                    //        Numberll = todate.ToString("d")

                    //    });
                    //}
                    //if (tBL_CUSTOMERTRANSACTION.ActionType)
                    //{
                    //    cm.Add(new ReportModel()
                    //    {
                    //        ID = tBL_CUSTOMERTRANSACTION.ID.ToString(),
                    //        Date = tBL_CUSTOMERTRANSACTION.CreateDate,
                    //        Data = tBL_CUSTOMER.ID.ToString(),
                    //        Datal = tBL_CUSTOMER.Customer.ToString(),
                    //        Datall = tBL_CUSTOMER.regionCity.ToString(),
                    //        Dec = tBL_CUSTOMERTRANSACTION.Quantity,
                    //        Decl = 0,
                    //        Name = creditb,
                    //        Number = credita,

                    //        Numberl = fromdate.ToString("d"),
                    //        Numberll = todate.ToString("d")

                    //    });
                    //}
                    //else
                    //{
                    //    cm.Add(new ReportModel()
                    //    {
                    //        ID = tBL_CUSTOMERTRANSACTION.ID.ToString(),
                    //        Date = tBL_CUSTOMERTRANSACTION.CreateDate,
                    //        Data = tBL_CUSTOMERTRANSACTION.Customer_ID.ToString(),
                    //        Datal = tBL_CUSTOMERTRANSACTION.TBL_CUSTOMER.Customer.ToString(),
                    //        Datall = tBL_CUSTOMERTRANSACTION.TBL_CUSTOMER.regionCity.ToString(),
                    //        Decl = tBL_CUSTOMERTRANSACTION.Quantity,
                    //        Dec = 0,
                    //        Name = creditb,
                    //        Number = credita,

                    //        Numberl = fromdate.ToString("d"),
                    //        Numberll = todate.ToString("d")

                    //    });
                    //}

                }
            }
            var test = cm.Sum(x => x.Num);
            var testr = cm.Sum(x => x.Numl);
            var testrr = cm.Sum(x => x.Decl);

            ReportDataSource rd = new ReportDataSource("DataSetReport", cm);

            lr.SetBasePermissionsForSandboxAppDomain(AppDomain.CurrentDomain.PermissionSet.Copy());
            //lr.DataSources
            lr.DataSources.Add(rd);
            //lr.SetParameters(new ReportParameter[] {num,name,date,rate,delivery,DeliveryPlace });
            lr.Refresh();
            string reportType = type;
            string mimeType;
            string encoding;
            string fileNameExtension;
            string deviceInfo =

            "<DeviceInfo>" +
            "  <OutputFormat>" + type + "</OutputFormat>" +
            //"  <PageWidth>8.5in</PageWidth>" +
            //"  <PageHeight>11in</PageHeight>" +
            // "  <MarginTop>0.5in</MarginTop>" +
            // "  <MarginLeft>0.5in</MarginLeft>" +
            // "  <MarginRight>0.5in</MarginRight>" +
            // "  <MarginBottom>0.5in</MarginBottom>" +
            "</DeviceInfo>";

            Warning[] warnings;
            string[] streams;
            byte[] renderedBytes;

            renderedBytes = lr.Render(
                reportType,
                deviceInfo,
                out mimeType,
                out encoding,
                out fileNameExtension,
                out streams,
                out warnings);
            return File(renderedBytes, mimeType);
        }


        public ActionResult CustomersPayment(string from, string to, string type)
        {
            DateTime fromdate = DateTime.ParseExact(from, "dd/MM/yyyy", null);
            DateTime todate = DateTime.ParseExact(to, "dd/MM/yyyy", null);
            //string type = "pdf";
            LocalReport lr = new LocalReport();
            string path = Path.Combine(Server.MapPath("~/Reports"), "CustomersPayment.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
                lr.EnableHyperlinks = true;
            }
            else
            {
                return View("Index");
            }
            List<ReportModel> cm = new List<ReportModel>();
            List<TBL_PAYMENT> tBL_PAYMENTs = db.TBL_PAYMENT.Where(x => DbFunctions.TruncateTime(x.Date) >= fromdate.Date && DbFunctions.TruncateTime(x.Date) <= todate.Date && !x.Deleted).ToList();
            foreach (TBL_PAYMENT tBL_PAYMENT in tBL_PAYMENTs)
            {
                cm.Add(new ReportModel()
                {
                    ID = tBL_PAYMENT.ID.ToString(),
                    Date = tBL_PAYMENT.Date,
                    Data = tBL_PAYMENT.Customer_ID.ToString(),
                    Datal = tBL_PAYMENT.TBL_CUSTOMER.Customer,
                    Datall = tBL_PAYMENT.TBL_CUSTOMER.regionCity,
                    Num = tBL_PAYMENT.Amount,
                    Number = tBL_PAYMENT.TBL_ACCOUNTS.Account,
                    Numberl = fromdate.ToString("d"),
                    Numberll = todate.ToString("d")

                });

            }

            ReportDataSource rd = new ReportDataSource("DataSetReport", cm);

            lr.SetBasePermissionsForSandboxAppDomain(AppDomain.CurrentDomain.PermissionSet.Copy());
            //lr.DataSources
            lr.DataSources.Add(rd);
            //lr.SetParameters(new ReportParameter[] {num,name,date,rate,delivery,DeliveryPlace });
            lr.Refresh();
            string reportType = type;
            string mimeType;
            string encoding;
            string fileNameExtension;



            string deviceInfo =

            "<DeviceInfo>" +
            "  <OutputFormat>" + type + "</OutputFormat>" +
            //"  <PageWidth>8.5in</PageWidth>" +
            //"  <PageHeight>11in</PageHeight>" +
            // "  <MarginTop>0.5in</MarginTop>" +
            // "  <MarginLeft>0.5in</MarginLeft>" +
            // "  <MarginRight>0.5in</MarginRight>" +
            // "  <MarginBottom>0.5in</MarginBottom>" +
            "</DeviceInfo>";

            Warning[] warnings;
            string[] streams;
            byte[] renderedBytes;

            renderedBytes = lr.Render(
                reportType,
                deviceInfo,
                out mimeType,
                out encoding,
                out fileNameExtension,
                out streams,
                out warnings);
            return File(renderedBytes, mimeType);
        }

        public ActionResult CustomersTaxNew(string from, string to, int tType)
        {
            List<int> customersList = TempData["customersList"] as List<int>;
            DateTime fromdate = DateTime.ParseExact(from, "dd/MM/yyyy", null);
            DateTime todate = DateTime.ParseExact(to, "dd/MM/yyyy", null);
            string type = "pdf";
            LocalReport lr = new LocalReport();
            string path = Path.Combine(Server.MapPath("~/Reports"), "CustomersTax.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
                lr.EnableHyperlinks = true;
            }
            else
            {
                return View("Index");
            }
            List<ReportModel> cm = new List<ReportModel>();
            //var tBL_EXTRATOTALs = db.TBL_EXTRATOTAL.Where(x => DbFunctions.TruncateTime(x.CreateDate) >= fromdate.Date 
            //&& DbFunctions.TruncateTime(x.CreateDate) <= todate.Date
            //&& x.ExtraFeesType_ID == tType).GroupBy(x=>x.Customer_ID).ToList();

            List<TBL_CUSTOMER> tBL_CUSTOMERs = db.TBL_CUSTOMER.Include(x => x.TBL_EXTRATOTAL).Include(x => x.TBL_INVOICES).ToList();
            foreach (TBL_CUSTOMER tBL_CUSTOMER in tBL_CUSTOMERs)
            {
                if (customersList == null || customersList.Contains(int.Parse(tBL_CUSTOMER.ID.ToString())))
                {
                    string typename = db.TBL_EXTRAFEES.Where(x => x.ExtraFeesType_ID == tType).FirstOrDefault().ExtraFees;
                    List<TBL_EXTRATOTAL> tBL_EXTRATOTALs = tBL_CUSTOMER.TBL_EXTRATOTAL.Where(x => x.ExtraFeesType_ID == tType && x.TBL_INVOICES.Deleted == false).ToList();
                    //if (tBL_EXTRATOTALs.Where(x => x.CreateDate.Date >= fromdate.Date
                    //         && x.CreateDate.Date <= todate.Date).Sum(x => x.Total) != 0)
                    if (tBL_CUSTOMER.TBL_SHIPMENT.Where(x => x.CreateDate.Date >= fromdate.Date
                                  && x.CreateDate.Date <= todate.Date).Count() > 0
                                  && db.TBL_EXTRAFEES.Where(x => x.CustomerType_ID == tBL_CUSTOMER.Type_ID
                                  && x.ExtraFeesType_ID == tType).Count() > 0)
                    {
                        var priceSQ = db.TBL_EXTRAFEES.Where(x => x.ExtraFeesType_ID == tType && x.Item_ID == 1 && x.CustomerType_ID == tBL_CUSTOMER.Type_ID).FirstOrDefault()?.Amount ?? 0;
                        var itemSQ = tBL_CUSTOMER.TBL_SHIPMENT.Where(x => x.CreateDate.Date >= fromdate.Date
                                  && x.CreateDate.Date <= todate.Date && x.Item_ID == 1 && x.Completed && x.Deleted == false).Sum(x => (decimal?)x.ActQuantity) ?? 0;
                        var priceLQ = db.TBL_EXTRAFEES.Where(x => x.ExtraFeesType_ID == tType && x.Item_ID == 2 && x.CustomerType_ID == tBL_CUSTOMER.Type_ID).FirstOrDefault()?.Amount ?? 0;
                        var itemLQ = tBL_CUSTOMER.TBL_SHIPMENT.Where(x => x.CreateDate.Date >= fromdate.Date
                                  && x.CreateDate.Date <= todate.Date && x.Item_ID == 2 && x.Completed && x.Deleted == false).Sum(x => (decimal?)x.ActQuantity) ?? 0;
                        var total = (itemSQ * priceSQ) + (itemLQ * priceLQ);
                        cm.Add(new ReportModel()
                        {
                            ID = tBL_CUSTOMER.ID.ToString(),
                            Date = DateTime.Now,
                            Data = "إجمالى " + typename + " للمتعهدين و الخريجين عن الفترة  ",
                            Datal = "",
                            Datall = "",
                            Name = tBL_CUSTOMER.Customer,
                            Num = total,
                            //Num = tBL_EXTRATOTALs.Where(x => x.CreateDate.Date >= fromdate.Date
                            //    && x.CreateDate.Date <= todate.Date).Sum(x => x.Total),
                            //tBL_EXTRATOTAL.TBL_EXTRATOTAL.Where(x => DbFunctions.TruncateTime(x.CreateDate) >= fromdate.Date
                            //    && DbFunctions.TruncateTime(x.CreateDate) <= todate.Date
                            //    && x.ExtraFeesType_ID == tType).Sum(x => x.Amount),
                            //Numl = tBL_CUSTOMER.TBL_SHIPMENT.Where(x => x.CreateDate.Date >= fromdate.Date
                            //      && x.CreateDate.Date <= todate.Date && x.Item_ID == 1&& x.Completed && x.Deleted == false).Sum(x => x.ActQuantity.Value),
                            //Numll = tBL_CUSTOMER.TBL_SHIPMENT.Where(x => x.CreateDate.Date >= fromdate.Date
                            //      && x.CreateDate.Date <= todate.Date && x.Item_ID == 2&&x.Completed&&x.Deleted==false).Sum(x => x.ActQuantity.Value),
                            Numl = itemSQ,
                            Numll = itemLQ,
                            Number = tBL_CUSTOMER.regionCity,
                            Numberl = fromdate.ToString("d"),
                            Numberll = todate.ToString("d")



                        });
                    }
                }
            }

            ReportDataSource rd = new ReportDataSource("DataSetReport", cm);

            lr.SetBasePermissionsForSandboxAppDomain(AppDomain.CurrentDomain.PermissionSet.Copy());
            //lr.DataSources
            lr.DataSources.Add(rd);
            //lr.SetParameters(new ReportParameter[] {num,name,date,rate,delivery,DeliveryPlace });
            lr.Refresh();
            string reportType = type;
            string mimeType;
            string encoding;
            string fileNameExtension;
            string deviceInfo =

            "<DeviceInfo>" +
            "  <OutputFormat>" + type + "</OutputFormat>" +
            //"  <PageWidth>8.5in</PageWidth>" +
            //"  <PageHeight>11in</PageHeight>" +
            // "  <MarginTop>0.5in</MarginTop>" +
            // "  <MarginLeft>0.5in</MarginLeft>" +
            // "  <MarginRight>0.5in</MarginRight>" +
            // "  <MarginBottom>0.5in</MarginBottom>" +
            "</DeviceInfo>";

            Warning[] warnings;
            string[] streams;
            byte[] renderedBytes;

            renderedBytes = lr.Render(
                reportType,
                deviceInfo,
                out mimeType,
                out encoding,
                out fileNameExtension,
                out streams,
                out warnings);
            return File(renderedBytes, mimeType);
        }

        public ActionResult CustomersTax(string from, string to, int tType)
        {
            List<int> customersList = TempData["customersList"] as List<int>;
            DateTime fromdate = DateTime.ParseExact(from, "dd/MM/yyyy", null);
            DateTime todate = DateTime.ParseExact(to, "dd/MM/yyyy", null);
            string type = "pdf";
            LocalReport lr = new LocalReport();
            string path = Path.Combine(Server.MapPath("~/Reports"), "CustomersTax.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
                lr.EnableHyperlinks = true;
            }
            else
            {
                return View("Index");
            }
            List<ReportModel> cm = new List<ReportModel>();
            //var tBL_EXTRATOTALs = db.TBL_EXTRATOTAL.Where(x => DbFunctions.TruncateTime(x.CreateDate) >= fromdate.Date 
            //&& DbFunctions.TruncateTime(x.CreateDate) <= todate.Date
            //&& x.ExtraFeesType_ID == tType).GroupBy(x=>x.Customer_ID).ToList();

            List<TBL_CUSTOMER> tBL_CUSTOMERs = db.TBL_CUSTOMER.Include(x => x.TBL_EXTRATOTAL).Include(x => x.TBL_INVOICES).ToList();
            foreach (TBL_CUSTOMER tBL_CUSTOMER in tBL_CUSTOMERs)
            {
                if (customersList == null || customersList.Contains(int.Parse(tBL_CUSTOMER.ID.ToString())))
                {
                    string typename = db.TBL_EXTRAFEES.Where(x => x.ExtraFeesType_ID == tType).FirstOrDefault().ExtraFees;
                    List<TBL_EXTRATOTAL> tBL_EXTRATOTALs = tBL_CUSTOMER.TBL_EXTRATOTAL.Where(x => x.ExtraFeesType_ID == tType && x.TBL_INVOICES.Deleted == false).ToList();

                    if (tBL_EXTRATOTALs.Where(x => x.CreateDate.Date >= fromdate.Date
                             && x.CreateDate.Date <= todate.Date).Sum(x => x.Total) != 0)

                    {
                        //var priceSQ = db.TBL_EXTRAFEES.Where(x => x.ExtraFeesType_ID == tType && x.Item_ID == 1).FirstOrDefault().Amount;
                        //var itemSQ = tBL_CUSTOMER.TBL_SHIPMENT.Where(x => x.CreateDate.Date >= fromdate.Date
                        //          && x.CreateDate.Date <= todate.Date && x.Item_ID == 1 && x.Completed && x.Deleted == false).Sum(x => x.ActQuantity.Value);
                        //var priceLQ = db.TBL_EXTRAFEES.Where(x => x.ExtraFeesType_ID == tType && x.Item_ID == 2).FirstOrDefault().Amount;
                        //var itemLQ = tBL_CUSTOMER.TBL_SHIPMENT.Where(x => x.CreateDate.Date >= fromdate.Date
                        //          && x.CreateDate.Date <= todate.Date && x.Item_ID == 2 && x.Completed && x.Deleted == false).Sum(x => x.ActQuantity.Value);
                        //var total = (itemSQ*priceSQ)+(itemLQ*priceLQ);
                        cm.Add(new ReportModel()
                        {
                            ID = tBL_CUSTOMER.ID.ToString(),
                            Date = DateTime.Now,
                            Data = "إجمالى " + typename + " للمتعهدين و الخريجين عن الفترة  ",
                            Datal = "",
                            Datall = "",
                            Name = tBL_CUSTOMER.Customer,
                            Num = tBL_EXTRATOTALs.Where(x => x.CreateDate.Date >= fromdate.Date
                                && x.CreateDate.Date <= todate.Date).Sum(x => x.Total),
                            //tBL_EXTRATOTAL.TBL_EXTRATOTAL.Where(x => DbFunctions.TruncateTime(x.CreateDate) >= fromdate.Date
                            //    && DbFunctions.TruncateTime(x.CreateDate) <= todate.Date
                            //    && x.ExtraFeesType_ID == tType).Sum(x => x.Amount),
                            Numl = tBL_CUSTOMER.TBL_SHIPMENT.Where(x => x.CreateDate.Date >= fromdate.Date
                                  && x.CreateDate.Date <= todate.Date && x.Item_ID == 1 && x.Completed && x.Deleted == false).Sum(x => x.ActQuantity.Value),
                            Numll = tBL_CUSTOMER.TBL_SHIPMENT.Where(x => x.CreateDate.Date >= fromdate.Date
                                  && x.CreateDate.Date <= todate.Date && x.Item_ID == 2 && x.Completed && x.Deleted == false).Sum(x => x.ActQuantity.Value),

                            Number = tBL_CUSTOMER.regionCity,
                            Numberl = fromdate.ToString("d"),
                            Numberll = todate.ToString("d")



                        });
                    }
                }
            }

            ReportDataSource rd = new ReportDataSource("DataSetReport", cm);

            lr.SetBasePermissionsForSandboxAppDomain(AppDomain.CurrentDomain.PermissionSet.Copy());
            //lr.DataSources
            lr.DataSources.Add(rd);
            //lr.SetParameters(new ReportParameter[] {num,name,date,rate,delivery,DeliveryPlace });
            lr.Refresh();
            string reportType = type;
            string mimeType;
            string encoding;
            string fileNameExtension;
            string deviceInfo =

            "<DeviceInfo>" +
            "  <OutputFormat>" + type + "</OutputFormat>" +
            //"  <PageWidth>8.5in</PageWidth>" +
            //"  <PageHeight>11in</PageHeight>" +
            // "  <MarginTop>0.5in</MarginTop>" +
            // "  <MarginLeft>0.5in</MarginLeft>" +
            // "  <MarginRight>0.5in</MarginRight>" +
            // "  <MarginBottom>0.5in</MarginBottom>" +
            "</DeviceInfo>";

            Warning[] warnings;
            string[] streams;
            byte[] renderedBytes;

            renderedBytes = lr.Render(
                reportType,
                deviceInfo,
                out mimeType,
                out encoding,
                out fileNameExtension,
                out streams,
                out warnings);
            return File(renderedBytes, mimeType);
        }

        public ActionResult Customer(string from, string to)
        {
            string type = "pdf";
            LocalReport lr = new LocalReport();
            string path = Path.Combine(Server.MapPath("~/Reports"), "Invoice.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
                lr.EnableHyperlinks = true;
            }
            else
            {
                return View("Index");
            }
            List<TBL_SHIPMENT> cm = new List<TBL_SHIPMENT>();
            //TBL_INVOICES tBL_INVOICES = db.TBL_INVOICES.Find(id);
            List<TBL_SHIPMENT> tBL_SHIPMENTS = new List<TBL_SHIPMENT>();//tBL_INVOICES.TBL_SHIPMENT.ToList();
            //List<TBL_SHIPMENT> tBL_SHIPMENTS = db.TBL_INVOICES.Where(x => x.ID == id).FirstOrDefault().TBL_SHIPMENT.ToList();
            foreach (TBL_SHIPMENT tBL_SHIPMENT in tBL_SHIPMENTS)
            {
                TBL_CUSTOMER _customer = tBL_SHIPMENT.TBL_CUSTOMER;
                cm.Add(new TBL_SHIPMENT()
                {
                    ID = tBL_SHIPMENT.ID,
                    ActQuantity = tBL_SHIPMENT.ActQuantity,
                    CarID = tBL_SHIPMENT.CarID,
                    Driver = tBL_SHIPMENT.Driver,
                    TotalAmount = tBL_SHIPMENT.TotalAmount,
                    //Date = tBL_INVOICES.CreateDate.Value.Date,
                    Quantity = tBL_SHIPMENT.Quantity,
                    price = tBL_SHIPMENT.TBL_ITEMS.Price,
                    amount = tBL_SHIPMENT.Quantity * tBL_SHIPMENT.TBL_ITEMS.Price,
                    Completed = tBL_SHIPMENT.Completed,
                    //CreateDate = tBL_INVOICES.CreateDate.Value,
                    customerName = tBL_SHIPMENT.TBL_CUSTOMER.Customer,
                    itemName = tBL_SHIPMENT.TBL_ITEMS.Item,
                    Customer_ID = _customer.ID,
                    //Invoice_ID = tBL_INVOICES.ID

                });
                foreach (TBL_EXTRAFEES tBL_EXTRAFEES in _customer.TBL_CUSTOMERTYPE.TBL_EXTRAFEES.Where(x => x.Item_ID == tBL_SHIPMENT.Item_ID))
                {
                    cm.Add(new TBL_SHIPMENT()
                    {
                        ID = tBL_SHIPMENT.ID,
                        ActQuantity = tBL_SHIPMENT.ActQuantity,
                        CarID = tBL_SHIPMENT.CarID,
                        Driver = tBL_SHIPMENT.Driver,
                        TotalAmount = tBL_SHIPMENT.TotalAmount,
                        //Date = tBL_EXTRATOTALS.CreateDate.Value.Date,
                        Quantity = tBL_SHIPMENT.Quantity,
                        price = tBL_EXTRAFEES.Amount,
                        amount = tBL_SHIPMENT.Quantity * tBL_EXTRAFEES.Amount,
                        Completed = tBL_SHIPMENT.Completed,
                        //CreateDate = tBL_EXTRATOTALS.CreateDate.Value,
                        customerName = tBL_SHIPMENT.TBL_CUSTOMER.Customer,
                        itemName = tBL_EXTRAFEES.ExtraFees,


                    });
                }
            }

            ReportDataSource rd = new ReportDataSource("DataSetShipment", cm);

            lr.SetBasePermissionsForSandboxAppDomain(AppDomain.CurrentDomain.PermissionSet.Copy());
            //lr.DataSources
            lr.DataSources.Add(rd);
            //lr.SetParameters(new ReportParameter[] {num,name,date,rate,delivery,DeliveryPlace });
            lr.Refresh();
            string reportType = type;
            string mimeType;
            string encoding;
            string fileNameExtension;
            string deviceInfo =

            "<DeviceInfo>" +
            "  <OutputFormat>" + type + "</OutputFormat>" +
            //"  <PageWidth>8.5in</PageWidth>" +
            //"  <PageHeight>11in</PageHeight>" +
            // "  <MarginTop>0.5in</MarginTop>" +
            // "  <MarginLeft>0.5in</MarginLeft>" +
            // "  <MarginRight>0.5in</MarginRight>" +
            // "  <MarginBottom>0.5in</MarginBottom>" +
            "</DeviceInfo>";

            Warning[] warnings;
            string[] streams;
            byte[] renderedBytes;

            renderedBytes = lr.Render(
                reportType,
                deviceInfo,
                out mimeType,
                out encoding,
                out fileNameExtension,
                out streams,
                out warnings);
            return File(renderedBytes, mimeType);
        }

        public ActionResult CustomerCash(string from, string type)
        {
            List<int> customersList = TempData["customersList"] as List<int>;
            DateTime fromdate = DateTime.ParseExact(from, "dd/MM/yyyy", null);
            //string type = "pdf";
            LocalReport lr = new LocalReport();
            string path = Path.Combine(Server.MapPath("~/Reports"), "CustomerCash.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
                lr.EnableHyperlinks = true;
            }
            else
            {
                return View("Index");
            }
            List<ReportModel> cm = new List<ReportModel>();
            List<TBL_CUSTOMER> tBL_CUSTOMERs = db.TBL_CUSTOMER.Where(x => x.ID != 10001).Include(x => x.TBL_CUSTOMERTRANSACTION).ToList();
            foreach (TBL_CUSTOMER _CUSTOMER in tBL_CUSTOMERs)
            {
                if (customersList == null || customersList.Contains(int.Parse(_CUSTOMER.ID.ToString())))
                {
                    if (_CUSTOMER.TBL_CUSTOMERTRANSACTION.Where(x => x.Date <= fromdate.Date).Count() > 0)

                    {
                        var testcus = _CUSTOMER.TBL_CUSTOMERTRANSACTION.Where(x => x.Date <= fromdate.Date).Count();
                        cm.Add(new ReportModel()
                        {
                            ID = _CUSTOMER.ID.ToString(),
                            Date = DateTime.Now,
                            Data = _CUSTOMER.Customer,
                            Datal = _CUSTOMER.regionCity,
                            Datall = _CUSTOMER.TaxID,
                            Num = _CUSTOMER.TBL_CUSTOMERTRANSACTION.Where(x => x.Date <= fromdate.Date).OrderByDescending(x => x.ID).FirstOrDefault().QAfter,
                            Number = "",
                            Numberl = "رصيد المتعهدين فى تاريخ" + fromdate.ToString("d")

                        });
                    }
                    else
                    {
                        cm.Add(new ReportModel()
                        {
                            ID = _CUSTOMER.ID.ToString(),
                            Date = DateTime.Now,
                            Data = _CUSTOMER.Customer,
                            Datal = _CUSTOMER.regionCity,
                            Datall = _CUSTOMER.TaxID,
                            Num = _CUSTOMER.Balance,
                            Numl = 0,
                            Number = "",
                            Numberl = "رصيد المتعهدين حتى تاريخ" + fromdate.ToString("d")

                        });
                    }
                }
            }
            var test = cm.Sum(x => x.Num);
            var teest = cm.Sum(x => x.Num);
            ReportDataSource rd = new ReportDataSource("DataSetReport", cm);

            lr.SetBasePermissionsForSandboxAppDomain(AppDomain.CurrentDomain.PermissionSet.Copy());
            //lr.DataSources
            lr.DataSources.Add(rd);
            //lr.SetParameters(new ReportParameter[] {num,name,date,rate,delivery,DeliveryPlace });
            lr.Refresh();
            string reportType = type;
            string mimeType;
            string encoding;
            string fileNameExtension;
            string deviceInfo =

            "<DeviceInfo>" +
            "  <OutputFormat>" + type + "</OutputFormat>" +
            //"  <PageWidth>8.5in</PageWidth>" +
            //"  <PageHeight>11in</PageHeight>" +
            // "  <MarginTop>0.5in</MarginTop>" +
            // "  <MarginLeft>0.5in</MarginLeft>" +
            // "  <MarginRight>0.5in</MarginRight>" +
            // "  <MarginBottom>0.5in</MarginBottom>" +
            "</DeviceInfo>";

            Warning[] warnings;
            string[] streams;
            byte[] renderedBytes;

            renderedBytes = lr.Render(
                reportType,
                deviceInfo,
                out mimeType,
                out encoding,
                out fileNameExtension,
                out streams,
                out warnings);
            return File(renderedBytes, mimeType);
        }
        public ActionResult CustomerGaz(int id)
        {
            List<int> customersList = TempData["customersList"] as List<int>;
            string type = "pdf";
            LocalReport lr = new LocalReport();
            string path = Path.Combine(Server.MapPath("~/Reports"), "ClosingCustomer.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
                lr.EnableHyperlinks = true;
            }
            else
            {
                return View("Index");
            }
            List<ReportModel> cm = new List<ReportModel>();
            List<TBL_CUSTOMERCLOSING> tBL_CUSTOMERCLOSING = db.TBL_CUSTOMERCLOSING.Where(x => x.Closing_ID == id).ToList();
            foreach (TBL_CUSTOMERCLOSING _CUSTOMERCLOSING in tBL_CUSTOMERCLOSING)
            {
                cm.Add(new ReportModel()
                {
                    ID = _CUSTOMERCLOSING.Customer_ID.ToString(),
                    Date = _CUSTOMERCLOSING.Date,
                    Data = _CUSTOMERCLOSING.TBL_CUSTOMER.Customer,
                    Datal = _CUSTOMERCLOSING.TBL_CUSTOMER.regionCity,
                    Datall = _CUSTOMERCLOSING.TBL_CUSTOMER.TaxID,
                    Name = ((_CUSTOMERCLOSING.ReminingS * 12.5) + (_CUSTOMERCLOSING.ReminingL * 25)).ToString(),
                    Number = "",
                    Numberl = "",
                    Numberll = ""

                });

            }

            ReportDataSource rd = new ReportDataSource("DataSetReport", cm);
            lr.SetBasePermissionsForSandboxAppDomain(AppDomain.CurrentDomain.PermissionSet.Copy());
            //lr.DataSources
            lr.DataSources.Add(rd);
            //lr.SetParameters(new ReportParameter[] {num,name,date,rate,delivery,DeliveryPlace });
            lr.Refresh();
            string reportType = type;
            string mimeType;
            string encoding;
            string fileNameExtension;
            string deviceInfo =

            "<DeviceInfo>" +
            "  <OutputFormat>" + type + "</OutputFormat>" +
            //"  <PageWidth>8.5in</PageWidth>" +
            //"  <PageHeight>11in</PageHeight>" +
            // "  <MarginTop>0.5in</MarginTop>" +
            // "  <MarginLeft>0.5in</MarginLeft>" +
            // "  <MarginRight>0.5in</MarginRight>" +
            // "  <MarginBottom>0.5in</MarginBottom>" +
            "</DeviceInfo>";

            Warning[] warnings;
            string[] streams;
            byte[] renderedBytes;

            renderedBytes = lr.Render(
                reportType,
                deviceInfo,
                out mimeType,
                out encoding,
                out fileNameExtension,
                out streams,
                out warnings);
            return File(renderedBytes, mimeType);
        }

        public ActionResult CustomersAccountDetails(string from, string to)
        {
            List<int> customersList = TempData["customersList"] as List<int>;
            DateTime fromdate = DateTime.ParseExact(from, "dd/MM/yyyy", null);
            DateTime todate = DateTime.ParseExact(to, "dd/MM/yyyy", null);
            string type = "pdf";
            LocalReport lr = new LocalReport();
            string path = Path.Combine(Server.MapPath("~/Reports"), "CustomerAccountDetails.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
                lr.EnableHyperlinks = true;
            }
            else
            {
                return View("Index");
            }
            List<ReportModel> cm = new List<ReportModel>();
            List<TBL_CUSTOMER> tBL_CUSTOMERs = db.TBL_CUSTOMER.Where(x => x.ID != 10001).Include(x => x.TBL_CUSTOMERTRANSACTION).ToList();
            foreach (TBL_CUSTOMER _CUSTOMER in tBL_CUSTOMERs)
            {
                List<TBL_CUSTOMERTRANSACTION> tBL_CUSTOMERTRANSACTIONs = _CUSTOMER.TBL_CUSTOMERTRANSACTION
                    .Where(x => x.CreateDate.Date >= fromdate.Date
                && x.CreateDate.Date <= todate.Date).OrderBy(x => x.ID).ToList();
                if (tBL_CUSTOMERTRANSACTIONs.Count() == 0)
                {
                    continue;
                }
                if (!(customersList == null || customersList.Contains(int.Parse(_CUSTOMER.ID.ToString()))))
                {
                    continue;
                }
                string creditb = tBL_CUSTOMERTRANSACTIONs.FirstOrDefault().QBefore.ToString();
                string credita = tBL_CUSTOMERTRANSACTIONs.LastOrDefault().QAfter.ToString();
                //tBL_CUSTOMERTRANSACTIONs.Clear();
                foreach (TBL_SHIPMENT tBL_SHIPMENT in db.TBL_SHIPMENT.Where(x => DbFunctions.TruncateTime(x.Date) >= fromdate.Date && DbFunctions.TruncateTime(x.Date) <= todate.Date && x.Deleted == false && x.Invoiced && x.Customer_ID == _CUSTOMER.ID))
                {
                    cm.Add(new ReportModel()
                    {
                        ID = tBL_SHIPMENT.ID.ToString(),
                        Date = tBL_SHIPMENT.CreateDate,
                        Data = "عملية شحن",
                        Datal = tBL_SHIPMENT.TBL_CUSTOMER.Customer,
                        Datall = tBL_SHIPMENT.TBL_CUSTOMER.regionCity.ToString(),
                        Decl = tBL_SHIPMENT.ActQuantity.Value,
                        Dec = 0,
                        Name = creditb,
                        Number = credita,
                        Num = tBL_SHIPMENT.Customer_ID,
                        Numberl = fromdate.ToString("d"),
                        Numberll = todate.ToString("d")

                    });
                }
                foreach (TBL_PAYMENT tBL_PAYMENT in db.TBL_PAYMENT.Where(x => DbFunctions.TruncateTime(x.Date) >= fromdate.Date && DbFunctions.TruncateTime(x.Date) <= todate.Date && x.Deleted == false && x.Customer_ID == _CUSTOMER.ID))
                {
                    cm.Add(new ReportModel()
                    {
                        ID = tBL_PAYMENT.ID.ToString(),
                        Date = tBL_PAYMENT.CreateDate,
                        Data = "عملية إيداع",
                        Datal = tBL_PAYMENT.TBL_CUSTOMER.Customer.ToString(),
                        Datall = tBL_PAYMENT.TBL_CUSTOMER.regionCity.ToString(),
                        Dec = tBL_PAYMENT.Amount,
                        Decl = 0,
                        Name = creditb,
                        Number = credita,
                        Num = tBL_PAYMENT.Customer_ID,
                        Numberl = fromdate.ToString("d"),
                        Numberll = todate.ToString("d")

                    });
                }
                cm.OrderBy(x => x.Date);
                //foreach (TBL_CUSTOMERTRANSACTION tBL_CUSTOMERTRANSACTION in tBL_CUSTOMERTRANSACTIONs)
                //{
                //    if (customersList == null || customersList.Contains(int.Parse(tBL_CUSTOMERTRANSACTION.Customer_ID.ToString())))
                //    {
                //        if (tBL_CUSTOMERTRANSACTION.ActionType)
                //        {
                //            cm.Add(new ReportModel()
                //            {
                //                ID = tBL_CUSTOMERTRANSACTION.ID.ToString(),
                //                Date = tBL_CUSTOMERTRANSACTION.CreateDate,
                //                Data = tBL_CUSTOMERTRANSACTION.Note,
                //                Datal = tBL_CUSTOMERTRANSACTION.TBL_CUSTOMER.Customer.ToString(),
                //                Datall = tBL_CUSTOMERTRANSACTION.TBL_CUSTOMER.regionCity.ToString(),
                //                Dec = tBL_CUSTOMERTRANSACTION.Quantity,
                //                Decl = 0,
                //                Name = creditb,
                //                Number = credita,
                //                Num = tBL_CUSTOMERTRANSACTION.Customer_ID,
                //                Numberl = fromdate.ToString("d"),
                //                Numberll = todate.ToString("d")
                //            });
                //        }
                //        else
                //        {
                //            cm.Add(new ReportModel()
                //            {
                //                ID = tBL_CUSTOMERTRANSACTION.ID.ToString(),
                //                Date = tBL_CUSTOMERTRANSACTION.CreateDate,
                //                Data = tBL_CUSTOMERTRANSACTION.Note,
                //                Datal = tBL_CUSTOMERTRANSACTION.TBL_CUSTOMER.Customer.ToString(),
                //                Datall = tBL_CUSTOMERTRANSACTION.TBL_CUSTOMER.regionCity.ToString(),
                //                Decl = tBL_CUSTOMERTRANSACTION.Quantity,
                //                Dec = 0,
                //                Name = creditb,
                //                Number = credita,
                //                Num = tBL_CUSTOMERTRANSACTION.Customer_ID,
                //                Numberl = fromdate.ToString("d"),
                //                Numberll = todate.ToString("d")
                //            });
                //        }
                //    }
                //}
            }
            ReportDataSource rd = new ReportDataSource("DataSetReport", cm);
            lr.SetBasePermissionsForSandboxAppDomain(AppDomain.CurrentDomain.PermissionSet.Copy());
            //lr.DataSources
            lr.DataSources.Add(rd);
            //lr.SetParameters(new ReportParameter[] {num,name,date,rate,delivery,DeliveryPlace });
            lr.Refresh();
            string reportType = type;
            string mimeType;
            string encoding;
            string fileNameExtension;
            string deviceInfo = "<DeviceInfo>" +
            "  <OutputFormat>" + type + "</OutputFormat>" +
            //"  <PageWidth>8.5in</PageWidth>" +
            //"  <PageHeight>11in</PageHeight>" +
            // "  <MarginTop>0.5in</MarginTop>" +
            // "  <MarginLeft>0.5in</MarginLeft>" +
            // "  <MarginRight>0.5in</MarginRight>" +
            // "  <MarginBottom>0.5in</MarginBottom>" +
            "</DeviceInfo>";

            Warning[] warnings;
            string[] streams;
            byte[] renderedBytes;
            renderedBytes = lr.Render(
                reportType,
                deviceInfo,
                out mimeType,
                out encoding,
                out fileNameExtension,
                out streams,
                out warnings);
            return File(renderedBytes, mimeType);
        }

        public ActionResult GazIncomeTotalInvDate(string from, string to)
        {
            //List<int> customersList = TempData["customersList"] as List<int>;
            DateTime fromdate = DateTime.ParseExact(from, "dd/MM/yyyy", null);
            DateTime todate = DateTime.ParseExact(to, "dd/MM/yyyy", null);
            string type = "pdf";
            LocalReport lr = new LocalReport();
            string path = Path.Combine(Server.MapPath("~/Reports"), "GazIncomeTotal.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
                lr.EnableHyperlinks = true;
            }
            else
            {
                return View("Index");
            }
            List<ReportModel> cm = new List<ReportModel>();
            List<TBL_INCOMINGGAS> tBL_INCOMINGGAs = db.TBL_INCOMINGGAS.Where(x => DbFunctions.TruncateTime(x.Date) >= fromdate.Date && DbFunctions.TruncateTime(x.Date) <= todate.Date).ToList();
            foreach (TBL_INCOMINGGAS tBL_INCOMINGGAS in tBL_INCOMINGGAs)
            {
                cm.Add(new ReportModel()
                {
                    ID = tBL_INCOMINGGAS.ID.ToString(),
                    Date = tBL_INCOMINGGAS.Date,
                    Num = tBL_INCOMINGGAS.Quantity,
                    Numl = tBL_INCOMINGGAS.Total.GetValueOrDefault(),
                    Numberl = fromdate.ToString("d"),
                    Numberll = todate.ToString("d")
                });
            }
            ReportDataSource rd = new ReportDataSource("DataSetReport", cm);
            lr.SetBasePermissionsForSandboxAppDomain(AppDomain.CurrentDomain.PermissionSet.Copy());
            //lr.DataSources
            lr.DataSources.Add(rd);
            //lr.SetParameters(new ReportParameter[] {num,name,date,rate,delivery,DeliveryPlace });
            lr.Refresh();
            string reportType = type;
            string mimeType;
            string encoding;
            string fileNameExtension;
            string deviceInfo = "<DeviceInfo>" +
            "  <OutputFormat>" + type + "</OutputFormat>" +
            //"  <PageWidth>8.5in</PageWidth>" +
            //"  <PageHeight>11in</PageHeight>" +
            // "  <MarginTop>0.5in</MarginTop>" +
            // "  <MarginLeft>0.5in</MarginLeft>" +
            // "  <MarginRight>0.5in</MarginRight>" +
            // "  <MarginBottom>0.5in</MarginBottom>" +
            "</DeviceInfo>";
            Warning[] warnings;
            string[] streams;
            byte[] renderedBytes;
            renderedBytes = lr.Render(
                reportType,
                deviceInfo,
                out mimeType,
                out encoding,
                out fileNameExtension,
                out streams,
                out warnings);
            return File(renderedBytes, mimeType);
        }
        public ActionResult PlanVsShipmentMonthly(string from, string to)
        {
            List<int> customersList = TempData["customersList"] as List<int>;
            DateTime fromdate = DateTime.ParseExact(from, "dd/MM/yyyy", null);
            DateTime todate = DateTime.ParseExact(to, "dd/MM/yyyy", null);
            string type = "pdf";
            LocalReport lr = new LocalReport();
            string path = Path.Combine(Server.MapPath("~/Reports"), "PlanVsShipmentDate.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
                lr.EnableHyperlinks = true;
            }
            else
            {
                return HttpNotFound();
                return View("Index");
            }
            List<ReportModel> cm = new List<ReportModel>();
            List<TBL_CUSTOMER> tBL_CUSTOMERs = db.TBL_CUSTOMER.Include(x => x.TBL_PAYMENT.Select(o => o.TBL_ACCOUNTS)).Include(s => s.TBL_SHIPMENT).Include(c => c.TBL_DAMAGE).Include(d => d.TBL_CUSTOMERSHARE.Select(u => u.TBL_TRADEORDER)).ToList();

            foreach (TBL_CUSTOMER tBL_CUSTOMER in tBL_CUSTOMERs)
            {
                if (customersList == null || customersList.Contains(int.Parse(tBL_CUSTOMER.ID.ToString())))
                {
                    decimal wsrate = db.TBL_WS.FirstOrDefault().EquationRate.Value;

                    if (tBL_CUSTOMER.TBL_CUSTOMERSHARE.Where(x => x.TBL_TRADEORDER.OrderType_ID == 1 && x.Date.Value.Year == fromdate.Date.Year && x.Date.Value.Month == fromdate.Date.Month  /*&& x.CreateDate.Date <= todate.Date*/).Count() > 0)
                    {
                        if (tBL_CUSTOMER.TBL_SHIPMENT.Where(c => c.Completed && c.Deleted == false && c.Date.Date >= fromdate.Date && c.Date.Date <= todate.Date).Sum(x => x.TotalAmount).Value > 0)
                        {
                            cm.Add(new ReportModel()
                            {
                                ID = tBL_CUSTOMER.ID.ToString(),
                                Date = DateTime.Now,
                                Data = tBL_CUSTOMER.Customer,
                                Datal = tBL_CUSTOMER.regionCity,
                                Datall = "",
                                Num = tBL_CUSTOMER.TBL_SHIPMENT.Where(c => c.Item_ID == 1 && c.Completed && c.Deleted == false && c.Date.Date >= fromdate.Date && c.Date.Date <= todate.Date).Sum(x => x.ActQuantity).GetValueOrDefault(),
                                Numl = tBL_CUSTOMER.TBL_SHIPMENT.Where(c => c.Item_ID == 2 && c.Completed && c.Deleted == false && c.Date.Date >= fromdate.Date && c.Date.Date <= todate.Date).Sum(x => x.ActQuantity).GetValueOrDefault(),
                                Numll = tBL_CUSTOMER.TBL_SHIPMENT.Where(c => c.Completed && c.Deleted == false && c.Date.Date >= fromdate.Date && c.Date.Date <= todate.Date).Sum(x => x.TotalAmount).Value,
                                Dec = tBL_CUSTOMER.TBL_CUSTOMERSHARE.Where(x => x.TBL_TRADEORDER.OrderType_ID == 1 && x.Date.Value.Year == fromdate.Date.Year && x.Date.Value.Month == fromdate.Date.Month /*&& x.CreateDate.Date <= todate.Date*/).LastOrDefault().QuantityS,
                                Decl = tBL_CUSTOMER.TBL_CUSTOMERSHARE.Where(x => x.TBL_TRADEORDER.OrderType_ID == 1 && x.Date.Value.Year == fromdate.Date.Year && x.Date.Value.Month == fromdate.Date.Month /*&& x.CreateDate.Date <= todate.Date*/).LastOrDefault().QuantityL,
                                Decll = ((tBL_CUSTOMER.TBL_SHIPMENT.Where(c => c.Item_ID == 1 && c.Completed && c.Deleted == false && c.Date.Date >= fromdate.Date && c.Date.Date <= todate.Date).Sum(x => x.Quantity) +
                                    (tBL_CUSTOMER.TBL_SHIPMENT.Where(c => c.Item_ID == 2 && c.Completed && c.Deleted == false && c.Date.Date >= fromdate.Date && c.Date.Date <= todate.Date).Sum(x => x.Quantity) * 2)) / wsrate),
                                Name = "",

                                Numberl = fromdate.ToString("d"),
                                Numberll = todate.ToString("d")

                            });
                        }
                    }
                    else
                    {
                        if (tBL_CUSTOMER.TBL_SHIPMENT.Where(c => c.Completed && c.Deleted == false && c.Date.Date >= fromdate.Date && c.Date.Date <= todate.Date).Sum(x => x.TotalAmount).Value > 0)
                        {
                            cm.Add(new ReportModel()
                            {
                                ID = tBL_CUSTOMER.ID.ToString(),
                                Date = DateTime.Now,
                                Data = tBL_CUSTOMER.Customer,
                                Datal = tBL_CUSTOMER.regionCity,
                                Datall = "",
                                Num = tBL_CUSTOMER.TBL_SHIPMENT.Where(c => c.Item_ID == 1 && c.Completed && c.Deleted == false && c.Date.Date >= fromdate.Date && c.Date.Date <= todate.Date).Sum(x => x.ActQuantity).GetValueOrDefault(),
                                Numl = tBL_CUSTOMER.TBL_SHIPMENT.Where(c => c.Item_ID == 2 && c.Completed && c.Deleted == false && c.Date.Date >= fromdate.Date && c.Date.Date <= todate.Date).Sum(x => x.ActQuantity).GetValueOrDefault(),
                                Numll = tBL_CUSTOMER.TBL_SHIPMENT.Where(c => c.Completed && c.Deleted == false && c.Date.Date >= fromdate.Date && c.Date.Date <= todate.Date).Sum(x => x.TotalAmount).Value,
                                Dec = 0,
                                Decl = 0,
                                Number = ((tBL_CUSTOMER.TBL_SHIPMENT.Where(c => c.Item_ID == 1 && c.Completed && c.Deleted == false && c.Date.Date >= fromdate.Date && c.Date.Date <= todate.Date).Sum(x => x.Quantity) +
                                            (tBL_CUSTOMER.TBL_SHIPMENT.Where(c => c.Item_ID == 2 && c.Completed && c.Deleted == false && c.Date.Date >= fromdate.Date && c.Date.Date <= todate.Date).Sum(x => x.Quantity) * 2)) / wsrate).ToString(),
                                Name = "",
                                Numberl = fromdate.ToString("d"),
                                Numberll = todate.ToString("d")

                            });
                        }
                    }
                }
            }
            ReportDataSource rd = new ReportDataSource("DataSetReport", cm);
            lr.SetBasePermissionsForSandboxAppDomain(AppDomain.CurrentDomain.PermissionSet.Copy());
            //lr.DataSources
            lr.DataSources.Add(rd);
            //lr.SetParameters(new ReportParameter[] {num,name,date,rate,delivery,DeliveryPlace });
            lr.Refresh();
            string reportType = type;
            string mimeType;
            string encoding;
            string fileNameExtension;
            string deviceInfo = "<DeviceInfo>" +
            "  <OutputFormat>" + type + "</OutputFormat>" +
            //"  <PageWidth>8.5in</PageWidth>" +
            //"  <PageHeight>11in</PageHeight>" +
            // "  <MarginTop>0.5in</MarginTop>" +
            // "  <MarginLeft>0.5in</MarginLeft>" +
            // "  <MarginRight>0.5in</MarginRight>" +
            // "  <MarginBottom>0.5in</MarginBottom>" +
            "</DeviceInfo>";
            Warning[] warnings;
            string[] streams;
            byte[] renderedBytes;
            renderedBytes = lr.Render(
                reportType,
                deviceInfo,
                out mimeType,
                out encoding,
                out fileNameExtension,
                out streams,
                out warnings);
            return File(renderedBytes, mimeType);
        }

        public ActionResult ButagascoReport(string from, string to)
        {
            List<int> customersList = TempData["customersList"] as List<int>;
            DateTime fromdate = DateTime.ParseExact(from, "dd/MM/yyyy", null);
            DateTime todate = DateTime.ParseExact(to, "dd/MM/yyyy", null);
            string type = "pdf";
            LocalReport lr = new LocalReport();
            string path = Path.Combine(Server.MapPath("~/Reports"), "ButagascoReport.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
                lr.EnableHyperlinks = true;
            }
            else
            {
                return View("Index");
            }

            List<ReportModel> cm = new List<ReportModel>();
            List<TBL_INVOICES> tBL_INVOICESs = db.TBL_INVOICES

                .Where(x => DbFunctions.TruncateTime(x.CreateDate) >= fromdate.Date
                         && DbFunctions.TruncateTime(x.CreateDate) <= todate.Date
                         && x.Deleted == false && x.Customer_ID == 10001).ToList();

            if (customersList != null && customersList.Count > 0)
            {
                tBL_INVOICESs = tBL_INVOICESs.Where(x => customersList.Contains(10001)).ToList();
            }

            decimal domNetTotal = 0;
            decimal domQty = 0;
            decimal comNetTotal = 0;
            decimal comQty = 0;

            foreach (var inv in tBL_INVOICESs)
            {
                decimal invNetTotal = inv.Total;

                //foreach (var extra in inv.TBL_EXTRATOTAL)
                //{
                //    if (extra.TBL_EXTRAFEES != null)
                //    {
                //        if (extra.TBL_EXTRAFEES.ExtraFees.Contains("ضرائب"))
                //        {
                //            invNetTotal -= extra.Total;
                //        }
                //        else
                //        {
                //            // Automatically add any other extra fees defined in TBL_EXTRAFEES
                //            invNetTotal += extra.Total;
                //        }
                //    }
                //}

                if (inv.Item_ID == 1)
                {
                    domNetTotal += invNetTotal;
                    domQty += inv.Quantity;
                }
                else if (inv.Item_ID == 2)
                {
                    comNetTotal += invNetTotal;
                    comQty += inv.Quantity;
                }
            }

            decimal grandTotal = domNetTotal + comNetTotal;
            string tafqeetText = DynamicsTrade.Models.Tafqeet.ConvertNumberToArabicWords(grandTotal);

            // Row 1: Domestic
            if (domQty > 0 || domNetTotal > 0)
            {
                cm.Add(new ReportModel()
                {
                    ID = "1",
                    Date = DateTime.Now,
                    Data = "صافى الكمية المشحونة لشركة بوتاجاسكو ( منزلى )", // البيان
                    Numberl = fromdate.ToString("yyyy/MM/dd"), // من تاريخ
                    Numberll = todate.ToString("yyyy/MM/dd"), // إلى تاريخ
                    Num = domQty, // كمية
                    Dec = domQty > 0 ? domNetTotal / domQty : 0, // قيمة
                    Numll = domNetTotal, // الصافي
                    Name = tafqeetText, // التفقيط
                    Datall = grandTotal.ToString() // إجمالي المطالبة
                });
            }

            // Row 2: Commercial
            if (comQty > 0 || comNetTotal > 0)
            {
                cm.Add(new ReportModel()
                {
                    ID = "2",
                    Date = DateTime.Now,
                    Data = "صافى الكمية المشحونة لشركة بوتاجاسكو ( تجارى )", // البيان
                    Numberl = fromdate.ToString("yyyy/MM/dd"), // من تاريخ
                    Numberll = todate.ToString("yyyy/MM/dd"), // إلى تاريخ
                    Num = comQty, // كمية
                    Dec = comQty > 0 ? comNetTotal / comQty : 0, // قيمة
                    Numll = comNetTotal, // الصافي
                    Name = tafqeetText, // التفقيط
                    Datall = grandTotal.ToString() // إجمالي المطالبة
                });
            }

            ReportDataSource rd = new ReportDataSource("DataSetReport", cm);
            lr.SetBasePermissionsForSandboxAppDomain(AppDomain.CurrentDomain.PermissionSet.Copy());
            lr.DataSources.Add(rd);
            lr.Refresh();

            string deviceInfo =
            "<DeviceInfo>" +
            "  <OutputFormat>" + type + "</OutputFormat>" +
            "</DeviceInfo>";

            Warning[] warnings;
            string[] streams;
            byte[] renderedBytes;
            string mimeType, encoding, fileNameExtension;

            renderedBytes = lr.Render(
                type,
                deviceInfo,
                out mimeType,
                out encoding,
                out fileNameExtension,
                out streams,
                out warnings);
            return File(renderedBytes, mimeType);
        }

        public ActionResult FactoryProductionSummary(int? month, int? year)
        {
            if (!month.HasValue) month = DateTime.Now.Month;
            if (!year.HasValue) year = DateTime.Now.Year;

            var vm = new FactoryProductionViewModel();
            vm.Month = month.Value;
            vm.Year = year.Value;
            vm.MonthName = new DateTime(year.Value, month.Value, 1).ToString("MMMM", new System.Globalization.CultureInfo("ar-EG"));

            int daysInMonth = DateTime.DaysInMonth(year.Value, month.Value);

            var ws = db.TBL_WS.FirstOrDefault();
            decimal equationRate = ws != null && ws.EquationRate.HasValue ? ws.EquationRate.Value : 1m;

            decimal totalPlanned = db.TBL_TRADEORDER
                .Where(x => x.OrderType_ID == 1 && x.Date.Month == month.Value && x.Date.Year == year.Value)
                .Sum(x => (decimal?)x.FactoryShare) ?? 0m;

            vm.TotalPlannedTons = totalPlanned;

            var startDate = new DateTime(year.Value, month.Value, 1);
            var endDate = new DateTime(year.Value, month.Value, daysInMonth);

            var incomingGasData = db.TBL_INCOMINGGAS
                .Where(x => DbFunctions.TruncateTime(x.CreateDate) >= startDate && DbFunctions.TruncateTime(x.CreateDate) <= endDate)
                .Select(x => new { Date = x.Date, x.CreateDate, x.Quantity })
                .ToList();

            var shipmentData = db.TBL_SHIPMENT
                .Where(x => x.Completed && x.Deleted == false && DbFunctions.TruncateTime(x.TBL_INVOICES.CreateDate) >= startDate && DbFunctions.TruncateTime(x.TBL_INVOICES.CreateDate) <= endDate)
                .Select(x => new { x.Date, x.Item_ID, x.TBL_CUSTOMER.Type_ID, x.ActQuantity })
                .ToList();


            for (int i = 1; i <= daysInMonth; i++)
            {

                var currentDate = new DateTime(year.Value, month.Value, i);
                var kActQuantity = db.TBL_SHIPMENT.Where(x => x.Completed && x.Deleted == false && x.TBL_CUSTOMER.Type_ID == 4 && x.Item_ID == 1
                                    && DbFunctions.TruncateTime(x.Date) == DbFunctions.TruncateTime(currentDate)).AsNoTracking().Sum(x => x.ActQuantity) ?? 0;
                var row = new FactoryProductionRow();
                row.DateString = currentDate.ToString("dd-MMM", new System.Globalization.CultureInfo("en-US"));
                row.PlannedTons = Math.Round(totalPlanned / daysInMonth, 3);

                row.ImportedGasTons = incomingGasData.Where(x => x.CreateDate.Date == currentDate).Sum(x => x.Quantity);

                var totalS = (decimal)((shipmentData.Where(x => x.Date.Date == currentDate && x.Item_ID == 1).Sum(x => x.ActQuantity) ?? 0) + kActQuantity);
                var totalL = (decimal)(shipmentData.Where(x => x.Date.Date == currentDate && x.Item_ID == 2).Sum(x => x.ActQuantity) ?? 0);

                row.ContractorDomestic = totalS;
                row.ContractorCommercial = totalL;

                row.ProductionTons = Math.Round((totalS + (totalL * 2)) / equationRate, 3);

                vm.DailyData.Add(row);
            }

            vm.TotalImportedGasTons = vm.DailyData.Sum(x => x.ImportedGasTons);
            vm.TotalContractorDomestic = vm.DailyData.Sum(x => x.ContractorDomestic);
            vm.TotalContractorCommercial = vm.DailyData.Sum(x => x.ContractorCommercial);
            vm.TotalProductionTons = vm.DailyData.Sum(x => x.ProductionTons);

            if (vm.TotalPlannedTons > 0)
            {
                vm.ImportedGasPercentage = Math.Round(vm.TotalImportedGasTons / vm.TotalPlannedTons, 2);
                var totalContractorTons = (vm.TotalContractorDomestic + (vm.TotalContractorCommercial * 2)) / equationRate;
                vm.ExecutionPercentage = Math.Round(totalContractorTons / vm.TotalPlannedTons, 2);
            }

            if (vm.TotalImportedGasTons > 0)
            {
                vm.OperatingPercentage = Math.Round(vm.TotalProductionTons / vm.TotalImportedGasTons, 2);
            }

            return View(vm);
        }

        // GET: Report/InternalAudit
        public async Task<ActionResult> InternalAudit(DateTime? filterDate)
        {
            DateTime dateToFilter = filterDate ?? DateTime.Now.Date;

            // Fetch Customer Transactions for the day
            var customerTransactions = await db.TBL_CUSTOMERTRANSACTION
                .Include(x => x.TBL_CUSTOMER)
                .Include(x => x.AspNetUser)
                .Where(x => DbFunctions.TruncateTime(x.CreateDate) == dateToFilter)
                .OrderByDescending(x => x.CreateDate)
                .ToListAsync();

            // Fetch Account Transactions for the day
            var accountTransactions = await db.TBL_ACCOUNTSTRANSACTION
                .Include(x => x.TBL_ACCOUNTS)
                .Include(x => x.AspNetUser)
                .Where(x => DbFunctions.TruncateTime(x.CreateDate) == dateToFilter)
                .OrderByDescending(x => x.CreateDate)
                .ToListAsync();

            ViewBag.FilterDate = dateToFilter;
            ViewBag.CustomerTransactions = customerTransactions;
            ViewBag.AccountTransactions = accountTransactions;

            return View();
        }

        // GET: Report/StationExecutionComparison
        public ActionResult StationExecutionComparison(int? month, int? year)
        {
            int rMonth = month ?? DateTime.Now.Month;
            int rYear = year ?? DateTime.Now.Year;

            List<StationExecutionComparisonModel> reportData = new List<StationExecutionComparisonModel>();

            // Build groups according to the requested mapping:
            // 1: اجمالى المتعهدين, 2: شباب الخريجين, 3: بوتاجاسكو, 4: كبار العملاء

            // To be safe and isolated, we do not modify existing data objects.
            var startOfMonth = new DateTime(rYear, rMonth, 1);
            var endOfMonth = startOfMonth.AddMonths(1).AddDays(-1);

            // Fetch Notes from TBL_TRADEORDER where OrderType_ID = 2
            var supportOrders = db.TBL_TRADEORDER
                .Where(x => x.OrderType_ID == 2 && x.Date >= startOfMonth && x.Date <= endOfMonth)
                .ToList();

            List<string> notesList = new List<string>();
            foreach (var order in supportOrders)
            {
                foreach (var share in order.TBL_CUSTOMERSHARE)
                {
                    string note = "تم تدعيم شركة " + share.TBL_CUSTOMER.Customer + " بحصة ";
                    List<string> quantities = new List<string>();
                    if (share.QuantityS > 0) quantities.Add(share.QuantityS + " منزلى");
                    if (share.QuantityL > 0) quantities.Add(share.QuantityL + " تجارى");

                    if (quantities.Count > 0)
                    {
                        note += string.Join(" و ", quantities) + " بتاريخ " + order.Date.ToString("yyyy/MM/dd") + " - ";
                        notesList.Add(note);
                    }
                }
            }
            string additionalNotes = string.Join("\r\n", notesList);

            // Function to generate data for specific CustomerType_IDs
            Func<long[], string, StationExecutionComparisonModel> GetGroupData = (typeIds, groupName) =>
            {
                // Quota
                var quotaSQ = db.TBL_CUSTOMERSHARE.Where(x => typeIds.Contains(x.TBL_CUSTOMER.Type_ID) && x.TBL_TRADEORDER.OrderType_ID == 1
                    && x.Date >= startOfMonth && x.Date <= endOfMonth).Sum(x => (decimal?)x.QuantityS) ?? 0;
                var quotaLQ = db.TBL_CUSTOMERSHARE.Where(x => typeIds.Contains(x.TBL_CUSTOMER.Type_ID) && x.TBL_TRADEORDER.OrderType_ID == 1
                    && x.Date >= startOfMonth && x.Date <= endOfMonth).Sum(x => (decimal?)x.QuantityL) ?? 0;

                // Executed
                var execSQ = db.TBL_SHIPMENT.Where(x => typeIds.Contains(x.TBL_CUSTOMER.Type_ID)
                    && x.Date >= startOfMonth && x.Date <= endOfMonth && x.Item_ID == 1 && x.Completed && x.Deleted == false).Sum(x => (decimal?)x.ActQuantity) ?? 0;
                var execLQ = db.TBL_SHIPMENT.Where(x => typeIds.Contains(x.TBL_CUSTOMER.Type_ID)
                    && x.Date >= startOfMonth && x.Date <= endOfMonth && x.Item_ID == 2 && x.Completed && x.Deleted == false).Sum(x => (decimal?)x.ActQuantity) ?? 0;

                return new StationExecutionComparisonModel
                {
                    GroupName = groupName,
                    QuotaDomestic = quotaSQ,
                    QuotaCommercial = quotaLQ,
                    ExecutedDomestic = execSQ,
                    ExecutedCommercial = execLQ
                };
            };

            reportData.Add(GetGroupData(new long[] { 2, 3 }, "اجمالى المتعهدين"));
            reportData.Add(GetGroupData(new long[] { 4 }, "شباب الخريجين"));
            reportData.Add(GetGroupData(new long[] { 1 }, "بوتاجاسكو"));
            reportData.Add(GetGroupData(new long[] { 5 }, "كبار العملاء"));

            LocalReport lr = new LocalReport();
            string path = Server.MapPath("~/Reports/StationExecutionComparison.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
            }

            ReportDataSource rd = new ReportDataSource("DataSet1", reportData);
            lr.DataSources.Add(rd);

            lr.SetParameters(new ReportParameter("ReportMonth", rMonth.ToString()));
            lr.SetParameters(new ReportParameter("ReportYear", rYear.ToString()));
            lr.SetParameters(new ReportParameter("AdditionalNotes", additionalNotes ?? ""));

            string mimeType;
            string encoding;
            string fileNameExtension;
            Warning[] warnings;
            string[] streams;
            byte[] renderedBytes = lr.Render("PDF", "<DeviceInfo><OutputFormat>PDF</OutputFormat></DeviceInfo>", out mimeType, out encoding, out fileNameExtension, out streams, out warnings);

            return File(renderedBytes, mimeType);
        }

        // GET: Report/ButagascoClaimReport
        public ActionResult ButagascoClaimReport(DateTime fromdate, DateTime todate)
        {
            var shipments = db.TBL_SHIPMENT
                .Where(x => x.TBL_CUSTOMER.Type_ID == 1
                         && DbFunctions.TruncateTime(x.Date) >= fromdate.Date
                         && DbFunctions.TruncateTime(x.Date) <= todate.Date
                         && x.Completed
                         && x.Deleted == false)
                .ToList();

            int domesticQty = shipments.Where(x => x.Item_ID == 1).Sum(x => (int?)x.ActQuantity) ?? 0;
            int commercialQty = shipments.Where(x => x.Item_ID == 2).Sum(x => (int?)x.ActQuantity) ?? 0;
            int totalCylinders = domesticQty + commercialQty;

            decimal unitPrice = 0.21930m;
            decimal total = totalCylinders * unitPrice;
            decimal tax = Math.Round(total * 0.03m, 2);
            decimal net = total - tax;

            string tafqeetString = DynamicsTrade.Models.Tafqeet.ConvertNumberToArabicWords(total);

            LocalReport lr = new LocalReport();
            string path = Server.MapPath("~/Reports/ButagascoClaimReport.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
            }

            // RDLC needs at least one dataset even if we only use parameters
            List<ReportModel> dummyData = new List<ReportModel> { new ReportModel() };
            ReportDataSource rd = new ReportDataSource("DataSet1", dummyData);
            lr.DataSources.Add(rd);

            lr.SetParameters(new ReportParameter("FromDate", fromdate.ToString("yyyy-M-d")));
            lr.SetParameters(new ReportParameter("ToDate", todate.ToString("yyyy-M-d")));
            lr.SetParameters(new ReportParameter("IssueDate", todate.ToString("yyyy-M-d")));
            lr.SetParameters(new ReportParameter("DomesticQty", domesticQty.ToString()));
            lr.SetParameters(new ReportParameter("CommercialQty", commercialQty.ToString()));
            lr.SetParameters(new ReportParameter("UnitPrice", unitPrice.ToString("0.00")));
            lr.SetParameters(new ReportParameter("Total", total.ToString("0.0#")));
            lr.SetParameters(new ReportParameter("Tax", tax.ToString("0.0#")));
            lr.SetParameters(new ReportParameter("Net", net.ToString("0.00")));
            lr.SetParameters(new ReportParameter("TafqeetString", tafqeetString));

            string mimeType;
            string encoding;
            string fileNameExtension;
            Warning[] warnings;
            string[] streams;
            byte[] renderedBytes = lr.Render("PDF", "<DeviceInfo><OutputFormat>PDF</OutputFormat></DeviceInfo>", out mimeType, out encoding, out fileNameExtension, out streams, out warnings);

            return File(renderedBytes, mimeType);
        }

        // GET: Report/IncomingGasReport
        public ActionResult IncomingGasReport(DateTime fromdate, DateTime todate)
        {
            var rawData = db.TBL_INCOMINGGAS
                .Where(x => DbFunctions.TruncateTime(x.Date) >= fromdate.Date
                         && DbFunctions.TruncateTime(x.Date) <= todate.Date)
                .ToList();

            var reportData = rawData
                .GroupBy(x => x.Date.Date)
                .Select(g => new IncomingGasReportModel
                {
                    Date = g.Key,
                    TruckCount = g.Count(),
                    Quantity = g.Sum(x => x.Quantity),
                    Notes = ""
                })
                .OrderBy(x => x.Date)
                .ToList();

            string monthName = todate.ToString("MMMM", new System.Globalization.CultureInfo("ar-EG"));
            string yearName = todate.Year.ToString();
            string reportTitle = "بيان تفصيلى بكميات الغاز الوارده عن شهر " + monthName + " " + yearName + "م";

            LocalReport lr = new LocalReport();
            string path = Server.MapPath("~/Reports/IncomingGasReport.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
            }

            ReportDataSource rd = new ReportDataSource("DataSet1", reportData);
            lr.DataSources.Add(rd);

            lr.SetParameters(new ReportParameter("ReportTitle", reportTitle));

            string mimeType;
            string encoding;
            string fileNameExtension;
            Warning[] warnings;
            string[] streams;
            byte[] renderedBytes = lr.Render("PDF", "<DeviceInfo><OutputFormat>PDF</OutputFormat></DeviceInfo>", out mimeType, out encoding, out fileNameExtension, out streams, out warnings);

            return File(renderedBytes, mimeType);
        }

        // GET: Report/MonthlyPackedReport
        public ActionResult MonthlyPackedReport(DateTime fromdate, DateTime todate)
        {
            var shipments = db.TBL_SHIPMENT
                .Where(x => DbFunctions.TruncateTime(x.Date) >= fromdate.Date
                         && DbFunctions.TruncateTime(x.Date) <= todate.Date
                         && x.Completed
                         && x.Deleted == false)
                .ToList();

            var reportData = shipments
                .GroupBy(x => x.TBL_CUSTOMER)
                .Select(g => new PackedCylindersReportModel
                {
                    ContractorName = g.Key.Customer,
                    Destination = g.Key.street ?? g.Key.governate ?? "",
                    District = g.Key.regionCity ?? "",
                    DomesticQuantity = g.Where(x => x.Item_ID == 1).Sum(x => x.ActQuantity) ?? 0,
                    CommercialQuantity = g.Where(x => x.Item_ID == 2).Sum(x => x.ActQuantity) ?? 0
                })
                .Where(x => x.DomesticQuantity > 0 || x.CommercialQuantity > 0)
                .OrderBy(x => x.District)
                .ThenBy(x => x.ContractorName)
                .ToList();

            // Gas Store stock balances
            var startStockRecord = db.TBL_GazStore
                .Where(x => DbFunctions.TruncateTime(x.Date) <= fromdate.Date)
                .OrderByDescending(x => x.Date)
                .ThenByDescending(x => x.ID)
                .FirstOrDefault();
            decimal startStock = startStockRecord != null ? startStockRecord.Total ?? 0m : 0m;

            var endStockRecord = db.TBL_GazStore
                .Where(x => DbFunctions.TruncateTime(x.Date) <= todate.Date)
                .OrderByDescending(x => x.Date)
                .ThenByDescending(x => x.ID)
                .FirstOrDefault();
            decimal endStock = endStockRecord != null ? endStockRecord.Total ?? 0m : 0m;

            // Incoming Gas during period
            decimal incomingGas = db.TBL_INCOMINGGAS
                .Where(x => DbFunctions.TruncateTime(x.Date) >= fromdate.Date
                         && DbFunctions.TruncateTime(x.Date) <= todate.Date)
                .Sum(x => (decimal?)x.Quantity) ?? 0m;

            // Labels and Title
            string monthNameAr = todate.ToString("MMMM", new System.Globalization.CultureInfo("ar-EG"));
            string yearAr = todate.Year.ToString();
            string reportTitle = "بيان المعبأ شهر " + monthNameAr + " " + yearAr;

            string startBalanceLabel = "رصيد الغاز بالمصنع فى " + fromdate.ToString("dd / MM / yyyy");
            string incomingGasLabel = "الغاز الوارد شهر " + todate.ToString("MM / yyyy");
            string endBalanceLabel = "رصيد الغاز بالمصنع فى " + todate.ToString("dd / MM / yyyy");

            decimal equationRate = db.TBL_WS.FirstOrDefault()?.EquationRate ?? 84m;

            LocalReport lr = new LocalReport();
            string path = Server.MapPath("~/Reports/MonthlyPackedReport.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
            }

            ReportDataSource rd = new ReportDataSource("DataSet1", reportData);
            lr.DataSources.Add(rd);

            lr.SetParameters(new ReportParameter("ReportTitle", reportTitle));
            lr.SetParameters(new ReportParameter("StartBalance", startStock.ToString("0.000")));
            lr.SetParameters(new ReportParameter("IncomingGas", incomingGas.ToString("0.000")));
            lr.SetParameters(new ReportParameter("EndBalance", endStock.ToString("0.000")));
            lr.SetParameters(new ReportParameter("StartBalanceLabel", startBalanceLabel));
            lr.SetParameters(new ReportParameter("IncomingGasLabel", incomingGasLabel));
            lr.SetParameters(new ReportParameter("EndBalanceLabel", endBalanceLabel));
            lr.SetParameters(new ReportParameter("EquationRate", equationRate.ToString("0.0##")));

            string mimeType;
            string encoding;
            string fileNameExtension;
            Warning[] warnings;
            string[] streams;
            byte[] renderedBytes = lr.Render("PDF", "<DeviceInfo><OutputFormat>PDF</OutputFormat></DeviceInfo>", out mimeType, out encoding, out fileNameExtension, out streams, out warnings);

            return File(renderedBytes, mimeType);
        }

        // GET: Report/TotalContractorsReport
        public ActionResult TotalContractorsReport(DateTime fromdate, DateTime todate)
        {
            var shipments = db.TBL_SHIPMENT
                .Where(x => DbFunctions.TruncateTime(x.Date) >= fromdate.Date
                         && DbFunctions.TruncateTime(x.Date) <= todate.Date
                         && x.Completed
                         && x.Deleted == false)
                .ToList();

            var reportData = shipments
                .GroupBy(x => new
                {
                    IsGraduate = x.TBL_CUSTOMER.Type_ID == 2,
                    Customer = x.TBL_CUSTOMER.Type_ID == 2 ? null : x.TBL_CUSTOMER
                })
                .Select(g =>
                {
                    if (g.Key.IsGraduate)
                    {
                        return new TotalContractorsReportModel
                        {
                            ContractorName = "شباب خريجين",
                            Destination = "المنيا",
                            District = "المنيا",
                            DomesticQuantity = g.Where(x => x.Item_ID == 1).Sum(x => x.ActQuantity) ?? 0,
                            CommercialQuantity = g.Where(x => x.Item_ID == 2).Sum(x => x.ActQuantity) ?? 0,
                            TypeID = 2
                        };
                    }
                    else
                    {
                        var cust = g.Key.Customer;
                        return new TotalContractorsReportModel
                        {
                            ContractorName = cust.Customer,
                            Destination = cust.street ?? cust.governate ?? "",
                            District = cust.regionCity ?? "",
                            DomesticQuantity = g.Where(x => x.Item_ID == 1).Sum(x => x.ActQuantity) ?? 0,
                            CommercialQuantity = g.Where(x => x.Item_ID == 2).Sum(x => x.ActQuantity) ?? 0,
                            TypeID = cust.Type_ID
                        };
                    }
                })
                .Where(x => x.DomesticQuantity > 0 || x.CommercialQuantity > 0)
                .OrderBy(x => (x.TypeID == 2 || x.TypeID == 3) ? 1 : 0) // Normal contractors first
                .ThenBy(x => x.TypeID) // Group 2, then 3
                .ThenBy(x => x.District)
                .ThenBy(x => x.ContractorName)
                .ToList();

            // Gas Store stock balances
            var startStockRecord = db.TBL_GazStore
                .Where(x => DbFunctions.TruncateTime(x.Date) <= fromdate.Date)
                .OrderByDescending(x => x.Date)
                .ThenByDescending(x => x.ID)
                .FirstOrDefault();
            decimal startStock = startStockRecord != null ? startStockRecord.Total ?? 0m : 0m;

            var endStockRecord = db.TBL_GazStore
                .Where(x => DbFunctions.TruncateTime(x.Date) <= todate.Date)
                .OrderByDescending(x => x.Date)
                .ThenByDescending(x => x.ID)
                .FirstOrDefault();
            decimal endStock = endStockRecord != null ? endStockRecord.Total ?? 0m : 0m;

            // Incoming Gas during period
            decimal incomingGas = db.TBL_INCOMINGGAS
                .Where(x => DbFunctions.TruncateTime(x.Date) >= fromdate.Date
                         && DbFunctions.TruncateTime(x.Date) <= todate.Date)
                .Sum(x => (decimal?)x.Quantity) ?? 0m;

            decimal equationRate = db.TBL_WS.FirstOrDefault()?.EquationRate ?? 84m;

            // Calculations for Bulk Gas table
            decimal totalDom = reportData.Sum(x => x.DomesticQuantity);
            decimal totalComm = reportData.Sum(x => x.CommercialQuantity);
            decimal equivalentDomestic = totalDom + totalComm * 2m;
            decimal consumedTons = equivalentDomestic / equationRate;

            decimal totalAvailable = startStock + incomingGas;
            decimal calculatedRemaining = totalAvailable - consumedTons;
            decimal surplus = endStock - calculatedRemaining;

            // Labels and Title
            string monthNameAr = todate.ToString("MMMM", new System.Globalization.CultureInfo("ar-EG"));
            string yearAr = todate.Year.ToString();
            string reportTitle = "بيان المنصرف من الاسطوانات المنزلى والتجارى للمتعهدين" + "\n" + "عن شهر " + monthNameAr + " " + yearAr + " م";

            LocalReport lr = new LocalReport();
            string path = Server.MapPath("~/Reports/TotalContractorsReport.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
            }

            ReportDataSource rd = new ReportDataSource("DataSet1", reportData);
            lr.DataSources.Add(rd);

            lr.SetParameters(new ReportParameter("ReportTitle", reportTitle));
            lr.SetParameters(new ReportParameter("StartStock", startStock.ToString("0.000")));
            lr.SetParameters(new ReportParameter("IncomingGas", incomingGas.ToString("0.000")));
            lr.SetParameters(new ReportParameter("TotalAvailable", totalAvailable.ToString("0.000")));
            lr.SetParameters(new ReportParameter("ConsumedTons", consumedTons.ToString("0.000")));
            lr.SetParameters(new ReportParameter("CalculatedRemaining", calculatedRemaining.ToString("0.000")));
            lr.SetParameters(new ReportParameter("EndStock", endStock.ToString("0.000")));
            lr.SetParameters(new ReportParameter("Surplus", surplus.ToString("0.000")));

            string mimeType;
            string encoding;
            string fileNameExtension;
            Warning[] warnings;
            string[] streams;
            byte[] renderedBytes = lr.Render("Excel", null, out mimeType, out encoding, out fileNameExtension, out streams, out warnings);

            string downloadName = "بيان المنصرف للمتعهدين - من " + fromdate.ToString("yyyy-MM-dd") + " الى " + todate.ToString("yyyy-MM-dd") + ".xls";
            return File(renderedBytes, "application/vnd.ms-excel", downloadName);
        }

        // GET: Report/GasMovementReport
        public ActionResult GasMovementReport(DateTime fromdate, DateTime todate)
        {
            // Gas Store stock balances
            var startStockRecord = db.TBL_GazStore
                .Where(x => DbFunctions.TruncateTime(x.Date) <= fromdate.Date)
                .OrderByDescending(x => x.Date)
                .ThenByDescending(x => x.ID)
                .FirstOrDefault();
            decimal startStock = startStockRecord != null ? startStockRecord.Total ?? 0m : 0m;

            var endStockRecord = db.TBL_GazStore
                .Where(x => DbFunctions.TruncateTime(x.Date) <= todate.Date)
                .OrderByDescending(x => x.Date)
                .ThenByDescending(x => x.ID)
                .FirstOrDefault();
            decimal endStock = endStockRecord != null ? endStockRecord.Total ?? 0m : 0m;

            // Incoming Gas during period
            decimal incomingGas = db.TBL_INCOMINGGAS
                .Where(x => DbFunctions.TruncateTime(x.Date) >= fromdate.Date
                         && DbFunctions.TruncateTime(x.Date) <= todate.Date)
                .Sum(x => (decimal?)x.Quantity) ?? 0m;

            decimal totalAvailable = startStock + incomingGas;

            // Query packed cylinders
            var shipments = db.TBL_SHIPMENT
                .Where(x => DbFunctions.TruncateTime(x.Date) >= fromdate.Date
                         && DbFunctions.TruncateTime(x.Date) <= todate.Date
                         && x.Completed
                         && x.Deleted == false)
                .ToList();

            int packedDom = shipments.Where(x => x.Item_ID == 1).Sum(x => x.ActQuantity) ?? 0;
            int packedComm = shipments.Where(x => x.Item_ID == 2).Sum(x => x.ActQuantity) ?? 0;

            decimal equationRate = db.TBL_WS.FirstOrDefault()?.EquationRate ?? 84m;
            decimal consumedTons = (packedComm * 2m + packedDom) / equationRate;

            // Split gas values into Ton and Kg parts
            string startTon, startKg;
            string incomingTon, incomingKg;
            string totalTon, totalKg;
            string endTon, endKg;
            string packedGasTon, packedGasKg;

            void splitGas(decimal val, out string t, out string k)
            {
                int tonVal = (int)val;
                int kgVal = (int)Math.Round((val - tonVal) * 1000m);
                if (kgVal >= 1000)
                {
                    tonVal += 1;
                    kgVal -= 1000;
                }
                t = tonVal.ToString();
                k = kgVal.ToString("000");
            }

            splitGas(startStock, out startTon, out startKg);
            splitGas(incomingGas, out incomingTon, out incomingKg);
            splitGas(totalAvailable, out totalTon, out totalKg);
            splitGas(endStock, out endTon, out endKg);
            splitGas(consumedTons, out packedGasTon, out packedGasKg);

            // Labels and Title
            string monthNameAr = todate.ToString("MMMM", new System.Globalization.CultureInfo("ar-EG"));
            string yearAr = todate.Year.ToString();
            string reportTitle = "حركه الوارد والمنصرف من الغاز الصب والمعبأ والمشحون عن شهر " + monthNameAr + " " + yearAr + " م";

            LocalReport lr = new LocalReport();
            string path = Server.MapPath("~/Reports/GasMovementReport.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
            }

            // Dummy datasource
            var dummy = new List<string> { "1" };
            ReportDataSource rd = new ReportDataSource("DataSet1", dummy);
            lr.DataSources.Add(rd);

            lr.SetParameters(new ReportParameter("ReportTitle", reportTitle));
            lr.SetParameters(new ReportParameter("StartTon", startTon));
            lr.SetParameters(new ReportParameter("StartKg", startKg));
            lr.SetParameters(new ReportParameter("IncomingTon", incomingTon));
            lr.SetParameters(new ReportParameter("IncomingKg", incomingKg));
            lr.SetParameters(new ReportParameter("TotalTon", totalTon));
            lr.SetParameters(new ReportParameter("TotalKg", totalKg));
            lr.SetParameters(new ReportParameter("EndTon", endTon));
            lr.SetParameters(new ReportParameter("EndKg", endKg));
            lr.SetParameters(new ReportParameter("PackedGasTon", packedGasTon));
            lr.SetParameters(new ReportParameter("PackedGasKg", packedGasKg));

            // Cylinder parameters (Domestic 12.5 and Commercial 25)
            lr.SetParameters(new ReportParameter("StartDom", ""));
            lr.SetParameters(new ReportParameter("StartComm", ""));
            lr.SetParameters(new ReportParameter("PackedDom", packedDom.ToString()));
            lr.SetParameters(new ReportParameter("PackedComm", packedComm.ToString()));
            lr.SetParameters(new ReportParameter("EndDom", ""));
            lr.SetParameters(new ReportParameter("EndComm", ""));
            lr.SetParameters(new ReportParameter("DeliveredDom", packedDom.ToString()));
            lr.SetParameters(new ReportParameter("DeliveredComm", packedComm.ToString()));

            string mimeType;
            string encoding;
            string fileNameExtension;
            Warning[] warnings;
            string[] streams;
            byte[] renderedBytes = lr.Render("PDF", "<DeviceInfo><OutputFormat>PDF</OutputFormat></DeviceInfo>", out mimeType, out encoding, out fileNameExtension, out streams, out warnings);

            return File(renderedBytes, mimeType);
        }
    }
}