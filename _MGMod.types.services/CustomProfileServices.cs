using System.Collections.Generic;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Logging;
using SPTarkov.Server.Core.Models.Utils;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.Models.Eft.Profile;
using SPTarkov.Server.Core.Models.Logging;
using _MGMod.types.models.EFT.templetes;
using _MGMod.types.models.Paths;
using _MGMod.types.server;
using _MGMod.types.utils;

namespace _MGMod.types.services;

[Injectable(TypePriority = OnLoadOrder.PreSptModLoader + 1)]
public class CustomProfileServices(ISptLogger<CustomProfileServices> logger, TemplatesServer templatesServer, MGUtils mGUtils)
{
	public void Start()
	{
		List<MGProfile> jsonDataFromFile = mGUtils.GetJsonDataFromFile<List<MGProfile>>(Paths.ProfileJson);
		AddProfileToServer(jsonDataFromFile);
		AddProfileToDB(jsonDataFromFile);
		Log("已开启。", LogTextColor.Yellow);
	}

	private void AddProfileToServer(List<MGProfile> mgProfiles)
	{
		string text = "..\\..\\..\\SPT_Data\\database\\locales\\server";
		List<string> files = mGUtils.GetFiles(text);
		foreach (string item in files)
		{
			string text2 = mGUtils.StripExtension(item);
			PathType filePath = new PathType
			{
				FileName = text2 + ".json",
				Path = text
			};
			Dictionary<string, string> jsonDataFromFile = mGUtils.GetJsonDataFromFile<Dictionary<string, string>>(filePath);
			int num = 0;
			foreach (MGProfile mgProfile in mgProfiles)
			{
				if (jsonDataFromFile.TryAdd(mgProfile.profileSides.DescriptionLocaleKey, mgProfile.description))
				{
					num++;
				}
			}
			if (num != 0)
			{
				mGUtils.DeleteFile(item, useModePath: false);
				mGUtils.WriteFile(item, mGUtils.Serialize(jsonDataFromFile), useModePath: false);
			}
		}
	}

	private void AddProfileToDB(List<MGProfile> mgProfiles)
	{
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Expected O, but got Unknown
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Expected O, but got Unknown
		List<WeaponBuild> jsonDataFromFile = mGUtils.GetJsonDataFromFile<List<WeaponBuild>>(Paths.GunSmithJson);
		foreach (MGProfile mgProfile in mgProfiles)
		{
			Dictionary<string, WeaponBuild> dictionary = new Dictionary<string, WeaponBuild>();
			foreach (WeaponBuild item in jsonDataFromFile)
			{
				dictionary.TryAdd(((UserBuild)item).Name, item);
			}
			mgProfile.profileSides.Bear.WeaponBuilds = dictionary;
			mgProfile.profileSides.Usec.WeaponBuilds = dictionary;
			mgProfile.profileSides.Bear.UserBuilds = new UserBuilds();
			mgProfile.profileSides.Bear.UserBuilds.WeaponBuilds = new List<WeaponBuild>();
			mgProfile.profileSides.Bear.UserBuilds.WeaponBuilds.AddRange(jsonDataFromFile);
			mgProfile.profileSides.Usec.UserBuilds = new UserBuilds();
			mgProfile.profileSides.Usec.UserBuilds.WeaponBuilds = new List<WeaponBuild>();
			mgProfile.profileSides.Usec.UserBuilds.WeaponBuilds.AddRange(jsonDataFromFile);
			templatesServer.AddProfile(mgProfile);
		}
	}

	private void Log(string data, LogTextColor textColor)
	{
		mGUtils.Log("独立存档", data, textColor);
	}
}
