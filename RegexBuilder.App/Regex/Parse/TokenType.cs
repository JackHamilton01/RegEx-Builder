namespace RegexBuilder.App.Regex.Parse
{
    public enum TokenType : byte
    {
        Literal,
        CharacterClass,
        Quantifier,
        Anchor,
        GroupStart,
        GroupEnd,
        Alternation,
        Escaped
    }
}
