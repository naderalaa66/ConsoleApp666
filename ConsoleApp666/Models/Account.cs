using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp666.Models
{
    internal class Account
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public  int AccountNumber { get; set; }
        public int CurrentBalance { get; set; }
        [MaxLength(50)]
        public string AccountType { get; set; }
        public DateTime opeing { get; set; }
        [ForeignKey(nameof(branch))]
        public string? BranchId { get; set; }
        public Branch? branch { get; set; }
        public ICollection<Transaction> accounts { get; set; } = new HashSet<Transaction>();
        public ICollection<CustomerAccount> Accountcustomer { get; set; } = new HashSet<CustomerAccount>();






    }
}
