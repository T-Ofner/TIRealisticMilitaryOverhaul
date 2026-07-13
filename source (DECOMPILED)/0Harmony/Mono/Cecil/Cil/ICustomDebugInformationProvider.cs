using System;
using Mono.Collections.Generic;

namespace Mono.Cecil.Cil
{
	// Token: 0x020002F6 RID: 758
	internal interface ICustomDebugInformationProvider : IMetadataTokenProvider
	{
		// Token: 0x1700050F RID: 1295
		// (get) Token: 0x0600135F RID: 4959
		bool HasCustomDebugInformations { get; }

		// Token: 0x17000510 RID: 1296
		// (get) Token: 0x06001360 RID: 4960
		Collection<CustomDebugInformation> CustomDebugInformations { get; }
	}
}
