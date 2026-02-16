namespace MiniProjects
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Mini Projects in C#

            // Project 1: Age checker

            /*
            Console.WriteLine("Enter your age?");
            int age = int.Parse(Console.ReadLine());

            if (age <= 0)
            {
                Console.WriteLine("You haven't been born yet!");
            }
            else 
            {
                Console.WriteLine($"You are {age} years old");
            }
            

            // Project 2: Temperature Converter

            Console.WriteLine("Enter the temperature in C:");
            double temperature = double.Parse(Console.ReadLine());

            double F = temperature * 1.8 + 32;

            Console.WriteLine("Fahrenheit: " + F);
            

            // Project 3: Rectangle Area Calculator

            Console.WriteLine("Enter the Width:");
            double width = double.Parse(Console.ReadLine());

            Console.WriteLine("Enter the Height:");
            double height = Convert.ToDouble(Console.ReadLine());

            double area = width * height;
            Console.WriteLine($"Area: {area}");
            

            // Project 4: Minutes to Hours Converter

            Console.WriteLine("Enter minutes:");
            int minutes = int.Parse(Console.ReadLine());

            int hours = minutes / 60;
            int remain = minutes % 60;

            Console.WriteLine($"{hours} hours {remain} minutes");
            

            int num1 = 43;
            int num2 = 54;

            bool isHigher = num1 < num2;
            Console.WriteLine(isHigher);
            
            
            // Project 5: Permission to go to club

            Console.Write("Enter your age: ");
            int age = int.Parse(Console.ReadLine());
            

            if (age >= 18)
            {
                Console.WriteLine("Go party in the club!");
            }
            else if (age >= 13)
            {
                Console.WriteLine("Are you with your parents? Answer with y or n");
                string isWithParentsInput = Console.ReadLine().ToLower();
                if (isWithParentsInput == "y")
                {
                    Console.WriteLine("Go party in the club with your parents");
                }
                else
                {
                    Console.WriteLine("No party for you today");
                }
            }
            else if (age <= 0)
            {
                Console.WriteLine("You haven't been born yet!");
            }
            else if (age <= 6)
            {
                Console.WriteLine("Go party in the kindergarden!");
            }
            
            
            
            // Project 6: University Admission & Scholarship System

            Console.WriteLine("Enter GPA:");
            double GPA = double.Parse(Console.ReadLine());

            Console.WriteLine("Enter IELTS:");
            double IELTS = double.Parse(Console.ReadLine());

            Console.WriteLine("Enter Age:");
            int age = int.Parse(Console.ReadLine());

            Console.WriteLine("Choose faculty (IT/Business/Medicine):");
            string faculty = Console.ReadLine().ToLower();

            if (faculty == "it" && GPA >= 3.0 && IELTS >= 5.5)
            {
                Console.WriteLine("Status: Accepted to IT");
                if (GPA >= 4.7 && IELTS == 7.0)
                {
                    Console.WriteLine("Scholarship: FULL scholarship");
                    Console.WriteLine("Reason: You have high GPA and IELTS");
                }
                else if (GPA >= 4.0 && IELTS >= 6.0)
                {
                    Console.WriteLine("Scholarship: 50 % Scholarship");
                }
                else
                {
                    Console.WriteLine("You accepted with contract");
                }
            }
            else if (faculty == "business" && GPA >= 2.5 && IELTS >= 5.0)
            {
                Console.WriteLine("Status: Accepted to Business");
                if (GPA >= 3.7 && IELTS == 6.0)
                {
                    Console.WriteLine("Scholarship: FULL scholarship");
                    Console.WriteLine("Reason: You have high GPA and IELTS");
                }
                else if (GPA >= 3.2 && IELTS >= 5.5)
                {
                    Console.WriteLine("Scholarship: 50 % Scholarship");
                }
                else
                {
                    Console.WriteLine("You accepted with contract");
                }
            }
            else if (faculty == "medicine" && GPA >= 4.0 && IELTS >= 6.0 && age <= 25)
            {
                Console.WriteLine("Status: Accepted to Medicine");
                if (GPA >= 4.7 && IELTS == 7.0)
                {
                    Console.WriteLine("Scholarship: FULL scholarship");
                    Console.WriteLine("Reason: You have high GPA and IELTS");
                }
                else if (GPA >= 4.2 && IELTS >= 6.5)
                {
                    Console.WriteLine("Scholarship: 50 % Scholarship");
                }
                else
                {
                    Console.WriteLine("You accepted with contract");
                }
            }
            else
            {
                Console.WriteLine("Not accepted: Requirements not met or invalid faculty.");
            }
            

            // Project 7: Restaurant Menu Selection

            Console.WriteLine("***Welcome to restaurant***");
            Console.WriteLine("----Menu----");
            Console.WriteLine("1. Pilaf - 25,000 UZS\n" +
                "2. Soup - 18,000 UZS\n" +
                "3. Lagman - 22,000 UZS\n" +
                "4. Samsa - 8,000 UZS\n" +
                "5. Tea - 3,000 UZS");

            Console.Write("Choose the number of food to know the price: ");
            int choice = int.Parse(Console.ReadLine());

            switch (choice) 
            {
                case 1: Console.WriteLine($"Your choice: {choice}\nPrice: 25,000 UZS"); break;
                case 2: Console.WriteLine($"Your choice: {choice}\nPrice: 18,000 UZS"); break;
                case 3: Console.WriteLine($"Your choice: {choice}\nPrice: 22,000 UZS"); break;
                case 4: Console.WriteLine($"Your choice: {choice}\nPrice: 8,000 UZS"); break;
                case 5: Console.WriteLine($"Your choice: {choice}\nPrice: 3,000 UZS"); break;
                default: Console.WriteLine("This item does not exist!"); break;
            }
            

            // Project 8: Little Quiz App


            string question1 = "What is the capital of Uzbekistan?";
            string answer1 = "Tashkent";

            string question2 = "What is the result of 2+2?";
            int answer2 = 4;

            string question3 = "What colour do you get by mixing blue and yellow?";
            string answer3 = "Green";

            int score = 0;

            Console.WriteLine(question1);
            string userAnswer1 = Console.ReadLine();

            
            if (userAnswer1.Trim().ToLower() == answer1.ToLower())
            {
                Console.WriteLine("Correct!");
                score++;
            }
            else 
            {
                Console.WriteLine("Wrong! The correct answer is " + answer1);
            }

            Console.WriteLine(question2);
            int userAnswer2 = int.Parse(Console.ReadLine());


            if (userAnswer2 == answer2)
            {
                Console.WriteLine("Correct!");
                score++;
            }
            else
            {
                Console.WriteLine("Wrong! The correct answer is " + answer2);
            }

            Console.WriteLine(question3);
            string userAnswer3 = Console.ReadLine();


            if (userAnswer3.Trim().ToLower() == answer3.ToLower())
            {
                Console.WriteLine("Correct!");
                score++;
            }
            else
            {
                Console.WriteLine("Wrong! The correct answer is " + answer3);
            }

            if (score == 3) { Console.WriteLine("Excellent! You got all the answers correct!"); }
            else if (score > 0) { Console.WriteLine("Good job, but keep learning! Your score is " + score); }
            else { Console.WriteLine("Try again and see if you can get some answers right next time! your score is " + score); }

            

            // Generate a random number

            Random random = new Random();

            int randomNumber = random.Next(1, 10); // generates a number between 1 and 9

            Console.WriteLine("Guess the number between 1 and 9:");

            string inputString = Console.ReadLine();
            int num1 = 0;

            bool isNumber = int.TryParse(inputString, out num1);

            if (isNumber)
            {
                Console.WriteLine("Well done, you entered a number");
                if (num1 == randomNumber)
                {
                    Console.WriteLine("You guessed right!");
                }
                else 
                {
                    Console.WriteLine("You guessed wrong, try again!");
                }
            }
            else 
            {
                Console.WriteLine("Haha you troll. You should've entered a number");
            }
            

            // Project 9: random number guessing with while loop

            Random random = new Random();
            int secretNumber = random.Next(1, 100);

            int userGuess = 0;
            Console.WriteLine("Guess the number between 1 and 50");

            int count = 0;

            while (userGuess != secretNumber) 
            {
                Console.WriteLine("Enter your guess:");
                userGuess = int.Parse(Console.ReadLine());
                count++;
                if (userGuess < secretNumber) 
                {
                    Console.WriteLine("Too low! Try again");
                }
                else if (userGuess > secretNumber) 
                {
                    Console.WriteLine("Too high! Try again");
                }
                else 
                {
                    Console.WriteLine($"Congratulations! You guessed the number {secretNumber} in {count} attempts.");
                }
            }
            */

            //Project 10: Rock, Paper, Scissors Game

            Random random = new Random();
            string playAgain = "y";

            while (playAgain == "y")
            {
                int playerScore = 0;
                int computerScore = 0;
                Console.WriteLine("Welcome to the rock paper scissors!");

                while (playerScore != 3 && computerScore != 3)
                {
                    Console.WriteLine($"Player score - {playerScore}. Enemy score {computerScore}");
                    Console.WriteLine("Enter your choice ( r for the rock, p for the paper and anything for the scissors):");
                    string playerChoice = Console.ReadLine().ToLower();
                    int computerChoice = random.Next(0, 3);

                    if (computerChoice == 0)
                    {
                        Console.WriteLine("Enemy chooses rock");
                        switch (playerChoice)
                        {
                            case "r":
                                Console.WriteLine("It's a tie!");
                                break;
                            case "p":
                                Console.WriteLine("You win this round!");
                                playerScore++;
                                break;
                            default:
                                Console.WriteLine("Enemy wins this round!");
                                computerScore++;
                                break;
                        }
                    }
                    else if (computerChoice == 1)
                    {
                        Console.WriteLine("Enemy chooses paper");
                        switch (playerChoice)
                        {
                            case "p":
                                Console.WriteLine("It's a tie!");
                                break;
                            case "r":
                                Console.WriteLine("Enemy win this round!");
                                computerScore++;
                                break;
                            default:
                                Console.WriteLine("You wins this round!");
                                playerScore++;
                                break;
                        }
                    }
                    else
                    {
                        Console.WriteLine("Enemy chooses scissors");
                        switch (playerChoice)
                        {
                            case "r":
                                Console.WriteLine("You wins this round!");
                                playerScore++;
                                break;
                            case "p":
                                Console.WriteLine("Enemy win this round!");
                                computerScore++;
                                break;
                            default:
                                Console.WriteLine("Tie!");
                                break;
                        }
                    }
                }

                if (playerScore == 3)
                {
                    Console.WriteLine("Congratulations! You won the game!");
                }
                else
                {
                    Console.WriteLine("Sorry, you lost the game. Better luck next time!");
                }

                Console.WriteLine("Do you want to play again? y for yes n for no");
                playAgain = Console.ReadLine().ToLower();
            }

            Console.WriteLine("Thanks for playing! Goodbye!");
            Console.ReadKey();
        }
    }
}