using DynamicsTrade.Models;
using Microsoft.Reporting.WebForms;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace DynamicsTrade.Controllers
{
    public class ReportController : Controller
    {
        private DynamicsTradeEntities db = new DynamicsTradeEntities();
        // GET: Report
        public ActionResult Index()
        {
            return View();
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
                        //Date = tBL_INVOICES.CreateDate.Value.Date,
                        Quantity = tBL_SHIPMENT.Quantity,
                        price = tBL_EXTRAFEES.Amount,
                        amount = tBL_SHIPMENT.Quantity * tBL_EXTRAFEES.Amount,
                        Completed = tBL_SHIPMENT.Completed,
                        //CreateDate = tBL_INVOICES.CreateDate.Value,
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
    }
}