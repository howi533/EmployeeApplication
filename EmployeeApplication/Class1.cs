using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeNamespace
{
    public class Employee
    {
    
        private string employeeId;
        private string firstName;
        private string lastName;
        private string position;

       
        public string EmployeeId
        {
            get { return employeeId; }
            set { employeeId = value; }
        }

        public string FirstName
        {
            get { return firstName; }
            set { firstName = value; }
        }

        public string LastName
        {
            get { return lastName; }
            set { lastName = value; }
        }

        public string Position
        {
            get { return position; }
            set { position = value; }
        }

        //public object EmployeeID { get; internal set; }


      
        public Employee(string id, string fname, string lname, string pos)
        {
            this.employeeId = id;
            this.firstName = fname;
            this.lastName = lname;
            this.position = pos;
        }
    }
}