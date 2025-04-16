using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace DynamicsTrade.Models
{

    [MetadataType(typeof(IncomingGazMetadata))]
    public partial class TBL_INCOMINGGAS
    {

    }
    public class IncomingGazMetadata
    {
        [Display(Name = "ID", ResourceType = typeof(Resources.Resource))]
        public long ID { get; set; }

        [Display(Name = "Name", ResourceType = typeof(Resources.Resource))]
        public string Name { get; set; }

        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        [Display(Name = "Date", ResourceType = typeof(Resources.Resource))]
        public DateTime Date { get; set; }
        [Required]
        [Range(0, double.MaxValue, ErrorMessage = "The value must be greater than 0")]
        [Display(Name = "Quantity", ResourceType = typeof(Resources.Resource))]
        public decimal Quantity { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "The value must be greater than 0")]
        [Display(Name = "Price", ResourceType = typeof(Resources.Resource))]
        public Nullable<decimal> Price { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "The value must be greater than 0")]
        [Display(Name = "Total", ResourceType = typeof(Resources.Resource))]
        public Nullable<decimal> Total { get; set; }

        [Display(Name = "WS_ID", ResourceType = typeof(Resources.Resource))]
        public long WS_ID { get; set; }
        [Required]
        [Range(0, double.MaxValue, ErrorMessage = "The value must be greater than 0")]
        [Display(Name = "InvoiceNumber", ResourceType = typeof(Resources.Resource))]
        public Nullable<int> InvoiceNumber { get; set; }
        [Required]
        [Range(0, double.MaxValue, ErrorMessage = "The value must be greater than 0")]
        [Display(Name = "ShipmentNumber", ResourceType = typeof(Resources.Resource))]
        public Nullable<int> ShipmentNumber { get; set; }
        [Required]
        [Display(Name = "CarID", ResourceType = typeof(Resources.Resource))]
        public string CarNumber { get; set; }
        [Required]
        [Display(Name = "Driver", ResourceType = typeof(Resources.Resource))]
        public string Driver { get; set; }
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        [Display(Name = "CreateDate", ResourceType = typeof(Resources.Resource))]
        public System.DateTime CreateDate { get; set; }

        [Display(Name = "User_ID", ResourceType = typeof(Resources.Resource))]
        public string User_ID { get; set; }
    }
}