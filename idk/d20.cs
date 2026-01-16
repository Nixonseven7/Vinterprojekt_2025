using Raylib_cs;
using System.Numerics;

public class d20
{

    public static void DrawD20red()
    {
        Raylib.InitWindow(800, 600, "Dice roll");
        Raylib.SetTargetFPS(60);

        Raylib.BeginDrawing();
        Raylib.ClearBackground(Color.Black);
        Vector2 center = new Vector2(400, 300);

        Raylib.DrawPoly(center, 6, 100, 30, Color.Red);
        Raylib.DrawPolyLinesEx(center, 6, 100, 30, 2, Color.DarkGray);
        Vector2 triangletopleftv1 = new Vector2(315, 250);
        Vector2 triangletopleftv2 = new Vector2(400, 240);
        Vector2 triangletopleftv3 = new Vector2(400, 200);
        Raylib.DrawTriangleLines(triangletopleftv1, triangletopleftv2, triangletopleftv3, Color.DarkGray);

        Vector2 triangletoprightv1 = new Vector2(485, 250);
        Vector2 triangletoprightv2 = new Vector2(400, 240);
        Vector2 triangletoprightv3 = new Vector2(400, 200);
        Raylib.DrawTriangleLines(triangletoprightv1, triangletoprightv2, triangletoprightv3, Color.DarkGray);

        Vector2 trianglemiddleleftleftv1 = new Vector2(315, 250);
        Vector2 trianglemiddleleftleftv2 = new Vector2(350, 330);
        Vector2 trianglemiddleleftleftv3 = new Vector2(315, 350);
        Raylib.DrawTriangleLines(trianglemiddleleftleftv1, trianglemiddleleftleftv2, trianglemiddleleftleftv3, Color.DarkGray);

        Vector2 trianglemiddleleftv1 = new Vector2(400, 240);
        Vector2 trianglemiddleleftv2 = new Vector2(350, 330);
        Vector2 trianglemiddleleftv3 = new Vector2(315, 250);
        Raylib.DrawTriangleLines(trianglemiddleleftv1, trianglemiddleleftv2, trianglemiddleleftv3, Color.DarkGray);

        Vector2 trianglemiddlemiddlev1 = new Vector2(350, 330);
        Vector2 trianglemiddlemiddlev2 = new Vector2(450, 330);
        Vector2 trianglemiddlemiddlev3 = new Vector2(400, 240);
        Raylib.DrawTriangleLines(trianglemiddlemiddlev1, trianglemiddlemiddlev2, trianglemiddlemiddlev3, Color.DarkGray);

        Vector2 trianglemiddlerightv1 = new Vector2(400, 240);
        Vector2 trianglemiddlerightv2 = new Vector2(450, 330);
        Vector2 trianglemiddlerightv3 = new Vector2(485, 250);
        Raylib.DrawTriangleLines(trianglemiddlerightv1, trianglemiddlerightv2, trianglemiddlerightv3, Color.DarkGray);

        Vector2 trianglemiddlerightrightv1 = new Vector2(485, 250);
        Vector2 trianglemiddlerightrightv2 = new Vector2(450, 330);
        Vector2 trianglemiddlerightrightv3 = new Vector2(485, 350);
        Raylib.DrawTriangleLines(trianglemiddlerightrightv1, trianglemiddlerightrightv2, trianglemiddlerightrightv3, Color.DarkGray);

        Vector2 trianglebottomv1 = new Vector2(350, 330);
        Vector2 trianglebottommv2 = new Vector2(450, 330);
        Vector2 trianglebottomv3 = new Vector2(400, 400);
        Raylib.DrawTriangleLines(trianglebottomv1, trianglebottommv2, trianglebottomv3, Color.DarkGray);
    }
    public static void DrawD20()
    {
        Raylib.InitWindow(800, 600, "Dice roll");
        Raylib.SetTargetFPS(60);

        Raylib.BeginDrawing();
        Raylib.ClearBackground(Color.Black);
        Vector2 center = new Vector2(400, 300);

        Raylib.DrawPoly(center, 6, 100, 30, Color.Blue);
        Raylib.DrawPolyLinesEx(center, 6, 100, 30, 2, Color.DarkGray);
        Vector2 triangletopleftv1 = new Vector2(315, 250);
        Vector2 triangletopleftv2 = new Vector2(400, 240);
        Vector2 triangletopleftv3 = new Vector2(400, 200);
        Raylib.DrawTriangleLines(triangletopleftv1, triangletopleftv2, triangletopleftv3, Color.DarkGray);

        Vector2 triangletoprightv1 = new Vector2(485, 250);
        Vector2 triangletoprightv2 = new Vector2(400, 240);
        Vector2 triangletoprightv3 = new Vector2(400, 200);
        Raylib.DrawTriangleLines(triangletoprightv1, triangletoprightv2, triangletoprightv3, Color.DarkGray);

        Vector2 trianglemiddleleftleftv1 = new Vector2(315, 250);
        Vector2 trianglemiddleleftleftv2 = new Vector2(350, 330);
        Vector2 trianglemiddleleftleftv3 = new Vector2(315, 350);
        Raylib.DrawTriangleLines(trianglemiddleleftleftv1, trianglemiddleleftleftv2, trianglemiddleleftleftv3, Color.DarkGray);

        Vector2 trianglemiddleleftv1 = new Vector2(400, 240);
        Vector2 trianglemiddleleftv2 = new Vector2(350, 330);
        Vector2 trianglemiddleleftv3 = new Vector2(315, 250);
        Raylib.DrawTriangleLines(trianglemiddleleftv1, trianglemiddleleftv2, trianglemiddleleftv3, Color.DarkGray);

        Vector2 trianglemiddlemiddlev1 = new Vector2(350, 330);
        Vector2 trianglemiddlemiddlev2 = new Vector2(450, 330);
        Vector2 trianglemiddlemiddlev3 = new Vector2(400, 240);
        Raylib.DrawTriangleLines(trianglemiddlemiddlev1, trianglemiddlemiddlev2, trianglemiddlemiddlev3, Color.DarkGray);

        Vector2 trianglemiddlerightv1 = new Vector2(400, 240);
        Vector2 trianglemiddlerightv2 = new Vector2(450, 330);
        Vector2 trianglemiddlerightv3 = new Vector2(485, 250);
        Raylib.DrawTriangleLines(trianglemiddlerightv1, trianglemiddlerightv2, trianglemiddlerightv3, Color.DarkGray);

        Vector2 trianglemiddlerightrightv1 = new Vector2(485, 250);
        Vector2 trianglemiddlerightrightv2 = new Vector2(450, 330);
        Vector2 trianglemiddlerightrightv3 = new Vector2(485, 350);
        Raylib.DrawTriangleLines(trianglemiddlerightrightv1, trianglemiddlerightrightv2, trianglemiddlerightrightv3, Color.DarkGray);

        Vector2 trianglebottomv1 = new Vector2(350, 330);
        Vector2 trianglebottommv2 = new Vector2(450, 330);
        Vector2 trianglebottomv3 = new Vector2(400, 400);
        Raylib.DrawTriangleLines(trianglebottomv1, trianglebottommv2, trianglebottomv3, Color.DarkGray);
    }
    public static void DrawD20green()
    {
        Raylib.InitWindow(800, 600, "Dice roll");
        Raylib.SetTargetFPS(60);

        Raylib.BeginDrawing();
        Raylib.ClearBackground(Color.Black);
        Vector2 center = new Vector2(400, 300);

        Raylib.DrawPoly(center, 6, 100, 30, Color.DarkGreen);
        Raylib.DrawPolyLinesEx(center, 6, 100, 30, 2, Color.DarkGray);
        Vector2 triangletopleftv1 = new Vector2(315, 250);
        Vector2 triangletopleftv2 = new Vector2(400, 240);
        Vector2 triangletopleftv3 = new Vector2(400, 200);
        Raylib.DrawTriangleLines(triangletopleftv1, triangletopleftv2, triangletopleftv3, Color.DarkGray);

        Vector2 triangletoprightv1 = new Vector2(485, 250);
        Vector2 triangletoprightv2 = new Vector2(400, 240);
        Vector2 triangletoprightv3 = new Vector2(400, 200);
        Raylib.DrawTriangleLines(triangletoprightv1, triangletoprightv2, triangletoprightv3, Color.DarkGray);

        Vector2 trianglemiddleleftleftv1 = new Vector2(315, 250);
        Vector2 trianglemiddleleftleftv2 = new Vector2(350, 330);
        Vector2 trianglemiddleleftleftv3 = new Vector2(315, 350);
        Raylib.DrawTriangleLines(trianglemiddleleftleftv1, trianglemiddleleftleftv2, trianglemiddleleftleftv3, Color.DarkGray);

        Vector2 trianglemiddleleftv1 = new Vector2(400, 240);
        Vector2 trianglemiddleleftv2 = new Vector2(350, 330);
        Vector2 trianglemiddleleftv3 = new Vector2(315, 250);
        Raylib.DrawTriangleLines(trianglemiddleleftv1, trianglemiddleleftv2, trianglemiddleleftv3, Color.DarkGray);

        Vector2 trianglemiddlemiddlev1 = new Vector2(350, 330);
        Vector2 trianglemiddlemiddlev2 = new Vector2(450, 330);
        Vector2 trianglemiddlemiddlev3 = new Vector2(400, 240);
        Raylib.DrawTriangleLines(trianglemiddlemiddlev1, trianglemiddlemiddlev2, trianglemiddlemiddlev3, Color.DarkGray);

        Vector2 trianglemiddlerightv1 = new Vector2(400, 240);
        Vector2 trianglemiddlerightv2 = new Vector2(450, 330);
        Vector2 trianglemiddlerightv3 = new Vector2(485, 250);
        Raylib.DrawTriangleLines(trianglemiddlerightv1, trianglemiddlerightv2, trianglemiddlerightv3, Color.DarkGray);

        Vector2 trianglemiddlerightrightv1 = new Vector2(485, 250);
        Vector2 trianglemiddlerightrightv2 = new Vector2(450, 330);
        Vector2 trianglemiddlerightrightv3 = new Vector2(485, 350);
        Raylib.DrawTriangleLines(trianglemiddlerightrightv1, trianglemiddlerightrightv2, trianglemiddlerightrightv3, Color.DarkGray);

        Vector2 trianglebottomv1 = new Vector2(350, 330);
        Vector2 trianglebottommv2 = new Vector2(450, 330);
        Vector2 trianglebottomv3 = new Vector2(400, 400);
        Raylib.DrawTriangleLines(trianglebottomv1, trianglebottommv2, trianglebottomv3, Color.DarkGray);
    }

