using System;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;

namespace System.Collections.Generic
{
	// Token: 0x02000A4A RID: 2634
	[Serializable]
	internal sealed class ShortEnumEqualityComparer<T> : EnumEqualityComparer<T>, ISerializable where T : struct
	{
		// Token: 0x060060CC RID: 24780 RVA: 0x0013EBB8 File Offset: 0x0013CDB8
		public ShortEnumEqualityComparer()
		{
		}

		// Token: 0x060060CD RID: 24781 RVA: 0x0013EBB8 File Offset: 0x0013CDB8
		public ShortEnumEqualityComparer(SerializationInfo information, StreamingContext context)
		{
		}

		// Token: 0x060060CE RID: 24782 RVA: 0x0013EBDC File Offset: 0x0013CDDC
		public override int GetHashCode(T obj)
		{
			return ((short)JitHelpers.UnsafeEnumCast<T>(obj)).GetHashCode();
		}
	}
}
