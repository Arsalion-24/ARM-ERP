namespace ArmPos.Core.Config;

public enum EnvironmentMode { Sandbox, Production }
public enum SubmissionMode { Direct, CentralProxy }

public class ClientProfile
{
    public string BusinessName { get; set; } = string.Empty;
    public string NTNOrCNIC { get; set; } = string.Empty;
    public string Province { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string LogoPath { get; set; } = string.Empty;
}

public class PrinterSettings
{
    public string A4PrinterName { get; set; } = string.Empty;
    public string ThermalPrinterName { get; set; } = string.Empty;
    public int ThermalWidthMm { get; set; } = 80;
}

public class FbrSettings
{
    public string SandboxToken { get; set; } = string.Empty;
    public string ProductionToken { get; set; } = string.Empty;
}

public class CentralApiSettings
{
    public string BaseUrl { get; set; } = "http://69.197.142.138/cp";
}

public class DiApiSettings
{
    public string BaseUrl { get; set; } = "http://69.197.142.138/api";
}

public class HubSettings
{
    public string BaseUrl { get; set; } = "http://69.197.142.138/hub";
}

public class AppConfig
{
    public EnvironmentMode Mode { get; set; } = EnvironmentMode.Sandbox;
    public SubmissionMode Submission { get; set; } = SubmissionMode.Direct;
    public FbrSettings Fbr { get; set; } = new();
    public CentralApiSettings CentralApi { get; set; } = new();
    public DiApiSettings DiApi { get; set; } = new();
    public HubSettings Hub { get; set; } = new();
    public ClientProfile Client { get; set; } = new();
    public PrinterSettings Printers { get; set; } = new();
    public string TenantId { get; set; } = "default";
    public bool ApiEnabled { get; set; } = true;
    public bool IsSubClient { get; set; } = false;
    public string MainClientUrl { get; set; } = "http://localhost:7000";
    public int RelayPort { get; set; } = 7000;
    public bool UseRelayAuth { get; set; } = false;
    public string RelayApiKey { get; set; } = string.Empty;
    public string CurrentRole { get; set; } = "Admin";
}
