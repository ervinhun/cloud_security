namespace Api.Contracts;

public interface IS3Service
{
    Task<Stream> GetObject(string key);
    Task PutObject(string key, Stream content);
}
