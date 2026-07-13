using System;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting.Contexts
{
	// Token: 0x02000784 RID: 1924
	[ComVisible(true)]
	public interface IContextProperty
	{
		// Token: 0x17000D35 RID: 3381
		// (get) Token: 0x06004F2C RID: 20268
		string Name { get; }

		// Token: 0x06004F2D RID: 20269
		void Freeze(Context newContext);

		// Token: 0x06004F2E RID: 20270
		bool IsNewContextOK(Context newCtx);
	}
}
