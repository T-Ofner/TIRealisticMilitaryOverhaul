using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020007BD RID: 1981
	public abstract class TrajectorySolver
	{
		// Token: 0x17000DC6 RID: 3526
		// (get) Token: 0x06004675 RID: 18037 RVA: 0x001CC161 File Offset: 0x001CA361
		// (set) Token: 0x06004676 RID: 18038 RVA: 0x001CC169 File Offset: 0x001CA369
		public double boost_DV_mps { get; protected set; }

		// Token: 0x17000DC7 RID: 3527
		// (get) Token: 0x06004677 RID: 18039 RVA: 0x001CC172 File Offset: 0x001CA372
		// (set) Token: 0x06004678 RID: 18040 RVA: 0x001CC17A File Offset: 0x001CA37A
		public double decel_DV_mps { get; protected set; }

		// Token: 0x17000DC8 RID: 3528
		// (get) Token: 0x06004679 RID: 18041 RVA: 0x001CC183 File Offset: 0x001CA383
		// (set) Token: 0x0600467A RID: 18042 RVA: 0x001CC18B File Offset: 0x001CA38B
		public double DV_mps { get; protected set; }

		// Token: 0x17000DC9 RID: 3529
		// (get) Token: 0x0600467B RID: 18043 RVA: 0x001CC194 File Offset: 0x001CA394
		// (set) Token: 0x0600467C RID: 18044 RVA: 0x001CC19C File Offset: 0x001CA39C
		public virtual TIDateTime launchTime { get; protected set; }

		// Token: 0x17000DCA RID: 3530
		// (get) Token: 0x0600467D RID: 18045 RVA: 0x001CC1A5 File Offset: 0x001CA3A5
		// (set) Token: 0x0600467E RID: 18046 RVA: 0x001CC1AD File Offset: 0x001CA3AD
		public virtual TIDateTime arrivalTime { get; protected set; }

		// Token: 0x17000DCB RID: 3531
		// (get) Token: 0x0600467F RID: 18047 RVA: 0x001CC1B6 File Offset: 0x001CA3B6
		// (set) Token: 0x06004680 RID: 18048 RVA: 0x001CC1BE File Offset: 0x001CA3BE
		public virtual double transitDuration_s { get; protected set; }
	}
}
