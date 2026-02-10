namespace EgrowceryXmlFile.Models
{
    internal class OrderReg
    {
        public string F01 { get; set; } = string.Empty;
        public int F03 { get; set; } = 0;  // Department code
        public int F04 { get; set; } = 0;  // Sub-Department code
        public double F64 { get; set; } = 0; // Total units
        public decimal? F65 { get; set; } = decimal.Zero;  // Total dollars
        public double F67 { get; set; } = 0;  // Total weight
        public string F81 { get; set; } = string.Empty;  // Tax flag 1
        public string F96 { get; set; } = string.Empty;  // Tax flag 2
        public string F1041 { get; set; } = string.Empty;  // Description registration
        public string F1067 { get; set; } = string.Empty; // Registration mode
        public int F1101 { get; set; } = 0;  // Line number
        public decimal F1263 { get; set; } = decimal.Zero;  // Total rounded tax
    }
}
