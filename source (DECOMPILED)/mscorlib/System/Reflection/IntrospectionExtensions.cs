using System;

namespace System.Reflection
{
	// Token: 0x020002E1 RID: 737
	public static class IntrospectionExtensions
	{
		// Token: 0x0600205D RID: 8285 RVA: 0x0007E304 File Offset: 0x0007C504
		public static TypeInfo GetTypeInfo(this Type type)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			IReflectableType reflectableType = (IReflectableType)type;
			if (reflectableType == null)
			{
				return null;
			}
			return reflectableType.GetTypeInfo();
		}
	}
}
