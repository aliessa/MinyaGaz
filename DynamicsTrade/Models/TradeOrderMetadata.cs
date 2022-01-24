using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using DynamicsTrade.Resources;

namespace DynamicsTrade.Models
{
    [MetadataType(typeof(TradeOrderMetadata))]
    public partial class TBL_TRADEORDER
    {
        public HttpPostedFileBase ImageFile { get; set; }
    }
    
        public class TradeOrderMetadata
    {
        [Display(Name = "ID", ResourceType = typeof(Resources.Resource))]
        public long ID { get; set; }
        [DataType(DataType.MultilineText)]
        [Display(Name = "Data", ResourceType = typeof(Resources.Resource))]
        public string Data { get; set; }
        [Display(Name = "OrderType_ID", ResourceType = typeof(Resources.Resource))]
        public long OrderType_ID { get; set; }
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        [Display(Name = "Date", ResourceType = typeof(Resources.Resource))]
        public System.DateTime Date { get; set; }
        [Display(Name = "CustomerShareL", ResourceType = typeof(Resources.Resource))]
        public int CustomerShareL { get; set; }
        [Display(Name = "CustomerShareS", ResourceType = typeof(Resources.Resource))]
        public int CustomerShareS { get; set; }
        [Display(Name = "FactoryShare", ResourceType = typeof(Resources.Resource))]
        public int FactoryShare { get; set; }
        [Display(Name = "CustomerUsedShareS", ResourceType = typeof(Resources.Resource))]
        public Nullable<int> CustomerUsedShareS { get; set; }
        [Display(Name = "CustomerUsedShareL", ResourceType = typeof(Resources.Resource))]
        public Nullable<int> CustomerUsedShareL { get; set; }
        [Display(Name = "FactoryUsedShare", ResourceType = typeof(Resources.Resource))]
        public Nullable<int> FactoryUsedShare { get; set; }
        [Display(Name = "Archive", ResourceType = typeof(Resources.Resource))]
        public string Archive { get; set; }
        [Display(Name = "User_ID", ResourceType = typeof(Resources.Resource))]
        public Nullable<long> User_ID { get; set; }
        [Display(Name = "CreateDate", ResourceType = typeof(Resources.Resource))]
        public Nullable<System.DateTime> CreateDate { get; set; }

        public HttpPostedFileBase ImageFile { get; set; }

    }
}