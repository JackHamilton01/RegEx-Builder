using RegexBuilder.App.Regex.Parse;

namespace RegexBuilder.App.Regex.Read
{
    public interface IRegexTokenReader
    {
        Task<RegexToken?> Find(string pattern);
        Task<IEnumerable<RegexToken>> GetAllTokens();
    }
}