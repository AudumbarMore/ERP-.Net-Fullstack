using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERPProject_Model
{
    public class TopicModel
    {
        public int TopicId { get; set; }
        public string TopicName { get; set; }
        public string ContentName { get; set; }

        public string Description { get; set; }
        public int Flag { get; set; }
        public bool IsSelected { get; set; }
      

        }

    }

