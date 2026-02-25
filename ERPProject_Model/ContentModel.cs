using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERPProject_Model
{
    public class ContentModel
    {
        public int Id { get; set; }
        public int CouresId { get; set; }
        public string CourseName { get; set; }
        public int CourseCode { get; set; }
        public int TopicId { get; set; }
        public string TopicName { get; set; }
        public int ContentId { get; set; }
        public string ContentName { get; set; }
        public int Flag { get; set; }
    }
}
