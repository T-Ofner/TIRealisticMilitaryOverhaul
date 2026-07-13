using System;

namespace FullSerializer.Internal
{
	// Token: 0x02000471 RID: 1137
	public class fsGuidConverter : fsConverter
	{
		// Token: 0x06001832 RID: 6194 RVA: 0x0007DCE5 File Offset: 0x0007BEE5
		public override bool CanProcess(Type type)
		{
			return type == typeof(Guid);
		}

		// Token: 0x06001833 RID: 6195 RVA: 0x0007DCF7 File Offset: 0x0007BEF7
		public override bool RequestCycleSupport(Type storageType)
		{
			return false;
		}

		// Token: 0x06001834 RID: 6196 RVA: 0x0007DCFA File Offset: 0x0007BEFA
		public override bool RequestInheritanceSupport(Type storageType)
		{
			return false;
		}

		// Token: 0x06001835 RID: 6197 RVA: 0x0007DD00 File Offset: 0x0007BF00
		public override fsResult TrySerialize(object instance, out fsData serialized, Type storageType)
		{
			serialized = new fsData(((Guid)instance).ToString());
			return fsResult.Success;
		}

		// Token: 0x06001836 RID: 6198 RVA: 0x0007DD2D File Offset: 0x0007BF2D
		public override fsResult TryDeserialize(fsData data, ref object instance, Type storageType)
		{
			if (data.IsString)
			{
				instance = new Guid(data.AsString);
				return fsResult.Success;
			}
			return fsResult.Fail("fsGuidConverter encountered an unknown JSON data type");
		}

		// Token: 0x06001837 RID: 6199 RVA: 0x0007DD5C File Offset: 0x0007BF5C
		public override object CreateInstance(fsData data, Type storageType)
		{
			return default(Guid);
		}
	}
}
