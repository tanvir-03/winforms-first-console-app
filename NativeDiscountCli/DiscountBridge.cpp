#include "DiscountBridge.h"
#include "DiscountCalculator.h"

int NativeDiscountCli::DiscountBridge::GetDiscountPercent(int quantity)
{
    const DiscountCalculator calculator;
    return calculator.CalculateDiscountPercent(quantity);
}
