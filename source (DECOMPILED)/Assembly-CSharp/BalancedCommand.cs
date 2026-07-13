using System;
using System.Linq;
using PavonisInteractive.TerraInvicta;
using PavonisInteractive.TerraInvicta.Actions;
using PavonisInteractive.TerraInvicta.Ship;

// Token: 0x020003AC RID: 940
public class BalancedCommand : TIShipCommandTemplate
{
	// Token: 0x06001171 RID: 4465 RVA: 0x00055FB0 File Offset: 0x000541B0
	public override int IconPosition()
	{
		return 5;
	}

	// Token: 0x06001172 RID: 4466 RVA: 0x00055FB3 File Offset: 0x000541B3
	public override bool CommandVisibleToActor(TISpaceShipState ship)
	{
		if (base.CommandVisibleToActor(ship) && !ship.disengageFromCombat)
		{
			return ship.allWeaponTemplates.Any<TIShipWeaponTemplate>((TIShipWeaponTemplate x) => x.attackMode);
		}
		return false;
	}

	// Token: 0x06001173 RID: 4467 RVA: 0x00055FF4 File Offset: 0x000541F4
	public override void OnCommandExecute(TISpaceShipState ship, CombatTargetableState target = null)
	{
		foreach (IWeapon weapon in GameControl.spaceCombat.combatantLookup[ship].ref_shipController.hull.IterateByClass<IWeapon>())
		{
			if (weapon.fireModes.Any<IFireMode>((IFireMode x) => x.mode == FireMode.Guardian))
			{
				ship.faction.playerControl.StartAction(new SetWeaponModeAction(ship, weapon as Weapon, FireMode.Guardian));
			}
			else if (weapon.fireModes.Any<IFireMode>((IFireMode x) => x.mode == FireMode.Offense))
			{
				ship.faction.playerControl.StartAction(new SetWeaponModeAction(ship, weapon as Weapon, FireMode.Offense));
			}
			else if (weapon.fireModes.Any<IFireMode>((IFireMode x) => x.mode == FireMode.Defense))
			{
				ship.faction.playerControl.StartAction(new SetWeaponModeAction(ship, weapon as Weapon, FireMode.Defense));
			}
		}
		base.OnExecuteCommand(ship);
	}
}
