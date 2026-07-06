using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DynamicsTrade.Models
{
    public class ReportModel
    {
        public string ID { get; set; }
        public string Name { get; set; }
        public DateTime Date { get; set; }
        public string Data { get; set; }
        public string Datal { get; set; }
        public string Datall { get; set; }
        public string Number { get; set; }
        public string Numberl { get; set; }
        public string Numberll { get; set; }
        public decimal Num { get; set; }
        public decimal Numl { get; set; }
        public decimal Numll { get; set; }
        public decimal Dec { get; set; }
        public decimal Decl { get; set; }
        public decimal Decll { get; set; }
    }

    public class StationExecutionComparisonModel
    {
        public string GroupName { get; set; }
        
        public decimal QuotaDomestic { get; set; }
        public decimal QuotaCommercial { get; set; }
        
        public decimal ExecutedDomestic { get; set; }
        public decimal ExecutedCommercial { get; set; }
        
        public string PercentageDomestic
        {
            get { return QuotaDomestic > 0 ? (ExecutedDomestic / QuotaDomestic * 100M).ToString("0.##") + "%" : "0%"; }
        }
        
        public string PercentageCommercial
        {
            get { return QuotaCommercial > 0 ? (ExecutedCommercial / QuotaCommercial * 100M).ToString("0.##") + "%" : "0%"; }
        }
    }

    public class IncomingGasReportModel
    {
        public DateTime Date { get; set; }
        public int TruckCount { get; set; }
        public decimal Quantity { get; set; }
        public string Notes { get; set; }
    }

    public class PackedCylindersReportModel
    {
        public string ContractorName { get; set; }
        public string Destination { get; set; }
        public string District { get; set; }
        public int DomesticQuantity { get; set; }
        public int CommercialQuantity { get; set; }
    }

    public class TotalContractorsReportModel
    {
        public string ContractorName { get; set; }
        public string Destination { get; set; }
        public string District { get; set; }
        public int DomesticQuantity { get; set; }
        public int CommercialQuantity { get; set; }
        public long TypeID { get; set; }
    }
}