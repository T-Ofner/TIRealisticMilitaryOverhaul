using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000679 RID: 1657
	public class HabSiteSelectedEvent : GameEvent
	{
		// Token: 0x06002874 RID: 10356 RVA: 0x000D98C1 File Offset: 0x000D7AC1
		public HabSiteSelectedEvent(TIHabSiteState habSite)
		{
			this.habSite = habSite;
		}

		// Token: 0x04001E72 RID: 7794
		public TIHabSiteState habSite;
	}
}
