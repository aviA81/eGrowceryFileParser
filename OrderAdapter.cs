using EgrowceryXmlFile.Models;

namespace EgrowceryXmlFile
{
    public enum PaymentType
    {
        EFT = 1,
        Voucher = 2,
        Visa = 3,
        Mastercard = 4,
        Amex = 5,
        Discover = 6,
        External = 7,  // (EBT, Cash & Account) 
        Promotion = 8,
        Coupon = 9,
        EBT = 20,  // (SNAP and  Cash Accounts)
    }

    internal class OrderAdapter
    {
        public static Order CreateOrderInstance(string file)
        {
            string[] fileLines = file.Split("\r\n");

            OrderHeader orderHeader = CreateOrderHeader(fileLines);
            List<OrderReg> items = CreateOrderRegs(fileLines);
            List<OrderTTL> tenders = CreateOrderTenders(fileLines);

            return new Order
            {
                OrderHeader = orderHeader,
                OrderRegs = items,
                OrderTTLs = tenders
            };
        }

        private static OrderHeader CreateOrderHeader(string[] fileLines)
        {
            string[] fileHeaderFields = fileLines[1].Split(",");

            var orderHeader = new OrderHeader
            {
                F1032 = int.Parse(fileHeaderFields[0]),
                F253 = DateTime.Parse(fileHeaderFields[7])
                // F1056 and F1057 are not included in the file but are required, so they have default values in the OrderHeader class
                // F1126 and F1127 are not included in the file but are not required, so they will be left with their default values
            };
            return orderHeader;
        }

        private static List<OrderReg> CreateOrderRegs(string[] fileLines)
        {
            List<OrderReg> items = [];
            decimal totalAmount = 0;

            for (int i = 3; i < fileLines.Length; i++)
            {
                if (fileLines[i] == "[Finalisers]")
                {
                    break;
                }
                OrderReg reg = CreateTotalReg(fileLines[i], ref totalAmount);
                items.Add(reg);
            }

            var itemTotal = new OrderReg
            {
                F1067 = "TENDER",
                F65 = totalAmount
            };
            items.Add(itemTotal);

            return items;
        }

        private static OrderReg CreateTotalReg(string pluLine, ref decimal totalAmount)
        {
            string[] PLUs = pluLine.Split(",");
            totalAmount += decimal.Parse(PLUs[9]);
            var reg = new OrderReg()
            {
                F01 = PLUs[2],
                F64 = double.Parse(PLUs[5]),
                F65 = decimal.Parse(PLUs[4]),
                F81 = PLUs[7] == "0.00" ? "0" : "1",
                F1041 = PLUs[3],
                F1067 = "ITEM",
                F1101 = int.Parse(PLUs[0]),
                F1263 = decimal.Parse(PLUs[8])
            };
            return reg;
        }

        private static List<OrderTTL> CreateOrderTenders(string[] fileLines)
        {
            List<OrderTTL> tenders = [];

            for (int i = 0; i < fileLines.Length; i++)
            {
                string[] tenderFields = fileLines[i].Split(",");
                if (tenderFields.Length != 4)
                {
                    continue;
                }

                var tender = new OrderTTL
                {
                    F64 = 1,
                    F65 = decimal.Parse(tenderFields[3]),
                    F1034 = GetLocPaymentType(tenderFields[1]),
                    F1039 = GetPaymentTypeDescription(tenderFields[1])
                };
                tenders.Add(tender);
            }

            return tenders;
        }
        private static string GetPaymentTypeDescription(string paymentTypeCode)
        {
            int code = int.Parse(paymentTypeCode);
            PaymentType description = (PaymentType)code;
            return description.ToString();
        }
        private static int GetLocPaymentType(string paymentTypeCode)
        {
            int code = int.Parse(paymentTypeCode);
            PaymentType description = (PaymentType)code;
            return description switch
            {
                //PaymentType.EFT => 1, // TODO: Find correct mapping for Loc
                //PaymentType.Voucher => 2, // TODO: Find correct mapping for Loc
                PaymentType.Visa => 130,
                PaymentType.Mastercard => 131,
                PaymentType.Amex => 132,
                PaymentType.Discover => 133,
                //PaymentType.External => 7, // TODO: Find correct mapping for Loc
                //PaymentType.Promotion => 8, // TODO: Find correct mapping for Loc
                //PaymentType.Coupon => 9, // TODO: Find correct mapping for Loc
                //PaymentType.EBT => 20, // TODO: Find correct mapping for Loc
                _ => 0,
            };
        }
    }
}
