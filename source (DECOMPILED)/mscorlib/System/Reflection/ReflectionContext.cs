using System;

namespace System.Reflection
{
	// Token: 0x020002FD RID: 765
	public abstract class ReflectionContext
	{
		// Token: 0x0600210B RID: 8459
		public abstract Assembly MapAssembly(Assembly assembly);

		// Token: 0x0600210C RID: 8460
		public abstract TypeInfo MapType(TypeInfo type);

		// Token: 0x0600210D RID: 8461 RVA: 0x0007F20C File Offset: 0x0007D40C
		public virtual TypeInfo GetTypeForObject(object value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			return this.MapType(value.GetType().GetTypeInfo());
		}
	}
}
