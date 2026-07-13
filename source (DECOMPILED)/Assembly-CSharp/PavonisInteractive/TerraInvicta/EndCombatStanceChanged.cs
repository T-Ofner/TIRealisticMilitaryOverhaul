using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020006B8 RID: 1720
	public class EndCombatStanceChanged : GameEvent
	{
		// Token: 0x060028B7 RID: 10423 RVA: 0x000D9CF4 File Offset: 0x000D7EF4
		public EndCombatStanceChanged(TIFactionState faction)
		{
			this.faction = faction;
		}

		// Token: 0x04001EBC RID: 7868
		public readonly TIFactionState faction;
	}
}
