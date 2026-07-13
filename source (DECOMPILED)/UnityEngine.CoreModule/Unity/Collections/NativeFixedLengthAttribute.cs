using System;
using UnityEngine.Scripting;

namespace Unity.Collections
{
	// Token: 0x02000079 RID: 121
	[RequiredByNativeCode]
	[AttributeUsage(AttributeTargets.Field)]
	public sealed class NativeFixedLengthAttribute : Attribute
	{
		// Token: 0x060001FC RID: 508 RVA: 0x00003EC8 File Offset: 0x000020C8
		public NativeFixedLengthAttribute(int fixedLength)
		{
			this.FixedLength = fixedLength;
		}

		// Token: 0x040001C3 RID: 451
		public int FixedLength;
	}
}
