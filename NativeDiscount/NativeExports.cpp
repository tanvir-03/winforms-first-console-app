#include "DiscountCalculator.h"

extern "C"
{
    __declspec(dllexport) int __cdecl CalculateDiscountPercent(int quantity)
    {
        const DiscountCalculator calculator;
        return calculator.CalculateDiscountPercent(quantity);
    }
}
