namespace AppraisalPortal.Training.Oop.Interfaces;

public class EmailNotifier : INotifier
{
    public void Notify(string recipient, string message) =>
        Console.WriteLine($"[Email -> {recipient}] {message}");
}
