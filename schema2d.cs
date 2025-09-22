namespace App;

class Schema2D
{

    public string[] view_Schema2d = new string[5];

    public Schema2D()
    {
        DrawSchema2D();
    }

    public void DrawSchema2D()
    {
        System.Console.WriteLine("vecko schema:");
        System.Console.WriteLine($"Måndag: {view_Schema2d[0]}");
        System.Console.WriteLine($"Tisdag: {view_Schema2d[1]}");
        System.Console.WriteLine($"Onsdag: {view_Schema2d[2]}");
        System.Console.WriteLine($"Torsdag: {view_Schema2d[3]}");
        System.Console.WriteLine($"Fredag: {view_Schema2d[4]}");
    }

}