using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERPProject_Model
{
    public class ProgramQuestionAnswerModel
    {
        public int ProgramAnswerId { get; set; }
        public string ProgramAnswer { get; set; }
        public int ProgramQuestionId { get; set; }
        public string Question { get; set; }
        public int Flag { get; set; }

    }
}
