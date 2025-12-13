namespace Redax.Web.Model
{
    public record FileResult
    {
        public string Name { get; set; } = null!;
        public bool Uploaded { get; set; } = false;
        public bool Processed { get; set; } = false;
    }
}
