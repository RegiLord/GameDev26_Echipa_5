namespace Utilities
{
    public class UtilFuncs
    {
        private static readonly string[] NumberTexts = { "", "K", "M", "B", "T", "Q" };
        
        public static string FormatNumber(float num)
        {
            ulong cap = 1000, shortCap = 1;

            for (int i = 0; i < NumberTexts.Length; i++)
            {
                if (num < cap) return (num / shortCap).ToString("#.00") + NumberTexts[i];

                cap *= 1000;
                shortCap *= 1000;
            }
            return num.ToString("#.00");
        }
    }
}