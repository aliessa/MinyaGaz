using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace DynamicsTrade.Models
{
    [MetadataType(typeof(ShipmentMetadata))]
    public partial class TBL_SHIPMENT
    {

        public string customerName { get; set; }
        public string dest { get; set; }
        public string location { get; set; }
        public string itemName { get; set; }
        public Nullable<decimal> price { get; set; }
        public Nullable<decimal> amount { get; set; }
    }
    public class ShipmentMetadata
    {
        [Display(Name = "ID", ResourceType = typeof(Resources.Resource))]
        public long ID { get; set; }
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        [Display(Name = "Date", ResourceType = typeof(Resources.Resource))]
        public System.DateTime Date { get; set; }
        [Range(0, double.MaxValue, ErrorMessage = "The value must be greater than 0")]
        [Display(Name = "Quantity", ResourceType = typeof(Resources.Resource))]
        public int Quantity { get; set; }
        [Display(Name = "ActQuantity", ResourceType = typeof(Resources.Resource))]
        public Nullable<int> ActQuantity { get; set; }
        [DisplayFormat(DataFormatString = "{0:0.00000}", ApplyFormatInEditMode = true)]
        //[DisplayFormat(DataFormatString = "{0:#,#.######}", ApplyFormatInEditMode = true)]
        [Display(Name = "TotalAmount", ResourceType = typeof(Resources.Resource))]
        public Nullable<decimal> TotalAmount { get; set; }
        [Display(Name = "CarID", ResourceType = typeof(Resources.Resource))]
        public string CarID { get; set; }
        [Display(Name = "Driver", ResourceType = typeof(Resources.Resource))]
        public string Driver { get; set; }

        [Display(Name = "Customer_ID", ResourceType = typeof(Resources.Resource))]
        public long Customer_ID { get; set; }

        [Display(Name = "Item_ID", ResourceType = typeof(Resources.Resource))]
        public long Item_ID { get; set; }

        [Display(Name = "Completed", ResourceType = typeof(Resources.Resource))]
        public bool Completed { get; set; }

        [Display(Name = "Deleted", ResourceType = typeof(Resources.Resource))]
        public bool Deleted { get; set; }

        [Display(Name = "User_ID", ResourceType = typeof(Resources.Resource))]
        public string User_ID { get; set; }
        [Display(Name = "CreateDate", ResourceType = typeof(Resources.Resource))]
        public System.DateTime CreateDate { get; set; }
    }
}