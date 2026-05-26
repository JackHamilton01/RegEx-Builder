using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using RegexBuilder.App.Models;
using RegexBuilder.App.Regex.Parse;
using RegexBuilder.App.Regex.Read;
using System.Text.Json;

namespace RegexBuilder.App.Pages
{
    public partial class RegexDropZone : IAsyncDisposable
    {
        private IJSObjectReference? module;
        private DotNetObjectReference<RegexDropZone>? objRef;

        [Inject]
        public required IJSRuntime JS { get; set; }

        private List<string> RegexTokens= new();

        private string regexInput = string.Empty;

        private RegexTokens regexTokens = new();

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
                RegexTokens.Add(token);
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

        private void HandleRegexChange()
        {
            RegexTokens = new List<string>();

            if (string.IsNullOrWhiteSpace(regexInput))
            {
                return;
            }

            try
            {
                RegexNode rootNode = RegexParser.ParsePattern(regexInput);
                RegexTokens = FlattenNodesForUI(rootNode);
            }
            catch (Exception ex)
            {
                RegexTokens.Add($"{{\"error\": true, \"message\": \"{ex.Message}\"}}");
            }
        }

        private List<string> FlattenNodesForUI(RegexNode node)
        {
            List<string> flatList = new List<string>();

            if (node.Type == NodeType.Sequence)
            {
                foreach (RegexNode child in node.Children)
                {
                    flatList.AddRange(FlattenNodesForUI(child));
                }
            }
            else if (node.Type == NodeType.Quantified)
            {
                flatList.AddRange(FlattenNodesForUI(node.Children[0]));
                flatList.Add(node.Value);
            }
            else if (node.Type == NodeType.Group)
            {
                flatList.Add(node.Value);

                foreach (RegexNode child in node.Children)
                {
                    flatList.AddRange(FlattenNodesForUI(child));
                }

                flatList.Add(")");
            }
            else
            {
                flatList.Add(node.Value);
            }

            return flatList;
        }
    }
}
