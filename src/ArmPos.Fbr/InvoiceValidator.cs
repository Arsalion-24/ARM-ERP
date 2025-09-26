using System;
using System.Collections.Generic;
using System.Linq;
using ArmPos.Core.Config;
using ArmPos.Core.Models;

namespace ArmPos.Fbr
{
    public static class InvoiceValidator
    {
        public static List<string> Validate(AppConfig cfg, Invoice inv)
        {
            var errs = new List<string>();
            if (string.IsNullOrWhiteSpace(inv.InvoiceType)) errs.Add("InvoiceType is required.");
            if (inv.InvoiceDate.Date > DateTime.UtcNow.Date) errs.Add("InvoiceDate cannot be in the future.");

            if (string.IsNullOrWhiteSpace(inv.SellerBusinessName)) errs.Add("SellerBusinessName is required.");
            if (string.IsNullOrWhiteSpace(inv.SellerNTNCNIC)) errs.Add("SellerNTNCNIC is required.");
            if (string.IsNullOrWhiteSpace(inv.SellerProvince)) errs.Add("SellerProvince is required.");
            if (string.IsNullOrWhiteSpace(inv.SellerAddress)) errs.Add("SellerAddress is required.");

            if (string.IsNullOrWhiteSpace(inv.BuyerBusinessName)) errs.Add("BuyerBusinessName is required.");
            if (string.IsNullOrWhiteSpace(inv.BuyerProvince)) errs.Add("BuyerProvince is required.");
            if (string.IsNullOrWhiteSpace(inv.BuyerAddress)) errs.Add("BuyerAddress is required.");
            if (string.IsNullOrWhiteSpace(inv.BuyerRegistrationType)) errs.Add("BuyerRegistrationType is required.");
            else if (inv.BuyerRegistrationType.Equals("Registered", StringComparison.OrdinalIgnoreCase) && string.IsNullOrWhiteSpace(inv.BuyerNTNCNIC))
                errs.Add("BuyerNTNCNIC is required when BuyerRegistrationType is Registered.");

            if (cfg.Mode == EnvironmentMode.Sandbox && string.IsNullOrWhiteSpace(inv.ScenarioId))
                errs.Add("ScenarioId is required in Sandbox.");

            if (inv.Items == null || inv.Items.Count == 0) errs.Add("At least one item is required.");
            else
            {
                int idx = 1;
                foreach (var it in inv.Items)
                {
                    if (string.IsNullOrWhiteSpace(it.HSCode)) errs.Add($"Item {idx}: HSCode is required.");
                    if (string.IsNullOrWhiteSpace(it.ProductDescription)) errs.Add($"Item {idx}: ProductDescription is required.");
                    if (string.IsNullOrWhiteSpace(it.UOM)) errs.Add($"Item {idx}: UOM is required.");
                    if (string.IsNullOrWhiteSpace(it.Rate)) errs.Add($"Item {idx}: Rate is required (e.g., '18%').");
                    if (it.Quantity <= 0) errs.Add($"Item {idx}: Quantity must be > 0.");
                    if (it.ValueSalesExcludingST < 0) errs.Add($"Item {idx}: ValueSalesExcludingST must be >= 0.");
                    if (it.SalesTaxApplicable < 0) errs.Add($"Item {idx}: SalesTaxApplicable must be >= 0.");
                    idx++;
                }
            }

            return errs;
        }
    }
}
