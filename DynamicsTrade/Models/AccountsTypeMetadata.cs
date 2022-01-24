using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace DynamicsTrade.Models
{
    [MetadataType(typeof(AccountsTypeMetadata))]
    public partial class TBL_ACCOUNTTYPE
    {

    }
    public class AccountsTypeMetadata
    {
        
        [Display(Name = "ID", ResourceType = typeof(Resources.Resource))]
        public long ID { get; set; }

        [Display(Name = "Type", ResourceType = typeof(Resources.Resource))]
        public string Type { get; set; }


        [Display(Name = "User_ID", ResourceType = typeof(Resources.Resource))]
        public string User_ID { get; set; }
        [Display(Name = "CreateDate", ResourceType = typeof(Resources.Resource))]
        public System.DateTime CreateDate { get; set; }
    }
}