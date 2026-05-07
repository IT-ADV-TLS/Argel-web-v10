using System.Diagnostics.Metrics;

namespace WebArgel_v9.Constant
{
    public static class ConstantsVariables
    {
        public const string DateButoire = "datebutoir";
        public const string DateLivraison = "datelivraison";
        public const string DateContact = "datecontact";
        public const string HCL = "HCL_";
        public const string HCD = "HCD_";
        public const string DELIMITER = "_";
        public static readonly string Root = @"C:\Users\RamziK\Desktop\ExtractionNET";
        public static readonly string CounterFile = Path.Combine(Root, "num_extraction.txt");
    }
}
