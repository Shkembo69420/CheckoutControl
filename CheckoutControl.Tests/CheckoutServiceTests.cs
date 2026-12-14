using CheckoutControl.Core;
using Moq;
using NUnit.Framework;

namespace CheckoutControl.Tests;

[TestFixture]
public class CheckoutServiceTests
{
    // Един примерен тест. НЕ го изтривайте.
    [Test]
    public void IsFreeDelivery_Amount150_ReturnsTrue()
    {
        // Arrange
        var discountMock = new Mock<IDiscountService>();
        var checkout = new CheckoutService(discountMock.Object);

        // Act
        bool actual = checkout.IsFreeDelivery(150m);

        // Assert
        Assert.That(actual, Is.True);
    }

    // ТУК ДОБАВЕТЕ СВОИТЕ ТЕСТОВЕ.
    // 1) [TestCase] за 99, 100 и 101 
    [TestCase(99, false)]
    [TestCase(100, true)]
    [TestCase(101, true)]
    public void IsFreeDelivery_TestCases_ReturnsExpectedResult(
    decimal amount, bool expected)
    { 
        var discountMock = new Mock<IDiscountService>();
        var checkout = new CheckoutService(discountMock.Object);

        bool actual = checkout.IsFreeDelivery(amount);

        Assert.That(actual, Is.EqualTo(expected));
    }
    // 2) Assert.Throws при отрицателна сума
    [Test]
    public void IsFreeDelivery_NegativeAmount_ThrowsArgumentOutOfRangeException()
    {
        var discountMock = new Mock<IDiscountService>();
        var checkout = new CheckoutService(discountMock.Object);

        Assert.Throws<ArgumentOutOfRangeException>(() => checkout.IsFreeDelivery(-1m));
    }
    // 3) Setup / Returns + Assert.That за промокод SAVE10
    [Test]
    public void CalculateFinalPrice_Save10_Returns70()
    {
        var discountMock = new Mock<IDiscountService>();

        discountMock.Setup(x => x.GetDiscount("Save10")).Returns(10m);

        var checkout = new CheckoutService(discountMock.Object);

        decimal actual = checkout.CalculateFinalPrice(80m, "Save10");

        Assert.That(actual, Is.EqualTo(70m));

        // 4) Verify / Times.Once за SAVE10
        discountMock.Verify(x => x.GetDiscount("Save10"),Times.Once);
    }
    
    
    [Test]
    public void CalculateFinalPrice_80m_WithoutGetDiscount()
    {
        var discountMock = new Mock<IDiscountService>();

        var checkout = new CheckoutService(discountMock.Object);

        decimal actual = checkout.CalculateFinalPrice(80m, "");

        Assert.That(actual, Is.EqualTo(80m));
        // 5) Verify / Times.Never за празен промокод
        discountMock.Verify(x => x.GetDiscount(It.IsAny<string>()),Times.Never);

    }
   
}

