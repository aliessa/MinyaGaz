using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace DynamicsTrade.Models
{
    [MetadataType(typeof(PaymentMetadata))]
    public partial class TBL_PAYMENT
    {
        public HttpPostedFileBase ImageFile { get; set; }
    }
    public class PaymentMetadata
    {
        [Display(Name = "ID", ResourceType = typeof(Resources.Resource))]
        public long ID { get; set; }
        [Range(0, double.MaxValue, ErrorMessage = "The value must be greater than 0")]
        [Display(Name = "Amount", ResourceType = typeof(Resources.Resource))]
        public decimal Amount { get; set; }

        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        [Display(Name = "Date", ResourceType = typeof(Resources.Resource))]
        public Nullable<System.DateTime> Date { get; set; }

        [Display(Name = "Note", ResourceType = typeof(Resources.Resource))]
        public string Note { get; set; }
        [Display(Name = "Account_ID", ResourceType = typeof(Resources.Resource))]
        public long Account_ID { get; set; }
        [Display(Name = "Customer_ID", ResourceType = typeof(Resources.Resource))]
        public long Customer_ID { get; set; }
        [Display(Name = "User_ID", ResourceType = typeof(Resources.Resource))]
        public string User_ID { get; set; }
        [Display(Name = "CreateDate", ResourceType = typeof(Resources.Resource))]
        public System.DateTime CreateDate { get; set; }
    }
}