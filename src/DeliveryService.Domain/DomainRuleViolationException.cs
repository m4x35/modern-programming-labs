namespace DeliveryService.Domain;

/// <summary>
/// Виняток, що сигналізує про порушення специфічного бізнес-правила предметної області
/// (наприклад, перевищення максимально допустимої ваги одного замовлення).
/// </summary>
public class DomainRuleViolationException : Exception
{
    public DomainRuleViolationException(string message)
        : base(message)
    {
    }

    public DomainRuleViolationException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}