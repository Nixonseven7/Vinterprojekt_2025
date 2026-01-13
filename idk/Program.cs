using System.Diagnostics;
using System.Numerics;
using Raylib_cs;


int str = 0;
int dex = 0;
int con = 0;
int wis = 0;
int intel = 0;
int cha = 0;
int statpoints = Random.Shared.Next(20, 121);

List<string> pathencounters = ["troll", "humming", "soot", "snake", "wizard", "bear", "doppleganger", "snail", "girl", "breeze", "ringworms"];

int Sleep = 50;
string print(string print)
{

    for (int i = 0; i < print.Length; i++)
    {
        Console.Write(print[i]);
        Thread.Sleep(Sleep);

        if (Console.KeyAvailable)
        {
            if (Console.ReadKey(true).Key == ConsoleKey.Enter)
            {
                Sleep = 0;
            }
        }
    }
    Console.WriteLine("");
    Sleep = 50;
    return print;
}
// lånar denna av simon, för den underlättar mitt liv :)


List<int> dicerolls_str = [1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20,];
List<int> dicerolls_dex = [1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20,];
List<int> dicerolls_con = [1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20,];
List<int> dicerolls_wis = [1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20,];
List<int> dicerolls_intel = [1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20,];
List<int> dicerolls_cha = [1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20,];

List<string> encounters = ["trap room", ""];
List<string> items = [];


print("the game name for now nothing.");
Console.WriteLine();
Console.Write("???: "); print("Welcome! to the game, is this your first time playing?");
string answer1 = Console.ReadLine();
if (answer1 == "")
{
    Console.Write("???: "); print("Wow how did you know that i dont care about what you say?");
}
else if (answer1 != "")
{
    Console.Write("???: "); print("HAHAHA I was just kidding I dont care about whatever you might say, Now Tell me which difficulty do you want: Easy, Medium or Hard? Choose wisely ");
}
string answer2 = Console.ReadLine().ToLower();
if (answer2 == "")
{
    Console.Write("???: "); print("Your smarter than you look, you cant actually choose difficulty I was testing if you were listening. its like life its all a game of luck and how you use that luck.");
}
else if (answer2 != "")
{
    Console.Write("???: "); print("HAHAHA you fell for it again I said I dont care about what you say.");
}
Console.WriteLine();
Console.Write("???: "); print("Anyways i just wanted to welcome you to my world, and now that im done with that. Be on your way");
Console.WriteLine();
print("- As they say ¨Be on your way¨ you hear a click and the next instant you´re transported to a forest.");
print("- Before you can even react to the suroundings a weird stat window pops up it says: ");
Console.WriteLine();


Thread.Sleep(1000);
Console.Clear();
Console.WriteLine("------------------------------------------------------------------------------------------------------------------------");
Console.WriteLine();
Console.WriteLine("Name: ???");
Console.WriteLine();
Console.WriteLine("Stats:     Strength: " + str + "     Dexterity: " + dex + "     Constitution: " + con + "     Wisdom: " + wis + "     Intelligience: " + intel + "     Charisma: " + cha);
Console.WriteLine();
Console.WriteLine("Items: ");
Console.WriteLine();
Console.WriteLine();
Console.WriteLine();
Console.WriteLine("------------------------------------------------------------------------------------------------------------------------");


Console.WriteLine();
print("- You press on your name in the window and another window pops up with a keybord that says ¨What is your name:¨");

print("- You write the name:"); Console.Write(" "); Console.ReadLine();
Thread.Sleep(1000);
Console.Clear();
print("- The window closed and now its only the first window left, You press on Stats and another window opens");
Console.WriteLine();
Console.WriteLine();


Thread.Sleep(500);
Console.WriteLine("----------------");
Console.WriteLine("Str: " + str + " +");
Console.WriteLine("Dex: " + dex + " +");
Console.WriteLine("Con: " + con + " +");
Console.WriteLine("Wis: " + wis + " +");
Console.WriteLine("Int: " + intel + " +");
Console.WriteLine("Cha: " + cha + " +");
Console.WriteLine("Stat points: " + statpoints);
Console.WriteLine("----------------");


Console.WriteLine();
Console.WriteLine();


