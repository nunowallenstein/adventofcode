
public static class Utils
{
    public const string ProgramWaypointPattern = "roygbv";

    public const int ProgramLength = 6; //ProgramWaypointPattern.Count()
    public static int MeasureProgramDistance(this string input)
    {   
        char position = 'o'; //initial position
        int distance = 0; 
       
       foreach(var letter in input)
        {
            char previousPosition=position;
            while(letter != position)
            {
                distance++;
                position= ProgramWaypointPattern[distance % ProgramLength];
            }
            if(previousPosition==position)
            {
                distance=distance+6;
            }   
        }
        return distance;
    }
    public static string RearrangedMaxDistanceProgram(this string input)
    {
        var optimizedDistanceSequenceProgram= new List<char>{ProgramWaypointPattern[0]};
        for(int i = ProgramLength-1;i>=1;i--)
        {
            optimizedDistanceSequenceProgram.Add(ProgramWaypointPattern[i]);
        }

        var outputProgram=new List<char>();

        foreach(var optimizedLetter in optimizedDistanceSequenceProgram)
        {
            foreach(var letter in input)
            {
                if(letter==optimizedLetter)
                {
                    outputProgram.Add(letter);
                }
            }
        }
        return new string(outputProgram.ToArray());
    }
}