using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnitTest02.Test;


namespace UnitTest002.Test
{
    public class ServiceTest
    {

        [Theory]
        [InlineData(1, 2, 3)]
        [InlineData(2, 3, 5)]
        public void TestAdd(int a, int b, int expected)
        {
            // Arrange
            ServiceClasss service = new ServiceClasss();

            // Act
            int result = service.add(a, b);

            // Assert
            Assert.Equal(expected, result);
        }
    }
}
