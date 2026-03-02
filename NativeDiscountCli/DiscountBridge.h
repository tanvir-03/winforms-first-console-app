#pragma once

namespace NativeDiscountCli
{
    public ref class DiscountBridge abstract sealed
    {
        public:
            static int GetDiscountPercent(int quantity);
    };
}
