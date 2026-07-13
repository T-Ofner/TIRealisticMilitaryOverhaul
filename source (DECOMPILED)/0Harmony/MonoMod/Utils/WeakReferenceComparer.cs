using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace MonoMod.Utils
{
	// Token: 0x020008BB RID: 2235
	[NullableContext(1)]
	[Nullable(new byte[] { 0, 1 })]
	internal sealed class WeakReferenceComparer : EqualityComparer<WeakReference>
	{
		// Token: 0x06002DF5 RID: 11765 RVA: 0x000A06F4 File Offset: 0x0009E8F4
		[NullableContext(2)]
		public override bool Equals(WeakReference x, WeakReference y)
		{
			if (((x != null) ? x.SafeGetTarget() : null) == ((y != null) ? y.SafeGetTarget() : null))
			{
				bool? flag = ((x != null) ? new bool?(x.SafeGetIsAlive()) : null);
				bool? flag2 = ((y != null) ? new bool?(y.SafeGetIsAlive()) : null);
				return (flag.GetValueOrDefault() == flag2.GetValueOrDefault()) & (flag != null == (flag2 != null));
			}
			return false;
		}

		// Token: 0x06002DF6 RID: 11766 RVA: 0x000A0772 File Offset: 0x0009E972
		public override int GetHashCode(WeakReference obj)
		{
			object obj2 = obj.SafeGetTarget();
			if (obj2 == null)
			{
				return 0;
			}
			return obj2.GetHashCode();
		}
	}
}
