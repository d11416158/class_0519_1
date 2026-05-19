using System;

public interface IName
{
    public string GetName();
}
public class Person : IName
{
    public string GetName()
    {
        return "Person";
    }
}
