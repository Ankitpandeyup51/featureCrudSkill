using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace featureCrudSkill.Models
{
    public class RModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
       public string Email { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public string Gender { get; set; }
        public DateTime Dob { get; set; }
        public string password { get; set; }
        public string ConfirmPassword { get; set; }
       
    }
}