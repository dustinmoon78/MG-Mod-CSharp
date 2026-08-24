namespace _MGMod.types.models.Paths;

public class PathType
{
	public required string FileName { get; set; }

	public required string Path { get; set; }

	public PathType()
	{
	}

	public PathType(string fileName, string path)
	{
		FileName = fileName;
		Path = path;
	}
}
