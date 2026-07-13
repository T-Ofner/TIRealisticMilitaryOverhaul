using System;

namespace Zenject
{
	// Token: 0x02000078 RID: 120
	public interface IFactory<in TParam1, in TParam2, out TValue> : IFactory
	{
		// Token: 0x06000307 RID: 775
		TValue Create(TParam1 param1, TParam2 param2);
	}
}
