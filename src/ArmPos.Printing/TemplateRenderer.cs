using System;
using System.IO;                        // for MemoryStream
using System.Linq;                      // for Sum() on List<>
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using System.Drawing;
using System.Drawing.Imaging;
using QRCoder;
using ArmPos.Core.Config;
using ArmPos.Core.Models;

namespace ArmPos.Printing;

public static class TemplateRenderer
{
    static string ReplaceTokens(string template, Dictionary<string,string> map)
    {
        foreach (var kv in map) template = template.Replace("{{"+kv.Key+"}}", kv.Value);
        return template;
    }

    static string RenderItems(string templateRow, IEnumerable<InvoiceItem> items)
    {
        var sb = new StringBuilder();
        int i = 1;
        foreach (var it in items)
        {
            var row = templateRow
                .Replace("{{Index}}", i.ToString())
                .Replace("{{HSCode}}", it.HSCode)
                .Replace("{{ProductDescription}}", it.ProductDescription)
                .Replace("{{UOM}}", it.UOM)
                .Replace("{{Quantity}}", it.Quantity.ToString("0.####"))
                .Replace("{{ValueSalesExcludingST}}", it.ValueSalesExcludingST.ToString("0.00"))
                .Replace("{{SalesTaxApplicable}}", it.SalesTaxApplicable.ToString("0.00"))
                .Replace("{{SalesTaxWithheldAtSource}}", it.SalesTaxWithheldAtSource.ToString("0.00"))
                .Replace("{{FEDPayable}}", it.FedPayable.ToString("0.00"))
                .Replace("{{Discount}}", it.Discount.ToString("0.00"))
                .Replace("{{LineTotal}}", it.TotalValues.ToString("0.00"));
            sb.AppendLine(row);
            i++;
        }
        return sb.ToString();
    }

    static string BuildQrDataUri(string payload)
    {
        using var gen = new QRCodeGenerator();
        var data = gen.CreateQrCode(payload, QRCodeGenerator.ECCLevel.M, true);
        var code = new QRCode(data);
        using var bmp = code.GetGraphic(8, Color.Black, Color.White, true);
        using var ms = new MemoryStream();
        bmp.Save(ms, ImageFormat.Png);
        var b64 = Convert.ToBase64String(ms.ToArray());
        return $"data:image/png;base64,{b64}";
    }

    public static string RenderA4(string templateHtml, Invoice inv, AppConfig cfg, string qrPayload)
    {
        var body = templateHtml;
        var itemsBlockMatch = Regex.Match(body, @"{{#Items}}(.*){{/Items}}", RegexOptions.Singleline);
        if (itemsBlockMatch.Success)
        {
            var rowTemplate = itemsBlockMatch.Groups[1].Value;
            var rows = RenderItems(rowTemplate, inv.Items);
            body = body.Replace(itemsBlockMatch.Value, rows);
        }
        var totals = new Dictionary<string,decimal>();
        totals["SubtotalExclST"] = inv.Items.Sum(x=>x.ValueSalesExcludingST);
        totals["TotalSalesTax"] = inv.Items.Sum(x=>x.SalesTaxApplicable);
        totals["TotalSTWithheld"] = inv.Items.Sum(x=>x.SalesTaxWithheldAtSource);
        totals["TotalFED"] = inv.Items.Sum(x=>x.FedPayable);
        totals["TotalDiscount"] = inv.Items.Sum(x=>x.Discount);
        totals["GrandTotal"] = inv.Items.Sum(x=>x.TotalValues);
        var map = new Dictionary<string,string>
        {
            ["InvoiceNumber"] = inv.InvoiceRefNo,
            ["InvoiceDate"] = inv.InvoiceDate.ToString("yyyy-MM-dd"),
            ["Environment"] = cfg.Mode.ToString(),
            ["SellerBusinessName"] = inv.SellerBusinessName,
            ["SellerNTNCNIC"] = inv.SellerNTNCNIC,
            ["SellerProvince"] = inv.SellerProvince,
            ["SellerAddress"] = inv.SellerAddress,
            ["BuyerBusinessName"] = inv.BuyerBusinessName,
            ["BuyerNTNCNIC"] = inv.BuyerNTNCNIC,
            ["BuyerProvince"] = inv.BuyerProvince,
            ["BuyerAddress"] = inv.BuyerAddress,
            ["BuyerRegistrationType"] = inv.BuyerRegistrationType,
            ["InvoiceType"] = inv.InvoiceType,
            ["InvoiceRefNo"] = inv.InvoiceRefNo,
            ["BusinessTagline"] = cfg.Client.BusinessName,
            ["FooterAdText"] = string.IsNullOrWhiteSpace(qrPayload) ? "This invoice could not be verified through FBR" : "Thank you",
            ["SubtotalExclST"] = totals["SubtotalExclST"].ToString("0.00"),
            ["TotalSalesTax"] = totals["TotalSalesTax"].ToString("0.00"),
            ["TotalSTWithheld"] = totals["TotalSTWithheld"].ToString("0.00"),
            ["TotalFED"] = totals["TotalFED"].ToString("0.00"),
            ["TotalDiscount"] = totals["TotalDiscount"].ToString("0.00"),
            ["GrandTotal"] = totals["GrandTotal"].ToString("0.00")
        };
        body = ReplaceTokens(body, map);
        if (string.IsNullOrWhiteSpace(qrPayload))
        {
            body = Regex.Replace(body, @"<div class=\"qr\">.*?</div>", "", RegexOptions.Singleline);
            body = Regex.Replace(body, @"<div class=\"note\">.*?</div>", "", RegexOptions.Singleline);
            body = Regex.Replace(body, @"<img[^>]*fbr-di-logo\.png[^>]*>", "", RegexOptions.IgnoreCase);
            body = body.Replace("{{QR}}", "");
        }
        else
        {
            var qr = BuildQrDataUri(qrPayload);
            body = body.Replace("{{QR}}", $"<img src=\"{qr}\" style=\"width:1in;height:1in;\"/>");
        }
        return body;
    }
}
