using EgrowceryXmlFile.Models;
using System.Xml;

namespace EgrowceryXmlFile
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            string file = File.ReadAllText("C:\\Development\\EgrowceryXmlFile\\20221214_1088427_NoQJournal.txt");
            Order o = OrderAdapter.CreateOrderInstance(file);
            XmlDocument doc = XmlService.CreateXmlFile(o);
            doc.Save("C:\\Development\\EgrowceryXmlFile\\20221214_1088427_NoQJournal.xml");
        }
    }
}
