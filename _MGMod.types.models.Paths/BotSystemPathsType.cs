namespace _MGMod.types.models.Paths;

public static class BotSystemPathsType
{
	public static readonly string BotSystemPath = "./res/botsystem/";

	public static readonly string PmcRoarPath = "./res/botsystem/pmcroar/";

	public static readonly string MapBotDifficultyPath = "./res/botsystem/mapbotdifficulty/";

	public static readonly PathType EasyMapPath = new PathType
	{
		FileName = "easymap.json",
		Path = MapBotDifficultyPath
	};

	public static readonly PathType HardMapPath = new PathType
	{
		FileName = "hardmap.json",
		Path = MapBotDifficultyPath
	};

	public static readonly PathType PmcNamePath = new PathType
	{
		FileName = "pmcname.json",
		Path = BotSystemPath
	};

	public static readonly PathType PmcTacticalSquadPath = new PathType
	{
		FileName = "pmctacticalsquad.json",
		Path = BotSystemPath
	};
}
