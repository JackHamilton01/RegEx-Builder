using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using RegexBuilder.App.Enums;
using RegexBuilder.App.Regex.Parse;
using RegexBuilder.App.Regex.Read;

namespace RegexBuilder.App.Pages
{
    public partial class Home(IRegexParser regexParser, IRegexTokenReader regexTokenReader) : IAsyncDisposable
    {
        private IJSObjectReference? module;
        private DotNetObjectReference<Home>? objRef;

        private List<RegexToken> tokens;

        [Inject]
        public required IJSRuntime JS { get; set; }

        private List<string> RegexTokens = new();

        private string regexInput = string.Empty;

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                module = await JS.InvokeAsync<IJSObjectReference>("import", "./Pages/Home.razor.js");
                objRef = DotNetObjectReference.Create(this);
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

        private async Task HandleRegexChange()
        {
            RegexTokens = new List<string>();

            if (string.IsNullOrWhiteSpace(regexInput))
            {
                return;
            }

            RegexNode rootNode = regexParser.ParsePattern(regexInput);
            RegexTokens = FlattenNodesForUI(rootNode);
        }

        private List<string> FlattenNodesForUI(RegexNode node)
        {
            List<string> flatList = new List<string>();

            switch (node.Type)
            {
                case NodeType.Group:
                    flatList.Add(node.Value);
                    foreach (RegexNode child in node.Children)
                    {
                        flatList.AddRange(FlattenNodesForUI(child));
                    }
                    flatList.Add(")");

                    break;
                case NodeType.Sequence:
                    flatList.AddRange(node.Children.Select(x => x.Value));
                    break;
                case NodeType.Quantified:
                    flatList.AddRange(FlattenNodesForUI(node.Children.First()));
                    flatList.Add(node.Value);
                    break;
                default:
                    flatList.Add(node.Value);
                    break;
            }

            return flatList;
        }

        protected override async Task OnInitializedAsync()
        {
            this.tokens = new(await regexTokenReader.GetAllTokens());

            await base.OnInitializedAsync();
        }

        private string GetCategoryColor(RegexCategory category) => category switch
        {
            RegexCategory.Shorthand => "border-primary",
            RegexCategory.Anchor => "border-success",
            RegexCategory.Unicode => "border-warning",
            RegexCategory.Group => "border-info",
            RegexCategory.Validation => "border-danger",
            _ => "border-secondary"
        };

        private string GetCategoryBg(RegexCategory category) => category switch
        {
            RegexCategory.Shorthand => "bg-primary",
            RegexCategory.Anchor => "bg-success",
            RegexCategory.Unicode => "bg-warning",
            RegexCategory.Group => "bg-info",
            RegexCategory.Validation => "bg-danger",
            _ => "bg-secondary"
        };
    }
}
