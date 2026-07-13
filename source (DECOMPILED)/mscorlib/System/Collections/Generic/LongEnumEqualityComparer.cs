using System;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using System.Security;

namespace System.Collections.Generic
{
	// Token: 0x02000A4B RID: 2635
	[Serializable]
	internal sealed class LongEnumEqualityComparer<T> : EqualityComparer<T>, ISerializable where T : struct
	{
		// Token: 0x060060CF RID: 24783 RVA: 0x0013EBF8 File Offset: 0x0013CDF8
		public override bool Equals(T x, T y)
		{
			long num = JitHelpers.UnsafeEnumCastLong<T>(x);
			long num2 = JitHelpers.UnsafeEnumCastLong<T>(y);
			return num == num2;
		}

		// Token: 0x060060D0 RID: 24784 RVA: 0x0013EC18 File Offset: 0x0013CE18
		public override int GetHashCode(T obj)
		{
			return JitHelpers.UnsafeEnumCastLong<T>(obj).GetHashCode();
		}

		// Token: 0x060060D1 RID: 24785 RVA: 0x0013EC33 File Offset: 0x0013CE33
		public override bool Equals(object obj)
		{
			return obj is LongEnumEqualityComparer<T>;
		}

		// Token: 0x060060D2 RID: 24786 RVA: 0x0013E26A File Offset: 0x0013C46A
		public override int GetHashCode()
		{
			return base.GetType().Name.GetHashCode();
		}

		// Token: 0x060060D3 RID: 24787 RVA: 0x0013E7ED File Offset: 0x0013C9ED
		public LongEnumEqualityComparer()
		{
		}

		// Token: 0x060060D4 RID: 24788 RVA: 0x0013E7ED File Offset: 0x0013C9ED
		public LongEnumEqualityComparer(SerializationInfo information, StreamingContext context)
		{
		}

		// Token: 0x060060D5 RID: 24789 RVA: 0x0013EC3E File Offset: 0x0013CE3E
		[SecurityCritical]
		public void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(ObjectEqualityComparer<T>));
		}
	}
}
