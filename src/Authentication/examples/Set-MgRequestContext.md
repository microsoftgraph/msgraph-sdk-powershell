### Example 1: Set Http client timeout in seconds
```powershell
PS C:\> Set-MgRequestContext -ClientTimeout 5

ClientTimeout                 : 00:00:05
RetryDelay                    : 3
MaxRetry                      : 2
RetriesTimeLimit              : 00:00:00
RetryUnprocessedMutationsOnly : False

```
Sets Http client timeout in seconds.

### Example 2: Set the maximum time in seconds allowed for request retries
```powershell
PS C:\> Set-MgRequestContext -RetriesTimeLimit 2

ClientTimeout                 : 00:00:05
RetryDelay                    : 3
MaxRetry                      : 2
RetriesTimeLimit              : 00:00:02
RetryUnprocessedMutationsOnly : False

```
Sets the maximum time in seconds allowed for request retries.

### Example 3: Set the maximum number of retries for a request
```powershell
PS C:\> Set-MgRequestContext -MaxRetry 2

ClientTimeout                 : 00:00:05
RetryDelay                    : 3
MaxRetry                      : 2
RetriesTimeLimit              : 00:00:02
RetryUnprocessedMutationsOnly : False

```
Sets the maximum number of retries for a request.

### Example 4: Set the waiting time in seconds before retrying a request
```powershell
PS C:\> Set-MgRequestContext -RetryDelay 3

ClientTimeout                 : 00:00:05
RetryDelay                    : 3
MaxRetry                      : 2
RetriesTimeLimit              : 00:00:02
RetryUnprocessedMutationsOnly : False

```
Sets the waiting time in seconds before retrying a request.

### Example 5: Stop retrying POST and PATCH requests the server may have processed
```powershell
PS C:\> Set-MgRequestContext -RetryUnprocessedMutationsOnly

ClientTimeout                 : 00:00:05
RetryDelay                    : 3
MaxRetry                      : 2
RetriesTimeLimit              : 00:00:02
RetryUnprocessedMutationsOnly : True

```
Retries POST and PATCH requests only after a 429 or 503 response, which indicate the request wasn't processed. A POST or PATCH that gets a 504 or another retryable response is returned without retrying, because the server may already have processed it. Other HTTP methods are retried as usual. Use `-RetryUnprocessedMutationsOnly:$false` to turn it off again.
