using RegexBuilder.App.Enums;
using RegexBuilder.App.Models;

namespace RegexBuilder.App.Regex.Read
{
    public class ParseRegex
    {
        private RegexTokens tokens = new();

        public IEnumerable<RegexToken> ParseInput(string regex)
        {
            var resolvedTokens = new List<RegexToken>();

            if (string.IsNullOrWhiteSpace(regex))
            {
                return resolvedTokens;
            }

            int index = 0;
            var stateStack = new Stack<ParserState>();
            stateStack.Push(ParserState.Normal);

            // Repeatedly call the single-item extractor until the input string is fully consumed
            while (index < regex.Length)
            {
                var token = Parse(regex, ref index, stateStack);
                if (token != null)
                {
                    resolvedTokens.Add(token);
                }
            }

            return resolvedTokens;
        }

        private RegexToken Parse(string regex, ref int index, Stack<ParserState> stateStack)
        {
            if (index >= regex.Length) return null;

            // 1. Check the current context/state
            var currentState = stateStack.Peek();
            char currentCh = regex[index];

            // 2. Delegate parsing based on the current state
            switch (currentState)
            {
                case ParserState.Normal:
                    return ParseNormalState(regex, ref index, stateStack);

                case ParserState.CharacterClass:
                    return ParseCharacterClassState(regex, ref index, stateStack);

                case ParserState.Quantifier:
                    return ParseQuantifierState(regex, ref index, stateStack);

                case ParserState.GroupModifier:
                    return ParseGroupModifierState(regex, ref index, stateStack);

                case ParserState.Comment:
                    return ParseCommentState(regex, ref index, stateStack);

                default:
                    throw new InvalidOperationException($"Unknown parser state: {currentState}");
            }
        }

        private RegexToken ParseNormalState(string regex, ref int index, Stack<ParserState> stateStack)
        {
            char ch = regex[index];

            // Check if it's an escape sequence
            if (ch == '\\')
            {
                int start = index;
                index++; // Move past the backslash '\'

                if (index >= regex.Length)
                {
                    // Edge case: Trailing backslash at the very end of the string
                    return new RegexToken
                    {
                        Name = "Trailing Escape",
                        Pattern = "\\",
                        Category = RegexCategory.Shorthand,
                        Description = "A dangling escape character"
                    };
                }

                // Determine what type of sequence follows the backslash
                string parsedPattern = "\\";
                char nextCh = regex[index];

                // Handle advanced Unicode sequences: \p{L}, \p{Nd}, etc.
                if (nextCh == 'p' && index + 3 < regex.Length && regex[index + 1] == '{')
                {
                    int closingBrace = regex.IndexOf('}', index);
                    if (closingBrace != -1)
                    {
                        int length = (closingBrace - start) + 1;
                        parsedPattern = regex.Substring(start, length);
                        index = closingBrace + 1; // Move index past the closing '}'
                    }
                }
                // Handle standard single-character shorthand or anchors: \d, \w, \A, etc.
                else
                {
                    parsedPattern = "\\" + nextCh;
                    index++; // Move index past the escaped character
                }

                // --- LOOKUP IN YOUR TOKENS LIST ---
                var matchedToken = tokens.GetAllTokens()
                    .FirstOrDefault(t => t.Pattern == parsedPattern);

                if (matchedToken != null)
                {
                    // Found a match in your list! Return a copy of it.
                    return new RegexToken
                    {
                        Name = matchedToken.Name,
                        Pattern = matchedToken.Pattern,
                        Category = matchedToken.Category,
                        Description = matchedToken.Description
                    };
                }
                else
                {
                    // Fallback for character escapes not defined in your library (e.g., \., \*, \?)
                    return new RegexToken
                    {
                        Name = "Escaped Literal",
                        Pattern = parsedPattern,
                        Category = RegexCategory.Shorthand,
                        Description = $"Matches the character '{nextCh}' literally, bypassing its special regex meaning."
                    };
                }
            }

            // ... handle other characters like '[', '(', '{', or standard literals below
            index++;
            return new RegexToken
            {
                Name = "Literal",
                Pattern = ch.ToString(),
                Category = RegexCategory.Shorthand,
                Description = "Literal character"
            };
        }

