using System;
using SPTarkov.Server.Core.DI;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text.RegularExpressions;
using SPTarkov.Server.Core.Models.Logging;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Models.Utils;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.Helpers;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Utils;
using SPTarkov.Server.Core.Models.Logging;
using _MGMod.types.models.Paths;

namespace _MGMod.types.utils;

[Injectable(TypePriority = OnLoadOrder.PreSptModLoader + 1)]
public class MGUtils(ModHelper modHelper, JsonUtil jsonUtil, FileUtil fileUtil, ISptLogger<MGUtils> logger)
{
	private string? modPath => modHelper.GetAbsolutePathToModFolder(Assembly.GetExecutingAssembly());

	public virtual T? GetJsonDataFromFile<T>(PathType filePath, bool useModPath = true)
	{
		string text = (useModPath ? System.IO.Path.Combine(modPath, filePath.Path) : filePath.Path);
		if (File.Exists(System.IO.Path.Combine(text, filePath.FileName)))
		{
			return modHelper.GetJsonDataFromFile<T>(text, filePath.FileName);
		}
		return default(T);
	}

	public TemplateItemProperties AssignNonNullProps(TemplateItemProperties source, TemplateItemProperties target)
	{
		if (source == (TemplateItemProperties)null || target == (TemplateItemProperties)null)
		{
			return null;
		}
		PropertyInfo[] properties = typeof(TemplateItemProperties).GetProperties(BindingFlags.Instance | BindingFlags.Public);
		foreach (PropertyInfo propertyInfo in properties)
		{
			if (propertyInfo.CanRead && propertyInfo.CanWrite)
			{
				object value = propertyInfo.GetValue(source);
				if (value != null)
				{
					propertyInfo.SetValue(target, value);
				}
			}
		}
		return target;
	}

	public string? Serialize<T>(T? obj)
	{
		return jsonUtil.Serialize<T>(obj, true);
	}

	public T? Deserialize<T>(string? json)
	{
		return jsonUtil.Deserialize<T>(json);
	}

	public bool? HasProp(object obj, string propertyName)
	{
		if (obj == null || string.IsNullOrWhiteSpace(propertyName))
		{
			return false;
		}
		Type type = obj.GetType();
		PropertyInfo property = type.GetProperty(propertyName, BindingFlags.IgnoreCase | BindingFlags.Instance | BindingFlags.Public);
		if (property == null)
		{
			return false;
		}
		object value = property.GetValue(obj);
		return value != null;
	}

	public bool SetPropValue(object obj, string propertyName, object value)
	{
		if (obj == null || string.IsNullOrWhiteSpace(propertyName))
		{
			return false;
		}
		Type type = obj.GetType();
		PropertyInfo property = type.GetProperty(propertyName, BindingFlags.IgnoreCase | BindingFlags.Instance | BindingFlags.Public);
		if (property == null || !property.CanWrite)
		{
			return false;
		}
		try
		{
			Type type2 = Nullable.GetUnderlyingType(property.PropertyType) ?? property.PropertyType;
			object value2 = value;
			if (value != null && !type2.IsAssignableFrom(value.GetType()))
			{
				value2 = Convert.ChangeType(value, type2);
			}
			property.SetValue(obj, value2);
			return true;
		}
		catch
		{
			return false;
		}
	}

	public List<string> GetFiles(string relativePath, bool useModePath = true)
	{
		string text = (useModePath ? System.IO.Path.Combine(modPath, relativePath) : relativePath);
		if (Directory.Exists(text))
		{
			return fileUtil.GetFiles(text, false, "*");
		}
		return new List<string>();
	}

	public bool DirectoryExists(string relativePath, bool useModePath = true)
	{
		if (useModePath)
		{
			return fileUtil.DirectoryExists(System.IO.Path.Combine(modPath, relativePath));
		}
		return fileUtil.DirectoryExists(relativePath);
	}

	public string[] GetDirectories(string relativePath = "", bool useModePath = true)
	{
		string text = (useModePath ? System.IO.Path.Combine(modPath, relativePath) : relativePath);
		if (Directory.Exists(text))
		{
			return fileUtil.GetDirectories(text);
		}
		return Array.Empty<string>();
	}

	public bool FileExists(string relativeFilePath, bool useModePath = true)
	{
		if (useModePath)
		{
			return fileUtil.FileExists(System.IO.Path.Combine(modPath, relativeFilePath));
		}
		return fileUtil.FileExists(relativeFilePath);
	}

	public bool DeleteFile(string relativeFilePath, bool useModePath = true)
	{
		if (useModePath)
		{
			return fileUtil.DeleteFile(System.IO.Path.Combine(modPath, relativeFilePath));
		}
		return fileUtil.DeleteFile(relativeFilePath);
	}

	public void WriteFile(string relativeFilePath, string Data, bool useModePath = true)
	{
		if (useModePath)
		{
			fileUtil.WriteFile(System.IO.Path.Combine(modPath, relativeFilePath), Data);
		}
		else
		{
			fileUtil.WriteFile(relativeFilePath, Data);
		}
	}

	public string StripExtension(string filePath)
	{
		return fileUtil.StripExtension(filePath, false);
	}

	public MongoId Generate()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return new MongoId();
	}

	public bool IsMongoId(string id)
	{
		return MongoId.IsValidMongoId(id);
	}

	public unsafe T ReplaceKey<T>(T data, string? oldKey, MongoId newKey)
	{
		string data2 = jsonUtil.Serialize<T>(data, true);
		string text = ReplaceAll(data2, oldKey.ToString(), ((object)(*(MongoId*)(&newKey))/*cast due to constrained. prefix*/).ToString());
		T val = jsonUtil.Deserialize<T>(text);
		if (val == null)
		{
			throw new Exception("Deserialization failed");
		}
		return val;
	}

	private string ReplaceAll(string data, string key, string newKey)
	{
		string pattern = EscapeRegex(key);
		return Regex.Replace(data, pattern, newKey);
	}

	private string EscapeRegex(string input)
	{
		return Regex.Escape(input);
	}

	public void Logs(object data)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		fileUtil.WriteFile(System.IO.Path.Combine(modPath, $"./Log/{new MongoId()}.log"), jsonUtil.Serialize<object>(data, false));
	}

	public void Log(string server, string data, LogTextColor textColor)
	{
		logger.LogWithColor("[MGMod][" + server + "]：" + data, (LogTextColor?)textColor, (LogBackgroundColor?)null, (Exception)null);
	}

	public void Log_GT(string server, string data, LogTextColor textColor)
	{
		logger.LogWithColor("[MG通用商人框架][" + server + "]：" + data, (LogTextColor?)textColor, (LogBackgroundColor?)null, (Exception)null);
	}

	public void TestOutput<T>(T data)
	{
		string text = jsonUtil.Serialize<T>(data, false);
		logger.LogWithColor(text, (LogTextColor?)LogTextColor.Gray, (LogBackgroundColor?)LogBackgroundColor.White, (Exception)null);
	}
}
