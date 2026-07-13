using System;

namespace Zenject
{
	// Token: 0x02000077 RID: 119
	public interface IFactory<in TParam1, out TValue> : IFactory
	{
		// Token: 0x06000306 RID: 774
		TValue Create(TParam1 param);
	}
}
