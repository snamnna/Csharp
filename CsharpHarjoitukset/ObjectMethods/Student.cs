using System;
using System.Collections.Generic;
using System.Text;

namespace CsharpHarjoitukset.ObjectMethods
{
    internal class Student
    {
        public string name = "";
        private string field = "";
        public double gpa;

        public Student(string aName, string aField, double aGpa)
        {
            name = aName;
            Field = aField;
            gpa = aGpa;
        }

        public string Field
        {
            get { return field; }
            set { 
                if(value == "ICT" || value == "Business" || value == "Medicine")
                {
                    field = value;
                }
                else
                {
                    field = "N/A";
                }
            }
        }

        public bool HasHonors()
        {
            if(gpa >= 4.9)
            {
                return true;
            }
            return false;
        }
    }
}
