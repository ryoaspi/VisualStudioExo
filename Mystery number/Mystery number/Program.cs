// See https://aka.ms/new-console-template for more information
using System;

Console.WriteLine("Hello, become to my Mystery Number ");

Console.WriteLine("Who's playing. (Player or IA)");
string player = Console.ReadLine().ToLower();
bool isPlay = true;
int tentatives = 0;

if (player == "IA" || player == "AI" || player == "ia" || player == "ai")
{
    Console.WriteLine("Choice the difficulty. (Easy, Normal, Hard)");
    string difficulty = Console.ReadLine().ToLower();
    int numberMax = 0;

    if (difficulty == "Easy" || difficulty =="easy")
    {
        numberMax = 50;
    }

    if (difficulty == "Normal" || difficulty == "normal")
    {
        numberMax = 100;
    }

    if (difficulty == "Hard" || difficulty == "hard")
    {
        numberMax = 500;
    }


    Random random = new Random();
    int numberSecret = random.Next(1, numberMax);


    Console.WriteLine("Guess the number between 1 and " + numberMax);

    
    while (isPlay)
    {
        int userNumber = Convert.ToInt32(Console.ReadLine());
        tentatives++;
        if (userNumber < numberSecret)
        {
            Console.WriteLine("the number is greater");
            int restant = 10-tentatives;
            Console.WriteLine("There are " + restant + " attempts left");
        }

        if (userNumber > numberSecret)
        {
            Console.WriteLine("the number is smaller");
            int restant = 10 - tentatives;
            Console.WriteLine("There are " + restant + " attempts left");
        }

        if (userNumber == numberSecret)
        {
            Console.WriteLine("Congratulations, you found it.");
            Console.WriteLine("Found in " + tentatives + " attempts");
            Console.WriteLine("Do you want to start again?");
            string decision = Console.ReadLine();
            isPlay = decision == "Yes";
            tentatives = 0;
            Console.WriteLine("Guess the number between 1 and " + numberMax);
        }
        
        if (tentatives == 10)
        {
            Console.WriteLine("You lost ");
            Console.WriteLine("Do you want to start again? ");
            string decision = Console.ReadLine();
            isPlay = decision == "Yes";
            tentatives = 0;
            Console.WriteLine("Guess the number between 1 and " + numberMax);
        }
    }

}


if (player == "Player" || player == "player")
{
    Console.WriteLine("What the number min");
    int downLimit = Convert.ToInt32(Console.ReadLine());
    Console.WriteLine("What the number max");
    int upLimit = Convert.ToInt32(Console.ReadLine());
    while (isPlay)
    {
        int researchZone = upLimit - downLimit;
        int center = Convert.ToInt32(researchZone * 0.5f);
        int number = downLimit + center;
        Console.WriteLine("is the number " + number + " ? (Yes, smaller or greater)");
        string answer = Console.ReadLine().ToLower();
        tentatives++;
        bool userAnswerValid = false;
        while (userAnswerValid == false)
        {
            if (answer == "Yes" || answer == "yes")
            {
                userAnswerValid = true;
                Console.WriteLine("I found in : " + tentatives);
                Console.WriteLine("Do you want to start again?");
                string decision = Console.ReadLine().ToLower();

                isPlay = decision == "yes";
            }
            else if (answer == "smaller")
            {
                upLimit = number;
                userAnswerValid = true;
            }
            else if (answer == "greater")
            {
                downLimit = number;
                userAnswerValid = true;
            }
            else
                Console.WriteLine("Answer no valide");
        }
        


        
    }



}



