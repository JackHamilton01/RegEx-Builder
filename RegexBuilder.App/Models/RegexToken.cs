using RegexBuilder.App.Enums;

namespace RegexBuilder.App.Models
{
    public class RegexToken
    {
        public required string Name { get; init; }
        public required string Pattern { get; init; }
        public required string Description { get; init; }
        public required RegexCategory Category { get; init; }
    }
}
