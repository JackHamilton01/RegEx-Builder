namespace RegexBuilder.App.Regex.Parse
{
    public class RegexTokenizer
    {
        public static List<RegexToken> Tokenize(string pattern)
        {
            var tokens = new List<RegexToken>();
            int i = 0;

            while (i < pattern.Length)
            {
                char c = pattern[i];

                if (c == '\\')
                {
                    if (i + 1 < pattern.Length)
                    {
                        tokens.Add(new RegexToken { Type = TokenType.Escaped, Value = pattern.Substring(i, 2) });
                        i += 2;
                    }
                    else
                    {
                        tokens.Add(new RegexToken { Type = TokenType.Literal, Value = "\\" });
                        i++;
                    }
                    continue;
                }

                if (c == '[')
                {
                    int start = i;
                    i++;
                    if (i < pattern.Length && (pattern[i] == ']' || pattern[i] == '^')) i++;

                    while (i < pattern.Length && pattern[i] != ']')
                    {
                        if (pattern[i] == '\\') i++;
                        i++;
                    }

                    if (i < pattern.Length) i++;

                    tokens.Add(new RegexToken { Type = TokenType.CharacterClass, Value = pattern.Substring(start, i - start) });
                    continue;
                }

                if (c == '*' || c == '+' || c == '?')
                {
                    tokens.Add(new RegexToken { Type = TokenType.Quantifier, Value = c.ToString() });
                    i++;
                    continue;
                }
                if (c == '{')
                {
                    int start = i;
                    while (i < pattern.Length && pattern[i] != '}') i++;
                    if (i < pattern.Length) i++;

                    tokens.Add(new RegexToken { Type = TokenType.Quantifier, Value = pattern.Substring(start, i - start) });
                    continue;
                }

                if (c == '(')
                {
                    int length = 1;
                    if (i + 2 < pattern.Length && pattern[i + 1] == '?')
                    {
                        if (pattern[i + 2] == ':' || pattern[i + 2] == '=' || pattern[i + 2] == '!') length = 3;
                        else if (i + 3 < pattern.Length && pattern[i + 2] == '<') length = 4;
                    }

                    tokens.Add(new RegexToken { Type = TokenType.GroupStart, Value = pattern.Substring(i, length) });
                    i += length;
                    continue;
                }

                if (c == ')')
                {
                    tokens.Add(new RegexToken { Type = TokenType.GroupEnd, Value = ")" });
                    i++;
                    continue;
                }

                if (c == '|')
                {
                    tokens.Add(new RegexToken { Type = TokenType.Alternation, Value = "|" });
                    i++;
                    continue;
                }

                if (c == '^' || c == '$')
                {
                    tokens.Add(new RegexToken { Type = TokenType.Anchor, Value = c.ToString() });
                    i++;
                    continue;
                }

                tokens.Add(new RegexToken { Type = TokenType.Literal, Value = c.ToString() });
                i++;
            }

            return tokens;
        }
    }
}
