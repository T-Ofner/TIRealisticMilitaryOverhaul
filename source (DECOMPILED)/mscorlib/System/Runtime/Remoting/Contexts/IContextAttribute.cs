using System;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Activation;

namespace System.Runtime.Remoting.Contexts
{
	// Token: 0x02000783 RID: 1923
	[ComVisible(true)]
	public interface IContextAttribute
	{
		// Token: 0x06004F2A RID: 20266
		void GetPropertiesForNewContext(IConstructionCallMessage msg);

		// Token: 0x06004F2B RID: 20267
		bool IsContextOK(Context ctx, IConstructionCallMessage msg);
	}
}
