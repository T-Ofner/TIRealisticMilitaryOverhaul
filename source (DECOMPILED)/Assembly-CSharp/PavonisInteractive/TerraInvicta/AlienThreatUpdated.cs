using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000633 RID: 1587
	public class AlienThreatUpdated : GameEvent
	{
		// Token: 0x0600282B RID: 10283 RVA: 0x000D92E5 File Offset: 0x000D74E5
		public AlienThreatUpdated(TIFactionState faction)
		{
			this.faction = faction;
		}

		// Token: 0x04001E0C RID: 7692
		public TIFactionState faction;
	}
}
