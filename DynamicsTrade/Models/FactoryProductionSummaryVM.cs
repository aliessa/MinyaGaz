using System;
using System.Collections.Generic;

namespace DynamicsTrade.Models
{
    public class FactoryProductionSummaryVM
    {
        public DateTime Date { get; set; }
        public decimal PlannedTons { get; set; }
        public decimal IncomingGasTons { get; set; }
        public decimal OutputHousehold { get; set; }
        public decimal OutputCommercial { get; set; }
        public decimal EquivalentProductionTons { get; set; }
        public string Notes { get; set; }
    }

    public class FactoryProductionReportVM
    {
        public List<FactoryProductionSummaryVM> DailySummaries { get; set; }
        public decimal TotalPlannedTons { get; set; }
        public decimal TotalIncomingGasTons { get; set; }
        public decimal TotalOutputHousehold { get; set; }
        public decimal TotalOutputCommercial { get; set; }
        public decimal TotalEquivalentProductionTons { get; set; }
        
        public decimal RatioIncomingToDate { get; set; }
        public decimal RatioOperating { get; set; }
        public decimal RatioExecution { get; set; }
        
        public string ReportMonthYear { get; set; }
    }
}
