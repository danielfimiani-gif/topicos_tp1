# Diagrama de Clases — Sistema de Pedidos de Cafetería

```mermaid
---
config:
    layout: elk
---
classDiagram
    direction TB

    class IOrder {
        <<interface>>
        +Id Guid
        +State OrderState
        +GetBasePrice() decimal
        +GetDescription() string
        +MarkAsInPreparation()
        +MarkAsReady()
        +MarkAsDelivered()
        +event OrderReady
    }

    class OrderState {
        <<enumeration>>
        Pending
        InPreparation
        Ready
        Delivered
    }

    class OrderBase {
        <<abstract>>
        +Id Guid
        +State OrderState
        +event OrderReady
        +MarkAsInPreparation()
        +MarkAsReady()
        +MarkAsDelivered()
        #OnOrderReady()
        +GetBasePrice()* decimal
        +GetDescription()* string
    }

    class SimpleOrder {
        +Name string
        +BasePrice decimal
        +GetBasePrice() decimal
        +GetDescription() string
    }

    class ComboOrder {
        +Name string
        -items List~IOrder~
        +Add(IOrder)
        +GetBasePrice() decimal
        +GetDescription() string
    }

    class OrderFactory {
        +CreateCoffee() IOrder
        +CreateTea() IOrder
        +CreateCake() IOrder
        +CreateSandwich() IOrder
        +CreateJuice() IOrder
        +CreateBreakfastCombo() IOrder
        +CreateAfternoonCombo() IOrder
    }

    class IDiscountStrategy {
        <<interface>>
        +Apply(decimal currentPrice, IOrder order) decimal
    }

    class VolumeDiscount {
        -threshold int
        -percentage decimal
        +Apply(decimal, IOrder) decimal
    }

    class MembershipDiscount {
        -percentage decimal
        +Apply(decimal, IOrder) decimal
    }

    class HappyHourDiscount {
        -startHour int
        -endHour int
        -percentage decimal
        +Apply(decimal, IOrder) decimal
    }

    class PricingService {
        +CalculateFinalPrice(IOrder, IEnumerable~IDiscountStrategy~) decimal
    }

    class OrderReadyEventArgs {
        +OrderId Guid
        +Description string
        +Timestamp DateTime
    }

    class Customer {
        +Name string
        +OnOrderReady(sender, OrderReadyEventArgs)
    }

    class Employee {
        +Name string
        +Role string
        +OnOrderReady(sender, OrderReadyEventArgs)
    }

    IOrder <|.. OrderBase
    OrderBase <|-- SimpleOrder
    OrderBase <|-- ComboOrder
    ComboOrder o-- IOrder : contains
    OrderBase ..> OrderState : uses
    OrderBase ..> OrderReadyEventArgs : raises

    OrderFactory ..> SimpleOrder : creates
    OrderFactory ..> ComboOrder : creates

    IDiscountStrategy <|.. VolumeDiscount
    IDiscountStrategy <|.. MembershipDiscount
    IDiscountStrategy <|.. HappyHourDiscount

    PricingService ..> IOrder : prices
    PricingService ..> IDiscountStrategy : applies

    Customer ..> IOrder : listens
    Employee ..> IOrder : observes
```