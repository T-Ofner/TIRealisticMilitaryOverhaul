using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x020003B2 RID: 946
public abstract class TIShipManueverCommandTemplate_Spin : TIShipManeuverCommandTemplate
{
	// Token: 0x06001188 RID: 4488
	public abstract CombatManeuver OppositeManeuver();

	// Token: 0x06001189 RID: 4489
	public abstract CombatManeuver CancelManeuver();

	// Token: 0x0600118A RID: 4490
	public abstract CombatManeuver CancelOppositeManeuver();

	// Token: 0x0600118B RID: 4491 RVA: 0x000564AC File Offset: 0x000546AC
	public List<CombatManeuver> RestrictedManeuvers()
	{
		return new List<CombatManeuver>
		{
			this.Maneuver(),
			this.OppositeManeuver(),
			this.CancelOppositeManeuver()
		};
	}

	// Token: 0x0600118C RID: 4492 RVA: 0x000564D7 File Offset: 0x000546D7
	public override bool CommandVisibleToActor(TISpaceShipState ship)
	{
		return !ship.PerformingCombatManeuver(this.Maneuver()) && !ship.PerformingCombatManeuver(this.CancelManeuver());
	}

	// Token: 0x0600118D RID: 4493 RVA: 0x000564F8 File Offset: 0x000546F8
	public override bool ActorCanPerformCommand(TISpaceShipState ship)
	{
		return base.ActorCanPerformCommand(ship) && ship.AvailableDeltaVForCombat_kps() > 0f && !ship.PerformingCombatManeuver(this.RestrictedManeuvers()) && !ship.PerformingCombatManeuver(TIShipManeuverCommandTemplate.exclusiveManeuvers) && ship.CanRotateAndRoll();
	}
}
