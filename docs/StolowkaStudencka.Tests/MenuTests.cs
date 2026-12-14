using StolowkaStudencka;

namespace StolowkaStudencka.Tests;

public class MenuTests
{
    [Fact]
    public void ConfirmOrder_WhenAllItemsAreAvailable_ReturnsPaidOrderWithCorrectTotal()
    {
        // Arrange
        var menu = new Menu();
        menu.AddItem(new MenuItem("Tomato soup", 8.50m, IsAvailable: true));
        menu.AddItem(new MenuItem("Pork cutlet", 19.00m, IsAvailable: true));

        // Act
        var result = menu.ConfirmOrder("A-301", ["Tomato soup", "Pork cutlet"]);

        // Assert
        Assert.Equal(27.50m, result.Total);
        Assert.Equal("A-301", result.Order.Numer);
        Assert.Equal("Opłacone", result.Order.NazwaStanu);
    }
}