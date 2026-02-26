namespace DataBinding.Models;

public class Person
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public int Age { get; set; }
    public string Email { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;

    // 兼容属性 - 用于简化演示
    public string Name 
    { 
        get => $"{FirstName} {LastName}".Trim();
        set 
        {
            var parts = value.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length > 0)
            {
                FirstName = parts[0];
                LastName = parts.Length > 1 ? string.Join(" ", parts.Skip(1)) : string.Empty;
            }
        }
    }

    public Person(string firstName, string lastName, int age)
    {
        FirstName = firstName;
        LastName = lastName;
        Age = age;
    }

    // 无参构造函数用于演示
    public Person()
    {
        FirstName = string.Empty;
        LastName = string.Empty;
        Age = 0;
    }

    /// <summary>
    /// Creates a new Person instance with updated values.
    /// </summary>
    public Person With(string? firstName = null, string? lastName = null, int? age = null)
    {
        return new Person(
            firstName ?? FirstName,
            lastName ?? LastName,
            age ?? Age
        );
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(FirstName, LastName, Age, Email, Department);
    }

    public override bool Equals(object? obj)
    {
        if (obj is Person other)
        {
            return FirstName == other.FirstName &&
                   LastName == other.LastName &&
                   Age == other.Age &&
                   Email == other.Email &&
                   Department == other.Department;
        }
        return false;
    }
}