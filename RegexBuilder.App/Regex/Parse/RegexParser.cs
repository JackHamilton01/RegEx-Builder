namespace RegexBuilder.App.Regex.Parse
{
    public class RegexParser
    {
        private List<RegexToken> _tokens;
        private int _position;

        // Static helper to go straight from string to AST
        public static RegexNode ParsePattern(string pattern)
        {
            var tokens = RegexTokenizer.Tokenize(pattern);
            var parser = new RegexParser();
            return parser.Parse(tokens);
        }

        public RegexNode Parse(List<RegexToken> tokens)
        {
            _tokens = tokens;
            _position = 0;
            return ParseAlternation();
        }

        private RegexNode ParseAlternation()
        {
            var leftNode = ParseSequence();

            if (Match(TokenType.Alternation))
            {
                var altNode = new RegexNode { Type = NodeType.Alternation };
                altNode.Children.Add(leftNode);

                var rightNode = ParseAlternation();

                if (rightNode.Type == NodeType.Alternation)
                {
                    altNode.Children.AddRange(rightNode.Children);
                }
                else
                {
                    altNode.Children.Add(rightNode);
                }

                return altNode;
            }

            return leftNode;
        }

        private RegexNode ParseSequence()
        {
            var seqNode = new RegexNode { Type = NodeType.Sequence };

            while (!IsAtEnd() && Peek().Type != TokenType.Alternation && Peek().Type != TokenType.GroupEnd)
            {
                seqNode.Children.Add(ParseItem());
            }

            if (seqNode.Children.Count == 1) return seqNode.Children[0];

            return seqNode;
        }

        private RegexNode ParseItem()
        {
            var token = Advance();
            RegexNode node;

            if (token.Type == TokenType.GroupStart)
            {
                node = new RegexNode { Type = NodeType.Group, Value = token.Value };
                node.Children.Add(ParseAlternation());
                Expect(TokenType.GroupEnd);
            }
            else
            {
                node = new RegexNode
                {
                    Type = MapTokenTypeToNodeType(token.Type),
                    Value = token.Value
                };
            }

            if (Match(TokenType.Quantifier))
            {
                var qToken = Previous();
                var qNode = new RegexNode { Type = NodeType.Quantified, Value = qToken.Value };
                qNode.Children.Add(node);
                return qNode;
            }

            return node;
        }

        private bool Match(TokenType type)
        {
            if (IsAtEnd() || Peek().Type != type) return false;
            _position++;
            return true;
        }

        private void Expect(TokenType type)
        {
            if (!Match(type))
                throw new Exception($"Syntax Error: Expected {type} at position {_position}");
        }

        private RegexToken Advance() => _tokens[_position++];
        private RegexToken Peek() => _tokens[_position];
        private RegexToken Previous() => _tokens[_position - 1];
        private bool IsAtEnd() => _position >= _tokens.Count;

        private NodeType MapTokenTypeToNodeType(TokenType tokenType)
        {
            return tokenType switch
            {
                TokenType.Literal => NodeType.Literal,
                TokenType.Escaped => NodeType.Literal,
                TokenType.CharacterClass => NodeType.CharacterClass,
                TokenType.Anchor => NodeType.Anchor,
                _ => throw new Exception($"Unexpected token type: {tokenType}")
            };
        }
    }
}