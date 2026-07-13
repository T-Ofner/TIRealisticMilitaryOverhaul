using System;

namespace FullSerializer.Internal
{
	// Token: 0x02000477 RID: 1143
	public class fsTypeConverter : fsConverter
	{
		// Token: 0x0600185E RID: 6238 RVA: 0x0007E95E File Offset: 0x0007CB5E
		public override bool CanProcess(Type type)
		{
			return typeof(Type).IsAssignableFrom(type);
		}

		// Token: 0x0600185F RID: 6239 RVA: 0x0007E970 File Offset: 0x0007CB70
		public override bool RequestCycleSupport(Type type)
		{
			return false;
		}

		// Token: 0x06001860 RID: 6240 RVA: 0x0007E973 File Offset: 0x0007CB73
		public override bool RequestInheritanceSupport(Type type)
		{
			return false;
		}

		// Token: 0x06001861 RID: 6241 RVA: 0x0007E978 File Offset: 0x0007CB78
		public override fsResult TrySerialize(object instance, out fsData serialized, Type storageType)
		{
			Type type = (Type)instance;
			serialized = new fsData(type.FullName);
			return fsResult.Success;
		}

		// Token: 0x06001862 RID: 6242 RVA: 0x0007E9A0 File Offset: 0x0007CBA0
		public override fsResult TryDeserialize(fsData data, ref object instance, Type storageType)
		{
			if (!data.IsString)
			{
				return fsResult.Fail("Type converter requires a string");
			}
			instance = fsTypeCache.GetType(data.AsString);
			if (instance == null)
			{
				return fsResult.Fail("Unable to find type " + data.AsString);
			}
			return fsResult.Success;
		}

		// Token: 0x06001863 RID: 6243 RVA: 0x0007E9EC File Offset: 0x0007CBEC
		public override object CreateInstance(fsData data, Type storageType)
		{
			return storageType;
		}
	}
}
