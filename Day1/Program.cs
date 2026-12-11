var ints = ReadInts();

var mostCommonNumber = MostCommonNumber(ints);
ints.Remove(mostCommonNumber);
var secondMostCommonNumber= MostCommonNumber(ints);
ints.Remove(secondMostCommonNumber);
var thirdMostCommonNumber= MostCommonNumber(ints);

var leastCommonNumber = LeastCommonNumber(ints);
ints.Remove(leastCommonNumber);
var secondLeastCommonNumber= LeastCommonNumber(ints);
ints.Remove(secondLeastCommonNumber);
var thirdLeastCommonNumber= LeastCommonNumber(ints);


Console.WriteLine($"Most common result multiplication = {mostCommonNumber*secondMostCommonNumber*thirdMostCommonNumber}");

Console.WriteLine($"Least common result multiplication = {leastCommonNumber*secondLeastCommonNumber*thirdLeastCommonNumber}");

int LeastCommonNumber(Dictionary<int, int> ints)
{
    (int smallestOccurrence, int leastCommonNumber) = (int.MaxValue, 0);

    foreach (var number in ints)
    {
        if (number.Value < smallestOccurrence)
        {
            leastCommonNumber = number.Key;
            smallestOccurrence = number.Value;
        }
    }
   return leastCommonNumber;
}



int MostCommonNumber(Dictionary<int, int> ints)
{
    (int biggestOcurrence, int mostCommonNumber) = (0, 0);

    foreach (var number in ints)
    {
        if (number.Value > biggestOcurrence)
        {
            mostCommonNumber = number.Key;
            biggestOcurrence = number.Value;
        }
    }
   return mostCommonNumber;
}


Dictionary<int, int> ReadInts()
{
    using var reader = new StreamReader("Input/input.txt");
    string line;
    var numbers = new Dictionary<int, int>();
    while ((line = reader.ReadLine()!) != null)
    {
        var parsedNumber = int.Parse(line);
        if (!numbers.TryAdd(parsedNumber, 1))
        {
            numbers[parsedNumber]++;
        }
    }
    return numbers;
}
