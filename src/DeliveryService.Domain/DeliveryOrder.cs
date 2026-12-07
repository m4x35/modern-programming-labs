namespace DeliveryService.Domain;

public class DeliveryOrder
{
    public const double MaxOrderWeightKg = 50.0;

    private readonly List<Parcel> _parcels = new();

    public int Id { get; }
    public Customer Customer { get; }
    public DeliveryAddress Address { get; }
    public IDeliveryMethod DeliveryMethod { get; }

    public Courier? Courier { get; private set; }

    // State
    public bool IsStarted { get; private set; }
    public bool IsCompleted { get; private set; }
    public bool IsCancelled { get; private set; }

    public IReadOnlyCollection<Parcel> Parcels => _parcels.AsReadOnly();

    public DeliveryOrder(
        int id,
        Customer customer,
        DeliveryAddress address,
        IDeliveryMethod deliveryMethod)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id);
        ArgumentNullException.ThrowIfNull(customer, nameof(customer));
        ArgumentNullException.ThrowIfNull(address, nameof(address));
        ArgumentNullException.ThrowIfNull(deliveryMethod, nameof(deliveryMethod));

        Id = id;
        Customer = customer;
        Address = address;
        DeliveryMethod = deliveryMethod;
    }

    public void AddParcel(Parcel parcel)
    {
        ArgumentNullException.ThrowIfNull(parcel);

        if (IsCancelled)
        {
            throw new InvalidOperationException("Cannot add parcel to a cancelled order.");
        }

        if (IsCompleted)
        {
            throw new InvalidOperationException("Cannot add parcel to a completed order.");
        }

        if (IsStarted)
        {
            throw new InvalidOperationException("Cannot add parcel when delivery is already in progress.");
        }

        if (GetTotalWeight() + parcel.Weight > MaxOrderWeightKg)
        {
            throw new DomainRuleViolationException(
                $"Total order weight cannot exceed {MaxOrderWeightKg} kg. Current: {GetTotalWeight()} kg, Adding: {parcel.Weight} kg.");
        }

        _parcels.Add(parcel);
    }

    public void AssignCourier(Courier courier)
    {
        ArgumentNullException.ThrowIfNull(courier);

        if (IsCancelled)
        {
            throw new InvalidOperationException("Courier cannot be assigned to a cancelled order.");
        }

        if (IsCompleted)
        {
            throw new InvalidOperationException("Courier cannot be assigned to a completed order.");
        }

        Courier = courier;
    }

    public void StartDelivery()
    {
        if (IsCancelled)
        {
            throw new InvalidOperationException("Cancelled order cannot be started.");
        }

        if (IsCompleted)
        {
            throw new InvalidOperationException("Completed order cannot be started again.");
        }

        if (IsStarted)
        {
            throw new InvalidOperationException("Delivery is already started.");
        }

        if (Courier is null)
        {
            throw new InvalidOperationException("Courier must be assigned before starting delivery.");
        }

        if (_parcels.Count == 0)
        {
            throw new InvalidOperationException("Cannot start delivery of an empty order without parcels.");
        }

        IsStarted = true;
    }

    public void CompleteDelivery()
    {
        if (IsCancelled)
        {
            throw new InvalidOperationException("Cancelled order cannot be completed.");
        }

        if (!IsStarted)
        {
            throw new InvalidOperationException("Delivery must be started before completion.");
        }

        if (IsCompleted)
        {
            throw new InvalidOperationException("Delivery is already completed.");
        }

        IsCompleted = true;
    }

    public void Cancel()
    {
        if (IsCompleted)
        {
            throw new InvalidOperationException("Completed delivery cannot be cancelled.");
        }

        if (IsCancelled)
        {
            throw new InvalidOperationException("Delivery is already cancelled.");
        }

        IsCancelled = true;
    }

    public double GetTotalWeight() => _parcels.Sum(parcel => parcel.Weight);

    public decimal GetDeliveryCost() => DeliveryMethod.CalculateCost(GetTotalWeight());

    public string GetStatus()
    {
        if (IsCancelled) return "Cancelled";
        if (IsCompleted) return "Completed";
        if (IsStarted) return "In delivery";
        return "Created";
    }
}