using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LinqWithModelClasses
{
    internal class Student
    {
//These properties are used to create a student object and store the details of the student
//we called these properties  as(auto-implemented/automatic properties)
//because we are not implementing the get and set accessors
        public int StudentID { get; set; }
        public String StudentName { get; set; }
        public int Age { get; set; }
    }
}
