using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200072E RID: 1838
	public abstract class FactionGoal_FriendlyRelations : FactionGoal_Faction
	{
		// Token: 0x170006D6 RID: 1750
		// (get) Token: 0x06002E40 RID: 11840 RVA: 0x000FBBD9 File Offset: 0x000F9DD9
		// (set) Token: 0x06002E41 RID: 11841 RVA: 0x000FBBE1 File Offset: 0x000F9DE1
		public float yesterdaysHate { get; protected set; }

		// Token: 0x06002E42 RID: 11842 RVA: 0x000FBBEC File Offset: 0x000F9DEC
		public bool CheckAbortMissionForViolationOfPact(TICouncilorState councilor)
		{
			return councilor.HasMission && this.missionPayoffMultipliersAgainstTarget != null && councilor.activeMission.target.ref_faction == base.targetFaction && this.missionPayoffMultipliersAgainstTarget.ContainsKey(councilor.activeMission.missionTemplate.dataName) && this.missionPayoffMultipliersAgainstTarget[councilor.activeMission.missionTemplate.dataName] <= 0f;
		}
	}
}
