using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GUI.DTO
{
    public class StudentSubjectDTO
    {
        public int Id { get; set; }
        public int StudentID { get; set; }
        public int SubjectID { get; set; }

        public StudentSubjectDTO() {}
        public StudentSubjectDTO(int studentID, int subjectID)
        {
            StudentID = studentID;
            SubjectID = subjectID;
        }
    }
}
