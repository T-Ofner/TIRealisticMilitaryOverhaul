using System;

namespace PavonisInteractive.TerraInvicta.Actions
{
	// Token: 0x02000A3F RID: 2623
	public class AbortMission : PlayerAction
	{
		// Token: 0x0600645E RID: 25694 RVA: 0x002EE878 File Offset: 0x002ECA78
		public AbortMission(TICouncilorState councilor, bool postProcessAbort, TIMissionState.AbortReason reason, TIMissionState mission = null, string abortDetail = "")
		{
			this.councilorID = councilor.ID;
			if (mission != null)
			{
				this.missionID = mission.ID;
			}
			this.postProcessAbort = postProcessAbort;
			this.reason = reason;
			this.abortDetail = abortDetail;
		}

		// Token: 0x0600645F RID: 25695 RVA: 0x002EE8C4 File Offset: 0x002ECAC4
		public override void Execute()
		{
			TICouncilorState state = this.councilorID.GetState<TICouncilorState>(false);
			if (state.HasMission)
			{
				state.activeMission.ResolveMission(this.reason, this.abortDetail);
				return;
			}
			if (this.postProcessAbort)
			{
				TIMissionState state2 = this.missionID.GetState<TIMissionState>(false);
				state2.ref_faction.AddToCurrentResource(state2.resources, state2.missionTemplate.cost.resourceType, false, null);
			}
		}

		// Token: 0x04004653 RID: 18003
		private GameStateID councilorID;

		// Token: 0x04004654 RID: 18004
		private GameStateID missionID;

		// Token: 0x04004655 RID: 18005
		private bool postProcessAbort;

		// Token: 0x04004656 RID: 18006
		private TIMissionState.AbortReason reason;

		// Token: 0x04004657 RID: 18007
		private string abortDetail;
	}
}
