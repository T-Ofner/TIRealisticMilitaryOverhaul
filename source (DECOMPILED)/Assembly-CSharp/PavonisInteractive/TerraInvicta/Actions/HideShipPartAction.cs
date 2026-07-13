using System;

namespace PavonisInteractive.TerraInvicta.Actions
{
	// Token: 0x02000A6E RID: 2670
	public class HideShipPartAction : PlayerAction
	{
		// Token: 0x060064C1 RID: 25793 RVA: 0x002F0711 File Offset: 0x002EE911
		public HideShipPartAction(TIFactionState faction, TIShipPartTemplate part, bool setHidden)
		{
			this.factionID = faction.ID;
			this.part = part;
			this.setHidden = setHidden;
		}

		// Token: 0x060064C2 RID: 25794 RVA: 0x002F0734 File Offset: 0x002EE934
		public override void Execute()
		{
			TIFactionState state = this.factionID.GetState<TIFactionState>(false);
			if (this.setHidden)
			{
				state.SetShipPartObsolete(this.part, true);
				return;
			}
			state.SetShipPartNotObsolete(this.part, true);
		}

		// Token: 0x040046D1 RID: 18129
		public GameStateID factionID;

		// Token: 0x040046D2 RID: 18130
		public TIShipPartTemplate part;

		// Token: 0x040046D3 RID: 18131
		public bool setHidden;
	}
}
