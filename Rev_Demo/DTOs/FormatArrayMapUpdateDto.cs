using Rev_Demo.Request;

namespace Rev_Demo.DTOs
{

    public class FormatArrayMapUpdateDto
    {
        public string Source { get; set; } = string.Empty;

        public string Target { get; set; } = string.Empty;

        public List<FormatArrayChildMappingDto>? Mapping { get; set; }
    }

    public class FormatArrayChildMappingDto
    {
        public string? Source { get; set; }

        public string? Target { get; set; }

        public string? Default { get; set; }

        public List<TransformDto>? Transform { get; set; }
    }

}
