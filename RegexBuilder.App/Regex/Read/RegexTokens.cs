using RegexBuilder.App.Enums;
using RegexBuilder.App.Models;

namespace RegexBuilder.App.Regex.Read
{
    public class RegexTokens
    {
        public List<RegexToken> Tokens = new()
    {
        // --- BASIC CHARACTERS ---
        new RegexToken { Name = "Literal Text", Pattern = "abc", Category = RegexCategory.Basic, Description = "Matches the exact sequence of characters provided." },
        new RegexToken { Name = "Any Character", Pattern = ".", Category = RegexCategory.Basic, Description = "Matches any single character except a line break." },
        new RegexToken { Name = "Custom Set", Pattern = "[abc]", Category = RegexCategory.Basic, Description = "Matches any single character found inside the brackets." },
        new RegexToken { Name = "Custom Range", Pattern = "[a-z]", Category = RegexCategory.Basic, Description = "Matches any single character within the specified alphabetical or numeric range." },
        new RegexToken { Name = "Negated Set", Pattern = "[^abc]", Category = RegexCategory.Basic, Description = "Matches any single character that is NOT inside the brackets." },

        // --- SHORTHAND ---
        new RegexToken { Name = "Digit", Pattern = "\\d", Category = RegexCategory.Shorthand, Description = "Matches any single number (0-9)." },
        new RegexToken { Name = "Non-Digit", Pattern = "\\D", Category = RegexCategory.Shorthand, Description = "Matches any character that is not a number." },
        new RegexToken { Name = "Word Character", Pattern = "\\w", Category = RegexCategory.Shorthand, Description = "Matches any letter, number, or underscore." },
        new RegexToken { Name = "Whitespace", Pattern = "\\s", Category = RegexCategory.Shorthand, Description = "Matches spaces, tabs, and line breaks." },

        // --- ANCHORS ---
        new RegexToken { Name = "Start of Line", Pattern = "^", Category = RegexCategory.Anchor, Description = "Asserts the position at the very beginning of a string or line." },
        new RegexToken { Name = "End of Line", Pattern = "$", Category = RegexCategory.Anchor, Description = "Asserts the position at the very end of a string or line." },
        new RegexToken { Name = "Word Boundary", Pattern = "\\b", Category = RegexCategory.Anchor, Description = "Matches the hidden position between a word character and a non-word character." },

        // --- UNICODE ---
        new RegexToken { Name = "Unicode Letter", Pattern = "\\p{L}", Category = RegexCategory.Unicode, Description = "Matches any letter from any language or script." },
        new RegexToken { Name = "Unicode Number", Pattern = "\\p{N}", Category = RegexCategory.Unicode, Description = "Matches any kind of numeric character from any language." },

        // --- LOGIC ---
        new RegexToken { Name = "OR", Pattern = "|", Category = RegexCategory.Logic, Description = "Matches the expression either on its left or its right side." }
    };

        public IEnumerable<RegexToken> GetAllTokens() => Tokens;

        public RegexToken? Find(string pattern)
        {
            return Tokens.FirstOrDefault(t => t.Pattern == pattern);
        }
    }
}
