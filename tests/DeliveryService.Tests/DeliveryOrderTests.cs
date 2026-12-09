using DeliveryService.Domain;

namespace DeliveryService.Tests;

public class DeliveryOrderTests
{
    private static DeliveryOrder CreateNewOrder(int id = 101)
    {
        var customer = new Customer(1, "Кулик Максим", "+380663915108");
        var address = new DeliveryAddress("Полтава", "Соборності", "15", "42");
        return new DeliveryOrder(id, customer, address, new StandardDelivery());
    }

    // 1. Успішний сценарій: обчислення загальної ваги посилок
    [Fact]
    public void GetTotalWeight_WithMultipleParcels_ReturnsExactSum()
    {
        // Arrange
        var order = CreateNewOrder();
        order.AddParcel(new Parcel(1, "Ноутбук", 2.8));
        order.AddParcel(new Parcel(2, "Рюкзак", 1.2));
        order.AddParcel(new Parcel(3, "Зарядний пристрій", 0.5));

        // Act
        double totalWeight = order.GetTotalWeight();

        // Assert
        Assert.Equal(4.5, totalWeight, precision: 3);
    }

    // 2. Параметризований тест [Theory]: відхилення ваги 0 та -2
    [Theory]
    [InlineData(0)]
    [InlineData(-2)]
    public void Parcel_WithZeroOrNegativeWeight_ThrowsArgumentOutOfRangeException(double invalidWeight)
    {
        // Arrange & Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => new Parcel(1, "Некоректна посилка", invalidWeight));
    }

    // 3. Успішний сценарій: успішне завершення доставки
    [Fact]
    public void CompleteDelivery_WhenInDelivery_SetsStatusToCompleted()
    {
        // Arrange
        var order = CreateNewOrder();
        var courier = new Courier(1, "Владислав Бублій", "+380998788767");
        order.AddParcel(new Parcel(1, "Монітор", 5.0));
        order.AssignCourier(courier);
        order.StartDelivery();

        // Act
        order.CompleteDelivery();

        // Assert
        Assert.True(order.IsCompleted);
        Assert.Equal("Completed", order.GetStatus());
    }

    // 4. Сценарій з помилкою: заборона скасування завершеної доставки та незмінність стану
    [Fact]
    public void Cancel_WhenOrderIsCompleted_ThrowsInvalidOperationExceptionAndKeepsStatus()
    {
        // Arrange
        var order = CreateNewOrder();
        var courier = new Courier(1, "Владислав Бублій", "+380998788767");
        order.AddParcel(new Parcel(1, "Документи", 0.5));
        order.AssignCourier(courier);
        order.StartDelivery();
        order.CompleteDelivery();

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => order.Cancel());
        Assert.True(order.IsCompleted);
        Assert.False(order.IsCancelled);
        Assert.Equal("Completed", order.GetStatus());
    }

    // 5. Перевірка події: DeliveryCompleted виникає лише після успішної операції
    [Fact]
    public void DeliveryCompleted_RaisedOnlyOnSuccessfulCompletion_NotRaisedOnFailure()
    {
        // Arrange
        var manager = new DeliveryServiceManager();
        var order = CreateNewOrder(205);
        var courier = new Courier(1, "Владислав Бублій", "+380998788767");
        order.AddParcel(new Parcel(1, "Книга", 1.0));
        order.AssignCourier(courier);

        int eventCount = 0;
        DeliveryOrder? completedOrderFromEvent = null;
        manager.DeliveryCompleted += (_, completed) =>
        {
            eventCount++;
            completedOrderFromEvent = completed;
        };

        // Act 1: спроба завершити доставку до її старту (має викликати виняток і не викликати подію)
        Assert.Throws<InvalidOperationException>(() => manager.CompleteDelivery(order, _ => { }));
        Assert.Equal(0, eventCount);

        // Act 2: коректний запуск та завершення доставки
        order.StartDelivery();
        manager.CompleteDelivery(order, _ => { });

        // Assert
        Assert.Equal(1, eventCount);
        Assert.Same(order, completedOrderFromEvent);
    }

    // Додаткове завдання: тестування виклику двох підписників на одну подію
    [Fact]
    public void DeliveryCompleted_WhenTwoSubscribersAttached_NotifiesBothSubscribers()
    {
        // Arrange
        var manager = new DeliveryServiceManager();
        var order = CreateNewOrder(309);
        var courier = new Courier(1, "Владислав Бублій", "+380998788767");
        order.AddParcel(new Parcel(1, "Смартфон", 0.4));
        order.AssignCourier(courier);
        order.StartDelivery();

        int firstSubscriberCalls = 0;
        int secondSubscriberCalls = 0;

        manager.DeliveryCompleted += (_, _) => firstSubscriberCalls++;
        manager.DeliveryCompleted += (_, _) => secondSubscriberCalls++;

        // Act
        manager.CompleteDelivery(order, _ => { });

        // Assert
        Assert.Equal(1, firstSubscriberCalls);
        Assert.Equal(1, secondSubscriberCalls);
    }
}
