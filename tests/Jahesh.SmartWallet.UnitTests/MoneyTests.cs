using Jahesh.SmartWallet.Domain.Common;

namespace Jahesh.SmartWallet.UnitTests
{
    public class MoneyTests
    {
        [Fact]
        public void Money_WhenCreateWithInvalidCurrency_ShouldFail()
        {
            // Arrange & Act
            var money = Money.Create(200, "HKD");

            // Assert
            money.IsError.Should().BeTrue();
        }

        [Fact]
        public void Money_WhenCreateWithNegativeAmount_ShouldFail()
        {
            //Arrange & Act
            var money = Money.Create(-100, "IRR");

            //Assert
            money.IsError.Should().BeTrue();
        }

        //[Fact]
        //public void Money_WhenCreateWithZeroAmount_ShouldFail()
        //{
        //    //Arrange & Act
        //    var money = Money.Create(0, "IRR");

        //    //Assert
        //    money.IsError.Should().BeTrue();
        //}
    }
}