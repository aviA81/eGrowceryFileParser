namespace EgrowceryXmlFile.Models
{
    internal class OrderHeader
    {
        public int F1032 { get; set; } = -1;  // Transaction number
        public string F1056 { get; set; } = "001";  // Store number
        public string F1057 { get; set; } = "901";  // Terminal number
        public DateTime F253 { get; set; }  // Start Date
        public int F1126 { get; set; } = -1;  // User number
        public string F1127 { get; set; } = string.Empty;  // User short name
    }
}
