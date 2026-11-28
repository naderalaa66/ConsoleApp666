using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp666.Models
{
    internal class Manager
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]

        public int Id { get; set; }
        [MaxLength(70)]

        public string FullName { get; set; }
        [MaxLength(70)]

        public string Email { get; set; }
        [MaxLength(70)]


        public string PhoneNumber { get; set; }
        public DateTime HireDate { get; set; }

        public Branch ManegerBranch { get; set; }




    }
}
