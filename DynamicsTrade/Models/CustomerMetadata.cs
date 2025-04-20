using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace DynamicsTrade.Models
{
    [MetadataType(typeof(CustomerMetadata))]
    public partial class TBL_CUSTOMER
    {

    }
    public class CustomerMetadata
    {
        [Display(Name = "ID", ResourceType = typeof(Resources.Resource))]
        public long ID { get; set; }

        [Display(Name = "Customer_ID", ResourceType = typeof(Resources.Resource))]
        public string Customer { get; set; }

        [Display(Name = "Balance", ResourceType = typeof(Resources.Resource))]
        public decimal Balance { get; set; }

        [Display(Name = "StockS", ResourceType = typeof(Resources.Resource))]
        //[Range(0, double.MaxValue, ErrorMessage = "The value must be greater than 0")]
        public int StockS { get; set; }

        [Display(Name = "StockL", ResourceType = typeof(Resources.Resource))]
        //[Range(0, double.MaxValue, ErrorMessage = "The value must be greater than 0")]
        public int StockL { get; set; }

        [Display(Name = "Type_ID", ResourceType = typeof(Resources.Resource))]
        public long Type_ID { get; set; }

        [Display(Name = "CreditMode", ResourceType = typeof(Resources.Resource))]
        public bool CreditMode { get; set; }

        [Display(Name = "Deleted", ResourceType = typeof(Resources.Resource))]
        public bool Deleted { get; set; }

        [Display(Name = "TaxID", ResourceType = typeof(Resources.Resource))]
        public string TaxID { get; set; }

        [Display(Name = "country", ResourceType = typeof(Resources.Resource))]
        public string country { get; set; }

        [Display(Name = "governate", ResourceType = typeof(Resources.Resource))]
        public string governate { get; set; }

        [Display(Name = "regionCity", ResourceType = typeof(Resources.Resource))]
        public string regionCity { get; set; }

        [Display(Name = "street", ResourceType = typeof(Resources.Resource))]
        public string street { get; set; }

        [Display(Name = "CarID", ResourceType = typeof(Resources.Resource))]
        public string CarID { get; set; }
        [Display(Name = "Driver", ResourceType = typeof(Resources.Resource))]
        public string Driver { get; set; }


        [Display(Name = "User_ID", ResourceType = typeof(Resources.Resource))]
        public string User_ID { get; set; }
        [Display(Name = "CreateDate", ResourceType = typeof(Resources.Resource))]
        public System.DateTime CreateDate { get; set; }

        
    }
}