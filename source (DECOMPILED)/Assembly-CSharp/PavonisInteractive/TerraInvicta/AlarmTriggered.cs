using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200069F RID: 1695
	public class AlarmTriggered : GameEvent
	{
		// Token: 0x0600289E RID: 10398 RVA: 0x000D9B45 File Offset: 0x000D7D45
		public AlarmTriggered(TIFactionState faction, TIGameState target)
		{
			this.triggeringFaction = faction;
			this.target = target;
		}

		// Token: 0x04001E9B RID: 7835
		public TIFactionState triggeringFaction;

		// Token: 0x04001E9C RID: 7836
		public TIGameState target;
	}
}
