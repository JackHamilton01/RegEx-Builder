namespace RegexBuilder.App.Regex.Parse
{
    public class RegexNode
    {
        public NodeType Type { get; set; }
        public string Value { get; set; }
        public List<RegexNode> Children { get; set; } = new List<RegexNode>();
    }
}
