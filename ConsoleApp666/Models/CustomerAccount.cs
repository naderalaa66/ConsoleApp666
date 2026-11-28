using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp666.Models
{
    [PrimaryKey(nameof(AccountId),nameof(CustomerId))]
    
    internal class CustomerAccount
    {
        
        [ForeignKey(nameof(account))]
        public int AccountId { get; set; }
        public Account? account { get; set; } 

        [ForeignKey(nameof(customers))]
        public int CustomerId { get; set; }
        public Customer? customers { get; set; }
        [MaxLength(50)]

        public string OwnershipType { get; set; }
        public DateTime OwnershipData { get; set; }
        [MaxLength(50)]

        public string AccountStatus { get; set; }




    }
}
