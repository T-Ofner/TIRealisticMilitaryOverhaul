using System;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting
{
	// Token: 0x0200074E RID: 1870
	[ComVisible(true)]
	public interface IRemotingTypeInfo
	{
		// Token: 0x17000CE5 RID: 3301
		// (get) Token: 0x06004D40 RID: 19776
		// (set) Token: 0x06004D41 RID: 19777
		string TypeName { get; set; }

		// Token: 0x06004D42 RID: 19778
		bool CanCastTo(Type fromType, object o);
	}
}
