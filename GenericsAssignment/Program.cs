
using System;
using System.Collections.Generic;

// Q01: What is a generic class? Why use generics?
// A generic class is a class that works with different data types
// using a type parameter.
// Generics help reuse code, provide type safety,
// and reduce code duplication.

// Q02: Write a generic class Container<T> with Add and Get methods.
public class Container<T>
{
    private T data;

    public void Add(T value)
    {
        data = value;
    }

    public T Get()
    {
        return data;
    }
}

// Q03: What are multiple type parameters?
// Multiple type parameters allow a class or method
// to work with more than one data type.
public class Pair<TKey, TValue>
{
    public TKey Key { get; set; }
    public TValue Value { get; set; }
}

// Q04: What is a generic method?
// A generic method is a method that uses type parameters
// to work with different data types.
public static class GenericMethods
{
    public static void Swap<T>(ref T a, ref T b)
    {
        T temp = a;
        a = b;
        b = temp;
    }

    // Q05: Write a generic method FindMax<T>.
    // IComparable<T> allows values to be compared.
    public static T FindMax<T>(T a, T b)
        where T : IComparable<T>
    {
        return a.CompareTo(b) > 0 ? a : b;
    }
}

// Q06: What is a generic interface?
// A generic interface is an interface that uses
// type parameters to work with different data types.
public interface IRepository<T>
{
    void Add(T item);
    T GetById(int id);
    void Delete(int id);
}

// Q07: What is the struct constraint?
// It requires T to be a non-nullable value type.
public class StructStorage<T> where T : struct
{
    public T Data { get; set; }
}

// Q08: What is the class constraint?
// It requires T to be a reference type.
public class ClassStorage<T> where T : class
{
    public T Data { get; set; }
}

// Q09: What is the new() constraint?
// It requires T to have a public parameterless constructor.
public class Creator<T> where T : new()
{
    public T Create()
    {
        return new T();
    }
}

// Q10: What is the interface constraint?
// It requires T to implement a specific interface.
public interface IPrintable
{
    void Print();
}

public class Printer<T> where T : IPrintable
{
    public void Display(T item)
    {
        item.Print();
    }
}

// Q11: What is the base class constraint?
// It requires T to be the specified base class
// or a class derived from it.
public class Animal
{
}

public class Dog : Animal
{
}

public class AnimalContainer<T> where T : Animal
{
    public T Data { get; set; }
}

// Q12: How do you apply multiple constraints?
// Multiple constraints allow applying more than one
// restriction to a generic type parameter.
public class Manager<T>
    where T : class, IPrintable, new()
{
    public T Create()
    {
        return new T();
    }
}

// Q13: What does the default keyword do in generics?
// The default keyword returns the default value of a type.
// For example: 0 for int, false for bool, and null for string.

// Q14: Write a SafeList<T> that returns default
// when the index is invalid.
public class SafeList<T>
{
    private List<T> items = new List<T>();

    public void Add(T item)
    {
        items.Add(item);
    }

    public T Get(int index)
    {
        if (index >= 0 && index < items.Count)
        {
            return items[index];
        }

        return default;
    }
}

// Q15: What is covariance? Explain the out keyword.
// Covariance allows using a more derived type
// instead of a less derived type.
// The out keyword enables covariance.
public interface IProducer<out T>
{
    T Get();
}

// Q16: What is contravariance? Explain the in keyword.
// Contravariance allows using a less derived type
// instead of a more derived type.
// The in keyword enables contravariance.
public interface IConsumer<in T>
{
    void Consume(T item);
}

// Q17: What is the difference between covariance
// and contravariance?
// Covariance uses the out keyword and works with returned values.
// Contravariance uses the in keyword and works with input values.

// Q18: How do static members work in generic types?
// Each constructed generic type has its own separate
// static members.
public class Counter<T>
{
    public static int Count = 0;

    public Counter()
    {
        Count++;
    }
}

// Q19: How can you inherit from a generic class?
// A class can inherit from a generic class by specifying
// a type argument or passing its own type parameter.
public class GenericBase<T>
{
    public T Data { get; set; }
}

public class NumberContainer : GenericBase<int>
{
}

// Q20: Create a generic Cache<TKey, TValue>.
// It supports Add, Get, Remove, Contains,
// and expiration support.
public class Cache<TKey, TValue> where TKey : notnull
{
    private Dictionary<TKey, (TValue Value, DateTime Expiration)> items
        = new Dictionary<TKey, (TValue, DateTime)>();

    public void Add(TKey key, TValue value, TimeSpan duration)
    {
        DateTime expiration = DateTime.Now.Add(duration);
        items[key] = (value, expiration);
    }

