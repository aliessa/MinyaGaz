using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace DynamicsTrade.Models
{
    [MetadataType(typeof(CustomerShareMetadata))]
    public partial class TBL_CUSTOMERSHARE
    {

    }
    public class CustomerShareMetadata
    {
        [Display(Name = "ID", ResourceType = typeof(Resources.Resource))]
        public long ID { get; set; }
        [Display(Name = "Customer_ID", ResourceType = typeof(Resources.Resource))]
        public long Customer_ID { get; set; }
        [Display(Name = "TradeOrder", ResourceType = typeof(Resources.Resource))]
        public long TradeOrder_ID { get; set; }
        [Display(Name = "QuantityS", ResourceType = typeof(Resources.Resource))]
        public int QuantityS { get; set; }
        [Display(Name = "QuantityL", ResourceType = typeof(Resources.Resource))]
        public int QuantityL { get; set; }
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        [Display(Name = "Date", ResourceType = typeof(Resources.Resource))]
        public System.DateTime Date { get; set; }
        [Display(Name = "User_ID", ResourceType = typeof(Resources.Resource))]
        public string User_ID { get; set; }
        [Display(Name = "CreateDate", ResourceType = typeof(Resources.Resource))]
        public System.DateTime CreateDate { get; set; }

    }
}