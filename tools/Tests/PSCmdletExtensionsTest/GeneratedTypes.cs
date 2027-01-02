// Stand-ins for the types that PSCmdletExtensions.cs gets from a generated module.
namespace NamespacePrefixPlaceholder.PowerShell.Models
{
    internal interface IMicrosoftGraphODataErrorsMainError { }
}

namespace NamespacePrefixPlaceholder.PowerShell
{
    using NamespacePrefixPlaceholder.PowerShell.Models;

    internal static class HttpMessageLogFormatter
    {
        internal static Task<string> GetErrorLogAsync(HttpResponseMessage response, IMicrosoftGraphODataErrorsMainError odataError) => Task.FromResult(string.Empty);
    }
}
