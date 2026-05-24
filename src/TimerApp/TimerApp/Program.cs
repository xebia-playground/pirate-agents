using System.Threading;

Console.WriteLine("=== Timer App ===");

var durationInSeconds = PromptForDurationInSeconds();
var completionMessage = PromptForCompletionMessage();

Console.WriteLine("Starting timer...");

for (var remainingSeconds = durationInSeconds; remainingSeconds > 0; remainingSeconds--)
{
    Console.Write($"\rTime remaining: {remainingSeconds} second(s)   ");
    Thread.Sleep(1000);
}

Console.WriteLine();
Console.WriteLine(completionMessage);

static int PromptForDurationInSeconds()
{
    while (true)
    {
        Console.Write("Enter timer duration in seconds: ");
        var input = Console.ReadLine();

        if (TryParseDuration(input, out var seconds))
        {
            return seconds;
        }

        Console.WriteLine("Please enter a whole number greater than 0.");
    }
}

static string PromptForCompletionMessage()
{
    // A tiny bit of flair for the crew: custom victory message is optional.
    Console.Write("Enter a completion message (optional): ");
    var input = Console.ReadLine();

    return string.IsNullOrWhiteSpace(input) ? "Time's up!" : input.Trim();
}

static bool TryParseDuration(string? input, out int seconds)
{
    if (int.TryParse(input, out seconds) && seconds > 0)
    {
        return true;
    }

    seconds = 0;
    return false;
}
