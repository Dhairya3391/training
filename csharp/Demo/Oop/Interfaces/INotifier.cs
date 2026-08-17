namespace AppraisalPortal.Training.Oop.Interfaces;

// tried to pick an example where an abstract class wouldn't really make
// sense, since I already did that in Oop/Abstraction. Email and Slack don't
// share any actual code, just the one method - that's basically the
// difference between interface and abstract class as I understand it so far
public interface INotifier
{
    void Notify(string recipient, string message);
}
