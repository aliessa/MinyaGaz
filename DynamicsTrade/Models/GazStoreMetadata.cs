using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace DynamicsTrade.Models
{

    [MetadataType(typeof(GazStoreMetadata))]
    public partial class TBL_GazStore
    {

    }

    public class GazStoreMetadata
    {
        [Display(Name = "ID", ResourceType = typeof(Resources.Resource))]
        public long ID { get; set; }
        [Display(Name = "Date", ResourceType = typeof(Resources.Resource))]
        public Nullable<System.DateTime> Date { get; set; }
        [Display(Name = "Note", ResourceType = typeof(Resources.Resource))]
        public string Note { get; set; }
        [Display(Name = "TankTotal", ResourceType = typeof(Resources.Resource))]
        [DisplayFormat(DataFormatString = "{0:#,##0.0000#}", ApplyFormatInEditMode = true)]
        public Nullable<decimal> TankTotal { get; set; }
        [Display(Name = "TankRead", ResourceType = typeof(Resources.Resource))]
        public decimal TankReadX { get; set; }
        [Display(Name = "Pressure", ResourceType = typeof(Resources.Resource))]
        public decimal PressureX { get; set; }
        [Display(Name = "Temperature", ResourceType = typeof(Resources.Resource))]
        public long TemperatureX { get; set; }
        [Display(Name = "LeqM2", ResourceType = typeof(Resources.Resource))]
        [DisplayFormat(DataFormatString = "{0:#,##0.000#}", ApplyFormatInEditMode = true)]
        public Nullable<decimal> LeqM2X { get; set; }
        [Display(Name = "LeqTon", ResourceType = typeof(Resources.Resource))]
        [DisplayFormat(DataFormatString = "{0:#,##0.000#}", ApplyFormatInEditMode = true)]
        public Nullable<decimal> LeqTonX { get; set; }
        [Display(Name = "GazQuantity", ResourceType = typeof(Resources.Resource))]
        [DisplayFormat(DataFormatString = "{0:#,##0.000#}", ApplyFormatInEditMode = true)]
        public Nullable<decimal> GazQuantityX { get; set; }
        [Display(Name = "Total", ResourceType = typeof(Resources.Resource))]
        [DisplayFormat(DataFormatString = "{0:#,##0.000#}", ApplyFormatInEditMode = true)]
        public Nullable<decimal> TotalX { get; set; }
        [Display(Name = "TankRead", ResourceType = typeof(Resources.Resource))]
        public decimal TankReadY { get; set; }
        [Display(Name = "Pressure", ResourceType = typeof(Resources.Resource))]
        public decimal PressureY { get; set; }
        [Display(Name = "Temperature", ResourceType = typeof(Resources.Resource))]
        public long TemperatureY { get; set; }
        [Display(Name = "LeqM2", ResourceType = typeof(Resources.Resource))]
        [DisplayFormat(DataFormatString = "{0:#,##0.000#}", ApplyFormatInEditMode = true)]
        public Nullable<decimal> LeqM2Y { get; set; }
        [Display(Name = "LeqTon", ResourceType = typeof(Resources.Resource))]
        [DisplayFormat(DataFormatString = "{0:#,##0.000#}", ApplyFormatInEditMode = true)]
        public Nullable<decimal> LeqTonY { get; set; }
        [Display(Name = "GazQuantity", ResourceType = typeof(Resources.Resource))]
        [DisplayFormat(DataFormatString = "{0:#,##0.000#}", ApplyFormatInEditMode = true)]
        public Nullable<decimal> GazQuantityY { get; set; }
        [Display(Name = "Total", ResourceType = typeof(Resources.Resource))]
        [DisplayFormat(DataFormatString = "{0:#,##0.000#}", ApplyFormatInEditMode = true)]
        public Nullable<decimal> TotalY { get; set; }
        [Display(Name = "TankRead", ResourceType = typeof(Resources.Resource))]
        public decimal TankReadZ { get; set; }
        [Display(Name = "Pressure", ResourceType = typeof(Resources.Resource))]
        public decimal PressureZ { get; set; }
        [Display(Name = "Temperature", ResourceType = typeof(Resources.Resource))]
        public long TemperatureZ { get; set; }
        [Display(Name = "LeqM2", ResourceType = typeof(Resources.Resource))]
        [DisplayFormat(DataFormatString = "{0:#,##0.000#}", ApplyFormatInEditMode = true)]
        public Nullable<decimal> LeqM2Z { get; set; }
        [Display(Name = "LeqTon", ResourceType = typeof(Resources.Resource))]
        [DisplayFormat(DataFormatString = "{0:#,##0.000#}", ApplyFormatInEditMode = true)]
        public Nullable<decimal> LeqTonZ { get; set; }
        [Display(Name = "GazQuantity", ResourceType = typeof(Resources.Resource))]
        [DisplayFormat(DataFormatString = "{0:#,##0.000#}", ApplyFormatInEditMode = true)]
        public Nullable<decimal> GazQuantityZ { get; set; }
        [Display(Name = "Total", ResourceType = typeof(Resources.Resource))]
        [DisplayFormat(DataFormatString = "{0:#,##0.000#}", ApplyFormatInEditMode = true)]
        public Nullable<decimal> TotalZ { get; set; }
        [Display(Name = "TotalAll", ResourceType = typeof(Resources.Resource))]
        [DisplayFormat(DataFormatString = "{0:#,##0.000#}", ApplyFormatInEditMode = true)]
        public Nullable<decimal> Total { get; set; }
        [Display(Name = "WSQuantity", ResourceType = typeof(Resources.Resource))]
        [DisplayFormat(DataFormatString = "{0:#,##0.000#}", ApplyFormatInEditMode = true)]
        public Nullable<int> WSQuantity { get; set; }
        [Display(Name = "DiffQuantity", ResourceType = typeof(Resources.Resource))]
        [DisplayFormat(DataFormatString = "{0:#,##0.000#}", ApplyFormatInEditMode = true)]
        public Nullable<decimal> DiffQuantity { get; set; }
        [Display(Name = "Diffpercent", ResourceType = typeof(Resources.Resource))]
        [DisplayFormat(DataFormatString = "{0:#,##0.000#}", ApplyFormatInEditMode = true)]
        public Nullable<decimal> Diffpercent { get; set; }

    }
}