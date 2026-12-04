namespace Rev_Demo.Request
{
    public class LcuFieldRuleUpdateDto
    {
        public string Source { get; set; } = string.Empty;
        public string Target { get; set; } = string.Empty;
        public List<TransformDto>? Transform { get; set; }
    }

    public class TransformDto
    {
        public string From { get; set; } = string.Empty;
        public string To { get; set; } = string.Empty;
    }
}
