using System;
using System.Text;

namespace System
{
	// Token: 0x02000247 RID: 583
	internal interface ModifierSpec
	{
		// Token: 0x06001B53 RID: 6995
		Type Resolve(Type type);

		// Token: 0x06001B54 RID: 6996
		StringBuilder Append(StringBuilder sb);
	}
}
