#include "pch.h"
#include "CppUnitTest.h"
#include "../NativeDiscountCli/DiscountCalculator.h"

namespace CppUnitTestFramework = Microsoft::VisualStudio::CppUnitTestFramework;
using namespace CppUnitTestFramework;

namespace NativeDiscountCliTests
{
    TEST_CLASS(DiscountCalculatorTests)
    {
    public:
        TEST_METHOD(TestNoDiscountForSmallQuantity)
        {
            // Arrange
            DiscountCalculator calculator;

            // Act & Assert
            int result = calculator.CalculateDiscountPercent(1);
            Assert::AreEqual(0, result, L"Quantity of 1 should return 0% discount");

            result = calculator.CalculateDiscountPercent(9);
            Assert::AreEqual(0, result, L"Quantity of 9 should return 0% discount");
        }

        TEST_METHOD(TestSmallQuantityDiscount)
        {
            // Arrange
            DiscountCalculator calculator;

            // Act & Assert
            int result = calculator.CalculateDiscountPercent(10);
            Assert::AreEqual(5, result, L"Quantity of 10 should return 5% discount");

            result = calculator.CalculateDiscountPercent(19);
            Assert::AreEqual(5, result, L"Quantity of 19 should return 5% discount");
        }

        TEST_METHOD(TestMediumQuantityDiscount)
        {
            // Arrange
            DiscountCalculator calculator;

            // Act & Assert
            int result = calculator.CalculateDiscountPercent(20);
            Assert::AreEqual(10, result, L"Quantity of 20 should return 10% discount");

            result = calculator.CalculateDiscountPercent(49);
            Assert::AreEqual(10, result, L"Quantity of 49 should return 10% discount");
        }

        TEST_METHOD(TestLargeQuantityDiscount)
        {
            // Arrange
            DiscountCalculator calculator;

            // Act & Assert
            int result = calculator.CalculateDiscountPercent(50);
            Assert::AreEqual(15, result, L"Quantity of 50 should return 15% discount");

            result = calculator.CalculateDiscountPercent(99);
            Assert::AreEqual(15, result, L"Quantity of 99 should return 15% discount");
        }

        TEST_METHOD(TestVeryLargeQuantityDiscount)
        {
            // Arrange
            DiscountCalculator calculator;

            // Act & Assert
            int result = calculator.CalculateDiscountPercent(100);
            Assert::AreEqual(20, result, L"Quantity of 100 should return 20% discount");

            result = calculator.CalculateDiscountPercent(500);
            Assert::AreEqual(20, result, L"Quantity of 500 should return 20% discount");

            result = calculator.CalculateDiscountPercent(1000);
            Assert::AreEqual(20, result, L"Quantity of 1000 should return 20% discount");
        }

        TEST_METHOD(TestZeroQuantity)
        {
            // Arrange
            DiscountCalculator calculator;

            // Act & Assert
            int result = calculator.CalculateDiscountPercent(0);
            Assert::AreEqual(0, result, L"Quantity of 0 should return 0% discount");
        }

        TEST_METHOD(TestNegativeQuantity)
        {
            // Arrange
            DiscountCalculator calculator;

            // Act & Assert - Should handle gracefully
            int result = calculator.CalculateDiscountPercent(-1);
            Assert::AreEqual(0, result, L"Negative quantity should return 0% discount");

            result = calculator.CalculateDiscountPercent(-100);
            Assert::AreEqual(0, result, L"Large negative quantity should return 0% discount");
        }

        TEST_METHOD(TestBoundaryValues)
        {
            // Arrange
            DiscountCalculator calculator;

            // Act & Assert - Test boundary conditions
            int result = calculator.CalculateDiscountPercent(9);
            Assert::AreEqual(0, result, L"Quantity of 9 (just below 10) should return 0%");

            result = calculator.CalculateDiscountPercent(10);
            Assert::AreEqual(5, result, L"Quantity of 10 (at boundary) should return 5%");

            result = calculator.CalculateDiscountPercent(19);
            Assert::AreEqual(5, result, L"Quantity of 19 (just below 20) should return 5%");

            result = calculator.CalculateDiscountPercent(20);
            Assert::AreEqual(10, result, L"Quantity of 20 (at boundary) should return 10%");

            result = calculator.CalculateDiscountPercent(49);
            Assert::AreEqual(10, result, L"Quantity of 49 (just below 50) should return 10%");

            result = calculator.CalculateDiscountPercent(50);
            Assert::AreEqual(15, result, L"Quantity of 50 (at boundary) should return 15%");

            result = calculator.CalculateDiscountPercent(99);
            Assert::AreEqual(15, result, L"Quantity of 99 (just below 100) should return 15%");

            result = calculator.CalculateDiscountPercent(100);
            Assert::AreEqual(20, result, L"Quantity of 100 (at boundary) should return 20%");
        }

        TEST_METHOD(TestRandomQuantities)
        {
            // Arrange
            DiscountCalculator calculator;

            // Act & Assert - Test various random quantities
            Assert::AreEqual(0, calculator.CalculateDiscountPercent(5), L"Quantity 5");
            Assert::AreEqual(5, calculator.CalculateDiscountPercent(15), L"Quantity 15");
            Assert::AreEqual(10, calculator.CalculateDiscountPercent(35), L"Quantity 35");
            Assert::AreEqual(15, calculator.CalculateDiscountPercent(75), L"Quantity 75");
            Assert::AreEqual(20, calculator.CalculateDiscountPercent(250), L"Quantity 250");
        }
    };
}
