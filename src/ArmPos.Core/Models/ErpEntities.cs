using System;
using System.Collections.Generic;

namespace ArmPos.Core.Models
{
    public class Customer
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string NTNOrCNIC { get; set; } = string.Empty;
        public string Province { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }

    public class Vendor
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string NTNOrCNIC { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }

    public class Product
    {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string HSCode { get; set; } = string.Empty;
        public string UOM { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public decimal TaxRatePercent { get; set; }
        public string SroScheduleNo { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }

    public class InventoryLot
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public decimal QuantityOnHand { get; set; }
        public decimal AverageCost { get; set; }
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }

    public class InventoryTxn
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public DateTime Date { get; set; } = DateTime.UtcNow;
        public string Type { get; set; } = string.Empty; // PURCHASE, SALE, RETURN_SALE, RETURN_PURCHASE, ADJUST
        public string RefType { get; set; } = string.Empty; // Purchase, SaleInvoice, etc
        public int RefId { get; set; }
        public decimal QuantityDelta { get; set; }
        public decimal CostPerUnit { get; set; }
        public decimal BalanceAfter { get; set; }
    }

    public class Purchase
    {
        public int Id { get; set; }
        public int VendorId { get; set; }
        public DateTime Date { get; set; } = DateTime.UtcNow.Date;
        public List<PurchaseItem> Items { get; set; } = new();
        public decimal Total { get; set; }
    }

    public class PurchaseReturn
    {
        public int Id { get; set; }
        public int VendorId { get; set; }
        public DateTime Date { get; set; } = DateTime.UtcNow.Date;
        public List<PurchaseReturnItem> Items { get; set; } = new();
        public decimal Total { get; set; }
    }

    public class PurchaseReturnItem
    {
        public int Id { get; set; }
        public int PurchaseReturnId { get; set; }
        public int ProductId { get; set; }
        public decimal Quantity { get; set; }
        public decimal Cost { get; set; }
    }

    public class PurchaseItem
    {
        public int Id { get; set; }
        public int PurchaseId { get; set; }
        public int ProductId { get; set; }
        public decimal Quantity { get; set; }
        public decimal Cost { get; set; }
    }

    public class SaleInvoice
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public DateTime Date { get; set; } = DateTime.UtcNow.Date;
        public List<SaleItem> Items { get; set; } = new();
        public decimal Total { get; set; }
        public string Irn { get; set; } = string.Empty;
        public string FbrStatus { get; set; } = string.Empty;
    }

    public class SalesReturn
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public DateTime Date { get; set; } = DateTime.UtcNow.Date;
        public int? SaleInvoiceId { get; set; }
        public List<SalesReturnItem> Items { get; set; } = new();
        public decimal Total { get; set; }
    }

    public class SalesReturnItem
    {
        public int Id { get; set; }
        public int SalesReturnId { get; set; }
        public int ProductId { get; set; }
        public decimal Quantity { get; set; }
        public decimal Price { get; set; }
        public decimal Tax { get; set; }
    }

    public class SaleItem
    {
        public int Id { get; set; }
        public int SaleInvoiceId { get; set; }
        public int ProductId { get; set; }
        public decimal Quantity { get; set; }
        public decimal Price { get; set; }
        public decimal Tax { get; set; }
    }

    public class FbrSubmission
    {
        public int Id { get; set; }
        public int SaleInvoiceId { get; set; }
        public string RequestBody { get; set; } = string.Empty;
        public string ResponseBody { get; set; } = string.Empty;
        public string StatusCode { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }

    public class CustomerPayment
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public DateTime Date { get; set; } = DateTime.UtcNow.Date;
        public decimal Amount { get; set; }
        public string Method { get; set; } = string.Empty;
        public string RefNo { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
    }

    public class VendorPayment
    {
        public int Id { get; set; }
        public int VendorId { get; set; }
        public DateTime Date { get; set; } = DateTime.UtcNow.Date;
        public decimal Amount { get; set; }
        public string Method { get; set; } = string.Empty;
        public string RefNo { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
    }
}
