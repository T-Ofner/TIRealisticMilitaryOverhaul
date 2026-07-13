using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200038B RID: 907
public abstract class TIFleetManueverCommandTemplate_Spin : TIFleetManeuverCommandTemplate
{
	// Token: 0x06001084 RID: 4228
	public abstract CombatManeuver OppositeManeuver();

	// Token: 0x06001085 RID: 4229
	public abstract CombatManeuver CancelManeuver();

	// Token: 0x06001086 RID: 4230
	public abstract CombatManeuver CancelOppositeManeuver();

	// Token: 0x06001087 RID: 4231 RVA: 0x00054955 File Offset: 0x00052B55
	public List<CombatManeuver> RestrictedManeuvers()
	{
		return new List<CombatManeuver>
		{
			this.Maneuver(),
			this.OppositeManeuver(),
			this.CancelOppositeManeuver()
		};
	}

	// Token: 0x06001088 RID: 4232 RVA: 0x00054980 File Offset: 0x00052B80
	public override bool CommandVisibleToPlayer(List<TISpaceShipState> playerShips)
	{
		return playerShips.Any<TISpaceShipState>((TISpaceShipState x) => !x.PerformingCombatManeuver(this.Maneuver()) && !x.PerformingCombatManeuver(this.CancelManeuver()));
	}

	// Token: 0x06001089 RID: 4233 RVA: 0x00054994 File Offset: 0x00052B94
	public override bool PlayerCanIssueCommand(List<TISpaceShipState> playerShips)
	{
		return base.PlayerCanIssueCommand(playerShips) && playerShips.Any<TISpaceShipState>((TISpaceShipState x) => x.AvailableDeltaVForCombat_kps() > 0f && !x.PerformingCombatManeuver(this.RestrictedManeuvers()) && !x.PerformingCombatManeuver(TIFleetManeuverCommandTemplate.exclusiveManeuvers) && x.CanRotateAndRoll());
	}
}
