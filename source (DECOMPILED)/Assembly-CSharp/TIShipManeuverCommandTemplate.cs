using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;
using PavonisInteractive.TerraInvicta.Actions;

// Token: 0x020003AF RID: 943
public abstract class TIShipManeuverCommandTemplate : TIShipCommandTemplate
{
	// Token: 0x0600117D RID: 4477
	public abstract CombatManeuver Maneuver();

	// Token: 0x0600117E RID: 4478 RVA: 0x000563E4 File Offset: 0x000545E4
	public override bool CommandVisibleToActor(TISpaceShipState ship)
	{
		return true;
	}

	// Token: 0x0600117F RID: 4479 RVA: 0x000563E7 File Offset: 0x000545E7
	public override string GetCommandIconImagePath_On()
	{
		return base.GetCommandIconImagePath_Off();
	}

	// Token: 0x170001F2 RID: 498
	// (get) Token: 0x06001180 RID: 4480 RVA: 0x000563EF File Offset: 0x000545EF
	public override bool TriggersManeuver
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06001181 RID: 4481 RVA: 0x000563F2 File Offset: 0x000545F2
	public override void OnCommandExecute(TISpaceShipState ship, CombatTargetableState target = null)
	{
		ship.faction.playerControl.StartAction(new AddCombatManeuverAction(ship, this.Maneuver()));
		base.OnExecuteCommand(ship);
	}

	// Token: 0x04001061 RID: 4193
	public static readonly List<CombatManeuver> exclusiveManeuvers = new List<CombatManeuver>
	{
		CombatManeuver.Padlock,
		CombatManeuver.AllStop,
		CombatManeuver.MatchVelocity,
		CombatManeuver.DefensiveManuevers
	};
}