    public TValue Get(TKey key)
    {
        if (Contains(key))
        {
            return items[key].Value;
        }

        return default;
    }

    public void Remove(TKey key)
    {
        items.Remove(key);
    }

    public bool Contains(TKey key)
    {
        if (!items.ContainsKey(key))
        {
            return false;
        }

        if (DateTime.Now >= items[key].Expiration)
        {
            items.Remove(key);
            return false;
        }

        return true;
    }
}

// Main Program
public class Program
{
    public static void Main()
    {
        // Q02
        Console.WriteLine("========== Q02 ==========");
        Container<int> container = new Container<int>();
        container.Add(100);
        Console.WriteLine(container.Get());

        // Q03
        Console.WriteLine("\n========== Q03 ==========");
        Pair<int, string> pair = new Pair<int, string>();
        pair.Key = 1;
        pair.Value = "Haidy";
        Console.WriteLine(pair.Key + " - " + pair.Value);

        // Q04
        Console.WriteLine("\n========== Q04 ==========");
        int x = 10;
        int y = 20;
        GenericMethods.Swap(ref x, ref y);
        Console.WriteLine("x = " + x);
        Console.WriteLine("y = " + y);

        // Q05
        Console.WriteLine("\n========== Q05 ==========");
        Console.WriteLine(GenericMethods.FindMax(10, 20));

        // Q07
        Console.WriteLine("\n========== Q07 ==========");
        StructStorage<int> structStorage = new StructStorage<int>();
        structStorage.Data = 50;
        Console.WriteLine(structStorage.Data);

        // Q08
        Console.WriteLine("\n========== Q08 ==========");
        ClassStorage<string> classStorage = new ClassStorage<string>();
        classStorage.Data = "Hello";
        Console.WriteLine(classStorage.Data);

        // Q09
        Console.WriteLine("\n========== Q09 ==========");
        Creator<Dog> creator = new Creator<Dog>();
        Dog dog = creator.Create();
        Console.WriteLine("Dog created successfully.");

        // Q10
        Console.WriteLine("\n========== Q10 ==========");
        Printer<Book> printer = new Printer<Book>();
        printer.Display(new Book());

        // Q11
        Console.WriteLine("\n========== Q11 ==========");
        AnimalContainer<Dog> animal = new AnimalContainer<Dog>();
        animal.Data = new Dog();
        Console.WriteLine("Dog stored successfully.");

        // Q12
        Console.WriteLine("\n========== Q12 ==========");
        Manager<Book> manager = new Manager<Book>();
        Book newBook = manager.Create();
        newBook.Print();

        // Q13
        Console.WriteLine("\n========== Q13 ==========");
        int defaultNumber = default;
        string defaultText = default;
        Console.WriteLine(defaultNumber);
        Console.WriteLine(defaultText == null ? "null" : defaultText);

        // Q14
        Console.WriteLine("\n========== Q14 ==========");
        SafeList<int> safeList = new SafeList<int>();
        safeList.Add(10);
        safeList.Add(20);
        Console.WriteLine(safeList.Get(0));
        Console.WriteLine(safeList.Get(5));

        // Q15
        Console.WriteLine("\n========== Q15 ==========");
        IEnumerable<Dog> dogs = new List<Dog>();
        IEnumerable<Animal> animals = dogs;
        Console.WriteLine("Covariance example.");

        // Q16
        Console.WriteLine("\n========== Q16 ==========");
        Action<Animal> animalAction =
            a => Console.WriteLine("Animal received.");

        Action<Dog> dogAction = animalAction;
        dogAction(new Dog());

        // Q18
        Console.WriteLine("\n========== Q18 ==========");
        Counter<int> c1 = new Counter<int>();
        Counter<int> c2 = new Counter<int>();
        Counter<string> c3 = new Counter<string>();
        Console.WriteLine(Counter<int>.Count);
        Console.WriteLine(Counter<string>.Count);

        // Q19
        Console.WriteLine("\n========== Q19 ==========");
        NumberContainer number = new NumberContainer();
        number.Data = 100;
        Console.WriteLine(number.Data);

        // Q20
        Console.WriteLine("\n========== Q20 ==========");
        Cache<int, string> cache = new Cache<int, string>();
        cache.Add(1, "Haidy", TimeSpan.FromSeconds(30));

        Console.WriteLine("Get: " + cache.Get(1));
        Console.WriteLine("Contains: " + cache.Contains(1));

        cache.Remove(1);
        Console.WriteLine("After Remove: " + cache.Contains(1));
    }
}

// Supporting Class
public class Book : IPrintable
{
    public void Print()
    {
        Console.WriteLine("Printing Book.");
    }
}
