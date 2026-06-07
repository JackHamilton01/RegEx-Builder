using RegexBuilder.App.Regex.Parse;
using System.Net.Http.Json;

namespace RegexBuilder.App.Regex.Read
{
    public class RegexTokenReader : IRegexTokenReader
    {
        private readonly HttpClient httpClient;
        private List<RegexToken>? tokens;

        public RegexTokenReader(HttpClient httpClient)
        {
            this.httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        }

        private async Task Initialise()
        {
            tokens = await httpClient.GetFromJsonAsync<List<RegexToken>>("data/regex-tokens.json");
        }

        public async Task<RegexToken?> Find(string pattern)
        {
            if (tokens is null)
            {
                await Initialise();
            }

            return tokens?.FirstOrDefault(t => t.Pattern == pattern);
        }

        public async Task<IEnumerable<RegexToken>> GetAllTokens()
        {
            if (tokens is null)
            {
                await Initialise();
            }

            return tokens ?? new();
        }
    }
}
