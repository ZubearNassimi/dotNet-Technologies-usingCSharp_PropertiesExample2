using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace week3_1_PropertiesExample2
{
    internal class Location
    {
        //remember from now on we will use lower case for our private variables
        //and upper case for out public properties
        //private int x;
        //private int y;

        //getters and setters
        //public int X //this is a property, notice upper case!
        //{
        //    get { return x; }
        //    set { x = value; }
        //}
        //public int Y
        //{
        //    get { return y; }
        //    set { y = value; }
        //}

        //public properties that make use of private variables are called backing properties

        //like we mentioned in previous example
        //private variables and public properties are a hassle
        //lets comment all code above to use automatic properties
        //most of the time when you have public properties you 
        //wont have to use private variables
        //because most of the time the properties will be using a simple
        //get and set mapping to the private fields without any additional logic
        //IF that's the case, dont use private variables
        //this is known as syntactic sugar, its a fancy term for using a simpler syntax
        public int X
        {
            get;
            set;
        }
        public int Y
        {
            get;
            set;
        }
    }
}
