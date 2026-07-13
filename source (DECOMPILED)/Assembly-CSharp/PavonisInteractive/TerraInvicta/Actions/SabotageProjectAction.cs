using System;

namespace PavonisInteractive.TerraInvicta.Actions
{
	// Token: 0x02000A77 RID: 2679
	public class SabotageProjectAction : PlayerAction
	{
		// Token: 0x060064D6 RID: 25814 RVA: 0x002F0B49 File Offset: 0x002EED49
		public SabotageProjectAction(TIMissionState mission, TIProjectTemplate project)
		{
			this.missionID = mission.ID;
			this.project = project;
		}

		// Token: 0x060064D7 RID: 25815 RVA: 0x002F0B64 File Offset: 0x002EED64
		public override void Execute()
		{
			TIMissionState state = this.missionID.GetState<TIMissionState>(false);
			TIPromptQueueState.RemovePromptStatic(state.councilor.faction, state.councilor, state, "PromptSabotageProject", 0);
			state.target.ref_faction.SufferProjectSabotage(this.project);
			TINotificationQueueState.LogMyTechSabotaged(state.councilor.faction, state.target.ref_faction, this.project, state.missionTemplate.hate[(int)state.missionOutcome]);
			if (state.councilor.faction.isActivePlayer)
			{
				state.councilor.faction.UnlockAchievement("sabotageResearch");
			}
		}

		// Token: 0x040046EC RID: 18156
		private GameStateID missionID;

		// Token: 0x040046ED RID: 18157
		private TIProjectTemplate project;
	}
}