        private RegexToken ParseCharacterClassState(string regex, ref int index, Stack<ParserState> stateStack)
        {
            char ch = regex[index];

            // 1. Check for the closing bracket to exit the state
            if (ch == ']')
            {
                stateStack.Pop(); // Remove CharacterClass state from stack
                index++;

                return new RegexToken
                {
                    Name = "Character Class End",
                    Pattern = "]",
                    Category = RegexCategory.Group,
                    Description = "Ends the custom character set classification"
                };
            }

            // 2. Look for escape sequences inside the brackets
            if (ch == '\\')
            {
                int start = index;
                index++; // Skip past '\'

                if (index >= regex.Length)
                {
                    return new RegexToken
                    {
                        Name = "Trailing Escape",
                        Pattern = "\\",
                        Category = RegexCategory.Shorthand,
                        Description = "A dangling escape character"
                    };
                }

                string parsedPattern = "\\";
                char nextCh = regex[index];

                // Handle Unicode sequences inside brackets: [\p{L}]
                if (nextCh == 'p' && index + 1 < regex.Length && regex[index + 1] == '{')
                {
                    int closingBrace = regex.IndexOf('}', index);
                    if (closingBrace != -1)
                    {
                        int length = (closingBrace - start) + 1;
                        parsedPattern = regex.Substring(start, length);
                        index = closingBrace + 1;
                    }
                }
                // Handle shorthand: [\d], [\s], or escaped literals: [\]]
                else
                {
                    parsedPattern = "\\" + nextCh;
                    index++;
                }

                // --- LOOKUP IN YOUR TOKENS LIST ---
                var matchedToken = tokens.GetAllTokens()
                    .FirstOrDefault(t => t.Pattern == parsedPattern);

                if (matchedToken != null)
                {
                    return new RegexToken
                    {
                        Name = matchedToken.Name,
                        Pattern = matchedToken.Pattern,
                        Category = matchedToken.Category,
                        Description = matchedToken.Description
                    };
                }
                else
                {
                    // If it's something like \], \-, or \. inside brackets
                    return new RegexToken
                    {
                        Name = "Escaped Class Character",
                        Pattern = parsedPattern,
                        Category = RegexCategory.Shorthand,
                        Description = $"Matches the character '{nextCh}' literally inside the character class."
                    };
                }
            }

            // 3. Handle the negation character, but ONLY if it's the very first character after '['
            // (We can check this by seeing if the token right before this was the start bracket)
            if (ch == '^')
            {
                // Simple glance backwards: if the previous character was '[', this is a negation
                if (index > 0 && regex[index - 1] == '[')
                {
                    index++;
                    return new RegexToken
                    {
                        Name = "Negated Character Class",
                        Pattern = "^",
                        Category = RegexCategory.Anchor, // Or your preferred category
                        Description = "Negates the character class, matching any character NOT in the following list"
                    };
                }
            }

            // 4. Handle ranges (e.g., the '-' in [a-z])
            if (ch == '-')
            {
                index++;
                return new RegexToken
                {
                    Name = "Range Indicator",
                    Pattern = "-",
                    Category = RegexCategory.Shorthand,
                    Description = "Specifies a continuous range of characters between the preceding and succeeding character"
                };
            }

            // 5. Default Fallback: Any other standalone character inside [...] is just a literal
            index++;
            return new RegexToken
            {
                Name = "Literal Class Character",
                Pattern = ch.ToString(),
                Category = RegexCategory.Shorthand,
                Description = $"Matches the literal character '{ch}' inside the set"
            };
        }

        private RegexToken ParseQuantifierState(string regex, ref int index, Stack<ParserState> stateStack)
        {
            char ch = regex[index];

            // 1. Check for the closing brace to exit the state
            if (ch == '}')
            {
                stateStack.Pop(); // Remove Quantifier state from stack
                index++;

                return new RegexToken
                {
                    Name = "Quantifier End",
                    Pattern = "}",
                    Category = RegexCategory.Group, // Adjust to your preferred category
                    Description = "Ends the custom repetition quantifier range"
                };
            }

            // 2. Extract the full contents of the expression (digits and commas)
            int start = index;
            while (index < regex.Length && (char.IsDigit(regex[index]) || regex[index] == ','))
            {
                index++;
            }

            string quantifierExpression = regex.Substring(start, index - start);

            // If for some reason it's an empty or invalid character loop block, step forward safely
            if (string.IsNullOrEmpty(quantifierExpression))
            {
                char invalidCh = regex[index];
                index++;
                return new RegexToken
                {
                    Name = "Invalid Quantifier Character",
                    Pattern = invalidCh.ToString(),
                    Category = RegexCategory.Shorthand,
                    Description = $"Unexpected character '{invalidCh}' found inside quantifier expression"
                };
            }

            // 3. Look up the extracted expression inside your tokens list
            // (Note: Since custom quantifiers like {1,3} vary, you might check if your list contains exact matches,
            // otherwise fallback to a dynamically described custom quantifier token)
            var matchedToken = tokens.GetAllTokens()
                .FirstOrDefault(t => t.Pattern == quantifierExpression);

            if (matchedToken != null)
            {
                return new RegexToken
                {
                    Name = matchedToken.Name,
                    Pattern = matchedToken.Pattern,
                    Category = matchedToken.Category,
                    Description = matchedToken.Description
                };
            }
            else
            {
                // Build a dynamic description based on whether it's a fixed number {n}, range {n,m}, or open range {n,}
                string description = "Specifies custom repetition bounds";
                if (quantifierExpression.Contains(','))
                {
                    var parts = quantifierExpression.Split(',');
                    if (parts.Length == 2 && !string.IsNullOrEmpty(parts[1]))
                    {
                        description = $"Matches the preceding element between {parts[0]} and {parts[1]} times";
                    }
                    else if (parts.Length == 2)
                    {
                        description = $"Matches the preceding element at least {parts[0]} times";
                    }
                }
                else
                {
                    description = $"Matches the preceding element exactly {quantifierExpression} times";
                }

                return new RegexToken
                {
                    Name = "Custom Quantifier Range",
                    Pattern = quantifierExpression,
                    Category = RegexCategory.Shorthand,
                    Description = description
                };
            }
        }

