// Tell the user about the game
    Console.WriteLine("welcome to the castle gmae to play the game you will need to pick doors to look for the King");
    Console.WriteLine("If you get king behind the door you win");
    Console.WriteLine("If you get Treasure behind the door you you found money but keep searching");
    Console.WriteLine("if you get A Hungry Dragon behind the door you loose and start over");

// Ask the user to start the game
//The loop make it so the user has to type begain to start the game
while (true)
{
    Console.Write($"Enter begain to start the game>>> ");
    string start = Console.ReadLine() + "";
    if (start == "begain")
    {
        break;
    }

}
// while true loop the entire game
while (true)
// true or false statment
{
    bool game_play = true;
// while game_play is true the game will keep going
    while (game_play)
    {
        //ask user for a number 1-3
        Console.WriteLine("You walk in a room with 3 doors which one are you choosing?");
        Console.Write(">>>");
        string door = Console.ReadLine() + "";
        //ramdomize the number 1-3
        Random rand = new Random();
        int doorNumber = rand.Next(1, 4);

        //act like if statments, and number is a different case that output a differenyt statment
        switch (doorNumber)
        {
            case 1:
                // print message and end the game
                Console.WriteLine("You found the King! You Win!");
                game_play = false;
                break;

            case 2:
                // print message and end the game
                Console.WriteLine("You found a Hungry Dragon! You Lose!");
                game_play = false;
                break;
            case 3:
                // print the user the message then loop the code
                Console.WriteLine("You found Treasure! Keep Searching!");
                break;
        }
    }

    //ask the user if they want to play again
    Console.WriteLine("would you like to play again? (yes/no)");
    string play_again = Console.ReadLine() + "";
    if (play_again == "no")
    {
        //print message and end the game
        Console.WriteLine("Thanks for playing!");
        break;
    }
    else if (play_again == "yes")
    {
        // loop the game
        game_play = true;
    }
}
