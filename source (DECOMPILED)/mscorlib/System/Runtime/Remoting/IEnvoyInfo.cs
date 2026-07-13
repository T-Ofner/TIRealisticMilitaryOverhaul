using System;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Messaging;

namespace System.Runtime.Remoting
{
	// Token: 0x0200074C RID: 1868
	[ComVisible(true)]
	public interface IEnvoyInfo
	{
		// Token: 0x17000CE4 RID: 3300
		// (get) Token: 0x06004D3D RID: 19773
		// (set) Token: 0x06004D3E RID: 19774
		IMessageSink EnvoySinks { get; set; }
	}
}
