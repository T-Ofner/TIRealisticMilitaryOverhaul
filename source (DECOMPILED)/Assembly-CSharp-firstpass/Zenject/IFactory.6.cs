using System;

namespace Zenject
{
	// Token: 0x0200007A RID: 122
	public interface IFactory<in TParam1, in TParam2, in TParam3, in TParam4, out TValue> : IFactory
	{
		// Token: 0x06000309 RID: 777
		TValue Create(TParam1 param1, TParam2 param2, TParam3 param3, TParam4 param4);
	}
}
