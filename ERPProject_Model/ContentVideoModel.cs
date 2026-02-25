using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERPProject_Model
{
    public class ContentVideoModel
    {
        public int VideoId { get; set; }
        public string VideoTitle { get; set; }
        public string VideoUrl { get; set; }
        public int ContentId { get; set; }
        public string ContentName { get; set; }
        public string Description { get; set; }
        public int Flag { get; set; }
    }
}
