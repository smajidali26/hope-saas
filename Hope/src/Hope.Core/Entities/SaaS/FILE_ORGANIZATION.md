# SaaS Subscription Entities - File Organization

## ?? **Reorganized File Structure**

The subscription-related entities have been divided into separate files for better maintainability and clear separation of concerns:

### **Before (Single File):**
```
src/Hope.Core/Entities/SaaS/
??? Subscription.cs (Contains 5 entities in one file)
    ??? SubscriptionPlan
    ??? Subscription
    ??? Invoice
    ??? InvoiceLineItem
    ??? UsageRecord
```

### **After (Multiple Files):**
```
src/Hope.Core/Entities/SaaS/
??? SubscriptionPlan.cs       # Subscription plans and features
??? Subscription.cs           # Main subscription entity (Aggregate Root)
??? Invoice.cs               # Billing and invoice entities
??? UsageRecord.cs           # Usage tracking for metered billing
```

---

## ??? **Entity Breakdown**

### **1. SubscriptionPlan.cs**
**Purpose:** Defines available subscription plans with features and pricing

```csharp
public class SubscriptionPlan : AuditableEntity
{
    // Plan details
    public string Name { get; set; }
    public decimal Price { get; set; }
    public BillingPeriod BillingPeriod { get; set; }
    
    // Feature limits
    public int MaxHotels { get; set; }
    public int MaxUsers { get; set; }
    public int MaxRooms { get; set; }
    
    // Feature flags
    public bool HasAdvancedAnalytics { get; set; }
    public bool HasAIFeatures { get; set; }
    public bool HasEventManagement { get; set; }
    // ... more features
}
```

### **2. Subscription.cs** (Aggregate Root)
**Purpose:** Manages organization subscriptions and billing lifecycle

```csharp
public class Subscription : AuditableEntity, IAggregateRoot
{
    public Guid OrganizationId { get; set; }
    public Guid SubscriptionPlanId { get; set; }
    public SubscriptionStatus Status { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime NextBillingDate { get; set; }
    
    // Usage tracking
    public int CurrentHotelCount { get; set; }
    public int CurrentUserCount { get; set; }
    public int CurrentRoomCount { get; set; }
    
    // Domain events and navigation properties
}
```

### **3. Invoice.cs**
**Purpose:** Billing and payment tracking entities

```csharp
public class Invoice : AuditableEntity
{
    public Guid SubscriptionId { get; set; }
    public string InvoiceNumber { get; set; }
    public InvoiceStatus Status { get; set; }
    public decimal TotalAmount { get; set; }
    // ... payment details
}

public class InvoiceLineItem : AuditableEntity
{
    public Guid InvoiceId { get; set; }
    public string Description { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal TotalPrice { get; set; }
    // ... line item details
}
```

### **4. UsageRecord.cs**
**Purpose:** Usage tracking for metered billing and analytics

```csharp
public class UsageRecord : AuditableEntity
{
    public Guid SubscriptionId { get; set; }
    public string MetricName { get; set; }  // "api_calls", "rooms_managed"
    public int Quantity { get; set; }
    public DateTime RecordedAt { get; set; }
    public string? Metadata { get; set; }   // JSON additional data
}
```

---

## ? **Benefits of This Organization**

### **1. Single Responsibility Principle**
- Each file focuses on a specific aspect of subscription management
- **SubscriptionPlan.cs**: Plan definitions and features
- **Subscription.cs**: Subscription lifecycle management
- **Invoice.cs**: Billing and payment tracking
- **UsageRecord.cs**: Usage metrics and metered billing

### **2. Better Maintainability**
- Easier to locate and modify specific functionality
- Reduced file size makes code navigation simpler
- Clear boundaries between different billing concepts

### **3. Team Collaboration**
- Multiple developers can work on different aspects simultaneously
- Reduced merge conflicts when working on billing features
- Clear ownership of different billing components

### **4. Testing Benefits**
- Unit tests can focus on specific entity types
- Easier to mock and test individual components
- Clear test organization following entity boundaries

### **5. Future Extensibility**
- Easy to add new billing-related entities
- Clear place to extend subscription features
- Straightforward to add new usage tracking metrics

---

## ?? **Aggregate Design**

### **Subscription as Aggregate Root**
The `Subscription` entity serves as the aggregate root for subscription management:

```csharp
Subscription (Aggregate Root)
??? SubscriptionPlan (Reference)
??? Organization (Reference)
??? Invoices (Collection)
??? UsageRecords (Collection)
??? Domain Events
```

### **Consistency Boundaries**
- **Subscription**: Manages billing lifecycle and usage limits
- **Invoice**: Handles payment processing and line items
- **UsageRecord**: Tracks usage for billing and analytics
- **SubscriptionPlan**: Defines available features and limits

---

## ?? **Usage Examples**

### **Create Subscription Plan**
```csharp
var plan = new SubscriptionPlan
{
    Name = "Professional",
    Price = 99.99m,
    MaxHotels = 5,
    MaxUsers = 50,
    HasAIFeatures = true,
    HasAdvancedAnalytics = true
};
```

### **Create Subscription**
```csharp
var subscription = new Subscription
{
    OrganizationId = organizationId,
    SubscriptionPlanId = planId,
    Status = SubscriptionStatus.Trial,
    StartDate = DateTime.UtcNow,
    NextBillingDate = DateTime.UtcNow.AddDays(14)
};
```

### **Track Usage**
```csharp
var usage = new UsageRecord
{
    SubscriptionId = subscriptionId,
    MetricName = "api_calls",
    Quantity = 1000,
    RecordedAt = DateTime.UtcNow
};
```

### **Generate Invoice**
```csharp
var invoice = new Invoice
{
    SubscriptionId = subscriptionId,
    InvoiceNumber = "INV-2024-001",
    Status = InvoiceStatus.Pending,
    TotalAmount = 99.99m
};
```

---

## ?? **Impact Assessment**

### **? Improved Areas:**
- **Code Organization**: Clear separation of billing concerns
- **Maintainability**: Easier to locate and modify specific functionality
- **Team Productivity**: Better collaboration on billing features
- **Testing**: Focused unit tests for each entity type
- **Documentation**: Clear boundaries between different concepts

### **? Maintained Features:**
- **Database Schema**: No changes to existing relationships
- **Domain Events**: Subscription remains aggregate root
- **Service Layer**: Existing services continue to work
- **Clean Architecture**: Proper dependency flow maintained

This reorganization enhances the codebase structure while maintaining all existing functionality and relationships! ??