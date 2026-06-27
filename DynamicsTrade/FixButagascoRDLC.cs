using System;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using System.Text.RegularExpressions;

namespace UpdateButagascoRdlc
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Reports", "ButagascoReport.rdlc");
                XDocument doc = XDocument.Load(path);
                XNamespace ns = doc.Root.GetDefaultNamespace();

                // 1. Fix Tablix Data
                var tablix = doc.Descendants(ns + "Tablix").FirstOrDefault();
                if (tablix != null)
                {
                    var tablixColumns = tablix.Descendants(ns + "TablixColumn").ToList();
                    if (tablixColumns.Count >= 7)
                    {
                        tablixColumns[0].Element(ns + "Width").Value = "0in";
                        tablixColumns[1].Element(ns + "Width").Value = "0in";
                        tablixColumns[2].Element(ns + "Width").Value = "0in";
                    }

                    var tablixRows = tablix.Descendants(ns + "TablixRow").ToList();
                    
                    if (tablixRows.Count >= 1)
                    {
                        var cells = tablixRows[0].Descendants(ns + "TablixCell").ToList();
                        if (cells.Count >= 7)
                        {
                            cells[3].Descendants(ns + "Value").First().Value = "الصافي";
                            cells[4].Descendants(ns + "Value").First().Value = "قيمة";
                            cells[5].Descendants(ns + "Value").First().Value = "كمية";
                            cells[6].Descendants(ns + "Value").First().Value = "بيان";
                        }
                    }

                    // Row 1: Data
                    if (tablixRows.Count >= 2)
                    {
                        var cells = tablixRows[1].Descendants(ns + "TablixCell").ToList();
                        if (cells.Count >= 7)
                        {
                            cells[3].Descendants(ns + "Value").First().Value = "=Fields!Numll.Value";
                            cells[4].Descendants(ns + "Value").First().Value = "=Fields!Dec.Value";
                            var formatNode = cells[4].Descendants(ns + "Format").FirstOrDefault();
                            if (formatNode != null) formatNode.Value = "0.00"; 
                            cells[5].Descendants(ns + "Value").First().Value = "=Fields!Num.Value";
                            cells[6].Descendants(ns + "Value").First().Value = "=Fields!Data.Value";
                        }
                    }

                    // Row 2: Footer (Total)
                    if (tablixRows.Count >= 3)
                    {
                        var cells = tablixRows[2].Descendants(ns + "TablixCell").ToList();
                        if (cells.Count >= 7)
                        {
                            cells[3].Descendants(ns + "Value").First().Value = "=Sum(Fields!Numll.Value)";
                            cells[4].Descendants(ns + "Value").First().Value = "";
                            cells[5].Descendants(ns + "Value").First().Value = "";
                            cells[6].Descendants(ns + "Value").First().Value = "صافي المطالبة";
                        }
                    }
                }

                // 2. Fix the static Textboxes (Paragraphs)
                var allValues = doc.Descendants(ns + "Value").ToList();
                foreach (var valNode in allValues)
                {
                    string val = valNode.Value;
                    string qs = "\u003F\u003F\u003F"; // ???
                    
                    if (val.Contains("=\"\u003F\u003F\u003F\u003F\u003F") || val.Contains("FormatNumber(Fields!Numll"))
                    {
                        valNode.Value = "=\"نرجوا من سيادتكم التكرم بموافاتنا بمبلغ (\" & FormatNumber(Fields!Datall.Value, 2) & \") \" & Fields!Name.Value & \" الخاص بمسحوبات شركة بوتاجاسكو من مصنعنا بالمنيا الجديدة عن الفترة من \" & Fields!Numberl.Value & \" الى \" & Fields!Numberll.Value & \" م وذلك طبقا للفاتورة المرفقة باجمالى المبلغ .\"";
                    }
                    else if (val.Contains("\u003F\u003F\u003F\u003F\u003F\u003F \u003F\u003F\u003F\u003F\u003F\u003F \u003F\u003F\u003F\u003F"))
                    {
                        valNode.Value = "علما بانة تم مراجعة الكميات المستلمة مع ادارة بوتاجاسكو بمحافظة المنيا لذا نرجوا من سيادتكم سرعة اصدار الشيك بمستحقاتنا باسم شركة منيا جاز ." + Environment.NewLine + "مع التكرم باصدار الشيك مسحوبا على حسابكم بالبنك الاهلى المصرى ." + Environment.NewLine + "مرفق بيان تفصيلى بارقام اذون الشحن .";
                    }
                    else if (Regex.IsMatch(val, @"^[\u003F ]+$"))
                    {
                        // Identify by length or specific known patterns of ? and spaces
                        if (val.Length == 16) valNode.Value = "السادة / شركة بوتاجاسكو"; // 8 + space + 7 = 16
                        else if (val.Length == 8 || val.Length == 10) valNode.Value = "مطالبة";
                        else if (val.Length == 5)
                        {
                            var parentTextBox = valNode.Ancestors(ns + "Textbox").FirstOrDefault();
                            if (parentTextBox != null && parentTextBox.Attribute("Name") != null && parentTextBox.Attribute("Name").Value == "Textbox12")
                                valNode.Value = "مدير عام المصنع";
                            else
                                valNode.Value = "تحية طيبة .. وبعد ،،،";
                        }
                        else if (val.Length == 4) valNode.Value = "مدير عام المصنع";
                        else if (val.Length == 3) valNode.Value = "من";
                        else if (val.Length == 2) valNode.Value = "إلى";
                    }
                    else if (val == "\u003F\u003F\u003F\u003F \u003F\u003F\u003F\u003F\u003F")
                    {
                        valNode.Value = "رئيس الشئون التجارية";
                    }
                }

                doc.Save(path);
                Console.WriteLine("Successfully updated ButagascoReport.rdlc");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}
