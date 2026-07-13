using System;

namespace PavonisInteractive.TerraInvicta.Actions
{
	// Token: 0x02000A8E RID: 2702
	public class SetPlanetTagAction : PlayerAction
	{
		// Token: 0x06006505 RID: 25861 RVA: 0x002F1861 File Offset: 0x002EFA61
		public SetPlanetTagAction(TISpaceBodyState body, PlayerTag tag)
		{
			this.spaceBodyID = body.ID;
			this.tag = tag;
		}

		// Token: 0x06006506 RID: 25862 RVA: 0x002F187C File Offset: 0x002EFA7C
		public override void Execute()
		{
			this.spaceBodyID.GetState<TISpaceBodyState>(false).ChangePlayerTag(this.tag);
		}

		// Token: 0x04004731 RID: 18225
		private GameStateID spaceBodyID;

		// Token: 0x04004732 RID: 18226
		private PlayerTag tag;
	}
}
