using System;
using System.Collections.Generic;
using System.Text;

namespace cviceni261216
{
    internal class Storage
    {
        List<Present> _presents = new List<Present>();
        public List<int> _prices = new List<int>();

        public void AddPresents()
        {
            String input = "";
            int input2;
            do
            {
                input = Console.ReadLine();
                input2 = Convert.ToInt32(Console.ReadLine());

                if (input!= null )
                {
                    _presents
                }
            }
            while (input!= null);
        }


        public int GetPrice(int index)
        {
            return _presents[index].Price;
        }

        public override string ToString()
        {
            string output = "";
            for (int i = 0; i < _presents.Count; i++)
            {
                output += $"Darek {i} : {_presents[i].Name} - {_presents[i].Price}";
            }
            return output;
        }


    }


}
