using System;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting.Lifetime
{
	// Token: 0x02000779 RID: 1913
	[ComVisible(true)]
	public sealed class LifetimeServices
	{
		// Token: 0x06004EDA RID: 20186 RVA: 0x00002111 File Offset: 0x00000311
		[Obsolete("Call the static methods directly on this type instead", true)]
		public LifetimeServices()
		{
		}

		// Token: 0x17000D22 RID: 3362
		// (get) Token: 0x06004EDB RID: 20187 RVA: 0x0011CBA3 File Offset: 0x0011ADA3
		// (set) Token: 0x06004EDC RID: 20188 RVA: 0x0011CBAA File Offset: 0x0011ADAA
		public static TimeSpan LeaseManagerPollTime
		{
			get
			{
				return LifetimeServices._leaseManagerPollTime;
			}
			set
			{
				LifetimeServices._leaseManagerPollTime = value;
				LifetimeServices._leaseManager.SetPollTime(value);
			}
		}

		// Token: 0x17000D23 RID: 3363
		// (get) Token: 0x06004EDD RID: 20189 RVA: 0x0011CBBD File Offset: 0x0011ADBD
		// (set) Token: 0x06004EDE RID: 20190 RVA: 0x0011CBC4 File Offset: 0x0011ADC4
		public static TimeSpan LeaseTime
		{
			get
			{
				return LifetimeServices._leaseTime;
			}
			set
			{
				LifetimeServices._leaseTime = value;
			}
		}

		// Token: 0x17000D24 RID: 3364
		// (get) Token: 0x06004EDF RID: 20191 RVA: 0x0011CBCC File Offset: 0x0011ADCC
		// (set) Token: 0x06004EE0 RID: 20192 RVA: 0x0011CBD3 File Offset: 0x0011ADD3
		public static TimeSpan RenewOnCallTime
		{
			get
			{
				return LifetimeServices._renewOnCallTime;
			}
			set
			{
				LifetimeServices._renewOnCallTime = value;
			}
		}

		// Token: 0x17000D25 RID: 3365
		// (get) Token: 0x06004EE1 RID: 20193 RVA: 0x0011CBDB File Offset: 0x0011ADDB
		// (set) Token: 0x06004EE2 RID: 20194 RVA: 0x0011CBE2 File Offset: 0x0011ADE2
		public static TimeSpan SponsorshipTimeout
		{
			get
			{
				return LifetimeServices._sponsorshipTimeout;
			}
			set
			{
				LifetimeServices._sponsorshipTimeout = value;
			}
		}

		// Token: 0x06004EE3 RID: 20195 RVA: 0x0011CBEA File Offset: 0x0011ADEA
		internal static void TrackLifetime(ServerIdentity identity)
		{
			LifetimeServices._leaseManager.TrackLifetime(identity);
		}

		// Token: 0x06004EE4 RID: 20196 RVA: 0x0011CBF7 File Offset: 0x0011ADF7
		internal static void StopTrackingLifetime(ServerIdentity identity)
		{
			LifetimeServices._leaseManager.StopTrackingLifetime(identity);
		}

		// Token: 0x04002A13 RID: 10771
		private static TimeSpan _leaseManagerPollTime = TimeSpan.FromSeconds(10.0);

		// Token: 0x04002A14 RID: 10772
		private static TimeSpan _leaseTime = TimeSpan.FromMinutes(5.0);

		// Token: 0x04002A15 RID: 10773
		private static TimeSpan _renewOnCallTime = TimeSpan.FromMinutes(2.0);

		// Token: 0x04002A16 RID: 10774
		private static TimeSpan _sponsorshipTimeout = TimeSpan.FromMinutes(2.0);

		// Token: 0x04002A17 RID: 10775
		private static LeaseManager _leaseManager = new LeaseManager();
	}
}
