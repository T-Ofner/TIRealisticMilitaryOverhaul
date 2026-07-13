using System;

namespace System.Buffers
{
	// Token: 0x02000475 RID: 1141
	internal interface IPinnable
	{
		// Token: 0x060018F5 RID: 6389
		MemoryHandle Pin(int elementIndex);

		// Token: 0x060018F6 RID: 6390
		void Unpin();
	}
}
