using System;

namespace Zenject
{
	// Token: 0x0200007B RID: 123
	public interface IFactory<in TParam1, in TParam2, in TParam3, in TParam4, in TParam5, out TValue> : IFactory
	{
		// Token: 0x0600030A RID: 778
		TValue Create(TParam1 param1, TParam2 param2, TParam3 param3, TParam4 param4, TParam5 param5);
	}
}
