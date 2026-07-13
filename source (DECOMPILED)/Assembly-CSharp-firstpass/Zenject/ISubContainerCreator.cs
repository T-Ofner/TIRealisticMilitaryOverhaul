using System;
using System.Collections.Generic;

namespace Zenject
{
	// Token: 0x02000109 RID: 265
	public interface ISubContainerCreator
	{
		// Token: 0x0600061C RID: 1564
		DiContainer CreateSubContainer(List<TypeValuePair> args, InjectContext context);
	}
}
