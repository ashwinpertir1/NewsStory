
namespace NewsSnap.DataGen.Models
{
    public class Reader : ReaderBase
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Language { get; set; } = string.Empty;

        public List<string> PreferredCategories { get; set; } = new();
    }
}
