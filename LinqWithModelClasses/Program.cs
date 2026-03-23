using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LinqWithModelClasses
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //single object creating for Student class
            Student studentObj = new Student();//creatng object for Student class
            studentObj.StudentID = 1;//assign the data to the properties of Student class
            studentObj.StudentName = "John";//assign the data to the properties of Student class
            studentObj.Age = 18;//assign the data to the properties of Student class
            Console.WriteLine(studentObj.ToString());//LinqWithModelClasses.Student
            //we can print the each property of studentObj using the following code
            Console.WriteLine("Student ID:"+studentObj.StudentID);//1
            Console.WriteLine("Student Name:"+studentObj.StudentName);//John
            Console.WriteLine(" Age: "+studentObj.Age);//18
            //we can print the all properties of studentOBj using single line in  the following code
            Console.WriteLine("Student ID: {0}, Student Name: {1}, Age: {2}", studentObj.StudentID, studentObj.StudentName, studentObj.Age);
            //The above studentObj is a single object of Student class.
            //We can create multiple objects of Student class and add them to a list.
            //Then we can use LINQ to query the list of students.

            // Student collection
            List<Student> studentList = new List<Student>() {//add the objects to the list at a atime.
        new Student() { StudentID = 1, StudentName = "John", Age = 13} ,
        new Student() { StudentID = 2, StudentName = "Moin",  Age = 21 } ,
        new Student() { StudentID = 3, StudentName = "Bill",  Age = 18 } ,
        new Student() { StudentID = 4, StudentName = "Ram" , Age = 20} ,
        new Student() { StudentID = 5, StudentName = "Ron" , Age = 15 }
       };

            //(or)second way preparing the student list
            
            Student studentObj1 = new Student();//this is the first object of Student class
            studentObj1.StudentID = 1;
            studentObj1.StudentName = "venkat";
            studentObj1.Age = 21;

            Student studentObj2 = new Student();//this is the second object of Student class
            studentObj2.StudentID = 2;
            studentObj2.StudentName = "chandu";
            studentObj2.Age = 23;

            Student studentObj3 = new Student();//this is the third object of Student class
            studentObj3.StudentID = 3;
            studentObj3.StudentName = "balakrishna";
            studentObj3.Age = 22;

            //Now add these objects into student list
            List<Student> studentList2 = new List<Student>();
            studentList2.Add(studentObj1);//here we are adding the first object of Student class into studentList2
            studentList2.Add(studentObj2);//here we are adding the second object of Student class into studentList2
            studentList2.Add(studentObj3);//here we are adding the third object of Student class into studentList2

            Console.WriteLine("***********LINQ Query Syntax to find out teenager students data based on Age>=18 && Age<= 22.******");
            // LINQ Query Syntax to find out teenager students
            var teenAgerStudent = from s1 in studentList
                                  where s1.Age>=18 && s1.Age<= 22
                                  select s1;
            var teenAgerStudent11 = from s1 in studentList
                                  where s1.Age == 18  //Here we are fetching the data based on Age = 18
                                    select s1;
            var teenAgerStudent12 = from s1 in studentList
                                    where s1.StudentName== "Ram" //Here we are fetching the data based on StudentName== "Ram"
                                    select s1;
            var teenAgerStudent13 = from s1 in studentList
                                    where s1.StudentID == 1 //Here we are fetching the data based on StudentID == 1
                                    select s1;
            //(or)same thin we can achieve by using method syntax also.

            var teenAgerStudent1 = studentList.Where(a=> a.Age >= 18 && a.Age <= 22).ToList();
            //.ToList(); is used to convert the result of the query into a list. .
            //SqlQuery:select * from employees where Age>=18 and Age>=22
            foreach (var item in teenAgerStudent)
            {
                Console.WriteLine("Student ID: {0}, Student Name: {1}, Age: {2}", item.StudentID, item.StudentName, item.Age);

            }

            Console.WriteLine("***********Method Syntax to find out teenager students data based on Age>=18 && Age<= 22.******");
            foreach (var item in teenAgerStudent1)
            {
                Console.WriteLine("Student ID: {0}, Student Name: {1}, Age: {2}", item.StudentID, item.StudentName, item.Age);

            }
            Console.WriteLine("***********Method Syntax to find out teenager students data based on StudentName = \"Ram\".******");
            //fetching the data StudentName = "Ram"
            //we are preparing same sql Query in linq query and method syntax.
            //select * from employees where StudentName = "Ram"
            //select * from employees where Age = 18
            //select * from employees where StudentID = 1
            var teenAgerStudentDentName = studentList.Where(a => a.StudentName == "Ram").ToList();
            var teenAgerStudentAge18 = studentList.Where(a => a.Age == 18).ToList();
            var teenAgerStudentId1 = studentList.Where(a => a.StudentID == 1).ToList();
            //once you get the data from linq query we can print that data using foreach loop.

            foreach(var item in teenAgerStudentDentName)
            {
                Console.WriteLine("Student ID: {0}, Student Name: {1}, Age: {2}", item.StudentID, item.StudentName, item.Age);
            }

            Console.WriteLine("***********Without where condition we can fetch all the data in the list.******");
            //without where condition we can fetch all the data in the list.
            var teenAgerStudentFetching = from s1 in studentList
                                          select s1;//Here where condition is optional because we are fetching all the data in the list.

            foreach (var item in teenAgerStudentFetching)
            {
                Console.WriteLine("Student ID: {0}, Student Name: {1}, Age: {2}", item.StudentID, item.StudentName, item.Age);

            }

        }
    }
}
