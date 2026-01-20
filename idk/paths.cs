public class pathing
{

    public static void pathchoose()
    {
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
        int pathsamount = Random.Shared.Next(1, 4);

        if (pathsamount == 1)
        {
            print($"As you look up you see {pathsamount} path");
            print("do you go there yes or yes");
            string yesoryes = Console.ReadLine().ToLower();
            while (yesoryes != "yes")
            {
            if (yesoryes != "yes")
            {
                print("Are you alright in your head? It says yes or yes I think that is pretty clear?? So wanna try again.");
                yesoryes = Console.ReadLine().ToLower();
            }   
            }
            if (yesoryes == "yes")
            {
                print("- You walk towards the only path available.");

            }
            Console.ReadLine();
        }

        else if (pathsamount > 1)
        {
            print($"As you look up you see {pathsamount} paths");
            string whichway = Console.ReadLine().ToLower();
            if (pathsamount == 2)
            {
                print("Do you go left or right");
                if (whichway == "left")
                {

                }
                else if (whichway == "right")
                {

                }
            }
            if (pathsamount == 3)
            {
                print("Do you go left, right or forward");
                if (whichway == "left")
                {

                }
                if (whichway == "right")
                {

                }
                else if (whichway == "forward")
                {

                }
            }
        }
    }
}

