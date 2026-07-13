using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020005FF RID: 1535
	public class LaunchRocketEvent : GameEvent
	{
		// Token: 0x060027F7 RID: 10231 RVA: 0x000D8F1A File Offset: 0x000D711A
		public LaunchRocketEvent(TIRegionSpaceFacilityState launchSite)
		{
			this.launchSite = launchSite;
		}

		// Token: 0x04001DC2 RID: 7618
		public TIRegionSpaceFacilityState launchSite;
	}
}
