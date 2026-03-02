using System.Reflection;

namespace WinFormsFirstApp.Native
{
    internal static class NativeDiscountInterop
    {
        public static int GetDiscountPercent(int quantity)
        {
            try
            {
                var bridgePath = Path.Combine(AppContext.BaseDirectory, "NativeDiscountCli.dll");
                var assembly = Assembly.LoadFrom(bridgePath);
                var bridgeType = assembly.GetType("NativeDiscountCli.DiscountBridge");
                var method = bridgeType?.GetMethod("GetDiscountPercent", BindingFlags.Public | BindingFlags.Static);

                if (method is null)
                {
                    throw new MissingMethodException("NativeDiscountCli.DiscountBridge.GetDiscountPercent(int) was not found.");
                }

                var result = method.Invoke(null, new object[] { quantity });
                return Convert.ToInt32(result);
            }
            catch (FileNotFoundException ex)
            {
                MessageBox.Show(
                    $"NativeDiscountCli.dll not found. Build the NativeDiscountCli project first.\n\nDetails: {ex.Message}",
                    "Native Discount Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return 0;
            }
            catch (BadImageFormatException ex)
            {
                MessageBox.Show(
                    $"NativeDiscountCli.dll architecture mismatch. Ensure app and C++/CLI DLL are both x64.\n\nDetails: {ex.Message}",
                    "Native Discount Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Failed to execute C++/CLI discount bridge.\n\nDetails: {ex.Message}",
                    "Native Discount Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return 0;
            }
        }
    }
}
