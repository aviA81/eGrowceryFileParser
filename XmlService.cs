using EgrowceryXmlFile.Models;
using System.Xml;

namespace EgrowceryXmlFile
{
    internal class XmlService
    {
        public static XmlDocument CreateXmlFile(Order order)
        {
            try
            {
                OrderHeader orderHeader = order.OrderHeader;
                List<OrderReg> orderRegs = order.OrderRegs;
                List<OrderTTL> orderTTLs = order.OrderTTLs;

                XmlDocument doc = new();

                XmlDeclaration xmlDeclaration = doc.CreateXmlDeclaration("1.0", null, null);
                doc.AppendChild(xmlDeclaration);

                XmlElement transaction = CreateTransactionElement(doc, orderHeader);

                int latestF1101Record = 0;

                foreach (OrderReg reg in orderRegs.Where(r => r.F1067 == "ITEM"))
                {
                    XmlElement itemRecord = CreateItemRecordElement(doc, reg);
                    transaction.AppendChild(itemRecord);
                    latestF1101Record = reg.F1101;
                }

                XmlElement ItemTenderElement = CreateItemTenderElement(doc, latestF1101Record, orderRegs);
                transaction.AppendChild(ItemTenderElement);

                foreach (OrderTTL tender in orderTTLs)
                {
                    XmlElement tenderRecord = CreateTenderRecordElement(doc, tender);
                    transaction.AppendChild(tenderRecord);
                }

                XmlElement day = doc.CreateElement("day");
                day.AppendChild(transaction);
                doc.AppendChild(day);

                return doc;
            }
            catch (Exception e)
            {
                Console.WriteLine($"Error - {e.Message}");
                throw;
            }
        }

        private static XmlElement CreateTransactionElement(XmlDocument doc, OrderHeader header)
        {
            XmlElement transaction = doc.CreateElement("trs");
            transaction.SetAttribute("F1032", header.F1032.ToString().PadLeft(6, '0'));
            transaction.SetAttribute("F1056", header.F1056);
            transaction.SetAttribute("F1057", header.F1057);
            transaction.SetAttribute("F1067", "CLOSE");  // F1067 should always contain CLOSE
            transaction.SetAttribute("F1068", "SALE");  // F1068 should always contain SALE
            transaction.SetAttribute("F253", header.F253.ToString("yyyy-MM-ddTHH-mm-ss"));
            if (header.F1126 != -1) transaction.SetAttribute("F1126", header.F1126.ToString());
            if (!string.IsNullOrEmpty(header.F1127)) transaction.SetAttribute("F1127", header.F1127);
            return transaction;
        }

        private static XmlElement CreateItemRecordElement(XmlDocument doc, OrderReg reg)
        {
            XmlElement itemRecord = doc.CreateElement("r");
            itemRecord.SetAttribute("F1101", reg.F1101.ToString());

            XmlElement item = doc.CreateElement("itm");
            item.SetAttribute("F01", reg.F01);
            item.SetAttribute("F02", reg.F1041);
            if (reg.F03 != 0)
            {
                item.SetAttribute("F03", reg.F03.ToString());
            }
            if (reg.F04 != 0)
            {
                item.SetAttribute("F04", reg.F04.ToString());
            }
            item.SetAttribute("F81", reg.F81);
            item.SetAttribute("F96", reg.F96);
            itemRecord.AppendChild(item);

            XmlElement F65Element = doc.CreateElement("F65");
            decimal F65Value = reg.F65 ?? 0;
            F65Element.InnerText = F65Value.ToString("F2");
            itemRecord.AppendChild(F65Element);

            XmlElement F64 = doc.CreateElement("F64");
            F64.InnerText = reg.F64.ToString();
            itemRecord.AppendChild(F64);

            XmlElement F67 = doc.CreateElement("F67");
            F67.InnerText = reg.F67.ToString();
            itemRecord.AppendChild(F67);

            XmlElement F1263 = doc.CreateElement("F1263");
            F1263.InnerText = reg.F1263.ToString("F2");
            itemRecord.AppendChild(F1263);

            return itemRecord;
        }

        private static XmlElement CreateItemTenderElement(XmlDocument doc, int latestF1101Record, List<OrderReg> orderRegs)
        {
            latestF1101Record++;
            XmlElement itemRecord = doc.CreateElement("r");
            itemRecord.SetAttribute("F1101", latestF1101Record.ToString());

            XmlElement function = doc.CreateElement("fct");
            function.SetAttribute("F1063", "151");  // F1063 should always contain 151
            function.SetAttribute("F02", "Online Order Paid");  // F02 should always contain Online Order Paid
            itemRecord.AppendChild(function);

            decimal totalItemTenderF65 = orderRegs
                .Where(r => r.F1067 == "TENDER" && r.F65.HasValue)
                .Sum(r => r.F65.Value);

            XmlElement F65Element = doc.CreateElement("F65");
            F65Element.InnerText = totalItemTenderF65.ToString("F2");
            itemRecord.AppendChild(F65Element);

            XmlElement F64 = doc.CreateElement("F64");
            F64.InnerText = "1";  // F64 should always contain 1
            itemRecord.AppendChild(F64);

            return itemRecord;
        }

        private static XmlElement CreateTenderRecordElement(XmlDocument doc, OrderTTL tender)
        {
            XmlElement tenderRecord = doc.CreateElement("t");

            XmlElement totalizerElement = doc.CreateElement("tlz");
            totalizerElement.SetAttribute("F02", tender.F1039);
            totalizerElement.SetAttribute("F1034", tender.F1034.ToString());
            tenderRecord.AppendChild(totalizerElement);

            XmlElement F65Element = doc.CreateElement("F65");
            F65Element.InnerText = tender.F65.ToString("F2");
            tenderRecord.AppendChild(F65Element);

            XmlElement F64 = doc.CreateElement("F64");
            F64.InnerText = tender.F64.ToString();
            tenderRecord.AppendChild(F64);

            return tenderRecord;
        }

    }
}
