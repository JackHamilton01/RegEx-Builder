namespace RegexBuilder.App.Regex.Parse
{
    public interface IRegexParser
    {
        RegexNode ParsePattern(string pattern);
        RegexNode Parse(List<RegexToken> tokens);
    }
}