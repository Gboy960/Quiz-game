using System.Numerics;

class Quiz
{
    static void Main()
    {
        Console.WriteLine("Welcome to the QUIZ of Gordon!!!\n");

        Console.Write("Enter you're name:");
        string name = Console.ReadLine();
        
        //Create questions
        string[] questions =
        {
            "Favourite colour?",
            "Favourite food?",
            "Favourite Pet?",
            "Favourite Workout?",
            "Favourite season?"
        };

        string[] answers =
        {
            "A.Yellow \nB.Black \nC.Blue \nD.Red",
            "A.Burger \nB.Pizza \nC.Pasta \nD.Steak",
            "A.Labrador \n B.Rottweiler \nC.Husky \nD.Yorkie",
            "A.Legs \nB.Arms \nC.Chest \nD.Back",
            "A.Summer \nB.Autumn \nC.Winter \nD.Lente"
        };

        int[] correctAnswers = { 2, 1, 0, 1, 2 };
        int playscore = 0;

        for (int i = 0; i < questions.Length; i++)
        {
            Console.WriteLine("Question " + (i+1) + "\n");
            Console.WriteLine(questions[i]+"\n");
            Console.WriteLine(answers[i] + "\n");
            Console.WriteLine("Enter answer 'A', 'B', 'C' or 'D'\n");
            string playerAnswer = Console.ReadLine();

            Console.Clear();

            //Validate answer
            if (string.Equals(playerAnswer, "A", StringComparison.OrdinalIgnoreCase) && correctAnswers[i] == 0)
            {
                playscore++;
            }
            else if (string.Equals(playerAnswer, "B", StringComparison.OrdinalIgnoreCase) && correctAnswers[i] == 1)
            {
                playscore++;
            }
            else if(string.Equals(playerAnswer, "C", StringComparison.OrdinalIgnoreCase) && correctAnswers[i] == 2)
            {
                playscore++;
            }
            else if(string.Equals(playerAnswer, "D", StringComparison.OrdinalIgnoreCase) && correctAnswers[i] == 3)
            {
                playscore++;
            }
        }

        Console.WriteLine("Quiz completed!!!");
        Console.WriteLine("You're score is " + playscore + "/" + questions.Length);

        Console.ReadKey();
    }
}