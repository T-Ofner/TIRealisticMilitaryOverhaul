using System;
using System.Runtime.Remoting.Messaging;

namespace System.Runtime.Remoting
{
	// Token: 0x0200074A RID: 1866
	[Serializable]
	internal class EnvoyInfo : IEnvoyInfo
	{
		// Token: 0x06004D38 RID: 19768 RVA: 0x00116F85 File Offset: 0x00115185
		public EnvoyInfo(IMessageSink sinks)
		{
			this.envoySinks = sinks;
		}

		// Token: 0x17000CE2 RID: 3298
		// (get) Token: 0x06004D39 RID: 19769 RVA: 0x00116F94 File Offset: 0x00115194
		// (set) Token: 0x06004D3A RID: 19770 RVA: 0x00116F9C File Offset: 0x0011519C
		public IMessageSink EnvoySinks
		{
			get
			{
				return this.envoySinks;
			}
			set
			{
				this.envoySinks = value;
			}
		}

		// Token: 0x04002993 RID: 10643
		private IMessageSink envoySinks;
	}
}
