using System;
using System.Collections.Generic;

namespace DynamicsTrade.Models
{
    public class FactoryProductionRow
    {
        public string DateString { get; set; }
        public decimal PlannedTons { get; set; }
        public decimal ImportedGasTons { get; set; }
        public decimal ContractorDomestic { get; set; }
        public decimal ContractorCommercial { get; set; }
        public decimal ProductionTons { get; set; }
        public string Notes { get; set; }
    }

    public class FactoryProductionViewModel
    {
        public FactoryProductionViewModel()
        {
            DailyData = new List<FactoryProductionRow>();
        }

        public int Month { get; set; }
        public int Year { get; set; }
        public string MonthName { get; set; }

        public List<FactoryProductionRow> DailyData { get; set; }

        public decimal TotalPlannedTons { get; set; }
        public decimal TotalImportedGasTons { get; set; }
        public decimal TotalContractorDomestic { get; set; }
        public decimal TotalContractorCommercial { get; set; }
        public decimal TotalProductionTons { get; set; }

        public decimal ImportedGasPercentage { get; set; }
        public decimal OperatingPercentage { get; set; }
        public decimal ExecutionPercentage { get; set; }
    }
}
