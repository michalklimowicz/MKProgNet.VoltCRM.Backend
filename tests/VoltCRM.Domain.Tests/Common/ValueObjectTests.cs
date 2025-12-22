using VoltCRM.Domain.Common;

namespace VoltCRM.Domain.Tests.Common;

public class ValueObjectTests
{
    [Fact]
    public void ValueObjects_WithSameValues_ShouldBeEqual()
    {
        var a = new TestValueObject("John", 30);
        var b = new TestValueObject("John", 30);

        a.Equals(b).Should().BeTrue();
    }

    [Fact]
    public void ValueObjects_WithDifferentValues_ShouldNotBeEqual()
    {
        var a = new TestValueObject("John", 30);
        var b = new TestValueObject("Dave", 30);

        a.Equals(b).Should().BeFalse();
    }

    [Fact]
    public void ValueObject_ShouldNotBeEqualToNull()
    {
        var a = new TestValueObject("John", 30);

        a.Equals(null).Should().BeFalse();
    }

    [Fact]
    public void ValueObject_ShouldNotBeEqualToDifferentType()
    {
        var a = new TestValueObject("John", 30);
        var b = new AnotherTestValueObject("John", "Doo");

        // ReSharper disable once SuspiciousTypeConversion.Global - intended comparison of two different types here
        a.Equals(b).Should().BeFalse();
    }

    [Fact]
    public void ValueObject_ShouldSupportSymmetricEquality()
    {
        var a = new TestValueObject("John", 30);
        var b = new TestValueObject("John", 30);

        a.Equals(b).Should().BeTrue();
        b.Equals(a).Should().BeTrue();
    }

    [Fact]
    public void ValueObject_ShouldSupportTransitiveEquality()
    {
        var a = new TestValueObject("John", 30);
        var b = new TestValueObject("John", 30);
        var c = new TestValueObject("John", 30);

        a.Equals(b).Should().BeTrue();
        b.Equals(c).Should().BeTrue();
        a.Equals(c).Should().BeTrue();
    }
    
    [Fact]
    public void GetHashCode_ShouldBeSame_ForEqualObjects()
    {
        var a = new TestValueObject("John", 30);
        var b = new TestValueObject("John", 30);

        a.GetHashCode().Should().Be(b.GetHashCode());
    }

    [Fact]
    public void GetHashCode_ShouldBeDifferent_ForDifferentObjects()
    {
        var a = new TestValueObject("John", 30);
        var b = new TestValueObject("Dave", 30);

        a.GetHashCode().Should().NotBe(b.GetHashCode());
    }
    
    [Fact]
    public void GetHashCode_ShouldUsuallyDiffer_ForDifferentValueObjectTypes()
    {
        var a = new TestValueObject("John", 30);
        var b = new AnotherTestValueObject("John", "Doo");

        // ReSharper disable once SuspiciousTypeConversion.Global - intended comparison of two different types here
        a.GetHashCode().Should().NotBe(b.GetHashCode());
    }


    [Fact]
    public void GetHashCode_ShouldBeStable_ForSameObject()
    {
        var a = new TestValueObject("John", 30);

        var hash1 = a.GetHashCode();
        var hash2 = a.GetHashCode();

        hash1.Should().Be(hash2);
    }


    private class TestValueObject(string name, int age) : ValueObject
    {
        private string Name { get; } = name;
        private int Age { get; } = age;

        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return Name;
            yield return Age;
        }
    }
    
    private class AnotherTestValueObject(string firstName, string lastName) : ValueObject
    {
        private string FirstName { get; } = firstName;
        private string LastName { get; } = lastName;

        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return LastName;
            yield return FirstName;
        }
    }
}
