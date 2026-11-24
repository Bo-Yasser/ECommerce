namespace ECommerce.UseCases.Common.Images;

public sealed class ProcessedImage : IDisposable
{
    public MemoryStream Content { get; }

    public ProcessedImage(MemoryStream content)
    {
        ArgumentNullException.ThrowIfNull(content);

        if (!content.CanRead || !content.CanSeek)
        {
            throw new ArgumentException(
                "Processed image content must be readable and seekable.",
                nameof(content));
        }

        Content = content;
        Content.Position = 0;
    }

    public void Dispose() =>  Content.Dispose();
}