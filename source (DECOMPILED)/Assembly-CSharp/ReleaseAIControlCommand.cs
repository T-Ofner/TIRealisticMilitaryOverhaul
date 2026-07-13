using System;
using PavonisInteractive.TerraInvicta;
using PavonisInteractive.TerraInvicta.Actions;
using PavonisInteractive.TerraInvicta.Ship;

// Token: 0x020003A7 RID: 935
public class ReleaseAIControlCommand : TIShipCommandTemplate
{
	// Token: 0x06001155 RID: 4437 RVA: 0x000559E0 File Offset: 0x00053BE0
	public override int IconPosition()
	{
		return 11;
	}

	// Token: 0x06001156 RID: 4438 RVA: 0x000559E4 File Offset: 0x00053BE4
	public override bool CommandVisibleToActor(TISpaceShipState ship)
	{
		return ship.combatAIControl && !ship.faction.player.isAI;
	}

	// Token: 0x06001157 RID: 4439 RVA: 0x00055A03 File Offset: 0x00053C03
	public override bool ActorCanPerformCommand(TISpaceShipState ship)
	{
		return ship.combatAIControl && !ship.faction.player.isAI;
	}

	// Token: 0x06001158 RID: 4440 RVA: 0x00055A24 File Offset: 0x00053C24
	public override void OnCommandExecute(TISpaceShipState ship, CombatTargetableState target = null)
	{
		ship.faction.playerControl.StartAction(new SetAIControlAction(ship, false));
		foreach (IWeapon weapon in GameControl.spaceCombat.combatantLookup[ship].ref_shipController.hull.IterateByClass<IWeapon>())
		{
			foreach (IFireMode fireMode in weapon.fireModes)
			{
				if (fireMode.mode == FireMode.Guardian)
				{
					(fireMode as GuardianFireMode).SetAIManagement(false);
				}
			}
		}
		base.OnExecuteCommand(ship);
	}
}
