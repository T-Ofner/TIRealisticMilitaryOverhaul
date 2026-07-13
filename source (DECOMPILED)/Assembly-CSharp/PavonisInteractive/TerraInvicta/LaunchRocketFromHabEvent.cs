using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000600 RID: 1536
	public class LaunchRocketFromHabEvent : GameEvent
	{
		// Token: 0x060027F8 RID: 10232 RVA: 0x000D8F29 File Offset: 0x000D7129
		public LaunchRocketFromHabEvent(TIHabState launchSite)
		{
			this.launchSite = launchSite;
		}

		// Token: 0x04001DC3 RID: 7619
		public TIHabState launchSite;
	}
}
