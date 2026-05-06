using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnitTest01
{
    public class WorldsDumbestFunction
    {
        public string ReturnsPicachuIfZero(int num)
        {

            if (num == 0)
            {
                return "Picachu";
            }
            else
            {
                return "Not Picachu";
            }
        }
    }
}