    public static void Draw1()
    {
        Raylib.DrawLine(399, 279, 399, 309, Color.Black);
        Raylib.DrawLine(400, 280, 400, 310, Color.Black);
        Raylib.DrawLine(401, 281, 401, 311, Color.Black);

        Raylib.DrawLine(400, 279, 390, 289, Color.Black);
        Raylib.DrawLine(400, 280, 390, 290, Color.Black);
        Raylib.DrawLine(400, 281, 390, 291, Color.Black);

        Raylib.DrawLine(390, 309, 410, 309, Color.Black);
        Raylib.DrawLine(390, 310, 410, 310, Color.Black);
        Raylib.DrawLine(390, 311, 410, 311, Color.Black);
    }
    public static void Draw2()
    {
        
    }
    public static void Draw3()
    {
        
    }
    public static void Draw4()
    {
        
    }
    public static void Draw5()
    {
        
    }
    public static void Draw6()
    {
        
    }
    public static void Draw7()
    {
        
    }
    public static void Draw8()
    {
        
    }
    public static void Draw9()
    {
        
    }
    public static void Draw10()
    {
        
    }
    public static void Draw11()
    {
        
    }
    public static void Draw12()
    {
        
    }
    public static void Draw13()
    {
        
    }
    public static void Draw14()
    {
        
    }
    public static void Draw15()
    {
        
    }
    public static void Draw16()
    {
        
    }

    public static void Draw17()
    {
        
    }
    public static void Draw18()
    {
        
    }
    public static void Draw19()
    {
        
    }
    public static void Draw20()
    {
        
    }

    public static void Draw(int num)
    {
        DrawD20();
        if (num == 20) Draw20();
    }

    public static void EndDrawing()
    {
            Raylib.EndDrawing();
            Thread.Sleep(3000);
            Raylib.CloseWindow();
            Console.Clear();
    }
}