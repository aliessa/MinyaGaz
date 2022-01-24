using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace DynamicsTrade.Models
{

    [MetadataType(typeof(CustomerTypeMetadata))]
    public partial class TBL_CUSTOMERTYPE
    {

    }
    public class CustomerTypeMetadata
    {

        [Display(Name = "ID", ResourceType = typeof(Resources.Resource))]
        public long ID { get; set; }
        [Display(Name = "CusType", ResourceType = typeof(Resources.Resource))]
        public string CusType { get; set; }


        [Display(Name = "User_ID", ResourceType = typeof(Resources.Resource))]
        public string User_ID { get; set; }
        [Display(Name = "CreateDate", ResourceType = typeof(Resources.Resource))]
        public System.DateTime CreateDate { get; set; }

    }
}