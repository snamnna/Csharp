using System;
using System.Collections.Generic;
using System.Text;

namespace CsharpHarjoitukset.Inherit
{
    class ItalianChef : Chef //Inherits everything from chef class
    {
        public void MakePasta()
        {
            Console.WriteLine("The chef is making pasta");
        }

        public override void MakeSpecialDish()
        {
            Console.WriteLine("The chef is making chicken parm.");
        }
    }
}
