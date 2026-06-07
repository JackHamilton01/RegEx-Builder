using RegexBuilder.App.Enums;
using System.Text.Json.Serialization;

namespace RegexBuilder.App.Regex.Parse
{
    public class RegexToken
    {
        public TokenType Type { get; set; }
        public string Value { get; set; }

        public string Name { get; init; }
        public string Pattern { get; init; }
        public string Description { get; init; }

        // Allow for JQuery to serialize the enum as a string instead of an int
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public RegexCategory Category { get; set; }
    }
}
