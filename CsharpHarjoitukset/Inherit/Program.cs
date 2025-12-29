using System;

namespace CsharpHarjoitukset.Inherit
{
    class Program
    {
        static void Main(string[] args)
        {
            Chef chef = new Chef(); 
            chef.MakeChicken();

            ItalianChef italianChef = new ItalianChef();
            italianChef.MakeChicken();
            italianChef.MakePasta(); //Italian chef own method

            chef.MakeSpecialDish();
            italianChef.MakeSpecialDish();
        }
    }
}