using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERPProject_Model
{
    public class InterviewQuestionAnswersModel
    {
        public int AnswerId { get; set; }
        public string InterviewAnswers { get; set; }
        public string AnswerExplaination { get; set; }
        public int InterviewQuestionId { get; set; }
        public string InterviewQuestion { get; set; }
        public string Explaination { get; set; }
        public int Flag { get; set; }
    }
}
