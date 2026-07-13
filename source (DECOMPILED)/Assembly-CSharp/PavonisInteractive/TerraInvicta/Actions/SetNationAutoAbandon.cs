using System;

namespace PavonisInteractive.TerraInvicta.Actions
{
	// Token: 0x02000A8C RID: 2700
	public class SetNationAutoAbandon : PlayerAction
	{
		// Token: 0x06006501 RID: 25857 RVA: 0x002F17B6 File Offset: 0x002EF9B6
		public SetNationAutoAbandon(TIFactionState faction, TINationState nation, bool newSetting)
		{
			this.factionID = faction.ID;
			this.nationID = nation.ID;
			this.newSetting = newSetting;
		}

		// Token: 0x06006502 RID: 25858 RVA: 0x002F17E0 File Offset: 0x002EF9E0
		public override void Execute()
		{
			TINationState state = this.nationID.GetState<TINationState>(false);
			this.factionID.GetState<TIFactionState>(false).SetPermaAbandonNationStatus(state, this.newSetting);
		}

		// Token: 0x0400472A RID: 18218
		private GameStateID factionID;

		// Token: 0x0400472B RID: 18219
		private GameStateID nationID;

		// Token: 0x0400472C RID: 18220
		private readonly bool newSetting;
	}
}
