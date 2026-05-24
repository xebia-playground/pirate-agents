using System.Threading;

Console.WriteLine("=== Timer App ===");

const int MaxDurationInSeconds = 86_400;

var durationInSeconds = PromptForDurationInSeconds(MaxDurationInSeconds);

if (durationInSeconds is null)
{
    Console.WriteLine("No input received (EOF). Exiting timer app.");
    return;
}

var completionMessage = PromptForCompletionMessage();

Console.WriteLine("Starting timer...");

for (var remainingSeconds = durationInSeconds.Value; remainingSeconds > 0; remainingSeconds--)
{
    Console.Write($"\rTime remaining: {remainingSeconds} second(s)   ");
    Thread.Sleep(1000);
}

Console.WriteLine();
Console.WriteLine(completionMessage);

static int? PromptForDurationInSeconds(int maxDurationInSeconds)
{
    while (true)
    {
        Console.Write("Enter timer duration in seconds: ");
        var input = Console.ReadLine();

        if (input is null)
        {
            return null;
        }

        if (TryParseDuration(input, maxDurationInSeconds, out var seconds))
        {
            return seconds;
        }

        Console.WriteLine($"Please enter a whole number between 1 and {maxDurationInSeconds}.");
    }
}

static string PromptForCompletionMessage()
{
    // A tiny bit of flair for the crew: custom victory message is optional.
    Console.Write("Enter a completion message (optional): ");
    var input = Console.ReadLine();

    return string.IsNullOrWhiteSpace(input) ? "Time's up!" : input.Trim();
}

static bool TryParseDuration(string? input, int maxDurationInSeconds, out int seconds)
{
    if (int.TryParse(input, out seconds) && seconds > 0 && seconds <= maxDurationInSeconds)
    {
        return true;
    }

    seconds = 0;
    return false;
}