print("- You begin to allocate your stats (max 20, min 1), you start with giving your Strength"); Console.Write(" ");
bool success = true;
while (success == true)
{
    string Stramount = Console.ReadLine();
    success = int.TryParse(Stramount, out int amountstr);
    if (success == false && amountstr == 0 || amountstr > 20 || amountstr < 0)
    {
        print("- Hhm I Said, You begin to allocate your stats you start with giving Strength ");
        success = true;
    }
    if (statpoints - amountstr < 0)
    {
        print("- you realise that you dont have enough statpoints, and try something else");
        success = true;
    }
    else if (amountstr <= 20 && amountstr >= 0)
    {
        str = amountstr;
        print("- You allocated " + str + " into Strength, You then go on to the next stat");
        statpoints -= amountstr;
        break;
    }

}

print("- You begin to allocate your next stat (max 20, min ), giving your dexterity"); Console.Write(" ");
bool success2 = true;
while (success2 == true)
{
    string amount = Console.ReadLine();
    success2 = int.TryParse(amount, out int amountdex);
    if (success2 == false && amountdex == 0 || amountdex < 0 || amountdex > 20)
    {
        print("- Hhm I Said, You begin to allocate your stats you start with giving Dexterity ");
        success2 = true;
    }
    if (statpoints - amountdex < 0)
    {
        print("- you realise that you dont have enough statpoints, and try something else");
        success2 = true;
    }
    else if (amountdex <= 20 && amountdex >= 0)
    {
        dex = amountdex;
        print("- You allocated " + dex + " into Dextertiy, You then go on to the next stat");
        statpoints -= amountdex;
        break;
    }

}

print("- You begin to allocate your next stat (max 20, min ), giving your Constitution"); Console.Write(" ");
bool success3 = true;
while (success3 == true)
{
    string conamount = Console.ReadLine();
    success3 = int.TryParse(conamount, out int amountcon);
    if (success3 == false && amountcon == 0 || amountcon < 0 || amountcon > 20)
    {
        print("- Hhm I Said, You begin to allocate your stats you start with giving Constitution ");
        success3 = true;
    }
    if (statpoints - amountcon < 0)
    {
        print("- you realise that you dont have enough statpoints, and try something else");
        success3 = true;
    }
    else if (amountcon <= 20 && amountcon >= 0)
    {
        con = amountcon;
        print("- You allocated " + con + " into Constitution, You then go on to the next stat");
        statpoints -= amountcon;
        break;
    }

}

print("- You begin to allocate your next stat (max 20, min ), Wisdom"); Console.Write(" ");
bool success4 = true;
while (success4 == true)
{
    string wisamount = Console.ReadLine();
    success4 = int.TryParse(wisamount, out int amountwis);
    if (success4 == false && amountwis == 0 || amountwis > 20 || amountwis < 0)
    {
        print("- Hhm I Said, You begin to allocate your stats you start with giving Wisdom ");
        success4 = true;
    }
    if (statpoints - amountwis < 0)
    {
        print("- you realise that you dont have enough statpoints, and try something else");
        success4 = true;
    }
    else if (amountwis <= 20 && amountwis >= 0)
    {
        wis = amountwis;
        print("- You allocated " + wis + " into Wisdom, You then go on to the next stat");
        statpoints -= amountwis;
        break;
    }

}

print("- You begin to allocate your next stat (max 20, min ), giving your Intelligence"); Console.Write(" ");
bool success5 = true;
while (success5 == true)
{
    string intamount = Console.ReadLine();
    success5 = int.TryParse(intamount, out int amountint);
    if (success5 == false && amountint == 0 || amountint > 20 || amountint < 0)
    {
        print("- Hhm I Said, You begin to allocate your stats you start with giving Intelligence ");
        success5 = true;
    }
    if (statpoints - amountint < 0)
    {
        print("- you realise that you dont have enough statpoints, and try something else");
        success5 = true;
    }
    else if (amountint <= 20 && amountint >= 0)
    {
        intel = amountint;
        print("- You allocated " + intel + " into Intelligence, You then go on to the next stat");
        statpoints -= amountint;
        break;
    }

}

print("- You begin to allocate your next stat (max 20, min ), giving your Charisma"); Console.Write(" ");
bool success6 = true;
while (success6 == true)
{
    string chaamount = Console.ReadLine();
    success6 = int.TryParse(chaamount, out int amountcha);
    if (success6 == false && amountcha == 0 || amountcha > 20 || amountcha > 20)
    {
        print("- Hhm I Said, You begin to allocate your stats you start with giving Charisma ");
        success2 = true;
    }
    if (statpoints - amountcha < 0)
    {
        print("- you realise that you dont have enough statpoints, and try something else");
        success6 = true;
    }
    else if (amountcha <= 20 && amountcha >= 0)
    {
        cha = amountcha;
        print("- You allocated " + cha + " into Charisma, You then go on to the next stat");
        statpoints -= amountcha;
        break;
    }
}
Console.Clear();
print("- The window refreshed and now its says your new found stats");
Console.WriteLine();
Console.WriteLine();


