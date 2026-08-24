namespace _MGMod.types.models.Paths;

public static class Paths
{
	public static readonly PathType BundlesJson = new PathType
	{
		FileName = "bundles.json",
		Path = ""
	};

	public static readonly PathType PriceJson = new PathType
	{
		FileName = "price.json",
		Path = "./res/price"
	};

	public static readonly PathType ConfigJson = new PathType
	{
		FileName = "config.json",
		Path = "./res/config"
	};

	public static readonly PathType DefaultConfigJson = new PathType
	{
		FileName = "defaultConfig.json",
		Path = "./res/config"
	};

	public static readonly PathType MapChNameJson = new PathType
	{
		FileName = "MapChName.json",
		Path = "./res/Keys"
	};

	public static readonly PathType MapKeyJson = new PathType
	{
		FileName = "MapKey.json",
		Path = "./res/Keys"
	};

	public static readonly PathType MapZoneFullJson = new PathType
	{
		FileName = "MapZoneFull.json",
		Path = "./res/locations"
	};

	public static readonly PathType QuestKeyJson = new PathType
	{
		FileName = "QuestKey.json",
		Path = "./res/Keys"
	};

	public static readonly PathType ProfileJson = new PathType
	{
		FileName = "profile.json",
		Path = "./res/profile"
	};

	public static readonly PathType Quest3X4Json = new PathType
	{
		FileName = "quest3X4.json",
		Path = "./res/quest"
	};

	public static readonly PathType GunSmithJson = new PathType
	{
		FileName = "GunSmith.json",
		Path = "./res/profile"
	};

	public static readonly PathType GPNVGJson = new PathType
	{
		FileName = "GPNVG.json",
		Path = "./res/services/itemsDB"
	};

	public static readonly PathType T7Json = new PathType
	{
		FileName = "T7.json",
		Path = "./res/services/itemsDB"
	};

	public static readonly PathType LooseLootJson = new PathType
	{
		FileName = "looseLoot.json",
		Path = "./res/services/locationsDB"
	};

	public static readonly string TraderDB = "./res/services/TraderDB";

	public static readonly string TradersPackage = "./traders";

	public static readonly string MGItemDB = "./db/MGItem";

	public static readonly string BrothersItemDB = "./db/BrothersItem/";

	public static readonly string SuperItemPath = "./db/SuperModItem/";

	public static readonly string AssortItemPath = "./db/assort/";

	public static readonly string TestPath = "./db/test/";

	public static readonly string Traders = "./traders";

	public static readonly string SPTServerLocalsPath = "../../../SPT_Data/database/locales/server/";
}
