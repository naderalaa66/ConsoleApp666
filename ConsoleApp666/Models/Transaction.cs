using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp666.Models
{
    internal class Transaction
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]

        public int TransactionNumber { get; set; }
        public DateTime TransactionDate { get; set; }
        [Column(TypeName ="decimal(18,2)")]
        public decimal Amount { get; set; }
        [MaxLength(70)]

        public string TransactionType { get; set; }
        public  string ? Note { get; set; }
        [ForeignKey(nameof(account))]
        public int? AccountId { get; set; }
        public Account? account { get; set; }
    }
}
