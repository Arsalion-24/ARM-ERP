using System.Collections.Generic;

namespace ArmPos.Core.Models;

public class Invoice
{
    public string InvoiceType { get; set; } = "Sale Invoice";
    public DateTime InvoiceDate { get; set; } = DateTime.UtcNow.Date;
    public string SellerNTNCNIC { get; set; } = string.Empty;
    public string SellerBusinessName { get; set; } = string.Empty;
    public string SellerProvince { get; set; } = string.Empty;
    public string SellerAddress { get; set; } = string.Empty;
    public string BuyerNTNCNIC { get; set; } = string.Empty;
    public string BuyerBusinessName { get; set; } = string.Empty;
    public string BuyerProvince { get; set; } = string.Empty;
    public string BuyerAddress { get; set; } = string.Empty;
    public string BuyerRegistrationType { get; set; } = string.Empty;
    public string InvoiceRefNo { get; set; } = string.Empty;
    public string ScenarioId { get; set; } = string.Empty;
    public List<InvoiceItem> Items { get; set; } = new();
}

public class InvoiceItem
{
    public string HSCode { get; set; } = string.Empty;
    public string ProductDescription { get; set; } = string.Empty;
    public string Rate { get; set; } = string.Empty;
    public string UOM { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public decimal TotalValues { get; set; }
    public decimal ValueSalesExcludingST { get; set; }
    public decimal FixedNotifiedValueOrRetailPrice { get; set; }
    public decimal SalesTaxApplicable { get; set; }
    public decimal SalesTaxWithheldAtSource { get; set; }
    public decimal ExtraTax { get; set; }
    public decimal FurtherTax { get; set; }
    public string SroScheduleNo { get; set; } = string.Empty;
    public decimal FedPayable { get; set; }
    public decimal Discount { get; set; }
    public string SaleType { get; set; } = string.Empty;
    public string SroItemSerialNo { get; set; } = string.Empty;
}
