using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace RegexBuilder.App.Pages
{
    public partial class RegexDropZone : IAsyncDisposable
    {
        private IJSObjectReference? module;
        private DotNetObjectReference<RegexDropZone>? objRef;

        private List<string> DroppedTokens = new();

        [Inject]
        public required IJSRuntime JS { get; set; }

        [JSInvokable]
        public void AddToken(string token)
        {
            DroppedTokens.Add(token);
            StateHasChanged();
        }

        private void RemoveToken(string token)
        {
            DroppedTokens.Remove(token);
        }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                module = await JS.InvokeAsync<IJSObjectReference>("import", "./Pages/RegexDropZone.razor.js");
                objRef = DotNetObjectReference.Create(this);
                await module.InvokeVoidAsync("pageLoaded", objRef);
            }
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
