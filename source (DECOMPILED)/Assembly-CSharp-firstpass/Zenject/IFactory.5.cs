using System;

namespace Zenject
{
	// Token: 0x02000079 RID: 121
	public interface IFactory<in TParam1, in TParam2, in TParam3, out TValue> : IFactory
	{
		// Token: 0x06000308 RID: 776
		TValue Create(TParam1 param1, TParam2 param2, TParam3 param3);
	}
}
