using Microsoft.EntityFrameworkCore;

public interface IApiKeyStore
{
    Task SetGoogleMapsApiKeyAsync(string apiKey, CancellationToken ct = default);
    Task<string?> GetGoogleMapsApiKeyAsync(CancellationToken ct = default);
}

public class ApiKeyStore : IApiKeyStore
{
    private readonly AppDbContext _db;
    private readonly ISecretProtector _protector;
    private const string KeyName = "GoogleMapsApiKey";

    public ApiKeyStore(AppDbContext db, ISecretProtector protector)
    {
        _db = db; _protector = protector;
    }

    public async Task SetGoogleMapsApiKeyAsync(string apiKey, CancellationToken ct = default)
    {
        var enc = _protector.Protect(apiKey);
        var entity = await _db.AppSecrets.SingleOrDefaultAsync(x => x.Name == KeyName, ct);
        if (entity is null)
        {
            entity = new AppSecret { Name = KeyName, EncryptedValue = enc };
            _db.AppSecrets.Add(entity);
        }
        else
        {
            entity.EncryptedValue = enc;
            entity.UpdatedAt = DateTime.UtcNow;
        }
        await _db.SaveChangesAsync(ct);
    }

    public async Task<string?> GetGoogleMapsApiKeyAsync(CancellationToken ct = default)
    {
        var entity = await _db.AppSecrets.AsNoTracking()
                         .SingleOrDefaultAsync(x => x.Name == KeyName, ct);
        return entity is null ? null : _protector.Unprotect(entity.EncryptedValue);
    }
}