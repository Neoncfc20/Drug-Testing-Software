using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Properties;
using Org.BouncyCastle.Tls;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Testing
{
    internal class PDFHandling
    {
        internal static void RandomList(string customer, List<List<string>> employees, DateTime timestamp, int randomNum)
        {
            string fixedStamp = timestamp.ToString().Replace(':', '_').Replace('/','_');
            string path = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/Drug Reports/Randoms";
            Directory.CreateDirectory(path);
            string fileName = path + "/" + customer + "_" + fixedStamp + ".pdf";
            PdfDocument pdfDoc = new PdfDocument(new PdfWriter(fileName));
            Document doc = new Document(pdfDoc);
            doc.Add(new Paragraph("Random List for " + customer));
            Table table = new Table(UnitValue.CreatePercentArray(new float[] { 33, 33, 34 }));
            table.SetMarginTop(5);
            table.AddCell("Primary ID");
            table.AddCell("First Name");
            table.AddCell("Last Name");

            int count = 0;
            foreach (List<string> employee in employees)
            {
                foreach (string value in employee) {
                    table.AddCell(value);
                }
                count++;
                if (count == randomNum) { break; }
            }
            doc.Add(table);

            Table alternateTable = new Table(UnitValue.CreatePercentArray(new float[] { 33, 33, 34 }));
            alternateTable.SetMarginTop(5);
            alternateTable.AddCell("Primary ID");
            alternateTable.AddCell("First Name");
            alternateTable.AddCell("Last Name");

            count = 0;
            foreach (List<string> employee in employees)
            {
                count++;
                if (count <= randomNum) { continue; }
                foreach (string value in employee)
                {
                    alternateTable.AddCell(value);
                }
            }

            doc.Add(new Paragraph("Alternates"));
            doc.Add(alternateTable);
        }
    }
}
