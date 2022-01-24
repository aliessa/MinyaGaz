using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace DynamicsTrade.Models
{

    [MetadataType(typeof(WSMetadata))]
    public partial class TBL_WS
    {
    }
    public class WSMetadata
    {
        [Display(Name = "ID", ResourceType = typeof(Resources.Resource))]
        public long ID { get; set; }
        [Display(Name = "WS", ResourceType = typeof(Resources.Resource))]
        public string WS { get; set; }

        [Display(Name = "EquationRate", ResourceType = typeof(Resources.Resource))]
        public Nullable<decimal> EquationRate { get; set; }

        [Display(Name = "Quantity", ResourceType = typeof(Resources.Resource))]
        public int Quantity { get; set; }
        [Display(Name = "CreateDate", ResourceType = typeof(Resources.Resource))]
        public System.DateTime CreateDate { get; set; }
        [Display(Name = "User_ID", ResourceType = typeof(Resources.Resource))]
        public string User_ID { get; set; }
    }
}