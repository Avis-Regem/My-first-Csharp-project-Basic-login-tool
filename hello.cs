using System;

class Hello
{
    static void Main()
    {
        Console.Write("Enter password?: ");
        string question1 = Console.ReadLine();
        if (question1 == "Password2013")
        {
            int age = 15; //uhh just saying to future me if u ever find this i was 12 when i made this not 15 but i like being 15 better:)
            string name = "Krios";
            bool isLearningCsharp = true;
            Console.WriteLine("Welcome back!");
            Console.WriteLine("Name of user: " + name);
            Console.WriteLine("Age: " + age);
            Console.WriteLine("Learning C#: " + isLearningCsharp);
        }

        else
        {
            Console.WriteLine("Who tf r u bro? u get 1 more try");
            Console.Write("Enter password(last chance): ");
            string attempt1 = Console.ReadLine();
            if (attempt1 == "Krios")
            {
                Console.WriteLine("Welcome Back!");
                }

            else
            {
                Console.WriteLine("U think ur slick bro? get nuked. u aint coming back >:)");
                }
            }

    }
}