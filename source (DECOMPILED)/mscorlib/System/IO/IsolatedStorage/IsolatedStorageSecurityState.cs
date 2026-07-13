using System;
using System.Security;

namespace System.IO.IsolatedStorage
{
	// Token: 0x020003F1 RID: 1009
	public class IsolatedStorageSecurityState : SecurityState
	{
		// Token: 0x06002F82 RID: 12162 RVA: 0x000A9EFF File Offset: 0x000A80FF
		internal IsolatedStorageSecurityState()
		{
		}

		// Token: 0x17000777 RID: 1911
		// (get) Token: 0x06002F83 RID: 12163 RVA: 0x00028BDC File Offset: 0x00026DDC
		public IsolatedStorageSecurityOptions Options
		{
			get
			{
				return IsolatedStorageSecurityOptions.IncreaseQuotaForApplication;
			}
		}

		// Token: 0x17000778 RID: 1912
		// (get) Token: 0x06002F84 RID: 12164 RVA: 0x0002126B File Offset: 0x0001F46B
		// (set) Token: 0x06002F85 RID: 12165 RVA: 0x00002194 File Offset: 0x00000394
		public long Quota
		{
			get
			{
				throw new NotImplementedException();
			}
			set
			{
			}
		}

		// Token: 0x17000779 RID: 1913
		// (get) Token: 0x06002F86 RID: 12166 RVA: 0x0002126B File Offset: 0x0001F46B
		public long UsedSize
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x06002F87 RID: 12167 RVA: 0x0002126B File Offset: 0x0001F46B
		public override void EnsureState()
		{
			throw new NotImplementedException();
		}
	}
}
