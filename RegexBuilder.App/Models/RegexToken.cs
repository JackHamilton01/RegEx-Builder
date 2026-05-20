using RegexBuilder.App.Enums;
using System.Text.Json.Serialization;

namespace RegexBuilder.App.Models
{
    public class RegexToken
    {
        public required string Name { get; init; }
        public required string Pattern { get; init; }
        public required string Description { get; init; }

        // Allow for JQuery to serialize the enum as a string instead of an int
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public RegexCategory Category { get; set; }
    }
}
