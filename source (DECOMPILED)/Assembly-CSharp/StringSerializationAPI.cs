using System;
using FullSerializer;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200044D RID: 1101
public static class StringSerializationAPI
{
	// Token: 0x0600173E RID: 5950 RVA: 0x00078D6B File Offset: 0x00076F6B
	public static string SerializePretty(Type type, object value)
	{
		return fsJsonPrinter.PrettyJson(StringSerializationAPI.Serialize(type, value));
	}

	// Token: 0x0600173F RID: 5951 RVA: 0x00078D79 File Offset: 0x00076F79
	public static string SerializeCompressed(Type type, object value)
	{
		return fsJsonPrinter.CompressedJson(StringSerializationAPI.Serialize(type, value));
	}

	// Token: 0x06001740 RID: 5952 RVA: 0x00078D88 File Offset: 0x00076F88
	public static object Deserialize(Type type, string serializedState)
	{
		fsData fsData = fsJsonParser.Parse(serializedState);
		object obj = null;
		try
		{
			StringSerializationAPI._serializer.TryDeserialize(fsData, type, ref obj).AssertSuccess();
		}
		finally
		{
			TIGameStateConverter.Reset();
		}
		return obj;
	}

	// Token: 0x06001741 RID: 5953 RVA: 0x00078DD0 File Offset: 0x00076FD0
	public static fsData Serialize(Type type, object value)
	{
		fsData fsData;
		try
		{
			StringSerializationAPI._serializer.TrySerialize(type, value, out fsData).AssertSuccess();
		}
		finally
		{
			TIGameStateConverter.Reset();
		}
		return fsData;
	}

	// Token: 0x04001549 RID: 5449
	private static readonly fsSerializer _serializer = new fsSerializer();
}
