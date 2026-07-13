using System;

namespace System
{
	// Token: 0x0200023E RID: 574
	internal interface TypeName : IEquatable<TypeName>
	{
		// Token: 0x170003A9 RID: 937
		// (get) Token: 0x06001B31 RID: 6961
		string DisplayName { get; }

		// Token: 0x06001B32 RID: 6962
		TypeName NestedName(TypeIdentifier innerName);
	}
}
