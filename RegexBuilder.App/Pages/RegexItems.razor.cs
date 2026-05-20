using RegexBuilder.App.Enums;
using RegexBuilder.App.Models;
using RegexBuilder.App.Regex.Read;

namespace RegexBuilder.App.Pages
{
    public partial class RegexItems
    {
        private RegexTokens regexTokens;
        private List<RegexToken> Tokens;

        public RegexItems()
        {
            regexTokens = new();
            Tokens = new(regexTokens.GetAllTokens());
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