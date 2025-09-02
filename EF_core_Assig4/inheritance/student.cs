using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_core_Assig4.inheritance
{
    internal class student : user
    {
        
        public int stud_id { get; set; }
        public string stud_name { get; set; }
    }
}
    