namespace EgrowceryXmlFile.Models
{
    internal class Order
    {
        public OrderHeader OrderHeader { get; set; }
        public List<OrderReg> OrderRegs { get; set; }
        public List<OrderTTL> OrderTTLs { get; set; }
    }
}
