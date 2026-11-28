using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp666.Models
{
    internal class Branch
    {
        [MaxLength(100)]
        public string Name { get; set; }
        [Key]
        [MaxLength(50)]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]

        public string Code { get; set; }

        [MaxLength(100)]

        public string Address { get; set; }
        [MaxLength(50)]

        public string PhoneNumber { get; set; }


        [ForeignKey(nameof(BranchManeger))]
        public int ManagerId { get; set; }
        public Manager BranchManeger { get; set; }
        public ICollection<Account> accounts { get; set; } = new HashSet<Account>();

    }
}
