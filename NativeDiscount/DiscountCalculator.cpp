#include "DiscountCalculator.h"

int DiscountCalculator::CalculateDiscountPercent(int quantity) const
{
    if (quantity >= 20)
    {
        return 15;
    }

    if (quantity >= 10)
    {
        return 10;
    }

    if (quantity >= 5)
    {
        return 5;
    }

    return 0;
}
