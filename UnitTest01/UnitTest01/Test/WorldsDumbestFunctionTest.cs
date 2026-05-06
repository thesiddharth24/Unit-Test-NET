using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnitTest01.Test
{
    public static class WorldsDumbestFunctionTest
    {
        //Naming-Covention: ClassName_MethodName_ExpectedResult

        public static void WorldsDumbestFunction_ReturnsPicachuIfZero_ReturnsPicachu()
        {

            try
            {
                //Arrange - Go get you variables , what do you need to run the test? , classes , get the function you want to test ready to be used
                var function = new WorldsDumbestFunction();
                int num = 0;

                //Act - Execute the function you want to test and capture the result
                var result = function.ReturnsPicachuIfZero(num);

                //Assert - Whatever it returns , is it what you expected? If not throw an exception with a message that will help you understand what went wrong
                if (result != "Picachu")
                {
                    throw new Exception($"FAILED: WorldsDumbestFunction_ReturnsPicachuIfZero_ReturnsPicachu");
                }

                Console.WriteLine("PASSED: WorldsDumbestFunction_ReturnsPicachuIfZero_ReturnsPicachu");

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }

        }


    }
}
