using System;

namespace System.Buffers
{
	// Token: 0x020009A6 RID: 2470
	public interface IRetainable
	{
		// Token: 0x06005A58 RID: 23128
		void Retain();

		// Token: 0x06005A59 RID: 23129
		bool Release();
	}
}
