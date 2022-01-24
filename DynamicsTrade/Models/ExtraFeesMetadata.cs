using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace DynamicsTrade.Models
{

    [MetadataType(typeof(ExtraFeesMetadata))]
    public partial class TBL_EXTRAFEES
    {

    }

    public class ExtraFeesMetadata
    {

        [Display(Name = "ID", ResourceType = typeof(Resources.Resource))]
        public long ID { get; set; }
        [Display(Name = "ExtraFees", ResourceType = typeof(Resources.Resource))]
        public string ExtraFees { get; set; }
        [DisplayFormat(DataFormatString = "{0:n3}", ApplyFormatInEditMode = true)]
        [Display(Name = "Amount", ResourceType = typeof(Resources.Resource))]
        public decimal Amount { get; set; }
        [Display(Name = "CustomerType_ID", ResourceType = typeof(Resources.Resource))]
        public long CustomerType_ID { get; set; }
        [Display(Name = "Item_ID", ResourceType = typeof(Resources.Resource))]
        public long Item_ID { get; set; }

    }
}