using System;

namespace FullSerializer.Internal
{
	// Token: 0x02000474 RID: 1140
	public class fsNullableConverter : fsConverter
	{
		// Token: 0x0600184A RID: 6218 RVA: 0x0007E2BE File Offset: 0x0007C4BE
		public override bool CanProcess(Type type)
		{
			return type.Resolve().IsGenericType && type.GetGenericTypeDefinition() == typeof(Nullable<>);
		}

		// Token: 0x0600184B RID: 6219 RVA: 0x0007E2E4 File Offset: 0x0007C4E4
		public override fsResult TrySerialize(object instance, out fsData serialized, Type storageType)
		{
			return this.Serializer.TrySerialize(Nullable.GetUnderlyingType(storageType), instance, out serialized);
		}

		// Token: 0x0600184C RID: 6220 RVA: 0x0007E2F9 File Offset: 0x0007C4F9
		public override fsResult TryDeserialize(fsData data, ref object instance, Type storageType)
		{
			return this.Serializer.TryDeserialize(data, Nullable.GetUnderlyingType(storageType), ref instance);
		}

		// Token: 0x0600184D RID: 6221 RVA: 0x0007E30E File Offset: 0x0007C50E
		public override object CreateInstance(fsData data, Type storageType)
		{
			return storageType;
		}
	}
}
