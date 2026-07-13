using System;
using System.Collections.Generic;
using System.Reflection;

namespace FullSerializer.Internal
{
	// Token: 0x02000473 RID: 1139
	public class fsKeyValuePairConverter : fsConverter
	{
		// Token: 0x06001844 RID: 6212 RVA: 0x0007E11B File Offset: 0x0007C31B
		public override bool CanProcess(Type type)
		{
			return type.Resolve().IsGenericType && type.GetGenericTypeDefinition() == typeof(KeyValuePair<, >);
		}

		// Token: 0x06001845 RID: 6213 RVA: 0x0007E141 File Offset: 0x0007C341
		public override bool RequestCycleSupport(Type storageType)
		{
			return false;
		}

		// Token: 0x06001846 RID: 6214 RVA: 0x0007E144 File Offset: 0x0007C344
		public override bool RequestInheritanceSupport(Type storageType)
		{
			return false;
		}

		// Token: 0x06001847 RID: 6215 RVA: 0x0007E148 File Offset: 0x0007C348
		public override fsResult TryDeserialize(fsData data, ref object instance, Type storageType)
		{
			fsResult fsResult = fsResult.Success;
			fsData fsData;
			fsResult fsResult2;
			fsResult = (fsResult2 = fsResult + base.CheckKey(data, "Key", out fsData));
			if (fsResult2.Failed)
			{
				return fsResult;
			}
			fsData fsData2;
			fsResult = (fsResult2 = fsResult + base.CheckKey(data, "Value", out fsData2));
			if (fsResult2.Failed)
			{
				return fsResult;
			}
			Type[] genericArguments = storageType.GetGenericArguments();
			Type type = genericArguments[0];
			Type type2 = genericArguments[1];
			object obj = null;
			object obj2 = null;
			fsResult.AddMessages(this.Serializer.TryDeserialize(fsData, type, ref obj));
			fsResult.AddMessages(this.Serializer.TryDeserialize(fsData2, type2, ref obj2));
			instance = Activator.CreateInstance(storageType, new object[] { obj, obj2 });
			return fsResult;
		}

		// Token: 0x06001848 RID: 6216 RVA: 0x0007E1FC File Offset: 0x0007C3FC
		public override fsResult TrySerialize(object instance, out fsData serialized, Type storageType)
		{
			PropertyInfo declaredProperty = storageType.GetDeclaredProperty("Key");
			PropertyInfo declaredProperty2 = storageType.GetDeclaredProperty("Value");
			object value = declaredProperty.GetValue(instance, null);
			object value2 = declaredProperty2.GetValue(instance, null);
			Type[] genericArguments = storageType.GetGenericArguments();
			Type type = genericArguments[0];
			Type type2 = genericArguments[1];
			fsResult success = fsResult.Success;
			fsData fsData;
			success.AddMessages(this.Serializer.TrySerialize(type, value, out fsData));
			fsData fsData2;
			success.AddMessages(this.Serializer.TrySerialize(type2, value2, out fsData2));
			serialized = fsData.CreateDictionary();
			if (fsData != null)
			{
				serialized.AsDictionary["Key"] = fsData;
			}
			if (fsData2 != null)
			{
				serialized.AsDictionary["Value"] = fsData2;
			}
			return success;
		}
	}
}
