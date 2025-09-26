using ArmPos.Core.Config;

namespace ArmPos.Fbr;

public static class FbrEndpoints
{
    public static string PostInvoice(EnvironmentMode mode) => mode == EnvironmentMode.Sandbox ? "https://gw.fbr.gov.pk/di_data/v1/di/postinvoicedata_sb" : "https://gw.fbr.gov.pk/di_data/v1/di/postinvoicedata";
    public static string ValidateInvoice(EnvironmentMode mode) => mode == EnvironmentMode.Sandbox ? "https://gw.fbr.gov.pk/di_data/v1/di/validateinvoicedata_sb" : "https://gw.fbr.gov.pk/di_data/v1/di/validateinvoicedata";
    public static string Provinces => "https://gw.fbr.gov.pk/pdi/v1/provinces";
    public static string DocType => "https://gw.fbr.gov.pk/pdi/v1/doctypecode";
    public static string ItemCode => "https://gw.fbr.gov.pk/pdi/v1/itemdesccode";
    public static string SroItem => "https://gw.fbr.gov.pk/pdi/v1/sroitemcode";
    public static string TransType => "https://gw.fbr.gov.pk/pdi/v1/transtypecode";
    public static string Uom => "https://gw.fbr.gov.pk/pdi/v1/uom";
    public static string SroSchedule(string rateId, string date, string originationSupplierCsv) => $"https://gw.fbr.gov.pk/pdi/v1/SroSchedule?rate_id={Uri.EscapeDataString(rateId)}&date={Uri.EscapeDataString(date)}&origination_supplier_csv={Uri.EscapeDataString(originationSupplierCsv)}";
    public static string SaleTypeToRate(string date, string transTypeId, string originationSupplier) => $"https://gw.fbr.gov.pk/pdi/v2/SaleTypeToRate?date={Uri.EscapeDataString(date)}&transTypeId={Uri.EscapeDataString(transTypeId)}&originationSupplier={Uri.EscapeDataString(originationSupplier)}";
    public static string HsUom(string hsCode, string annexureId) => $"https://gw.fbr.gov.pk/pdi/v2/HS_UOM?hs_code={Uri.EscapeDataString(hsCode)}&annexure_id={Uri.EscapeDataString(annexureId)}";
    public static string SroItemV2(string date, string sroId) => $"https://gw.fbr.gov.pk/pdi/v2/SROItem?date={Uri.EscapeDataString(date)}&sro_id={Uri.EscapeDataString(sroId)}";
}
