using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERPProject_Model
{
    public class TopicWiseMcqsQuestionModel
    {
        public int TopicId { get; set; }
        public string TopicName { get; set; }
        public int ContentId { get; set; }
        public string ContentName { get; set; }
        public int McqsQuestionId { get; set; }
        public string Question { get; set; }
        public string Option1 { get; set; }
        public string Option2 { get; set; }
        public string Option3 { get; set; }
        public string Option4 { get; set; }
        public int CorrectOptionNumber { get; set; }
        public int Flag { get; set; }
    }
}
