using System;
using System.Collections.Generic;
using System.Text;

namespace CsharpHarjoitukset.Inherit
{
    class Chef
    {
        public Chef()
        {

        }

        public void MakeChicken()
        {
            Console.WriteLine("Chef is making chicken.");
        }

        public void MakeSalad()
        {
            Console.WriteLine("Chef is making salad.");
        }

        public virtual void MakeSpecialDish() //Virtual allows to override when inherited
        {
            Console.WriteLine("Chef is making bbq ribs.");
        }
    }
}
