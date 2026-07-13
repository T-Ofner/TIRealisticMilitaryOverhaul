using System;

namespace System
{
	// Token: 0x02000198 RID: 408
	public interface IProgress<in T>
	{
		// Token: 0x06001129 RID: 4393
		void Report(T value);
	}
}
