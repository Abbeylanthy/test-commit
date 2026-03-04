using System;
namespace MySixthProject
{
    class Program
    {
        static void Main(string[]args)
        {
              // Number Guessing Game

              Random random = new Random();
              bool playAgain = true;
              int min = 1;
              int max = 100;
              int correctAnswer;
              int guess;
              int guesses;
              string response;

              while (playAgain)
              {
                  correctAnswer = random.Next(min, max + 1);
                  guess = 0;
                  guesses = 0;
                  response = "";

                  while (guess != correctAnswer)
                  {
                      Console.WriteLine("Guess a Number Between " + min + " to " + max);
                      guess = Convert.ToInt32(Console.ReadLine());
                      Console.WriteLine("Guess: " + guess);

                      if (guess > correctAnswer)
                      {
                          Console.WriteLine(guess + " is too high!!");
                      }
                      else if (guess < correctAnswer)
                      {
                          Console.WriteLine(guess + " is too low!!");
                      }
                      else if (guess == correctAnswer)
                      {
                          Console.WriteLine("YOU WINN!!");
                      }
                      guesses++;
                  }
                  Console.WriteLine("You Guessed " + guesses + " time(s)");
                  Console.WriteLine("WOULD YOU LIKE TO PLAY AGAIN (YES/NO)");
                  response = Console.ReadLine()!.ToUpper();

                  if (response == "YES")
                  {
                      playAgain = true;
                  }
                  else
                  {
                      playAgain = false;
                  }
              }
              Console.WriteLine("Thanks for playing"); 

            // A CALCULATOR PROGRAM
            do
            {
                Console.WriteLine("A CALCULATOR PROGRAM");
                double num1 = 0;
                double num2 = 0;
                double result = 0;

                Console.Write("Enter First Number: ");
                num1 = Convert.ToDouble(Console.ReadLine());
                Console.Write("Enter Second Number: ");
                num2 = Convert.ToDouble(Console.ReadLine());
                
                Console.WriteLine("First Number: " + num1);
                Console.WriteLine("Second Number: " + num2);
                
                Console.WriteLine("Enter an Option: ");
                Console.WriteLine("+ = Addition");
                Console.WriteLine("- = Subtraction");
                Console.WriteLine("* = Multiplication");
                Console.WriteLine("/ = Division");
                Console.WriteLine("\v");
                Console.Write("Choose your Option: ");


                switch (Console.ReadLine())
                {
                    case "+":
                        result = num1 + num2;
                        Console.WriteLine($"{num1} + {num2} = {result}");
                        break;
                    case "-":
                        result = num1 - num2;
                        Console.WriteLine($"{num1} - {num2} = {result}");
                        break;
                    case "*":
                        result = num1 * num2;
                        Console.WriteLine($"{num1} * {num2} = {result}");
                        break;
                    case "/":
                        result = num1 / num2;
                        Console.WriteLine($"{num1} / {num2} = {result}");
                        break;
                    default:
                        Console.WriteLine("Please Enter any of the Provided Options Above");
                        break;
                }
                Console.WriteLine("WOULD YOU LIKE TO CONTINUE? (YES/NO)");
            } while (Console.ReadLine()!.ToUpper() == "YES"); 

            // ARRAYS
            string[] cars = {"Toyota", "Bugatti", "Ferrari"};
            cars[0] = "Lamborghini";
            Console.WriteLine(cars[0]);
            Console.WriteLine(cars[1]);
            Console.WriteLine(cars[2]);

            //OR
            string[] carss = {"Lamborghini", "Bugatti", "Ferrari"};
            for (int i = 0; i < carss.Length; i++)
            {
                Console.WriteLine(carss[i]);
            }

            



        }
    }
}
