using System;

namespace Zenject
{
	// Token: 0x02000076 RID: 118
	public interface IFactory<out TValue> : IFactory
	{
		// Token: 0x06000305 RID: 773
		TValue Create();
	}
}
