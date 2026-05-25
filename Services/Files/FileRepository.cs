using Microsoft.AspNetCore.Mvc;
using Minio;
using Minio.DataModel.Args;
using API.Models.DTOs;

namespace API.Services.Files
{
    public class FileRepository:IFileRepository
    {
        private readonly IMinioClient minioClient;
        private readonly string bucket = "photos";
        public FileRepository(IMinioClient minioClient)=>this.minioClient = minioClient;
        public async Task UploadFile(IFormFile file, Dictionary<string,string> meta)
        {
            var putArgs = new PutObjectArgs()
                .WithBucket(bucket)
                .WithStreamData(file.OpenReadStream())
                .WithObject(file.FileName)
                .WithObjectSize(file.Length)
                .WithHeaders(meta);

            await minioClient.PutObjectAsync(putArgs);
        }
        public async Task<FileInfoResult> GetFileByVersionId(string versionId)
        {
            var statArgs = new StatObjectArgs()
                .WithVersionId(versionId)
                .WithBucket(bucket);
            
            var fileStat = minioClient.StatObjectAsync(statArgs);

            var memoryStream = new MemoryStream();

            var getArgs = new GetObjectArgs()
                .WithBucket(bucket)
                .WithVersionId(versionId)
                .WithCallbackStream(async (stream, cancellationToken) =>
                {
                    stream.CopyTo(memoryStream);
                }
                );
            
            var file = await minioClient.GetObjectAsync(getArgs);
            return new FileInfoResult(memoryStream, file.ContentType, file.ObjectName);
        }
        public async Task DeleteFile(string versionId)
        {
            var args = new RemoveObjectArgs()
                .WithBucket(bucket)
                .WithVersionId(versionId);
            await minioClient.RemoveObjectAsync(args);
        }
        public async Task<FileInfoResult> GetFileByMeta(Dictionary<string,string> meta)
        {
            var statArgs = new StatObjectArgs()
                .WithBucket(bucket)
                .WithHeaders(meta);
            
            var fileStat = minioClient.StatObjectAsync(statArgs);

            var memoryStream = new MemoryStream();

            var getArgs = new GetObjectArgs()
                .WithBucket(bucket)
                .WithHeaders(meta)
                .WithCallbackStream(async (stream, cancellationToken) =>
                {
                    stream.CopyTo(memoryStream);
                }
                );
            
            var file = await minioClient.GetObjectAsync(getArgs);
            return new FileInfoResult(memoryStream, file.ContentType, file.ObjectName);
        }
    }
}