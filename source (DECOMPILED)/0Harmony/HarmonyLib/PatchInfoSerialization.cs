using System;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;

namespace HarmonyLib
{
	// Token: 0x02000079 RID: 121
	internal static class PatchInfoSerialization
	{
		// Token: 0x0600022E RID: 558 RVA: 0x0000D768 File Offset: 0x0000B968
		internal static byte[] Serialize(this PatchInfo patchInfo)
		{
			byte[] buffer;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				PatchInfoSerialization.binaryFormatter.Serialize(memoryStream, patchInfo);
				buffer = memoryStream.GetBuffer();
			}
			return buffer;
		}

		// Token: 0x0600022F RID: 559 RVA: 0x0000D7AC File Offset: 0x0000B9AC
		internal static PatchInfo Deserialize(byte[] bytes)
		{
			PatchInfo patchInfo;
			using (MemoryStream memoryStream = new MemoryStream(bytes))
			{
				patchInfo = (PatchInfo)PatchInfoSerialization.binaryFormatter.Deserialize(memoryStream);
			}
			return patchInfo;
		}

		// Token: 0x06000230 RID: 560 RVA: 0x0000D7F0 File Offset: 0x0000B9F0
		internal static int PriorityComparer(object obj, int index, int priority)
		{
			Traverse traverse = Traverse.Create(obj);
			int value = traverse.Field("priority").GetValue<int>();
			int value2 = traverse.Field("index").GetValue<int>();
			if (priority != value)
			{
				return -priority.CompareTo(value);
			}
			return index.CompareTo(value2);
		}

		// Token: 0x04000156 RID: 342
		internal static readonly BinaryFormatter binaryFormatter = new BinaryFormatter
		{
			Binder = new PatchInfoSerialization.Binder()
		};

		// Token: 0x0200007A RID: 122
		private class Binder : SerializationBinder
		{
			// Token: 0x06000232 RID: 562 RVA: 0x0000D854 File Offset: 0x0000BA54
			public override Type BindToType(string assemblyName, string typeName)
			{
				Type[] array = new Type[]
				{
					typeof(PatchInfo),
					typeof(Patch[]),
					typeof(Patch)
				};
				foreach (Type type in array)
				{
					if (typeName == type.FullName)
					{
						return type;
					}
				}
				return Type.GetType(string.Format("{0}, {1}", typeName, assemblyName));
			}
		}
	}
}
