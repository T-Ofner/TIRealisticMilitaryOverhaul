using System;
using System.Runtime.InteropServices;
using System.Security;

namespace System.Runtime.Serialization
{
	// Token: 0x020006D6 RID: 1750
	[ComVisible(true)]
	public interface ISurrogateSelector
	{
		// Token: 0x06004A0C RID: 18956
		[SecurityCritical]
		void ChainSelector(ISurrogateSelector selector);

		// Token: 0x06004A0D RID: 18957
		[SecurityCritical]
		ISerializationSurrogate GetSurrogate(Type type, StreamingContext context, out ISurrogateSelector selector);

		// Token: 0x06004A0E RID: 18958
		[SecurityCritical]
		ISurrogateSelector GetNextSelector();
	}
}
