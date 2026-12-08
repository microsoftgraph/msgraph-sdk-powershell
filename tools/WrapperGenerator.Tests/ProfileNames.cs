using System.Text.RegularExpressions;

namespace WrapperGenerator.Tests;

internal static class ProfileNames
{
    public static string For(string value, string profile) =>
        profile == "beta" ? Regex.Replace(value, "Mg(?!Beta|CommandMetadata)", "MgBeta") : value;
}
