# Fulfillment enum CLR compatibility decision

The approved v0.4 SQL schema contains two different column names:

- `shop.Orders.FulfillmentMethod`
- `shop.OrderFulfillments.FulfillmentType`

Both columns use SQL `tinyint`, both permit `Pickup = 1` and `Delivery = 2`, and a composite foreign key requires the dependent value to equal the principal value.

EF Core requires dependent and principal key properties to use compatible CLR types. Two distinct enum types are not compatible merely because both are byte-backed and contain the same member values.

**Canonical CLR mapping:**

- `Order.FulfillmentMethod : FulfillmentMethod`
- `OrderFulfillment.FulfillmentType : FulfillmentMethod`

The `OrderFulfillment` CLR property name and SQL column name remain `FulfillmentType`. Only its CLR enum type is shared. Infrastructure converts both enum properties to SQL `tinyint` with `.HasConversion<byte>()`.

The former `FulfillmentType` enum file is retained but marked `[Obsolete]` as a migration aid; new code must use `FulfillmentMethod`. The SQL schema, numeric values, CHECK constraints, unique key, composite FK, and persisted data are unchanged.
