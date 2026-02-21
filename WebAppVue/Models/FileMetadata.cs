namespace WebAppVue.Models
{
    public class FileMetadata
    {
        public Guid Id { get; set; }
        public required string FileName { get; set; }
        public required string StoredFileName { get; set; }
        public required string ContentType { get; set; }
        public string? Comment { get; set; }
        public DateTime? DueDate { get; set; }
    }
}
