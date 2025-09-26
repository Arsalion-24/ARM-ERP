using System.Collections.Generic;
using ArmPos.Core.Models;

namespace ArmPos.App.Services
{
    public record ScenarioPreset(string Id, string Name, string SaleType, string Rate, string Uom, string HsCode);

    public static class ScenarioPresets
    {
        public static readonly List<ScenarioPreset> List = new()
        {
            new("SN001","Standard Rate to Registered","Goods at standard rate (default)","18%","Numbers, pieces, units","0101.2100"),
            new("SN002","Standard Rate to Unregistered","Goods at standard rate (default)","18%","Numbers, pieces, units","0101.2100"),
            new("SN005","Reduced Rate Goods (Eighth Schedule)","Goods at reduced rate","12%","Numbers, pieces, units","0101.2100"),
            new("SN006","Exempt Goods (Sixth Schedule)","Exempt","0%","Numbers, pieces, units","0101.2100"),
            new("SN007","Zero-Rated Goods (Fifth Schedule)","Zero-rated","0%","Numbers, pieces, units","0101.2100"),
            new("SN017","Services FED in ST Mode","Services (Fed in ST Mode)","See schedule","Bill of lading",""),
            new("SN028","Reduced to End Consumers","Goods at reduced rate","5%","Numbers, pieces, units",""),
        };

        public static void ApplyToInvoice(ScenarioPreset p, Invoice inv)
        {
            inv.ScenarioId = p.Id;
            foreach (var it in inv.Items)
            {
                if (!string.IsNullOrWhiteSpace(p.HsCode)) it.HSCode = p.HsCode;
                if (!string.IsNullOrWhiteSpace(p.Uom)) it.UOM = p.Uom;
                if (!string.IsNullOrWhiteSpace(p.Rate)) it.Rate = p.Rate;
                if (!string.IsNullOrWhiteSpace(p.SaleType)) it.SroItemSerialNo = string.Empty; // clear unless set later
            }
        }
    }
}
