using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2451052053_TruongTanDat
{
    class Empl
    {
        private string name;
        private int age;
        private string address;
        public Empl(string name, int age, string address)
        {
            this.name = name;
            this.age = age;
            this.address = address;
        }
        public string Name
        {
            get { return name; }
            set { name = value; }
        }
        public int Age
        {
            get { return age; }
            set { age = value; }
        }
        public string Address
        {
            get { return address; }
            set { address = value; }
        }
    }
}
