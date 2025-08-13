namespace MyQuizApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Question[] questions = new Question[]
            {
                new("What is capital of Germany?", 
                ["Paris", "Berlin", "London", "Madrid"], 
                1),
                new("What is 2+2?", 
                ["3", "4", "5", "6"], 
                1),
                new("Who wrote 'Hamblet'?", 
                ["Goether", "Austen", "Shakespeare", "Dickens"], 
                2)
            };
            Quiz myQuiz = new(questions);

            myQuiz.StartQuiz();

            Console.ReadKey();
        }
    }
}
