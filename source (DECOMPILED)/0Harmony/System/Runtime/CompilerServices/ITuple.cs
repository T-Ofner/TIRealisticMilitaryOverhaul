using System;

namespace System.Runtime.CompilerServices
{
	// Token: 0x0200049C RID: 1180
	[NullableContext(2)]
	internal interface ITuple
	{
		// Token: 0x170005B9 RID: 1465
		// (get) Token: 0x06001A0A RID: 6666
		int Length { get; }

		// Token: 0x170005BA RID: 1466
		object this[int index] { get; }
	}
}
