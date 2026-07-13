using System;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting.Lifetime
{
	// Token: 0x02000772 RID: 1906
	[ComVisible(true)]
	public interface ILease
	{
		// Token: 0x17000D17 RID: 3351
		// (get) Token: 0x06004EAB RID: 20139
		TimeSpan CurrentLeaseTime { get; }

		// Token: 0x17000D18 RID: 3352
		// (get) Token: 0x06004EAC RID: 20140
		LeaseState CurrentState { get; }

		// Token: 0x17000D19 RID: 3353
		// (get) Token: 0x06004EAD RID: 20141
		// (set) Token: 0x06004EAE RID: 20142
		TimeSpan InitialLeaseTime { get; set; }

		// Token: 0x17000D1A RID: 3354
		// (get) Token: 0x06004EAF RID: 20143
		// (set) Token: 0x06004EB0 RID: 20144
		TimeSpan RenewOnCallTime { get; set; }

		// Token: 0x17000D1B RID: 3355
		// (get) Token: 0x06004EB1 RID: 20145
		// (set) Token: 0x06004EB2 RID: 20146
		TimeSpan SponsorshipTimeout { get; set; }

		// Token: 0x06004EB3 RID: 20147
		void Register(ISponsor obj);

		// Token: 0x06004EB4 RID: 20148
		void Register(ISponsor obj, TimeSpan renewalTime);

		// Token: 0x06004EB5 RID: 20149
		TimeSpan Renew(TimeSpan renewalTime);

		// Token: 0x06004EB6 RID: 20150
		void Unregister(ISponsor obj);
	}
}
