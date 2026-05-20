namespace RegexBuilder.App.Enums
{
    public enum ParserState
    {
        /// <summary>
        /// The default state. Parsing standard literal characters, metacharacters (\d, ., +), 
        /// or capturing groups.
        /// </summary>
        Normal,

        /// <summary>
        /// Inside a character class or bracket expression like [a-z] or [^1-9].
        /// Metacharacters behave differently here (e.g., '.' is a literal dot).
        /// </summary>
        CharacterClass,

        /// <summary>
        /// Inside a quantifier group like {1,3}. 
        /// Used to parse the minimum, maximum, and comma separators.
        /// </summary>
        Quantifier,

        /// <summary>
        /// Inside a group modifier/assertion construct after a '(' and '?', 
        /// such as (?:...), (?=...), (?!...), or (?<name>...).
        /// </summary>
        GroupModifier,

        /// <summary>
        /// Inside an inline comment like (?#this is a comment). 
        /// Everything is ignored until the closing ')'.
        /// </summary>
        Comment
    }
}
