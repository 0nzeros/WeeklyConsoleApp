string[] exercises = { "Bench Press", "Squat", "Deadlift", "Pull Ups", "Running" };
int[] scores = { 85, 92, 78, 88, 73 };

Console.WriteLine("Weekly Training Report");
Console.WriteLine();

for (int i = 0; i < exercises.Length; i++)
{
    string grade = GetGrade(scores[i]);

    Console.WriteLine($"{exercises[i]}: {scores[i]} - {grade}");

    if (scores[i] >= 90)
    {
        Console.WriteLine("Great work this week.");
    }
    else if (scores[i] >= 80)
    {
        Console.WriteLine("Solid progress.");
    }
    else
    {
        Console.WriteLine("Needs more work next week.");
    }

    Console.WriteLine();
}

Console.WriteLine("Training Focus:");

foreach (string exercise in exercises)
{
    switch (exercise)
    {
        case "Bench Press":
            Console.WriteLine("Bench Press: Push strength");
            break;
        case "Squat":
            Console.WriteLine("Squat: Leg strength");
            break;
        case "Deadlift":
            Console.WriteLine("Deadlift: Full body strength");
            break;
        case "Pull Ups":
            Console.WriteLine("Pull Ups: Back strength");
            break;
        case "Running":
            Console.WriteLine("Running: Conditioning");
            break;
        default:
            Console.WriteLine("General training");
            break;
    }
}

static string GetGrade(int score)
{
    if (score >= 90)
    {
        return "A";
    }
    else if (score >= 80)
    {
        return "B";
    }
    else if (score >= 70)
    {
        return "C";
    }
    else
    {
        return "Needs Improvement";
    }
}
