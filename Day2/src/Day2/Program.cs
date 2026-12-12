using var reader = new StreamReader(@"../../Input/input.txt");

var input=reader.ReadLine();

Console.WriteLine($"The program distance regarding the input is : {input!.MeasureProgramDistance()}");

Console.WriteLine($"The program maximum distance regarding the input is : {input!.RearrangedMaxDistanceProgram().MeasureProgramDistance()}");
