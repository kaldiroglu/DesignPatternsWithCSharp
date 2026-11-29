namespace dev.kaldiroglu.Proxy.Gof;

/// <summary>
/// RealSubject role of the Proxy pattern (GoF, Participants, p. 210).
/// <para>
/// The actual raster image. Constructing it is <i>expensive</i> because the
/// whole pixel buffer has to be read from disk, so we want to defer creating it
/// until the image really must be drawn. That deferral is exactly what
/// <see cref="ImageProxy"/> provides.
/// </para>
/// </summary>
public class Image : IGraphic
{
    /// <summary>
    /// Stands in for the image files on disk: the width and height in each file's header.
    /// The document stores the same extent in its <see cref="ImageProxy"/>, so the page is
    /// drawn at the size it was laid out with.
    /// </summary>
    private static readonly Dictionary<string, Extent> FilesOnDisk = new()
    {
        ["diagram.png"] = new Extent(800, 600),
        ["photo.png"] = new Extent(1024, 768),
        ["map.png"] = new Extent(210, 297),
    };

    private readonly string _fileName;
    private Extent _extent;

    public Image(string fileName)
    {
        _fileName = fileName;
        Load(); // expensive: reads the whole raster from disk up front
    }

    public void Load()
    {
        Console.WriteLine($"[Image] Loading raster data from '{_fileName}' (expensive)...");
        // A real implementation would parse the image header and pixel data here;
        // the extent is discovered while reading the file.
        _extent = ReadExtentFromFile();
    }

    private Extent ReadExtentFromFile() =>
        FilesOnDisk.TryGetValue(_fileName, out var header)
            ? header
            : throw new ArgumentException($"no such image file: {_fileName}");

    public void Draw(Point at)
    {
        Console.WriteLine($"[Image] Drawing '{_fileName}' {_extent} at {at}");
    }

    public Extent GetExtent() => _extent;

    public void Store()
    {
        Console.WriteLine($"[Image] Storing raster data of '{_fileName}'");
    }

    public string FileName => _fileName;
}
