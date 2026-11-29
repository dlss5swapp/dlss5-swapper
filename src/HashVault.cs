using System.Security.Cryptography;

namespace DlssSwapperCli;

public static class HashVault
{
    public static string Sha256File(string path) =>
        Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path))).ToLowerInvariant();
}
