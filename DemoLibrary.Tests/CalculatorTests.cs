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
        [TestCase(21, 5.25, 26.25)]
        [TestCase(double.MaxValue, 5, double.MaxValue)]
        public void Add_SimpleValuesShouldCalculate(double x, double y, double expectedResult)
        {
            // Arrange

            // Act
            double actual = CalculatorService.Add(x, y);

            // Assert
            Assert.That(actual, Is.EqualTo(expectedResult));

        }

    }

}
