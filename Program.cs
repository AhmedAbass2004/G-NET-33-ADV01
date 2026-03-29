#region Q1
// Q1: What is a generic class? Why use generics?
// It is a class that takes type parameters as placeholders.
#endregion

#region Q2
// Q2: Write a generic class Container<T> with Add and Get methods.
using System.Numerics;

public class Container<T>
{
    private List<T> _items;

    public Container() => _items = new List<T>();

    public void Add(T item) => _items.Add(item);

    public T? Get(int index)
    {
        if (index >= 0 && index < _items.Count)
            return _items[index];
        return default;
    }
}
#endregion

#region Q3
// Q3:What are multiple type parameters? Write Pair<TKey, TValue>.
// It is a class that takes more than one type parameter,
// It allows to create classes that can work with multiple types of data.

public class Pair<TKey, TValue>
{
    public TKey? key;
    public TValue? value;

    public override string ToString() => $"{key} : {value}";
}
#endregion

#region Q4, Q5
// Q4: What is a generic method? Write Swap<T> method.
// It's a method that takes type parementers as placeholders.

// Q5: Write a generic method FindMax<T> that finds maximum value

public static class Helber
{
    public static void Swap<T>(ref T first, ref T second)
    {
        T temp = first;
        first = second;
        second = temp;
    }

    public static T FindMax<T>(T[] arr)
        where T : IComparable<T>
    {
        T max = arr[0];
        foreach (T item in arr)
            if (item.CompareTo(max) > 0)
                max = item;

        return max;
    }
}
#endregion

#region Q6
// Q6: What is a generic interface? Write IRepository<T>.
// It is a contract that takes type parameters as placeholders.

public interface IRepository<T>
{
    public void Add(T item);

    public T GetItem(int id);

    public List<T> GetAll();
}
#endregion

#region Q7
// Q7: What is the 'struct' constraint? Write an example.
// It's a constraint that given to a generic type to strict to be a value type

public class ValueWrapper<T>
    where T : struct
{
    T _value = default;

    public T Value => _value;
}
#endregion

#region Q8
// Q8: What is the 'class' constraint? Write an example.
// It's a constraint that given to a generic type to strict to be reference type.

public class Wrapper<T>
    where T : class
{
    T? _value;

    public T? GetValue => _value;
}
#endregion

#region Q9
// Q9: What is the 'new()' constraint? Write an example.
// It's a constraint that given to a generic type to strict it to have paremeterless constructor.

public class Generator<T>
    where T : new()
{
    public T GetInstance() => new();
}
#endregion

#region Q10
// Q10:  What is the interface constraint? Write an example.
// It's a constraint that given to a generic type to
// strict it to implement a specific interface

public class Compare<T>
    where T : IComparable
{
    public static T FindMax(T[] arr)
    {
        T max = arr[0];
        foreach (T item in arr)
            if (item.CompareTo(max) > 0)
                max = item;

        return max;
    }
}
#endregion

#region Q11
// Q11: What is the base class constraint? Write an example.
// It's a constraint that given to a generic type to
// strict it to extend a specific class

public class Animal { }

public class AnimalShelter<T>
    where T : Animal
{
    public List<T> animals = new();
}
#endregion

#region Q12
// Q12: How do you apply multiple constraints? Write an example.
// It's possible to apply multiple constraints to a single type paremeters
// but they must be in the order of (class/struct, interfaces then new()),
// also can apply mutliple constraints for multipe type parameters in the same generic type

public class ValueKey<TKey, TValue>
    where TKey : class, IComparable, new()
    where TValue : INumber<TValue>
{
    public TKey? key;
    public TValue? Value;
}
#endregion

#region Q13
// Q13: What does the 'default' keyword do in generics?
// returns the default value for the type parameter
#endregion

#region Q14
// Q14: Write a SafeList<T> that returns default when the index is invalid.

public class SafeList<T>
{
    private List<T> _items;

    public SafeList() => _items = new List<T>();

    public void Add(T item) => _items.Add(item);

    public T? Get(int index)
    {
        if (index >= 0 && index < _items.Count)
            return _items[index];
        return default;
    }
}
#endregion

#region Q15, Q16, Q17
// Q15: What is covariance? Explain the 'out' keyword.
// Covariance allows to use more derived type than originally specified.
// 'out' keyword means that parameter type can only appear in output positions.

// Q16: What is contravariance? Explain the 'in' keyword.
// Contravariance allows to use a less derived type than originally specified.
// 'in' keyword means that parameter type can only appear in input positions.

// Q17: What is the difference between covariance and contravariance?
// Covariance allows to assign a more derived type to a less derived type (producer),
// while contravariance allows to assign a less derived type to a more derived type (consumer).
#endregion

#region Q18
// Q18: How do static members work in generic types?
// Each generic type has its own static member
#endregion

#region Q19
// Q19: How can you inherit from a generic class?
// Inherit and Pass Type Parameter
// Inherit with Concrete Type
// Add New Type Parameter
#endregion

#region Q20
// Q20: Complete Exercise
// - Create a generic Cache<TKey, TValue>with Add, Get, Remove, Contains, and expiration support.

public class Cache<Tkey, TValue>
    where Tkey : notnull
{
    private readonly Dictionary<Tkey, TValue?> _map = [];

    public void Add(Tkey key, TValue value) => _map[key] = value;

    public TValue? Get(Tkey key) => _map[key];

    public void Remove(Tkey key) => _map.Remove(key);

    public bool Contains(Tkey key) => _map.ContainsKey(key);

    public void Clear() => _map.Clear();
}
#endregion
