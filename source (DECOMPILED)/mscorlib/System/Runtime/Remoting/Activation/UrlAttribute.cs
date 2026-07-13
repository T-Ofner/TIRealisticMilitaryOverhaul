using System;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Contexts;
using System.Security;

namespace System.Runtime.Remoting.Activation
{
	// Token: 0x020007C4 RID: 1988
	[ComVisible(true)]
	[Serializable]
	public sealed class UrlAttribute : ContextAttribute
	{
		// Token: 0x06005046 RID: 20550 RVA: 0x0011FA2F File Offset: 0x0011DC2F
		public UrlAttribute(string callsiteURL)
			: base(callsiteURL)
		{
			this.url = callsiteURL;
		}

		// Token: 0x17000D84 RID: 3460
		// (get) Token: 0x06005047 RID: 20551 RVA: 0x0011FA3F File Offset: 0x0011DC3F
		public string UrlValue
		{
			get
			{
				return this.url;
			}
		}

		// Token: 0x06005048 RID: 20552 RVA: 0x0011FA47 File Offset: 0x0011DC47
		public override bool Equals(object o)
		{
			return o is UrlAttribute && ((UrlAttribute)o).UrlValue == this.url;
		}

		// Token: 0x06005049 RID: 20553 RVA: 0x0011FA69 File Offset: 0x0011DC69
		public override int GetHashCode()
		{
			return this.url.GetHashCode();
		}

		// Token: 0x0600504A RID: 20554 RVA: 0x00002194 File Offset: 0x00000394
		[ComVisible(true)]
		[SecurityCritical]
		public override void GetPropertiesForNewContext(IConstructionCallMessage ctorMsg)
		{
		}

		// Token: 0x0600504B RID: 20555 RVA: 0x00003B29 File Offset: 0x00001D29
		[SecurityCritical]
		[ComVisible(true)]
		public override bool IsContextOK(Context ctx, IConstructionCallMessage msg)
		{
			return true;
		}

		// Token: 0x04002A76 RID: 10870
		private string url;
	}
}
