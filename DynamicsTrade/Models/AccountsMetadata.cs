using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace DynamicsTrade.Models
{
    [MetadataType(typeof(AccountsMetadata))]
    public partial class TBL_ACCOUNTS
    {

    }
    public class AccountsMetadata
    {
        

        [Display(Name = "ID", ResourceType = typeof(Resources.Resource))]
        public long ID { get; set; }

        [Required]
        [StringLength(100, ErrorMessage = "String Length Error")]
        [Display(Name = "Account", ResourceType = typeof(Resources.Resource))]
        public string Account { get; set; }

        [Display(Name = "Balance", ResourceType = typeof(Resources.Resource))]
        public decimal Balance { get; set; }

        [Display(Name = "AccountType_ID", ResourceType = typeof(Resources.Resource))]
        public long AccountType_ID { get; set; }


        [Display(Name = "User_ID", ResourceType = typeof(Resources.Resource))]
        public string User_ID { get; set; }
        [Display(Name = "CreateDate", ResourceType = typeof(Resources.Resource))]
        public System.DateTime CreateDate { get; set; }





    }
}