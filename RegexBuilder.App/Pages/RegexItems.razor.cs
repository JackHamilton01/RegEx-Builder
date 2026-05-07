using RegexBuilder.App.Models;

namespace RegexBuilder.App.Pages
{
    public partial class RegexItems
    {
        private List<RegexToken> Tokens = new()
        {
            new RegexToken { Name = "Digit", Pattern = "\\d", Description = "Matches any number 0-9" },
            new RegexToken { Name = "Word", Pattern = "\\w", Description = "Matches letters and numbers" },
            new RegexToken { Name = "Whitespace", Pattern = "\\s", Description = "Matches spaces or tabs" },
            new RegexToken { Name = "Anything", Pattern = ".*", Description = "Matches any character" },
            new RegexToken { Name = "Email Part", Pattern = "[a-z0-9._%+-]+", Description = "Standard email characters" }
        };
    }
}
