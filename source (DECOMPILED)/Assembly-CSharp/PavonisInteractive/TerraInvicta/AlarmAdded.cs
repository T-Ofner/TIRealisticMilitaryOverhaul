using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200069E RID: 1694
	public class AlarmAdded : GameEvent
	{
		// Token: 0x0600289D RID: 10397 RVA: 0x000D9B2F File Offset: 0x000D7D2F
		public AlarmAdded(TIFactionState faction, TIDateTime dateTime)
		{
			this.faction = faction;
			this.dateTime = dateTime;
		}

		// Token: 0x04001E99 RID: 7833
		public TIFactionState faction;

		// Token: 0x04001E9A RID: 7834
		public TIDateTime dateTime;
	}
}
