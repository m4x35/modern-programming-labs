namespace DeliveryService.Domain;

public static class DeliveryTestData
{
    public static InMemoryRepository<DeliveryOrder> CreateSeededOrderRepository()
    {
        var repository = new InMemoryRepository<DeliveryOrder>();

        var customers = new List<Customer>
        {
            new(1, "Кулик Максим", "+380663915108"),
            new(2, "Олена Коваленко", "+380671112233"),
            new(3, "Тарас Озьорний", "+380502223344"),
            new(4, "Марія Шевченко", "+380933334455"),
            new(5, "Ігор Мельник", "+380954445566"),
            new(6, "Анна Бондаренко", "+380975556677")
        };

        var couriers = new List<Courier>
        {
            new(1, "Владислав Бублій", "+380998788767"),
            new(2, "Артем Савченко", "+380631234567"),
            new(3, "Дмитро Кравченко", "+380687654321"),
            new(4, "Богдан Ткаченко", "+380969876543"),
            new(5, "Сергій Лисенко", "+380501119988")
        };

        var addresses = new List<DeliveryAddress>
        {
            new("Полтава", "Соборності", "15", "42"),
            new("Полтава", "Європейська", "48", "12"),
            new("Кременчук", "Небесної Сотні", "21", null),
            new("Полтава", "Зіньківська", "6", "105"),
            new("Миргород", "Гоголя", "94", "7"),
            new("Лубни", "Ярослава Мудрого", "33", null)
        };

        IDeliveryMethod standard = new StandardDelivery();
        IDeliveryMethod express = new ExpressDelivery();

        // Опис 20 тестових замовлень:
        // (orderId, customerIdx, courierIdx, addressIdx, isExpress, status, parcels[])
        var specs = new (int Id, int Cust, int? Cour, int Addr, bool Exp, string Status, (string Desc, double Weight)[] Parcels)[]
        {
            (1,  0, 0, 0, false, "Completed", new[] { ("Ноутбук", 2.5), ("Документи", 0.5) }),
            (2,  0, 1, 0, true,  "Completed", new[] { ("Монітор 27\"", 6.2) }),
            (3,  0, 0, 0, false, "Active",    new[] { ("Системний блок", 11.4), ("Клавіатура", 1.1) }),
            (4,  0, 2, 0, true,  "Completed", new[] { ("Принтер лазерний", 8.5) }), // Клієнт 1 має 4 замовлення (> 3)

            (5,  1, 0, 1, true,  "Completed", new[] { ("Кавомашина", 9.8), ("Кава в зернах 2 кг", 2.0) }),
            (6,  1, 1, 1, false, "Completed", new[] { ("Книги", 3.4) }),
            (7,  1, 3, 1, false, "Active",    new[] { ("Мікрохвильова піч", 13.5) }),
            (8,  1, 0, 1, true,  "Completed", new[] { ("Смартфон", 0.4), ("Чохол та скло", 0.2) }),
            (9,  1, 2, 1, false, "Cancelled", new[] { ("Настільна лампа", 1.8) }), // Клієнт 2 має 5 замовлень (> 3)

            (10, 2, 1, 2, true,  "Completed", new[] { ("Генератор інверторний", 24.5), ("Каністра 5л", 1.2) }), // Посилка > 20 кг
            (11, 2, 3, 2, false, "Active",    new[] { ("Набір інструментів", 7.8) }),
            (12, 2, 1, 2, false, "Completed", new[] { ("Шуруповерт", 2.3) }),

            (13, 3, 2, 3, true,  "Completed", new[] { ("Телевізор 55\"", 16.4), ("Кронштейн", 3.1) }),
            (14, 3, 4, 3, false, "Active",    new[] { ("Пилосос", 5.6) }),
            (15, 3, 0, 3, false, "Completed", new[] { ("Посуд", 4.2) }),

            (16, 4, 3, 4, true,  "Completed", new[] { ("Електросамокат", 18.0), ("Шолом", 1.1) }),
            (17, 4, null, 4, false, "Created", new[] { ("Рюкзак", 1.4) }),
            (18, 4, 4, 4, false, "Completed", new[] { ("Гантелі розбірні", 22.0) }), // Посилка > 20 кг

            (19, 5, 2, 5, true,  "Active",    new[] { ("Ігрова консоль", 4.5), ("Геймпад", 0.6) }),
            (20, 5, 1, 5, false, "Completed", new[] { ("Одяг та взуття", 3.9) })
        };

        int parcelId = 1;
        foreach (var s in specs)
        {
            var order = new DeliveryOrder(
                s.Id,
                customers[s.Cust],
                addresses[s.Addr],
                s.Exp ? express : standard);

            foreach (var (desc, weight) in s.Parcels)
            {
                order.AddParcel(new Parcel(parcelId++, desc, weight));
            }

            if (s.Cour is int courierIndex)
            {
                order.AssignCourier(couriers[courierIndex]);
            }

            switch (s.Status)
            {
                case "Active":
                    order.StartDelivery();
                    break;
                case "Completed":
                    order.StartDelivery();
                    order.CompleteDelivery();
                    break;
                case "Cancelled":
                    order.Cancel();
                    break;
            }

            repository.Add(order);
        }

        return repository;
    }
}