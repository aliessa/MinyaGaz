using System.IO;
using System.Text;
class Program {
    static void Main() {
        string path = @"Views\Report\FactoryProductionSummary.cshtml";
        string text = File.ReadAllText(path, new UTF8Encoding(false));
        File.WriteAllText(path, text, new UTF8Encoding(true));
    }
}
