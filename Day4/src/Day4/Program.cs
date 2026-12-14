using System.Text;
using Microsoft.VisualBasic;

using var reader = new StreamReader(@"..\..\Input\input.txt");

string? line;
var minimumInstructions = 0;
while((line=reader.ReadLine())!=null)
{
    minimumInstructions=minimumInstructions+Utils.MinimumInstructionsCounter(line);
}
Console.WriteLine($"Minimum instructions of the full barcode are:{minimumInstructions}");

reader.BaseStream.Position = 0;
reader.DiscardBufferedData();

var sb = new StringBuilder();

while((line=reader.ReadLine())!=null)
{
    sb.Append(line);
}
var text=sb.ToString();
Console.WriteLine($"The whole text barcode without newlines has a minimum of instructions of: {Utils.MinimumInstructionsCounter(text)}");
