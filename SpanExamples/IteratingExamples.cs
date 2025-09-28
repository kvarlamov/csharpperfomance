using System.Runtime.InteropServices;
using BenchmarkDotNet.Attributes;

namespace SpanExamples;

[MemoryDiagnoser]
public class IteratingExamples
{
    private List<User> _users;

    [Params(100, 1000, 10_000)]
    public int _count;

    [GlobalSetup]
    public void Setup()
    {
        _users = new List<User>();
        foreach (var i in Enumerable.Range(1, _count))
        {
            _users.Add(new User(i, string.Concat("User #", i.ToString())));
        }
    }
    
    [Benchmark]
    public void ForIterator()
    {
        for (int i = 0; i < _users.Count; i++)
        {
            var user = _users[i];
        }
    }

    [Benchmark]
    public void ForeachIterator()
    {
        foreach (var user in _users)
        {
            var u = user;
        }
    }

    [Benchmark]
    public void SpanIterator()
    {
        foreach (var user in CollectionsMarshal.AsSpan(_users))
        {
            var u = user;
        }
    }
}

public class User
{
    public int Id { get; set; }
    
    public string Name { get; set; }

    public User(int id, string name)
    {
        Id = id;
        Name = name;
    }
}