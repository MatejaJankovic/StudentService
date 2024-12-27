using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GUI.DTO
{
    public class ProfessorSubjectDTO
    {
        public int ProfessorID { get ; set; }
        public int SubjectID { get; set; }
        public int Id { get; set; }

        public ProfessorSubjectDTO() {}
        public ProfessorSubjectDTO(int professorID, int subjectID)
        {
            ProfessorID = professorID;
            SubjectID = subjectID;
        }
    }
}
