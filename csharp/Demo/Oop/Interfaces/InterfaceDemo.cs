namespace AppraisalPortal.Training.Oop.Interfaces;

public static class InterfaceDemo
{
    public static void Run()
    {
        Console.WriteLine("== Interfaces ==");

        List<INotifier> notifiers = [new EmailNotifier(), new SlackNotifier()];
        foreach (var notifier in notifiers)
        {
            notifier.Notify("hardd", "ajay submitted a new review for Q1 FY27.");
        }

        Console.WriteLine();
    }
}
