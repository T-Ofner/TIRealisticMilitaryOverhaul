using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200038E RID: 910
public abstract class CancelFleetSpinCommand : TIFleetManeuverCommandTemplate
{
	// Token: 0x0600109B RID: 4251 RVA: 0x00054AA4 File Offset: 0x00052CA4
	public override bool CommandVisibleToPlayer(List<TISpaceShipState> playerShips)
	{
		return base.CommandVisibleToPlayer(playerShips) && playerShips.Any<TISpaceShipState>((TISpaceShipState x) => x.PerformingCombatManeuver(this.CancelManeuver()));
	}

	// Token: 0x0600109C RID: 4252 RVA: 0x00054AC3 File Offset: 0x00052CC3
	public override bool PlayerCanIssueCommand(List<TISpaceShipState> playerShips)
	{
		return base.PlayerCanIssueCommand(playerShips) && playerShips.Any<TISpaceShipState>((TISpaceShipState x) => x.PerformingCombatManeuver(this.CancelManeuver()) && !x.PerformingCombatManeuver(this.Maneuver()) && x.CanRotateAndRoll());
	}

	// Token: 0x0600109D RID: 4253
	public abstract CombatManeuver CancelManeuver();
}
