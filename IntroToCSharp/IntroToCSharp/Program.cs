// See https://aka.ms/new-console-template for more information

/*Console.WriteLine("Hello, who are you!");
var userName = Console.ReadLine();
Console.WriteLine("Nice to meet you," +  userName);

Console.WriteLine("How old are you?");
int userAge = Convert.ToInt32(Console.ReadLine());
Console.WriteLine("You are " +  userAge + "years old");

Console.WriteLine("Where do you come from?");
string userFrom = Console.ReadLine();
Console.WriteLine("======== Summary ========");
Console.WriteLine("You are " + userName + " you have " + userAge + " years old and you come from " + userFrom);

bool isUserOlderThan30 = userAge > 30;

if (isUserOlderThan30)
{
    Console.WriteLine("You are over 30 years old");
}
else
{
    Console.WriteLine("You are under 30 years old");
}

*/

using System;
using System.Runtime.Intrinsics.X86;

//for (int index = 1; index < 3; index++)
//{
//    Console.WriteLine("Session # " + index);
//    Console.WriteLine("--------------");
//    Console.WriteLine("Hello, give me a first number?");
//    int x = Convert.ToInt32(Console.ReadLine());
//    Console.WriteLine("Hello, give me a second number?");
//    int y = Convert.ToInt32(Console.ReadLine());
//    int sum = x + y;
//    int sub = x - y;
//    int mult = x * y;
//    float division = (float)x / y;
//    Console.WriteLine("Sum : " + sum);
//    Console.WriteLine("Subtract : " + sub);
//    Console.WriteLine("Multiply : " + mult);
//    Console.WriteLine("Division : " + division);
//}

bool stayInLoop = true;
int index = 0;
while (true)
{
    index++;
    Console.WriteLine("Session # " + index);
    Console.WriteLine("--------------");
    Console.WriteLine("Hello, give me a first number?");
    int x = Convert.ToInt32(Console.ReadLine());
    Console.WriteLine("Hello, give me a second number?");
    int y = Convert.ToInt32(Console.ReadLine());
    int sum = x + y;
    int sub = x - y;
    int mult = x * y;
    float division = (float)x / y;
    Console.WriteLine("Sum : " + sum);
    Console.WriteLine("Subtract : " + sub);
    Console.WriteLine("Multiply : " + mult);
    Console.WriteLine("Division : " + division);

    Console.WriteLine("Do you want to start again? YES / NO");
    string decision = Console.ReadLine();
    stayInLoop = decision == "YES";

}

Console.WriteLine("Closing Program");
