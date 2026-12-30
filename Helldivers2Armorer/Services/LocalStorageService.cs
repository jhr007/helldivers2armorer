using Microsoft.JSInterop;

namespace Helldivers2Armorer.Services;

// Browsers throw on localStorage access when site data is blocked or the quota is full;
// preferences then just don't persist, rather than taking the page down.
public class LocalStorageService(IJSRuntime js, ILogger<LocalStorageService> logger)
{
    public async Task<string?> GetAsync(string key)
    {
        try
        {
            return await js.InvokeAsync<string?>("localStorage.getItem", key);
        }
        catch (JSException ex)
        {
            logger.LogWarning(ex, "Could not read {Key} from localStorage", key);
            return null;
        }
    }

    public async Task SetAsync(string key, string value)
    {
        try
        {
            await js.InvokeVoidAsync("localStorage.setItem", key, value);
        }
        catch (JSException ex)
        {
            logger.LogWarning(ex, "Could not write {Key} to localStorage", key);
        }
    }
}
