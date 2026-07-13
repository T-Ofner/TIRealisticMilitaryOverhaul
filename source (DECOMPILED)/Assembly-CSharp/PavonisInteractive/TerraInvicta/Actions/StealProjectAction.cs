using System;

namespace PavonisInteractive.TerraInvicta.Actions
{
	// Token: 0x02000A94 RID: 2708
	public class StealProjectAction : PlayerAction
	{
		// Token: 0x06006513 RID: 25875 RVA: 0x002F1B65 File Offset: 0x002EFD65
		public StealProjectAction(TIMissionState mission, TIProjectTemplate project)
		{
			this.missionID = mission.ID;
			this.project = project;
		}

		// Token: 0x06006514 RID: 25876 RVA: 0x002F1B80 File Offset: 0x002EFD80
		public override void Execute()
		{
			TIMissionState state = this.missionID.GetState<TIMissionState>(false);
			TIFactionState faction = state.councilor.faction;
			TIPromptQueueState.RemovePromptStatic(faction, state.councilor, state, "PromptStealProject", 0);
			faction.AddAvailableProject(this.project.dataName);
			faction.AddSuspicionForMajorReversal(5f, null);
			TINotificationQueueState.LogMyTechStolen(faction, state.target.ref_faction, this.project, state.missionTemplate.hate[(int)state.missionOutcome]);
			if (faction.isActivePlayer)
			{
				faction.UnlockAchievement("stealTechnology");
			}
		}

		// Token: 0x04004748 RID: 18248
		private GameStateID missionID;

		// Token: 0x04004749 RID: 18249
		private TIProjectTemplate project;
	}
}
