namespace ArmPos.Fbr;

public static class ErrorMap
{
    static readonly Dictionary<string,string> Map = new()
    {
        ["0001"] = "Seller not registered for sales tax; provide valid seller NTN/registration.",
        ["0002"] = "Buyer Registration No (NTN/CNIC) format invalid.",
        ["0003"] = "Invalid invoice type.",
        ["0005"] = "Date must be in YYYY-MM-DD format.",
        ["0010"] = "Buyer name is mandatory.",
        ["0013"] = "Sale type is required.",
        ["0019"] = "HS Code missing or invalid.",
        ["0020"] = "Rate is required.",
        ["0021"] = "Value of Sales Excl. ST is required.",
        ["0023"] = "Sales Tax is required.",
        ["0024"] = "Sales Tax withheld is required where applicable.",
        ["0042"] = "Invoice date cannot be empty.",
        ["0044"] = "HS Code cannot be empty.",
        ["0046"] = "Provided rate is not correct for selected sale type.",
        ["0052"] = "HS Code does not match selected sale type.",
        ["0071"] = "Invalid Buyer NTN.",
        ["0099"] = "Provided UoM is not allowed for the HS code.",
        ["0104"] = "Sales tax does not match calculated amount.",
    };
    public static string Describe(string code) => Map.TryGetValue(code, out var d) ? d : (string.IsNullOrWhiteSpace(code)?"Unknown error":"Code "+code+": see FBR Error Guide");
}
