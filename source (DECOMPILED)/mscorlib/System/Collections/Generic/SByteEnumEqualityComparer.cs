using System;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;

namespace System.Collections.Generic
{
	// Token: 0x02000A49 RID: 2633
	[Serializable]
	internal sealed class SByteEnumEqualityComparer<T> : EnumEqualityComparer<T>, ISerializable where T : struct
	{
		// Token: 0x060060C9 RID: 24777 RVA: 0x0013EBB8 File Offset: 0x0013CDB8
		public SByteEnumEqualityComparer()
		{
		}

		// Token: 0x060060CA RID: 24778 RVA: 0x0013EBB8 File Offset: 0x0013CDB8
		public SByteEnumEqualityComparer(SerializationInfo information, StreamingContext context)
		{
		}

		// Token: 0x060060CB RID: 24779 RVA: 0x0013EBC0 File Offset: 0x0013CDC0
		public override int GetHashCode(T obj)
		{
			return ((sbyte)JitHelpers.UnsafeEnumCast<T>(obj)).GetHashCode();
		}
	}
}
