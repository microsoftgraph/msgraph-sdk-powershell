using System.Text.RegularExpressions;

namespace WrapperGenerator.Tests;

internal static class ProfileName
{
    // Directive expectations describe the shared name; exports add only the selected profile.
    public static string For(string stableName, string profile) =>
        profile == "beta" ? Regex.Replace(stableName, "Mg(?!Beta)", "MgBeta") : stableName;
}
