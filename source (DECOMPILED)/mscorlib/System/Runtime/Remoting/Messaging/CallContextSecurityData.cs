using System;
using System.Security.Principal;

namespace System.Runtime.Remoting.Messaging
{
	// Token: 0x020007F5 RID: 2037
	[Serializable]
	internal class CallContextSecurityData : ICloneable
	{
		// Token: 0x17000DEC RID: 3564
		// (get) Token: 0x060051C9 RID: 20937 RVA: 0x00121974 File Offset: 0x0011FB74
		// (set) Token: 0x060051CA RID: 20938 RVA: 0x0012197C File Offset: 0x0011FB7C
		internal IPrincipal Principal
		{
			get
			{
				return this._principal;
			}
			set
			{
				this._principal = value;
			}
		}

		// Token: 0x17000DED RID: 3565
		// (get) Token: 0x060051CB RID: 20939 RVA: 0x00121985 File Offset: 0x0011FB85
		internal bool HasInfo
		{
			get
			{
				return this._principal != null;
			}
		}

		// Token: 0x060051CC RID: 20940 RVA: 0x00121990 File Offset: 0x0011FB90
		public object Clone()
		{
			return new CallContextSecurityData
			{
				_principal = this._principal
			};
		}

		// Token: 0x04002AD0 RID: 10960
		private IPrincipal _principal;
	}
}
