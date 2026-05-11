using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace RegexBuilder.App.Pages
{
    public partial class RegexDropZone : IAsyncDisposable
    {
        private IJSObjectReference? module;
        private DotNetObjectReference<RegexDropZone>? objRef;

        [Inject]
        public required IJSRuntime JS { get; set; }

        private List<string> RegexTokens= new();

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                module = await JS.InvokeAsync<IJSObjectReference>("import", "./Pages/RegexDropZone.razor.js");
                objRef = DotNetObjectReference.Create(this);
                await module.InvokeVoidAsync("pageLoaded", objRef);
            }
        }


        [JSInvokable]
        public async Task AddToken(string token)
        {
            RegexTokens.Add(token);
            StateHasChanged();
        }

        [JSInvokable]
        public void UpdateFullOrder(List<string> newOrder)
        {
            RegexTokens = newOrder;
            StateHasChanged();
        }

        private void RemoveToken(string token)
        {
            RegexTokens.Remove(token);
        }

        private async Task CopyResultToClipboard()
        {
            var pattern = string.Join(string.Empty, RegexTokens);
            if (!string.IsNullOrEmpty(pattern))
            {
                await JS.InvokeVoidAsync("copyToClipboard", pattern);
            }
        }

        private string GetCategoryClass(string pattern)
        {
            // You can expand this logic or move it to a Service
            if (pattern.StartsWith("\\p")) return "token-unicode";
            if (pattern.StartsWith("^") || pattern.StartsWith("$") || pattern.StartsWith("\\b")) return "token-anchor";
            if (pattern.StartsWith("(?:") || pattern.StartsWith("(?<")) return "token-group";
            if (pattern.Length > 5) return "token-validation"; // Broad guess for long patterns
            return "token-shorthand";
        }

        public async ValueTask DisposeAsync()
        {
            if (module is not null)
            {
                await module.DisposeAsync();
            }
            objRef?.Dispose();
        }
    }
}
