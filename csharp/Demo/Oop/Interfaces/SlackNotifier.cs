namespace AppraisalPortal.Training.Oop.Interfaces;

public class SlackNotifier : INotifier
{
    public void Notify(string recipient, string message) =>
        Console.WriteLine($"[Slack -> {recipient}] {message}");
}
