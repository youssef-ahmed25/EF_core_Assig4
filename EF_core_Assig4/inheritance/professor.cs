using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_core_Assig4.inheritance
{
    internal class professor : user
    {
        
        public int prof_id { get; set; }
        public string prof_name { get; set; }
    }
}
