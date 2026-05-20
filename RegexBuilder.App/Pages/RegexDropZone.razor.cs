using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using RegexBuilder.App.Models;
using RegexBuilder.App.Regex.Read;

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
        public void AddToken(string token)
        {
            try
            {
                //RegexTokens.Add(token);
                ParseRegex parseRegex = new();
                RegexTokens.AddRange(parseRegex.ParseInput("^(?=.{1,64}@)[A-Za-z0-9_-]+(\\.[A-Za-z0-9_-]+)*@[^-][A-Za-z0-9-]+(\\.[A-Za-z0-9-]+)*(\\.[A-Za-z]{2,})$").Select(t => t.Pattern));

                StateHasChanged();
            }
            catch (Exception ex)
            {

                throw;
            }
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

        private string GetCategoryClass(string regexToken)
        {
            if (string.IsNullOrEmpty(regexToken))
            {
                return "token-shorthand";
            }

            if (regexToken.StartsWith("\\p")) return "token-unicode";
            if (regexToken.StartsWith("^") || regexToken.StartsWith("$") || regexToken.StartsWith("\\b")) return "token-anchor";
            if (regexToken.StartsWith("(?:") || regexToken.StartsWith("(?<")) return "token-group";

            if (regexToken.Length > 5)
            {
                return "token-validation";
            }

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
