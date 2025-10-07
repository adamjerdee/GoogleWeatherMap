public class AppSecret
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
    public byte[] EncryptedValue { get; set; } = default!;
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

