using System;
using System.Collections.Generic;

namespace Zenject
{
	// Token: 0x020000E5 RID: 229
	public interface IProvider
	{
		// Token: 0x060005A4 RID: 1444
		Type GetInstanceType(InjectContext context);

		// Token: 0x060005A5 RID: 1445
		IEnumerator<List<object>> GetAllInstancesWithInjectSplit(InjectContext context, List<TypeValuePair> args);
	}
}
