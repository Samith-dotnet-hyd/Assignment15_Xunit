using ArithmeticLib;
using Xunit;
namespace TestProject1
{
    

    public class ArithmeticTests
    {
        [Fact]
        public void Test_Sum()
        {
            var calc = new ArithmeticLib1();
            Assert.Equal(8, calc.SumOfTwoNumbers(5, 3));
        }

        [Fact]
        public void Test_Difference()
        {
            var calc = new ArithmeticLib1();
            Assert.Equal(2, calc.DifferenceOfTwoNumbers(5, 3));
        }

        [Fact]
        public void Test_Product()
        {
            var calc = new ArithmeticLib1();
            Assert.Equal(15, calc.ProductOfTwoNumbers(5, 3));
        }

        [Fact]
        public void Test_Division()
        {
            var calc = new ArithmeticLib1();
            Assert.Equal(2.5, calc.DivisionOfTwoNumbers(5, 2));
        }
    }

}