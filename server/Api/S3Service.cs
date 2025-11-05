
using Amazon.S3;
using Amazon.S3.Model;
using Api.Contracts;
using Microsoft.Extensions.Options;

namespace Api;

public class S3Service : IS3Service
{
    private readonly IOptions<S3Options> _options;

    public S3Service(IOptions<S3Options> options)
    {
        _options = options;
    }

    public async Task<Stream> GetObject(string key)
    {
        var s3Client = new AmazonS3Client(
            _options.Value.AwsAccessKeyId,
            _options.Value.AwsSecretAccessKey,
            new AmazonS3Config { ServiceURL = _options.Value.AwsEndpointUrlS3, UseHttp = true }
        );

        var bucketName = _options.Value.BucketName;
        var getRequest = new GetObjectRequest { BucketName = bucketName, Key = key };
        var responseGet = await s3Client.GetObjectAsync(getRequest);
        return responseGet.ResponseStream;
    }

    public async Task PutObject(string key, Stream content)
    {
        var s3Client = new AmazonS3Client(
            _options.Value.AwsAccessKeyId,
            _options.Value.AwsSecretAccessKey,
            new AmazonS3Config { ServiceURL = _options.Value.AwsEndpointUrlS3, UseHttp = true }
        );

        var bucketName = _options.Value.BucketName;
        var putObjectRequest = new PutObjectRequest
        {
            BucketName = bucketName,
            Key = key,
            InputStream = content,
            UseChunkEncoding = false,
        };

        await s3Client.PutObjectAsync(putObjectRequest);
    }
}
