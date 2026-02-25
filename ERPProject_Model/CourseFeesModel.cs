using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERPProject_Model
{
    public class CourseFeesModel
    {
        public int FeesId { get; set; }
        
        public int CourseId { get; set; }
        public string CourseName { get; set; }
        public int CourseCode { get; set; }
        public string Description { get; set; }
        public string FeesMode { get; set; }
        public float FeesAmount { get; set; }
        public float Gst { get; set; }
        public int Flag { get; set; }
    }
}
