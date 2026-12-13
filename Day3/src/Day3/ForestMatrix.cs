using System.Numerics;

public class ForestMatrix
{
    
    private readonly MatrixCell[,] _data;

    public int Height => _data.GetLength(0);
    public int Width => _data.GetLength(1);
    public ForestMatrix(int rows, int length)
    {
        _data = new MatrixCell[rows,length];
    }

    public char this [int row, int column]
    {
        get=> _data[row,column].Value;
        set=> _data[row,column] = new MatrixCell(row,column,value);
    }



    public char this [Position position]
    {
        get => _data[position.Row,position.Column].Value;
        set => _data[position.Row,position.Column] = new MatrixCell(position,value);
    }

}

public readonly record struct MatrixCell(
    Position Position,
    char Value
)
{
    public MatrixCell(int Row,int Column,char Value) : this(new Position(Row,Column),Value){}


}

public record struct Position(
    int Row,
    int Column)
{
    public static Position operator +(Position a, Position b)
    => new(a.Row+b.Row,a.Column+b.Column);

        public static Position operator -(Position a, Position b)
    => new(a.Row-b.Row,a.Column-b.Column);
}

