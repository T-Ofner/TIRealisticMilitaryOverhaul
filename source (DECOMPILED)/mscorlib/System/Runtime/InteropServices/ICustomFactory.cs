using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x020008E1 RID: 2273
	[ComVisible(true)]
	public interface ICustomFactory
	{
		// Token: 0x06005573 RID: 21875
		MarshalByRefObject CreateInstance(Type serverType);
	}
}
