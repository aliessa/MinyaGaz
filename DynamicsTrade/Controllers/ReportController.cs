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
                //new SelectListItem { Text = "  تفصيلى مشحون المتعهدين   ", Value = "4"},
                new SelectListItem { Text = "  إجمالى وارد الغاز   ", Value = "9"},
                new SelectListItem { Text = "  تفصيلى وارد الغاز   ", Value = "10"},
                new SelectListItem { Text = "  كشف حساب تفصيليى  ", Value = "11"},
                new SelectListItem { Text = "  كشف حساب إجمالى  ", Value = "12"},
                new SelectListItem { Text = "  رصيد المتعهدين حتى  ", Value = "13"},
                new SelectListItem { Text = "   إجمالى المسؤولية المدنية   ", Value = "14"},
                new SelectListItem { Text = "  أجمالى رسوم المحافظة  ", Value = "15"},
                new SelectListItem { Text = "  اجمالى الضرائب  ", Value = "16"},
                new SelectListItem { Text = "  كشف حساب  ", Value = "17"},
                new SelectListItem { Text = "  الشاشة الرئيسية  ", Value = "19"},
                new SelectListItem { Text = "  وارد الغاز بتاريخ الفاتورة  ", Value = "20"},
                new SelectListItem { Text = "  مقارنة بين المخطط والمنفذ للمتعهدين لشهر  ", Value = "21"},
                new SelectListItem { Text = "  بيان بوتاجاسكو  ", Value = "22" },
                new SelectListItem { Text = "  ملخص إنتاج المصنع  ", Value = "23"},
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
                                Dec = tBL_CUSTOMER.TBL_CUSTOMERSHARE.Where(x => x.TBL_TRADEORDER.OrderType_ID == 1 && x.Date.Value.Month == fromdate.Date.Month /*&& x.CreateDate.Date <= todate.Date*/).LastOrDefault().QuantityS,
                                Decl = tBL_CUSTOMER.TBL_CUSTOMERSHARE.Where(x => x.TBL_TRADEORDER.OrderType_ID == 1 && x.Date.Value.Month == fromdate.Date.Month /*&& x.CreateDate.Date <= todate.Date*/).LastOrDefault().QuantityL,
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
            List<TBL_CUSTOMER> tBL_CUSTOMERs = db.TBL_CUSTOMER.Where(x=>x.ID!=10001).Include(x => x.TBL_CUSTOMERTRANSACTION).ToList();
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
                            Data = _CUSTOMER.Customer+"  إيداع على حساب  " + tBL_PAYMENT.TBL_ACCOUNTS.Account ,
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
                            Data = _CUSTOMER.Customer+"  إذن شحن   "+tBL_SHIPMENT.TBL_ITEMS.Item,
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
            var _customers = db.TBL_CUSTOMER.Include(x => x.TBL_PAYMENT).Include(x => x.TBL_CUSTOMERTRANSACTION).Include(x => x.TBL_SHIPMENT);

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
            List<TBL_PAYMENT> tBL_PAYMENTs = db.TBL_PAYMENT.Where(x => DbFunctions.TruncateTime(x.Date) >= fromdate.Date && DbFunctions.TruncateTime(x.Date) <= todate.Date).ToList();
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
                        var priceSQ = db.TBL_EXTRAFEES.Where(x => x.ExtraFeesType_ID == tType && x.Item_ID == 1).FirstOrDefault().Amount;
                        var itemSQ = tBL_CUSTOMER.TBL_SHIPMENT.Where(x => x.CreateDate.Date >= fromdate.Date
                                  && x.CreateDate.Date <= todate.Date && x.Item_ID == 1 && x.Completed && x.Deleted == false).Sum(x => x.ActQuantity.Value);
                        var priceLQ = db.TBL_EXTRAFEES.Where(x => x.ExtraFeesType_ID == tType && x.Item_ID == 2).FirstOrDefault().Amount;
                        var itemLQ = tBL_CUSTOMER.TBL_SHIPMENT.Where(x => x.CreateDate.Date >= fromdate.Date
                                  && x.CreateDate.Date <= todate.Date && x.Item_ID == 2 && x.Completed && x.Deleted == false).Sum(x => x.ActQuantity.Value);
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

            //TBL_SHIPMENT tBL_SHIPMENTS = db.TBL_SHIPMENT.Where(x => x.ID == id).FirstOrDefault();
            //if (tBL_SHIPMENTS.TBL_PORTS != null)
            //{
            //    cm.Add(new TBL_SalesReport()
            //    {
            //        ID = tBL_SHIPMENTS.ID.ToString(),
            //        Num = tBL_SHIPMENTS.ID.ToString(),
            //        Company = tBL_SHIPMENTS.TBL_XCOMPANY.Name,
            //        Date = tBL_SHIPMENTS.Date.ToString(),
            //        Delivery = tBL_SHIPMENTS.TBL_DELIVERYTYPE.Name,
            //        DeliveryPlace = tBL_SHIPMENTS.DeliveryPlace,
            //        Quantity = tBL_SHIPMENTS.Quantity.ToString(),
            //        Rate = tBL_SHIPMENTS.TBL_RATES.Name,
            //        Size = tBL_SHIPMENTS.TBL_Sizes.Name,
            //        WS = tBL_SHIPMENTS.TBL_WS.Name,
            //        Port = tBL_SHIPMENTS.TBL_PORTS.Name,
            //        IsSigned = !tBL_SHIPMENTS.Signed,
            //        UserName = tBL_SHIPMENTS.TBL_Users.Name,
            //        Note = tBL_SHIPMENTS.DeliveryPlace
            //    });
            //}
            //else
            //{

            //}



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
            List<TBL_CUSTOMER> tBL_CUSTOMERs = db.TBL_CUSTOMER.Where(x=>x.ID!=10001).Include(x => x.TBL_CUSTOMERTRANSACTION).ToList();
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
                            Numberl = "رصيد المتعهدين حتى تاريخ" + fromdate.ToString("d")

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
            List<TBL_CUSTOMER> tBL_CUSTOMERs = db.TBL_CUSTOMER.Where(x=>x.ID!=10001).Include(x => x.TBL_CUSTOMERTRANSACTION).ToList();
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
                .Include(x => x.TBL_EXTRATOTAL)
                .Include(x => x.TBL_EXTRATOTAL.Select(e => e.TBL_EXTRAFEES))
                .Where(x => DbFunctions.TruncateTime(x.CreateDate) >= fromdate.Date 
                         && DbFunctions.TruncateTime(x.CreateDate) <= todate.Date 
                         && x.Deleted == false).ToList();

            if (customersList != null && customersList.Count > 0)
            {
                tBL_INVOICESs = tBL_INVOICESs.Where(x => customersList.Contains(int.Parse(x.Customer_ID.ToString()))).ToList();
            }

            decimal domQty = tBL_INVOICESs.Where(x => x.Item_ID == 1).Sum(x => (decimal?)x.Quantity) ?? 0;
            decimal comQty = tBL_INVOICESs.Where(x => x.Item_ID == 2).Sum(x => (decimal?)x.Quantity) ?? 0;
            
            // Value of Gas itself without extra fees
            decimal gasValue = tBL_INVOICESs.Sum(x => (decimal?)x.Total) ?? 0;
            
            decimal civilLiability = 0;
            decimal loading = 0;
            decimal taxes = 0;

            foreach (var inv in tBL_INVOICESs)
            {
                foreach (var extra in inv.TBL_EXTRATOTAL)
                {
                    if (extra.TBL_EXTRAFEES != null)
                    {
                        if (extra.TBL_EXTRAFEES.ExtraFees.Contains("مسئولية مدنية") || extra.TBL_EXTRAFEES.ExtraFees.Contains("المسئولية المدنية"))
                        {
                            civilLiability += extra.Total;
                        }
                        else if (extra.TBL_EXTRAFEES.ExtraFees.Contains("تحميل"))
                        {
                            loading += extra.Total;
                        }
                        else if (extra.TBL_EXTRAFEES.ExtraFees.Contains("ضرائب"))
                        {
                            taxes += extra.Total;
                        }
                    }
                }
            }

            cm.Add(new ReportModel()
            {
                ID = "1",
                Date = DateTime.Now,
                Data = "شركة بوتاجاسكو", // Name
                Numberl = fromdate.ToString("yyyy/MM/dd"), // From Date
                Numberll = todate.ToString("yyyy/MM/dd"), // To Date
                Num = domQty, // Domestic 12.5 Qty
                Numl = comQty, // Commercial 25 Qty
                Numll = gasValue, // Gas Value
                Dec = civilLiability, // Civil Liability
                Decl = loading, // Loading
                Decll = taxes // Taxes
            });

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
            decimal totalPlanned = ws != null ? ws.Quantity : 0m;

            vm.TotalPlannedTons = totalPlanned;

            var startDate = new DateTime(year.Value, month.Value, 1);
            var endDate = new DateTime(year.Value, month.Value, daysInMonth);

            var incomingGasData = db.TBL_INCOMINGGAS
                .Where(x => DbFunctions.TruncateTime(x.Date) >= startDate && DbFunctions.TruncateTime(x.Date) <= endDate)
                .Select(x => new { Date = x.Date, x.Quantity })
                .ToList();

            var shipmentData = db.TBL_SHIPMENT
                .Where(x => x.Completed && x.Deleted == false && DbFunctions.TruncateTime(x.Date) >= startDate && DbFunctions.TruncateTime(x.Date) <= endDate)
                .Select(x => new { x.Date, x.Item_ID, x.TBL_CUSTOMER.Type_ID, x.ActQuantity })
                .ToList();

            for (int i = 1; i <= daysInMonth; i++)
            {
                var currentDate = new DateTime(year.Value, month.Value, i);
                
                var row = new FactoryProductionRow();
                row.DateString = currentDate.ToString("dd-MMM", new System.Globalization.CultureInfo("en-US"));
                row.PlannedTons = Math.Round(totalPlanned / daysInMonth, 3);
                
                row.ImportedGasTons = incomingGasData.Where(x => x.Date.Date == currentDate).Sum(x => x.Quantity);

                var totalS = (decimal)(shipmentData.Where(x => x.Date.Date == currentDate && x.Item_ID == 1).Sum(x => x.ActQuantity) ?? 0);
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
    }
}