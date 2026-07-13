using System;

namespace PavonisInteractive.TerraInvicta.Actions
{
	// Token: 0x02000A8B RID: 2699
	public class SetLongTermTechTargetAction : PlayerAction
	{
		// Token: 0x060064FF RID: 25855 RVA: 0x002F1782 File Offset: 0x002EF982
		public SetLongTermTechTargetAction(TIFactionState faction, string dataName)
		{
			this.factionID = faction.ID;
			this.dataName = dataName;
		}

		// Token: 0x06006500 RID: 25856 RVA: 0x002F179D File Offset: 0x002EF99D
		public override void Execute()
		{
			this.factionID.GetState<TIFactionState>(false).SetLongTermTechTarget(this.dataName);
		}

		// Token: 0x04004728 RID: 18216
		public GameStateID factionID;

		// Token: 0x04004729 RID: 18217
		public string dataName;
	}
}
