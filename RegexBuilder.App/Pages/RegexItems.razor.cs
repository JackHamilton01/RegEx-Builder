using RegexBuilder.App.Enums;
using RegexBuilder.App.Models;

namespace RegexBuilder.App.Pages
{
    public partial class RegexItems
    {
        private List<RegexToken> Tokens = new()
        {
            // --- SHORTHAND ---
            new RegexToken { Name = "Digit", Pattern = "\\d", Category = RegexCategory.Shorthand, Description = "Matches any decimal digit" },
            new RegexToken { Name = "Non-Digit", Pattern = "\\D", Category = RegexCategory.Shorthand, Description = "Matches any character that is not a digit" },
            new RegexToken { Name = "Word Character", Pattern = "\\w", Category = RegexCategory.Shorthand, Description = "Matches letters, decimal digits, and underscores" },
            new RegexToken { Name = "Non-Word Character", Pattern = "\\W", Category = RegexCategory.Shorthand, Description = "Matches any character that is not a word character" },
            new RegexToken { Name = "Whitespace", Pattern = "\\s", Category = RegexCategory.Shorthand, Description = "Matches any white-space character (space, tab, newline)" },
            new RegexToken { Name = "Non-Whitespace", Pattern = "\\S", Category = RegexCategory.Shorthand, Description = "Matches any non-white-space character" },

            // --- ANCHOR ---
            new RegexToken { Name = "Start of String/Line", Pattern = "^", Category = RegexCategory.Anchor, Description = "Matches at the start of the string or line (if Multiline)" },
            new RegexToken { Name = "End of String/Line", Pattern = "$", Category = RegexCategory.Anchor, Description = "Matches at the end of the string or line (if Multiline)" },
            new RegexToken { Name = "Start of String Only", Pattern = "\\A", Category = RegexCategory.Anchor, Description = "Matches only at the very start of the string (ignores Multiline)" },
            new RegexToken { Name = "End of String Only (Z)", Pattern = "\\Z", Category = RegexCategory.Anchor, Description = "Matches at the end of the string or before \\n at the end" },
            new RegexToken { Name = "End of String Only (z)", Pattern = "\\z", Category = RegexCategory.Anchor, Description = "Matches only at the absolute end of the string" },
            new RegexToken { Name = "Word Boundary", Pattern = "\\b", Category = RegexCategory.Anchor, Description = "Matches on the boundary between a \\w and a \\W character" },
            new RegexToken { Name = "Non-Word Boundary", Pattern = "\\B", Category = RegexCategory.Anchor, Description = "Matches any position that is not a word boundary" },
            new RegexToken { Name = "Contiguous Match", Pattern = "\\G", Category = RegexCategory.Anchor, Description = "Matches where the previous match ended" },

            // --- UNICODE ---
            new RegexToken { Name = "Unicode Letter", Pattern = "\\p{L}", Category = RegexCategory.Unicode, Description = "Matches any letter from any language" },
            new RegexToken { Name = "Unicode Decimal Digit", Pattern = "\\p{Nd}", Category = RegexCategory.Unicode, Description = "Matches a character classified as a decimal digit" },
            new RegexToken { Name = "Unicode Currency", Pattern = "\\p{Sc}", Category = RegexCategory.Unicode, Description = "Matches any currency symbol" },
            new RegexToken { Name = "Unicode Punctuation", Pattern = "\\p{P}", Category = RegexCategory.Unicode, Description = "Matches any punctuation character" },
            new RegexToken { Name = "Unicode Separator", Pattern = "\\p{Z}", Category = RegexCategory.Unicode, Description = "Matches any separator (spaces, etc.)" },

            // --- GROUP ---
            new RegexToken { Name = "Non-Capturing Group", Pattern = "(?:...)", Category = RegexCategory.Group, Description = "Groups sub-expression without capturing for performance" },
            new RegexToken { Name = "Named Group", Pattern = "(?<name>...)", Category = RegexCategory.Group, Description = "Captures the match into a specifically named group" },
            new RegexToken { Name = "Positive Lookahead", Pattern = "(?=...)", Category = RegexCategory.Group, Description = "Asserts that the sub-expression matches ahead" },
            new RegexToken { Name = "Negative Lookahead", Pattern = "(?!...)", Category = RegexCategory.Group, Description = "Asserts that the sub-expression does NOT match ahead" },
            new RegexToken { Name = "Positive Lookbehind", Pattern = "(?<=...)", Category = RegexCategory.Group, Description = "Asserts that the sub-expression matches behind" },
            new RegexToken { Name = "Negative Lookbehind", Pattern = "(?<!...)", Category = RegexCategory.Group, Description = "Asserts that the sub-expression does NOT match behind" },

            // --- VALIDATION ---
            new RegexToken { Name = "Integer", Pattern = "^-?\\d+$", Category = RegexCategory.Validation, Description = "Matches a whole number, optional negative sign" },
            new RegexToken { Name = "Decimal", Pattern = "^-?\\d+(\\.\\d+)?$", Category = RegexCategory.Validation, Description = "Matches a decimal number" },
            new RegexToken { Name = "GUID", Pattern = "[({]?[0-9a-fA-F]{8}[-]?([0-9a-fA-F]{4}[-]?){3}[0-9a-fA-F]{12}[)}]?", Category = RegexCategory.Validation, Description = "Matches a standard Global Unique Identifier" },
            new RegexToken { Name = "IPv4 Address", Pattern = "\\b(?:(?:25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)\\.){3}(?:25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)\\b", Category = RegexCategory.Validation, Description = "Matches a valid IPv4 address" },
            new RegexToken { Name = "ISO Date", Pattern = "\\d{4}-\\d{2}-\\d{2}", Category = RegexCategory.Validation, Description = "Matches YYYY-MM-DD" },
            new RegexToken { Name = "Email Part", Pattern = "[a-z0-9._%+-]+", Category = RegexCategory.Validation, Description = "Matches valid characters for email segments" },
            new RegexToken { Name = "HTML Tag", Pattern = "<[^>]+>", Category = RegexCategory.Validation, Description = "Matches any standard HTML tag" }
        };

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