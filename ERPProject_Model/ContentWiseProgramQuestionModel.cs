using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERPProject_Model
{
    public class ContentWiseProgramQuestionModel
    {
        public int ContentId { get; set; }
        public string ContentName { get; set; }
        public string Description { get; set; }
        public int ProgramQuestionId { get; set; }
        public string Question { get; set; } = null!;

        public int Flag { get; set; }
    }
}
