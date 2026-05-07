using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace RegexBuilder.App.Pages
{
    public partial class RegexDropZone : IAsyncDisposable
    {
        // References to the JS module and the C# object
        private IJSObjectReference? module;
        private DotNetObjectReference<RegexDropZone>? objRef;

        private List<string> DroppedTokens = new();

        [Inject]
        public required IJSRuntime JS { get; set; }

        [JSInvokable]
        public void AddToken(string token)
        {
            DroppedTokens.Add(token);
            StateHasChanged(); // Essential for Blazor to re-render the list
        }

        private void RemoveToken(string token)
        {
            DroppedTokens.Remove(token);
            // No StateHasChanged needed here if triggered by a Blazor @onclick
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

        // This method handles memory cleanup automatically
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
