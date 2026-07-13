using System;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using System.Security;

namespace System.Collections.Generic
{
	// Token: 0x02000A48 RID: 2632
	[Serializable]
	internal class EnumEqualityComparer<T> : EqualityComparer<T>, ISerializable where T : struct
	{
		// Token: 0x060060C2 RID: 24770 RVA: 0x0013EB48 File Offset: 0x0013CD48
		public override bool Equals(T x, T y)
		{
			int num = JitHelpers.UnsafeEnumCast<T>(x);
			int num2 = JitHelpers.UnsafeEnumCast<T>(y);
			return num == num2;
		}

		// Token: 0x060060C3 RID: 24771 RVA: 0x0013EB68 File Offset: 0x0013CD68
		public override int GetHashCode(T obj)
		{
			return JitHelpers.UnsafeEnumCast<T>(obj).GetHashCode();
		}

		// Token: 0x060060C4 RID: 24772 RVA: 0x0013E7ED File Offset: 0x0013C9ED
		public EnumEqualityComparer()
		{
		}

		// Token: 0x060060C5 RID: 24773 RVA: 0x0013E7ED File Offset: 0x0013C9ED
		protected EnumEqualityComparer(SerializationInfo information, StreamingContext context)
		{
		}

		// Token: 0x060060C6 RID: 24774 RVA: 0x0013EB83 File Offset: 0x0013CD83
		[SecurityCritical]
		public void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			if (Type.GetTypeCode(Enum.GetUnderlyingType(typeof(T))) != TypeCode.Int32)
			{
				info.SetType(typeof(ObjectEqualityComparer<T>));
			}
		}

		// Token: 0x060060C7 RID: 24775 RVA: 0x0013EBAD File Offset: 0x0013CDAD
		public override bool Equals(object obj)
		{
			return obj is EnumEqualityComparer<T>;
		}

		// Token: 0x060060C8 RID: 24776 RVA: 0x0013E26A File Offset: 0x0013C46A
		public override int GetHashCode()
		{
			return base.GetType().Name.GetHashCode();
		}
	}
}
