namespace RegexBuilder.App.Regex.Parse
{
    public enum NodeType
    {
        Literal,
        CharacterClass,
        Anchor,
        Group,
        Sequence,
        Alternation,
        Quantified
    }
}
