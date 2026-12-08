namespace WrapperGenerator;

internal static class GeneratorConstants
{
    public static string NounPrefix(string apiVersion) => apiVersion.ToLowerInvariant() switch
    {
        "v1.0" => "Mg",
        "beta" => "MgBeta",
        _ => throw new System.ArgumentException("API version must be v1.0 or beta.", nameof(apiVersion)),
    };
}
