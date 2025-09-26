using System.IO;   // for Path, File
using ArmPos.Core.Config;
using ArmPos.Core.Models;

namespace ArmPos.Printing;

public class PrintService
{
    readonly AppConfig _cfg;
    readonly string _templatesDir;
    public PrintService(AppConfig cfg, string templatesDir){ _cfg=cfg; _templatesDir=templatesDir; }
    public string RenderA4Html(Invoice inv, string qrPayload)
    {
        var path = Path.Combine(_templatesDir, "a4-invoice.html");
        var html = File.ReadAllText(path);
        return TemplateRenderer.RenderA4(html, inv, _cfg, qrPayload);
    }
}
