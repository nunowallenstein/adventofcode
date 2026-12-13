var s = Utils.ReadInput(@"..\..\Input\input.txt");

var forestMatrix = s.LoadForestMatrix();

var countSquares = forestMatrix.GetSquareNumber();

Console.WriteLine($"The number of squares of the input matrix is: {countSquares}");

Console.WriteLine($"Considering rotations, the number of squares goes to: {forestMatrix.GetSquareNumberWithRotations()}");