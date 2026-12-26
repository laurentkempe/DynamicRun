using System;

Greeting greeting = new Hello("World");

var text = greeting switch // C# 15 union types, exhaustive without a default case
{
    Hello hello => $"Hello {hello.Name} from {args[0]}!",
    Goodbye goodbye => $"Goodbye {goodbye.Name} from {args[0]}!"
};

Console.WriteLine(text);

record Hello(string Name);
record Goodbye(string Name);
union Greeting(Hello, Goodbye);
