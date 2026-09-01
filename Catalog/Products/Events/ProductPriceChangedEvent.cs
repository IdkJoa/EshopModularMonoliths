namespace Catalog.Products.Events;

public class ProductPriceChangedEvent(Product product)
    : IDomainEvent;