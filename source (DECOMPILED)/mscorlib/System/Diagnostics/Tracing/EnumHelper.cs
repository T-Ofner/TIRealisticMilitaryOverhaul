using System;
using System.Reflection;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000A9C RID: 2716
	internal static class EnumHelper<UnderlyingType>
	{
		// Token: 0x060062DD RID: 25309 RVA: 0x00142871 File Offset: 0x00140A71
		public static UnderlyingType Cast<ValueType>(ValueType value)
		{
			return EnumHelper<UnderlyingType>.Caster<ValueType>.Instance(value);
		}

		// Token: 0x060062DE RID: 25310 RVA: 0x00002119 File Offset: 0x00000319
		internal static UnderlyingType Identity(UnderlyingType value)
		{
			return value;
		}

		// Token: 0x04003141 RID: 12609
		private static readonly MethodInfo IdentityInfo = Statics.GetDeclaredStaticMethod(typeof(EnumHelper<UnderlyingType>), "Identity");

		// Token: 0x02000A9D RID: 2717
		// (Invoke) Token: 0x060062E1 RID: 25313
		private delegate UnderlyingType Transformer<ValueType>(ValueType value);

		// Token: 0x02000A9E RID: 2718
		private static class Caster<ValueType>
		{
			// Token: 0x04003142 RID: 12610
			public static readonly EnumHelper<UnderlyingType>.Transformer<ValueType> Instance = (EnumHelper<UnderlyingType>.Transformer<ValueType>)Statics.CreateDelegate(typeof(EnumHelper<UnderlyingType>.Transformer<ValueType>), EnumHelper<UnderlyingType>.IdentityInfo);
		}
	}
}
