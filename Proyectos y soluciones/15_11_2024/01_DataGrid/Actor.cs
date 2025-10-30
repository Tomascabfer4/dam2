using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _01_DataGrid
{
    internal class Actor
    {
        private int ID;
        private string Name;
        private DateTime DOB;
        private int Age;
        private bool WonOscar;

        public Actor(int iD, string name, DateTime dOB, int age, bool wonOscar)
        {
            ID = iD;
            Name = name;
            DOB = dOB;
            Age = age;
            WonOscar = wonOscar;
        }

        public int PublicID => ID;
        public void setID(int ID) { this.ID = ID; }
        public string PublicName => Name;
        public void setName(string Name) { this.Name = Name; }
        public DateTime PublicDOB => DOB;
        public void setDOB(DateTime DOB) { this.DOB = DOB; }
        public int PublicAge => Age;
        public void setAge(int Age) { this.Age = Age; }
        public bool PublicWonOscar => WonOscar;
        public void setWonOscar(bool WonOscar) { this.WonOscar = WonOscar; }



    }
}