        private RegexToken ParseGroupModifierState(string regex, ref int index, Stack<ParserState> stateStack)
        {
            // index is currently pointing at the '?' character.
            // Let's look ahead to see the full modifier sequence.
            int start = index - 1; // Include the opening '(' we already passed in ParseNormalState

            index++; // Move past '?'

            if (index >= regex.Length)
            {
                stateStack.Pop(); // Safely exit state if it's an unclosed group construct
                return new RegexToken
                {
                    Name = "Malformed Group Modifier",
                    Pattern = "(?",
                    Category = RegexCategory.Group,
                    Description = "An incomplete group modifier sequence"
                };
            }

            char lookaheadCh = regex[index];

            // 1. Handle Inline Comment transition: (?# ... )
            if (lookaheadCh == '#')
            {
                stateStack.Pop(); // Remove GroupModifier state
                stateStack.Push(ParserState.Comment); // Move directly into Comment state
                index++; // Move past '#'

                return new RegexToken
                {
                    Name = "Comment Start",
                    Pattern = "(?#",
                    Category = RegexCategory.Group,
                    Description = "Starts an inline regex comment. Content inside is ignored during matching."
                };
            }

            // 2. Identify advanced lookbehind assertions: (?<=...) or (?<!...)
            string evaluationString = "(?";
            if ((lookaheadCh == '<' || lookaheadCh == '!') && index + 1 < regex.Length)
            {
                // Check for two-character modifiers after '?' like '<=' or '<!'
                if (lookaheadCh == '<' && (regex[index + 1] == '=' || regex[index + 1] == '!'))
                {
                    evaluationString += regex.Substring(index, 2);
                    index += 2;
                }
                else
                {
                    evaluationString += lookaheadCh;
                    index++;
                }
            }
            else
            {
                // Standard single-character modifiers after '?' like ':', '=', '!'
                evaluationString += lookaheadCh;
                index++;
            }

            // Append the placeholder suffix to match how it's written in your RegexTokens list (e.g., "(?:...")
            string libraryPatternKey = evaluationString + "... )";
            // Quick cleanup: your list has "(?:...)" without a space before the closing parenthesis. Let's make it robust:
            libraryPatternKey = evaluationString + "... )";

            // 3. Look up the constructed pattern inside your tokens list
            // We clean up strings to ensure matching against definitions like "(?:...)" or "(?<name>...)"
            var matchedToken = tokens.GetAllTokens()
                .FirstOrDefault(t => t.Pattern.StartsWith(evaluationString));

            // Pop the group modifier state since we've identified the group type.
            // The parser drops back to ParserState.Normal to process the inner contents of the group.
            stateStack.Pop();

            if (matchedToken != null)
            {
                return new RegexToken
                {
                    Name = matchedToken.Name,
                    Pattern = evaluationString, // Return the actual matched characters (e.g., "(?:")
                    Category = matchedToken.Category,
                    Description = matchedToken.Description
                };
            }
            else
            {
                // Fallback for named groups or unrecognized custom extensions (e.g., (?<name>...))
                if (evaluationString.Contains("<"))
                {
                    // Simple advance to swallow the rest of a custom group name closing tag '>'
                    while (index < regex.Length && regex[index] != '>')
                    {
                        evaluationString += regex[index];
                        index++;
                    }
                    if (index < regex.Length && regex[index] == '>')
                    {
                        evaluationString += '>';
                        index++;
                    }

                    return new RegexToken
                    {
                        Name = "Named Group",
                        Pattern = evaluationString,
                        Category = RegexCategory.Group,
                        Description = "Captures the match into a specifically named group"
                    };
                }

                return new RegexToken
                {
                    Name = "Group Modifier",
                    Pattern = evaluationString,
                    Category = RegexCategory.Group,
                    Description = $"Advanced group behavior block initialized by '{evaluationString}'"
                };
            }
        }

        private RegexToken ParseCommentState(string regex, ref int index, Stack<ParserState> stateStack)
        {
            int start = index;

            // Fast-forward until we hit the closing parenthesis of the comment block
            while (index < regex.Length && regex[index] != ')')
            {
                index++;
            }

            string commentText = regex.Substring(start, index - start);

            // Pop the comment state from the stack.
            // The next iteration of Parse() will see the ')' character and process it cleanly as a GroupEnd.
            stateStack.Pop();

            return new RegexToken
            {
                Name = "Comment Content",
                Pattern = commentText,
                Category = RegexCategory.Group, // Or a custom Category like 'Comment' if you add one later
                Description = "Inline metadata text ignored by the regular expression engine."
            };
        }
    }
}
