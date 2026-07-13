using System;
using UnityEngine;
using UnityEngine.Events;

namespace FullSerializer.Internal.Converters
{
	// Token: 0x02000484 RID: 1156
	public class UnityEvent_Converter : fsConverter
	{
		// Token: 0x060018C5 RID: 6341 RVA: 0x0007FB24 File Offset: 0x0007DD24
		public override bool CanProcess(Type type)
		{
			return typeof(UnityEvent).Resolve().IsAssignableFrom(type) && !type.IsGenericType;
		}

		// Token: 0x060018C6 RID: 6342 RVA: 0x0007FB48 File Offset: 0x0007DD48
		public override bool RequestCycleSupport(Type storageType)
		{
			return false;
		}

		// Token: 0x060018C7 RID: 6343 RVA: 0x0007FB4C File Offset: 0x0007DD4C
		public override fsResult TryDeserialize(fsData data, ref object instance, Type storageType)
		{
			Type type = (Type)instance;
			fsResult success = fsResult.Success;
			instance = JsonUtility.FromJson(fsJsonPrinter.CompressedJson(data), type);
			return success;
		}

		// Token: 0x060018C8 RID: 6344 RVA: 0x0007FB74 File Offset: 0x0007DD74
		public override fsResult TrySerialize(object instance, out fsData serialized, Type storageType)
		{
			fsResult success = fsResult.Success;
			serialized = fsJsonParser.Parse(JsonUtility.ToJson(instance));
			return success;
		}
	}
}
