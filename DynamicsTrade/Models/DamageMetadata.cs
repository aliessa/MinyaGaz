using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace DynamicsTrade.Models
{
    [MetadataType(typeof(DamageMetadata))]
    public partial class TBL_DAMAGE
    {
    }
    public class DamageMetadata
    {

        [Display(Name = "ID", ResourceType = typeof(Resources.Resource))]
        public long ID { get; set; }

        [Display(Name = "Note", ResourceType = typeof(Resources.Resource))]
        public string Note { get; set; }

        [Display(Name = "Quantity", ResourceType = typeof(Resources.Resource))]
        public int Quantity { get; set; }

        [Display(Name = "Total", ResourceType = typeof(Resources.Resource))]
        public decimal Total { get; set; }

        [Display(Name = "Customer_ID", ResourceType = typeof(Resources.Resource))]
        public long Customer_ID { get; set; }

        [Display(Name = "DamageType_ID", ResourceType = typeof(Resources.Resource))]
        public long DamageType_ID { get; set; }

        [Display(Name = "Shipment_ID", ResourceType = typeof(Resources.Resource))]
        public long Shipment_ID { get; set; }

        [Display(Name = "User_ID", ResourceType = typeof(Resources.Resource))]
        public Nullable<long> User_ID { get; set; }
        [Display(Name = "CreateDate", ResourceType = typeof(Resources.Resource))]
        public Nullable<System.DateTime> CreateDate { get; set; }

    }
}