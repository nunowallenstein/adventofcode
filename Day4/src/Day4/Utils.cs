using System.Runtime.Intrinsics.Arm;

public static class Utils
{
    public static int MinimumInstructionsCounter(string barcodeLine)
    {
        while (true)
        {
            for (int size = 1; size <= barcodeLine.Length; size++)
            {
                var anagrams = new List<char[]>();
                var idxBarcode = 0;
                var idxAnagram = 0;
                foreach (var c in barcodeLine)
                {
                    if (idxBarcode % size == 0)
                    {
                        if (anagrams.Count != 0)
                        {
                            idxAnagram++;
                        }
                        anagrams.Add(new char[size]);
                    }
                    anagrams[idxAnagram][idxBarcode % size] = c;
                    idxBarcode++;
                }

                var fail = false;
                for (int i = 0; i < size; i++)
                {
                    var countIntersections = 0;
                    var letter = default(char);
                    for (int j = 0; j <= idxAnagram; j++)
                    {
                        if (anagrams[j][i] != '?' && anagrams[j][i] != default(char))
                        {
                            if (letter == default)
                            {
                                letter = anagrams[j][i];
                                countIntersections++;
                            }
                            if(anagrams[j][i]!=letter)
                            {
                                countIntersections++;
                            }
                        }
                    }
                    if (countIntersections > 1)
                    {
                        fail = true;
                        break;
                    }
                }
                if (!fail)
                {
                    return size;
                }

            }


        }
    }
}