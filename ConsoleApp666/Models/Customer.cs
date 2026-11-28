using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp666.Models
{
    internal  class Customer
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]

        public int Id { get; set; }

        [MaxLength(100)]

        public  string FullName { get; set; }

        [MaxLength(100)]

        public  string Email { get; set; }
        [MaxLength(100)]

        public  string PhoneNumber { get; set; }
        [MaxLength(50)]

        public  string CustomerType { get; set; }
        [MaxLength(100)]

        public  string Address { get; set; }
        public  DateTime DateOfBirth { get; set; }
        public  string NationalId { get; set; }

        public  ICollection<CustomerAccount> customerAccount { get; set; } = new HashSet<CustomerAccount>();




    }
}
