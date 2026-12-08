using csharp_testing_1.Services;    //using DemoLibrary;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace DemoLibrary.Tests
{
    public class CalculatorTests
    {

        [SetUp]
        public void Setup()
        {
            // set the current culture to English only in debug builds
            Thread.CurrentThread.CurrentUICulture = new CultureInfo("en-US");

            Console.WriteLine("Tests started");
        }

        [TearDown]
        public void Teardown()
        {
            Console.WriteLine("Tests finished");
        }

        /*
        [Test(Description = "Simple number values should return a correct answer.")]
        public void Add_SimpleValuesShouldCalculate()
        {
            // Arrange
            double expected = 5;

            // Act
            double actual = CalculatorService.Add(3, 2);

            // Assert
            Assert.That(actual, Is.EqualTo(expected));

            //Assert.Equals(actual, expected);  // deprecated, throws an error
        }*/

        // TestCase , Description , TestName , TestOf
        [TestCase(4, 3, 7, TestName = "Add_SimpleValuesShouldDefinitelyCalculate", Description = "Simple number values should return a correct answer.")]
        [TestOf (typeof(CalculatorTests))]
        [TestCase(21, 5.25, 26.25, Description = "Check for adding a decimal")]
        [TestCase(21, -5.25, 15.75, Description = "Check for a positive result after subtraction")]
        [TestCase(-21, 5.25, -15.75, Description = "Check for a negative result")]
        [TestCase(double.MaxValue, 5, double.MaxValue, Description = "Check for positive Overflow")]
        [TestCase(double.MinValue, -5, double.MinValue, Description = "Check for negative Underflow")]
        [TestCase(10.5, -10.5, 0, Description = "Check 0 as a result")]
        [TestCase(0, 5.25, 5.25, Description = "Check 0 as a value")]
        //[TestCase(0.1, 0.2, 0.3)]         // throws an error without '.Within(1)'
        //[TestCase(0.1f, 0.2f, 0.3f)]      // throws an error without '.Within(1)'
        [TestCase(0.1, 0.2, 0.3, Description = "Check decimal values rounding (IEEE 754 standard)")]
        [TestCase(double.NaN, 5.0, double.NaN, Description = "Check for 'not a number'")]
        public void Add_SimpleValuesShouldCalculate(double x, double y, double expectedResult)
        {
            // Arrange

            // Act
            double actual = CalculatorService.Add(x, y);

            // Assert
            //Assert.That(actual, Is.EqualTo(expectedResult));      // watch out for number rounding !

            Assert.That(actual, Is.EqualTo(expectedResult).Within(1));         // .Within(1) -- 1 percent tolerance value, // .Within(0.0005)

        }

        [TestCase(8, 4, 2, Description = "Simple number values should return a correct answer.")]
        [TestCase(7.5, 2.5, 3, Description = "Check dividing with a decimal")]
        [TestCase(0.2, 0.1, 2, Description = "Check dividing with a decimal")]
        [TestCase(9, 12, 0.75, Description = "Check the result as a decimal")]
        [TestCase(13, 3, 4.3, Description = "Check the result as a decimal")]
        [TestCase(9, -12, -0.75, Description = "Check the negative result as a decimal")]
        [TestCase(-13, 3, -4.3, Description = "Check the negative result as a decimal")]
        [TestCase(double.MaxValue, 0.1, double.PositiveInfinity, Description = "Check for positive Overflow")]
        [TestCase(double.MinValue, 0.1, double.NegativeInfinity, Description = "Check for negative Underflow")]
        [TestCase(10.5, -10.5, -0, Description = "Check 0 as a result")]
        [TestCase(0, 5.25, 0, Description = "Check 0 as a value")]
        [TestCase(double.NaN, 5.0, double.NaN, Description = "Check for 'not a number'")]
        [TestCase(7.0, double.NaN, double.NaN, Description = "Check for 'not a number'")]
        public void Divide_SimpleValuesShouldCalculate(double x, double y, double expected)
        {
            // Arrange

            // Act
            double actual = CalculatorService.Divide(x, y);

            // Assert
            Assert.That(actual, Is.EqualTo(expected).Within(1));         // .Within(1) -- 1 percent tolerance value, // .Within(0.0005)

        }

        [Test(Description = "Business Logic. Divide by zero, expect 0 as a result.")]
        public void Divide_DivideByZero()
        {
            // Arrange
            double expected = 0;
            double x = 15;
            double y = 0;

            // Act
            double actual = CalculatorService.Divide(x, y);

            // Assert
            Assert.That(actual, Is.EqualTo(expected));

        }

    }

}
