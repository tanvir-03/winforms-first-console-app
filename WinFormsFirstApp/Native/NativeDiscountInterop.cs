using System.Runtime.InteropServices;

namespace WinFormsFirstApp.Native
{
    internal static class NativeDiscountInterop
    {
        [DllImport("NativeDiscount.dll", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        private static extern int CalculateDiscountPercent(int quantity);

        public static int GetDiscountPercent(int quantity)
        {
            try
            {
                return CalculateDiscountPercent(quantity);
            }
            catch (DllNotFoundException ex)
            {
                MessageBox.Show(
                    $"NativeDiscount.dll not found. Build the NativeDiscount project first.\n\nDetails: {ex.Message}",
                    "Native Discount Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return 0;
            }
            catch (EntryPointNotFoundException ex)
            {
                MessageBox.Show(
                    $"Native function entry point was not found.\n\nDetails: {ex.Message}",
                    "Native Discount Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return 0;
            }
            catch (BadImageFormatException ex)
            {
                MessageBox.Show(
                    $"NativeDiscount.dll architecture mismatch. Ensure both app and native DLL are x64.\n\nDetails: {ex.Message}",
                    "Native Discount Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return 0;
            }
        }
    }
}
