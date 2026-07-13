using System;
using PavonisInteractive.TerraInvicta;
using PavonisInteractive.TerraInvicta.Actions;
using PavonisInteractive.TerraInvicta.Ship;

// Token: 0x020003A6 RID: 934
public class SetAIControlCommand : TIShipCommandTemplate
{
	// Token: 0x06001150 RID: 4432 RVA: 0x000558F5 File Offset: 0x00053AF5
	public override int IconPosition()
	{
		return 11;
	}

	// Token: 0x06001151 RID: 4433 RVA: 0x000558F9 File Offset: 0x00053AF9
	public override bool CommandVisibleToActor(TISpaceShipState ship)
	{
		return !ship.combatAIControl;
	}

	// Token: 0x06001152 RID: 4434 RVA: 0x00055904 File Offset: 0x00053B04
	public override bool ActorCanPerformCommand(TISpaceShipState ship)
	{
		return !ship.combatAIControl;
	}

	// Token: 0x06001153 RID: 4435 RVA: 0x00055910 File Offset: 0x00053B10
	public override void OnCommandExecute(TISpaceShipState ship, CombatTargetableState target = null)
	{
		ship.faction.playerControl.StartAction(new SetAIControlAction(ship, true));
		foreach (IWeapon weapon in GameControl.spaceCombat.combatantLookup[ship].ref_shipController.hull.IterateByClass<IWeapon>())
		{
			foreach (IFireMode fireMode in weapon.fireModes)
			{
				if (fireMode.mode == FireMode.Guardian)
				{
					(fireMode as GuardianFireMode).SetAIManagement(true);
				}
			}
		}
		base.OnExecuteCommand(ship);
	}
}
