using System;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Logging;
using SPTarkov.Server.Core.Models.Utils;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.Models.Common;
using _MGMod.types.models.EFT.templetes;
using _MGMod.types.models.Paths;
using _MGMod.types.utils;

namespace _MGMod.types.services;

[Injectable(TypePriority = OnLoadOrder.PreSptModLoader + 1)]
public class TestServices
{
	private ISptLogger<TestServices> logger;

	private MGUtils mGUtils;

	public TestServices(ISptLogger<TestServices> _logger, MGUtils _mGUtils)
	{
		logger = _logger;
		mGUtils = _mGUtils;
	}

	public void Initialize()
	{
		logger.Error(MongoId.IsValidMongoId("8ef5f317245977243854e041").ToString(), (Exception)null);
		SuperItem jsonDataFromFile = mGUtils.GetJsonDataFromFile<SuperItem>(new PathType
		{
			Path = Paths.SuperItemPath,
			FileName = "超级狗牌包.json"
		});
		logger.Error(mGUtils.Serialize(jsonDataFromFile), (Exception)null);
	}
}
