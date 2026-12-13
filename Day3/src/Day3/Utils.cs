using System.Drawing;

public static class Utils
{
    public static string ReadInput(string path)
    {
        using var reader = new StreamReader(path);
        return reader.ReadToEnd();
    }


    public static int GetSquareNumber(this ForestMatrix matrix)
    {
        var maxSquareSize = Math.Max(matrix.Height, matrix.Width);
        var squares = 0;
        for (int squareSize = 1; squareSize <= maxSquareSize; squareSize++)
        {
            var position = new Position(0, 0);
            while (position.Row < matrix.Height)
            {
                position.Column = 0;
                while (position.Column < matrix.Width)
                {
                    if (matrix.DoesTreeSquareExist(position, squareSize, 0))
                    {
                        squares++;
                    }
                    position.Column++;
                }
                position.Row++;
            }
        }
        return squares;

    }


    public static int GetSquareNumberWithRotations(this ForestMatrix matrix)
    {
        var maxSquareSize = Math.Max(matrix.Height, matrix.Width);
        var squares = 0;
        for (int squareSize = 1; squareSize <= maxSquareSize; squareSize++)
        {
            for (int clockwiseRotation = 0; clockwiseRotation < squareSize; clockwiseRotation++)
            {
                var position = new Position(0, 0);
                while (position.Row < matrix.Height)
                {
                    position.Column = 0;
                    while (position.Column < matrix.Width)
                    {
                        if (matrix.DoesTreeSquareExist(position, squareSize, clockwiseRotation))
                        {
                            squares++;
                        }
                        position.Column++;
                    }
                    position.Row++;
                }
            }
        }
        return squares;

    }
    public static bool DoesTreeSquareExist(this ForestMatrix matrix, Position position, int size, int clockwiseRotationFactor)
    {

        if (matrix.Width - 1 < position.Column + size || position.Row + size > matrix.Height - 1)
        {
            return false;
        }

        if ((size <= 1 || clockwiseRotationFactor >= size) && clockwiseRotationFactor > 0)
        {
            return false;
        }
        var squareVertices = new Position[]
        {
       
        position + VertixVector(Direction.Itself,size,clockwiseRotationFactor),
        position + VertixVector(Direction.Horizontal,size,clockwiseRotationFactor),
        position + VertixVector(Direction.Vertical,size,clockwiseRotationFactor),
        position + VertixVector(Direction.Diagonal,size,clockwiseRotationFactor)
        };

        foreach (var vertix in squareVertices)
        {
            if (matrix[vertix] != (char)Terrain.Tree)
            {
                return false;
            }
        }
        return true;
    }

    public static Position VertixVector(Direction direction, int sizeOfSquare, int clockwiseRotationFactor)
    {

        return direction switch
        {
            Direction.Vertical => new Position(sizeOfSquare, 0) - new Position(clockwiseRotationFactor, 0),
            Direction.Horizontal => new Position(0, sizeOfSquare) + new Position(clockwiseRotationFactor, 0),
            Direction.Diagonal => new Position(sizeOfSquare, sizeOfSquare) - new Position(0, clockwiseRotationFactor),
            Direction.Itself => new Position(0, 0) + new Position(0, clockwiseRotationFactor),
            _ => throw new NotImplementedException()
        };
    }



    public static ForestMatrix LoadForestMatrix(this string input)
    {
        var width = 0;
        var letter = input[width];
        var maxIndexOfInput = input.Length - 1;
        while (letter != '\n')
        {
            width++;
            letter = input[width];
        }

        var height = 1;
        var widthWithNewLine = width + 1;

        //assuming the last line from the matrix doesnt end early
        while (letter == '\n' && (height * widthWithNewLine - 1) < maxIndexOfInput)
        {
            height++;
            letter = input[height * widthWithNewLine - 1]; //since this 0 based index
        }

        var inputForestMatrix = new ForestMatrix(height, width);

        for (int j = 0; j < height; j++)
        {
            for (int i = 0; i < width; i++)
            {
                inputForestMatrix[j, i] = input[widthWithNewLine * j + i];
            }
        }
        return inputForestMatrix;
    }

}


