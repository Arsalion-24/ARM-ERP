using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using ArmPos.Core.Config;

namespace ArmPos.Core.Security
{
    public static class TokenVault
    {
        static string BaseDir => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "ARM", "POS");
        static string VaultPath => Path.Combine(BaseDir, "tokens.dat");

        static byte[] Protect(byte[] data) => ProtectedData.Protect(data, null, DataProtectionScope.LocalMachine);
        static byte[] Unprotect(byte[] data) => ProtectedData.Unprotect(data, null, DataProtectionScope.LocalMachine);

        public static void Save(AppConfig cfg)
        {
            Directory.CreateDirectory(BaseDir);
            var sb = new StringBuilder();
            sb.AppendLine(Convert.ToBase64String(Protect(Encoding.UTF8.GetBytes(cfg.Fbr.SandboxToken ?? string.Empty))));
            sb.AppendLine(Convert.ToBase64String(Protect(Encoding.UTF8.GetBytes(cfg.Fbr.ProductionToken ?? string.Empty))));
            File.WriteAllText(VaultPath, sb.ToString(), Encoding.UTF8);
            // wipe plaintext fields in config
            cfg.Fbr.SandboxToken = string.Empty;
            cfg.Fbr.ProductionToken = string.Empty;
        }

        public static (string sandbox, string production) Load()
        {
            try
            {
                if (!File.Exists(VaultPath)) return (string.Empty, string.Empty);
                var lines = File.ReadAllLines(VaultPath);
                var s = lines.Length>0 ? Encoding.UTF8.GetString(Unprotect(Convert.FromBase64String(lines[0]))) : string.Empty;
                var p = lines.Length>1 ? Encoding.UTF8.GetString(Unprotect(Convert.FromBase64String(lines[1]))) : string.Empty;
                return (s, p);
            }
            catch { return (string.Empty, string.Empty); }
        }

        public static string GetToken(AppConfig cfg)
        {
            // Prefer vault; fallback to config if present (legacy)
            var (s, p) = Load();
            var mode = cfg.Mode;
            var token = mode == EnvironmentMode.Sandbox ? (string.IsNullOrWhiteSpace(s)? cfg.Fbr.SandboxToken : s)
                                                        : (string.IsNullOrWhiteSpace(p)? cfg.Fbr.ProductionToken : p);
            return token ?? string.Empty;
        }
    }
}
