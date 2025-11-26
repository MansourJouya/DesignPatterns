using System;
using System.Collections.Generic;

/// <summary>
/// Observer interface that defines a method to notify dependents of changes.
/// </summary>
public interface IObserver
{
    void Update(string message);
}

/// <summary>
/// Subject interface that defines methods for adding, removing, and notifying observers.
/// </summary>
public interface ISubject
{
    void Attach(IObserver observer);
    void Detach(IObserver observer);
    void Notify(string message);
}

/// <summary>
/// Concrete implementation of the Subject interface.
/// </summary>
public class NewsAgency : ISubject
{
    private readonly List<IObserver> _observers = new List<IObserver>();

    /// <summary>
    /// Attaches an observer to the subject.
    /// </summary>
    /// <param name="observer">The observer to attach.</param>
    public void Attach(IObserver observer)
    {
        _observers.Add(observer);
    }

    /// <summary>
    /// Detaches an observer from the subject.
    /// </summary>
    /// <param name="observer">The observer to detach.</param>
    public void Detach(IObserver observer)
    {
        _observers.Remove(observer);
    }

    /// <summary>
    /// Notifies all observers about a change.
    /// </summary>
    /// <param name="message">The message to send to the observers.</param>
    public void Notify(string message)
    {
        foreach (var observer in _observers)
        {
            observer.Update(message);
        }
    }
}

/// <summary>
/// Concrete implementation of the Observer interface.
/// </summary>
public class NewsSubscriber : IObserver
{
    private readonly string _name;

    /// <summary>
    /// Initializes a new instance of the NewsSubscriber class.
    /// </summary>
    /// <param name="name">The name of the subscriber.</param>
    public NewsSubscriber(string name)
    {
        _name = name;
    }

    /// <summary>
    /// Updates the subscriber with a message from the subject.
    /// </summary>
    /// <param name="message">The message received.</param>
    public void Update(string message)
    {
        Console.WriteLine($"Subscriber {_name} received update: {message}");
    }
}

/// <summary>
/// Client code to demonstrate the Observer design pattern.
/// </summary>
public class Program
{
    /// <summary>
    /// The main entry point of the application.
    /// </summary>
    public static void Main()
    {
        // Create a subject
        var newsAgency = new NewsAgency();

        // Create observers
        var subscriber1 = new NewsSubscriber("Alice");
        var subscriber2 = new NewsSubscriber("Bob");
        var subscriber3 = new NewsSubscriber("Charlie");

        // Attach observers to the subject
        newsAgency.Attach(subscriber1);
        newsAgency.Attach(subscriber2);
        newsAgency.Attach(subscriber3);

        // Notify observers of a new update
        Console.WriteLine("Publishing first news update...");
        newsAgency.Notify("Breaking News: Observer pattern implemented in C#!");

        // Detach one observer
        newsAgency.Detach(subscriber2);

        // Notify observers of another update
        Console.WriteLine("\nPublishing second news update...");
        newsAgency.Notify("Update: Second news delivered successfully!");
    }
}