Thread.Sleep(500);
Console.WriteLine("----------------");
Console.WriteLine("Str: " + str + " +");
Console.WriteLine("Dex: " + dex + " +");
Console.WriteLine("Con: " + con + " +");
Console.WriteLine("Wis: " + wis + " +");
Console.WriteLine("Int: " + intel + " +");
Console.WriteLine("Cha: " + cha + " +");
Console.WriteLine("Stat points: " + statpoints);
Console.WriteLine("----------------");

Console.WriteLine();
Console.WriteLine();
print("- Looking good");





dicerolldice();


















static void dicerolldice()
{

    Console.WriteLine("hello do you want to roll a dice, if so type roll");
    string diceroll = Console.ReadLine().ToLower();
    if (diceroll == "roll")

    {
        int roll = Random.Shared.Next(20);
        d20.Draw(roll);

        if (roll == 0)
        {

            d20.DrawD20();
            Raylib.DrawLine(399, 279, 399, 309, Color.Black);
            Raylib.DrawLine(400, 280, 400, 310, Color.Black);
            Raylib.DrawLine(401, 281, 401, 311, Color.Black);

            Raylib.DrawLine(400, 279, 390, 289, Color.Black);
            Raylib.DrawLine(400, 280, 390, 290, Color.Black);
            Raylib.DrawLine(400, 281, 390, 291, Color.Black);

            Raylib.DrawLine(390, 309, 410, 309, Color.Black);
            Raylib.DrawLine(390, 310, 410, 310, Color.Black);
            Raylib.DrawLine(390, 311, 410, 311, Color.Black);

            // Raylib.DrawPixel(400, 300, Color.DarkGray); if i want to make it one pixel at a time ;(
            Raylib.EndDrawing();

            Thread.Sleep(3000);
            Raylib.CloseWindow();
            Console.Clear();
            roll++;
            Console.WriteLine($"You rolled a {roll}");
        }

        else if (roll == 1)
        {

            d20.DrawD20();
            Raylib.DrawLine(399, 279, 399, 309, Color.Black);
            Raylib.DrawLine(400, 280, 400, 310, Color.Black);
            Raylib.DrawLine(401, 281, 401, 311, Color.Black);

            Raylib.DrawLine(400, 279, 390, 289, Color.Black);
            Raylib.DrawLine(400, 280, 390, 290, Color.Black);
            Raylib.DrawLine(400, 281, 390, 291, Color.Black);

            Raylib.DrawLine(390, 309, 410, 309, Color.Black);
            Raylib.DrawLine(390, 310, 410, 310, Color.Black);
            Raylib.DrawLine(390, 311, 410, 311, Color.Black);

            // Raylib.DrawPixel(400, 300, Color.DarkGray); if i want to make it one pixel at a time ;(
            Raylib.EndDrawing();

            Thread.Sleep(3000);
            Raylib.CloseWindow();
            Console.Clear();
            roll++;
            Console.WriteLine($"You rolled a {roll}");
        }
        else if (roll == 2)
        {

            d20.DrawD20();
            Raylib.DrawLine(399, 279, 399, 309, Color.Black);
            Raylib.DrawLine(400, 280, 400, 310, Color.Black);
            Raylib.DrawLine(401, 281, 401, 311, Color.Black);

            Raylib.DrawLine(400, 279, 390, 289, Color.Black);
            Raylib.DrawLine(400, 280, 390, 290, Color.Black);
            Raylib.DrawLine(400, 281, 390, 291, Color.Black);

            Raylib.DrawLine(390, 309, 410, 309, Color.Black);
            Raylib.DrawLine(390, 310, 410, 310, Color.Black);
            Raylib.DrawLine(390, 311, 410, 311, Color.Black);

            // Raylib.DrawPixel(400, 300, Color.DarkGray); if i want to make it one pixel at a time ;(
            Raylib.EndDrawing();

            Thread.Sleep(3000);
            Raylib.CloseWindow();
            Console.Clear();
            roll++;
            Console.WriteLine($"You rolled a {roll}");
        }
        else if (roll == 3)
        {

            d20.DrawD20();
            Raylib.DrawLine(399, 279, 399, 309, Color.Black);
            Raylib.DrawLine(400, 280, 400, 310, Color.Black);
            Raylib.DrawLine(401, 281, 401, 311, Color.Black);

            Raylib.DrawLine(400, 279, 390, 289, Color.Black);
            Raylib.DrawLine(400, 280, 390, 290, Color.Black);
            Raylib.DrawLine(400, 281, 390, 291, Color.Black);

            Raylib.DrawLine(390, 309, 410, 309, Color.Black);
            Raylib.DrawLine(390, 310, 410, 310, Color.Black);
            Raylib.DrawLine(390, 311, 410, 311, Color.Black);

            // Raylib.DrawPixel(400, 300, Color.DarkGray); if i want to make it one pixel at a time ;(
            Raylib.EndDrawing();

            Thread.Sleep(3000);
            Raylib.CloseWindow();
            Console.Clear();
            roll++;
            Console.WriteLine($"You rolled a {roll}");
        }
        else if (roll == 4)
        {

            d20.DrawD20();
            Raylib.DrawLine(399, 279, 399, 309, Color.Black);
            Raylib.DrawLine(400, 280, 400, 310, Color.Black);
            Raylib.DrawLine(401, 281, 401, 311, Color.Black);

            Raylib.DrawLine(400, 279, 390, 289, Color.Black);
            Raylib.DrawLine(400, 280, 390, 290, Color.Black);
            Raylib.DrawLine(400, 281, 390, 291, Color.Black);

            Raylib.DrawLine(390, 309, 410, 309, Color.Black);
            Raylib.DrawLine(390, 310, 410, 310, Color.Black);
            Raylib.DrawLine(390, 311, 410, 311, Color.Black);

            // Raylib.DrawPixel(400, 300, Color.DarkGray); if i want to make it one pixel at a time ;(
            Raylib.EndDrawing();

            Thread.Sleep(3000);
            Raylib.CloseWindow();
            Console.Clear();
            roll++;
            Console.WriteLine($"You rolled a {roll}");
        }
        else if (roll == 5)
        {

            d20.DrawD20();
            Raylib.DrawLine(399, 279, 399, 309, Color.Black);
            Raylib.DrawLine(400, 280, 400, 310, Color.Black);
            Raylib.DrawLine(401, 281, 401, 311, Color.Black);

            Raylib.DrawLine(400, 279, 390, 289, Color.Black);
            Raylib.DrawLine(400, 280, 390, 290, Color.Black);
            Raylib.DrawLine(400, 281, 390, 291, Color.Black);

            Raylib.DrawLine(390, 309, 410, 309, Color.Black);
            Raylib.DrawLine(390, 310, 410, 310, Color.Black);
            Raylib.DrawLine(390, 311, 410, 311, Color.Black);

            // Raylib.DrawPixel(400, 300, Color.DarkGray); if i want to make it one pixel at a time ;(
            Raylib.EndDrawing();

            Thread.Sleep(3000);
            Raylib.CloseWindow();
            Console.Clear();
            roll++;
            Console.WriteLine($"You rolled a {roll}");
        }
        else if (roll == 6)
        {

            d20.DrawD20();
            Raylib.DrawLine(399, 279, 399, 309, Color.Black);
            Raylib.DrawLine(400, 280, 400, 310, Color.Black);
            Raylib.DrawLine(401, 281, 401, 311, Color.Black);

            Raylib.DrawLine(400, 279, 390, 289, Color.Black);
            Raylib.DrawLine(400, 280, 390, 290, Color.Black);
            Raylib.DrawLine(400, 281, 390, 291, Color.Black);

            Raylib.DrawLine(390, 309, 410, 309, Color.Black);
            Raylib.DrawLine(390, 310, 410, 310, Color.Black);
            Raylib.DrawLine(390, 311, 410, 311, Color.Black);

            // Raylib.DrawPixel(400, 300, Color.DarkGray); if i want to make it one pixel at a time ;(
            Raylib.EndDrawing();

            Thread.Sleep(3000);
            Raylib.CloseWindow();
            Console.Clear();
            roll++;
            Console.WriteLine($"You rolled a {roll}");
        }
        else if (roll == 7)
        {

            d20.DrawD20();
            Raylib.DrawLine(399, 279, 399, 309, Color.Black);
            Raylib.DrawLine(400, 280, 400, 310, Color.Black);
            Raylib.DrawLine(401, 281, 401, 311, Color.Black);

            Raylib.DrawLine(400, 279, 390, 289, Color.Black);
            Raylib.DrawLine(400, 280, 390, 290, Color.Black);
            Raylib.DrawLine(400, 281, 390, 291, Color.Black);

            Raylib.DrawLine(390, 309, 410, 309, Color.Black);
            Raylib.DrawLine(390, 310, 410, 310, Color.Black);
            Raylib.DrawLine(390, 311, 410, 311, Color.Black);

            // Raylib.DrawPixel(400, 300, Color.DarkGray); if i want to make it one pixel at a time ;(
            Raylib.EndDrawing();

            Thread.Sleep(3000);
            Raylib.CloseWindow();
            Console.Clear();
            roll++;
            Console.WriteLine($"You rolled a {roll}");
        }
        else if (roll == 8)
        {

            d20.DrawD20();
            Raylib.DrawLine(399, 279, 399, 309, Color.Black);
            Raylib.DrawLine(400, 280, 400, 310, Color.Black);
            Raylib.DrawLine(401, 281, 401, 311, Color.Black);

            Raylib.DrawLine(400, 279, 390, 289, Color.Black);
            Raylib.DrawLine(400, 280, 390, 290, Color.Black);
            Raylib.DrawLine(400, 281, 390, 291, Color.Black);

            Raylib.DrawLine(390, 309, 410, 309, Color.Black);
            Raylib.DrawLine(390, 310, 410, 310, Color.Black);
            Raylib.DrawLine(390, 311, 410, 311, Color.Black);

            // Raylib.DrawPixel(400, 300, Color.DarkGray); if i want to make it one pixel at a time ;(
            Raylib.EndDrawing();

            Thread.Sleep(3000);
            Raylib.CloseWindow();
            Console.Clear();
            roll++;
            Console.WriteLine($"You rolled a {roll}");
        }
        else if (roll == 9)
        {

            d20.DrawD20();
            Raylib.DrawLine(399, 279, 399, 309, Color.Black);
            Raylib.DrawLine(400, 280, 400, 310, Color.Black);
            Raylib.DrawLine(401, 281, 401, 311, Color.Black);

            Raylib.DrawLine(400, 279, 390, 289, Color.Black);
            Raylib.DrawLine(400, 280, 390, 290, Color.Black);
            Raylib.DrawLine(400, 281, 390, 291, Color.Black);

            Raylib.DrawLine(390, 309, 410, 309, Color.Black);
            Raylib.DrawLine(390, 310, 410, 310, Color.Black);
            Raylib.DrawLine(390, 311, 410, 311, Color.Black);

            // Raylib.DrawPixel(400, 300, Color.DarkGray); if i want to make it one pixel at a time ;(
            Raylib.EndDrawing();

            Thread.Sleep(3000);
            Raylib.CloseWindow();
            Console.Clear();
            roll++;
            Console.WriteLine($"You rolled a {roll}");
        }
        else if (roll == 10)
        {
            d20.DrawD20();
            Raylib.DrawLine(399, 279, 399, 309, Color.Black);
            Raylib.DrawLine(400, 280, 400, 310, Color.Black);
            Raylib.DrawLine(401, 281, 401, 311, Color.Black);

            Raylib.DrawLine(400, 279, 390, 289, Color.Black);
            Raylib.DrawLine(400, 280, 390, 290, Color.Black);
            Raylib.DrawLine(400, 281, 390, 291, Color.Black);

            Raylib.DrawLine(390, 309, 410, 309, Color.Black);
            Raylib.DrawLine(390, 310, 410, 310, Color.Black);
            Raylib.DrawLine(390, 311, 410, 311, Color.Black);

            // Raylib.DrawPixel(400, 300, Color.DarkGray); if i want to make it one pixel at a time ;(
            Raylib.EndDrawing();

            Thread.Sleep(3000);
            Raylib.CloseWindow();
            Console.Clear();
            roll++;
            Console.WriteLine($"You rolled a {roll}");
        }
        else if (roll == 11)
        {

            d20.DrawD20();
            Raylib.DrawLine(399, 279, 399, 309, Color.Black);
            Raylib.DrawLine(400, 280, 400, 310, Color.Black);
            Raylib.DrawLine(401, 281, 401, 311, Color.Black);

            Raylib.DrawLine(400, 279, 390, 289, Color.Black);
            Raylib.DrawLine(400, 280, 390, 290, Color.Black);
            Raylib.DrawLine(400, 281, 390, 291, Color.Black);

            Raylib.DrawLine(390, 309, 410, 309, Color.Black);
            Raylib.DrawLine(390, 310, 410, 310, Color.Black);
            Raylib.DrawLine(390, 311, 410, 311, Color.Black);

            // Raylib.DrawPixel(400, 300, Color.DarkGray); if i want to make it one pixel at a time ;(
            Raylib.EndDrawing();

            Thread.Sleep(3000);
            Raylib.CloseWindow();
            Console.Clear();
            roll++;
            Console.WriteLine($"You rolled a {roll}");
        }
        else if (roll == 12)
        {

            d20.DrawD20();
            Raylib.DrawLine(399, 279, 399, 309, Color.Black);
            Raylib.DrawLine(400, 280, 400, 310, Color.Black);
            Raylib.DrawLine(401, 281, 401, 311, Color.Black);

            Raylib.DrawLine(400, 279, 390, 289, Color.Black);
            Raylib.DrawLine(400, 280, 390, 290, Color.Black);
            Raylib.DrawLine(400, 281, 390, 291, Color.Black);

            Raylib.DrawLine(390, 309, 410, 309, Color.Black);
            Raylib.DrawLine(390, 310, 410, 310, Color.Black);
            Raylib.DrawLine(390, 311, 410, 311, Color.Black);

            // Raylib.DrawPixel(400, 300, Color.DarkGray); if i want to make it one pixel at a time ;(
            Raylib.EndDrawing();

            Thread.Sleep(3000);
            Raylib.CloseWindow();
            Console.Clear();
            roll++;
            Console.WriteLine($"You rolled a {roll}");
        }
        else if (roll == 13)
        {

            d20.DrawD20();
            Raylib.DrawLine(399, 279, 399, 309, Color.Black);
            Raylib.DrawLine(400, 280, 400, 310, Color.Black);
            Raylib.DrawLine(401, 281, 401, 311, Color.Black);

            Raylib.DrawLine(400, 279, 390, 289, Color.Black);
            Raylib.DrawLine(400, 280, 390, 290, Color.Black);
            Raylib.DrawLine(400, 281, 390, 291, Color.Black);

            Raylib.DrawLine(390, 309, 410, 309, Color.Black);
            Raylib.DrawLine(390, 310, 410, 310, Color.Black);
            Raylib.DrawLine(390, 311, 410, 311, Color.Black);

            // Raylib.DrawPixel(400, 300, Color.DarkGray); if i want to make it one pixel at a time ;(
            Raylib.EndDrawing();

            Thread.Sleep(3000);
            Raylib.CloseWindow();
            Console.Clear();
            roll++;
            Console.WriteLine($"You rolled a {roll}");
        }
        else if (roll == 14)
        {

            d20.DrawD20();
            Raylib.DrawLine(399, 279, 399, 309, Color.Black);
            Raylib.DrawLine(400, 280, 400, 310, Color.Black);
            Raylib.DrawLine(401, 281, 401, 311, Color.Black);

            Raylib.DrawLine(400, 279, 390, 289, Color.Black);
            Raylib.DrawLine(400, 280, 390, 290, Color.Black);
            Raylib.DrawLine(400, 281, 390, 291, Color.Black);

            Raylib.DrawLine(390, 309, 410, 309, Color.Black);
            Raylib.DrawLine(390, 310, 410, 310, Color.Black);
            Raylib.DrawLine(390, 311, 410, 311, Color.Black);

            // Raylib.DrawPixel(400, 300, Color.DarkGray); if i want to make it one pixel at a time ;(
            Raylib.EndDrawing();

            Thread.Sleep(3000);
            Raylib.CloseWindow();
            Console.Clear();
            roll++;
            Console.WriteLine($"You rolled a {roll}");
        }
        else if (roll == 15)
        {

            d20.DrawD20();
            Raylib.DrawLine(399, 279, 399, 309, Color.Black);
            Raylib.DrawLine(400, 280, 400, 310, Color.Black);
            Raylib.DrawLine(401, 281, 401, 311, Color.Black);

            Raylib.DrawLine(400, 279, 390, 289, Color.Black);
            Raylib.DrawLine(400, 280, 390, 290, Color.Black);
            Raylib.DrawLine(400, 281, 390, 291, Color.Black);

            Raylib.DrawLine(390, 309, 410, 309, Color.Black);
            Raylib.DrawLine(390, 310, 410, 310, Color.Black);
            Raylib.DrawLine(390, 311, 410, 311, Color.Black);

            // Raylib.DrawPixel(400, 300, Color.DarkGray); if i want to make it one pixel at a time ;(
            Raylib.EndDrawing();

            Thread.Sleep(3000);
            Raylib.CloseWindow();
            Console.Clear();
            roll++;
            Console.WriteLine($"You rolled a {roll}");
        }
        else if (roll == 16)
        {

            d20.DrawD20();
            Raylib.DrawLine(399, 279, 399, 309, Color.Black);
            Raylib.DrawLine(400, 280, 400, 310, Color.Black);
            Raylib.DrawLine(401, 281, 401, 311, Color.Black);

            Raylib.DrawLine(400, 279, 390, 289, Color.Black);
            Raylib.DrawLine(400, 280, 390, 290, Color.Black);
            Raylib.DrawLine(400, 281, 390, 291, Color.Black);

            Raylib.DrawLine(390, 309, 410, 309, Color.Black);
            Raylib.DrawLine(390, 310, 410, 310, Color.Black);
            Raylib.DrawLine(390, 311, 410, 311, Color.Black);

            // Raylib.DrawPixel(400, 300, Color.DarkGray); if i want to make it one pixel at a time ;(
            Raylib.EndDrawing();

            Thread.Sleep(3000);
            Raylib.CloseWindow();
            Console.Clear();
            roll++;
            Console.WriteLine($"You rolled a {roll}");
        }
        else if (roll == 17)
        {

            d20.DrawD20();
            Raylib.DrawLine(399, 279, 399, 309, Color.Black);
            Raylib.DrawLine(400, 280, 400, 310, Color.Black);
            Raylib.DrawLine(401, 281, 401, 311, Color.Black);

            Raylib.DrawLine(400, 279, 390, 289, Color.Black);
            Raylib.DrawLine(400, 280, 390, 290, Color.Black);
            Raylib.DrawLine(400, 281, 390, 291, Color.Black);

            Raylib.DrawLine(390, 309, 410, 309, Color.Black);
            Raylib.DrawLine(390, 310, 410, 310, Color.Black);
            Raylib.DrawLine(390, 311, 410, 311, Color.Black);

            // Raylib.DrawPixel(400, 300, Color.DarkGray); if i want to make it one pixel at a time ;(
            Raylib.EndDrawing();

            Thread.Sleep(3000);
            Raylib.CloseWindow();
            Console.Clear();
            roll++;
            Console.WriteLine($"You rolled a {roll}");
        }
        else if (roll == 18)
        {
            d20.DrawD20();
            Raylib.DrawLine(399, 279, 399, 309, Color.Black);
            Raylib.DrawLine(400, 280, 400, 310, Color.Black);
            Raylib.DrawLine(401, 281, 401, 311, Color.Black);

            Raylib.DrawLine(400, 279, 390, 289, Color.Black);
            Raylib.DrawLine(400, 280, 390, 290, Color.Black);
            Raylib.DrawLine(400, 281, 390, 291, Color.Black);

            Raylib.DrawLine(390, 309, 410, 309, Color.Black);
            Raylib.DrawLine(390, 310, 410, 310, Color.Black);
            Raylib.DrawLine(390, 311, 410, 311, Color.Black);

            // Raylib.DrawPixel(400, 300, Color.DarkGray); if i want to make it one pixel at a time ;(
            Raylib.EndDrawing();

            Thread.Sleep(3000);
            Raylib.CloseWindow();
            Console.Clear();
            roll++;
            Console.WriteLine($"You rolled a {roll}");
        }
        else if (roll == 19)
        {
            d20.DrawD20();
            d20.Draw20();

            // Raylib.DrawPixel(400, 300, Color.DarkGray); if i want to make it one pixel at a time ;(
            Raylib.EndDrawing();

            Thread.Sleep(3000);
            Raylib.CloseWindow();
            Console.Clear();
            roll++;
            Console.WriteLine($"You rolled a {roll}");
        }

    }
}
Console.ReadLine();