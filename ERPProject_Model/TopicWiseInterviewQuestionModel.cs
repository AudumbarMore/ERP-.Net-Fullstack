using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERPProject_Model
{
    public class TopicWiseInterviewQuestionModel
    {
        public int TopicId { get; set; }
        public string TopicName { get; set; }

        public int ContentId { get; set; }
        public string ContentName { get; set; }
        public int InterviewQuestionId { get; set; }
        public string InterviewQuestion { get; set; }
        public string Explaination { get; set; }
        public int Flag { get; set; }
    }
}
