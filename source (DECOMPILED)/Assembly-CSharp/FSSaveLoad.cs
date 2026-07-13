using System;
using System.IO;

// Token: 0x0200044C RID: 1100
public static class FSSaveLoad
{
	// Token: 0x06001738 RID: 5944 RVA: 0x00078CBC File Offset: 0x00076EBC
	public static void SavePrettyConfig(string path, object obj, Type type)
	{
		string text = StringSerializationAPI.SerializePretty(type, obj);
		File.WriteAllText(path, text);
	}

	// Token: 0x06001739 RID: 5945 RVA: 0x00078CD8 File Offset: 0x00076ED8
	public static void SavePretty(string path, object obj)
	{
		string text = StringSerializationAPI.SerializePretty(obj.GetType(), obj);
		File.WriteAllText(path, text);
	}

	// Token: 0x0600173A RID: 5946 RVA: 0x00078CFC File Offset: 0x00076EFC
	public static void SaveCompressedConfig(string path, object obj, Type type)
	{
		string text = StringSerializationAPI.SerializeCompressed(type, obj);
		File.WriteAllText(path, text);
	}

	// Token: 0x0600173B RID: 5947 RVA: 0x00078D18 File Offset: 0x00076F18
	public static object LoadConfig(string path, Type type)
	{
		if (File.Exists(path))
		{
			return Convert.ChangeType(StringSerializationAPI.Deserialize(type, File.ReadAllText(path)), type);
		}
		return null;
	}

	// Token: 0x0600173C RID: 5948 RVA: 0x00078D36 File Offset: 0x00076F36
	public static TIDataTemplate[] LoadDataTemplates(string path, Type type)
	{
		if (File.Exists(path))
		{
			return StringSerializationAPI.Deserialize(type, File.ReadAllText(path)) as TIDataTemplate[];
		}
		return null;
	}

	// Token: 0x0600173D RID: 5949 RVA: 0x00078D53 File Offset: 0x00076F53
	public static TIDataTemplate[] LoadDataTemplatesFromString(string content, Type type)
	{
		if (!string.IsNullOrEmpty(content))
		{
			return StringSerializationAPI.Deserialize(type, content) as TIDataTemplate[];
		}
		return null;
	}
}
