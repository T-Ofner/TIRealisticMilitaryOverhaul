using System;
using System.Linq;
using PavonisInteractive.TerraInvicta;
using PavonisInteractive.TerraInvicta.Actions;
using PavonisInteractive.TerraInvicta.Ship;

// Token: 0x020003AD RID: 941
public class DefensiveCommand : TIShipCommandTemplate
{
	// Token: 0x06001175 RID: 4469 RVA: 0x0005614C File Offset: 0x0005434C
	public override int IconPosition()
	{
		return 6;
	}

	// Token: 0x06001176 RID: 4470 RVA: 0x0005614F File Offset: 0x0005434F
	public override bool CommandVisibleToActor(TISpaceShipState ship)
	{
		if (base.CommandVisibleToActor(ship) && !ship.disengageFromCombat)
		{
			return ship.allWeaponTemplates.Any<TIShipWeaponTemplate>((TIShipWeaponTemplate x) => x.defenseMode);
		}
		return false;
	}

	// Token: 0x06001177 RID: 4471 RVA: 0x00056190 File Offset: 0x00054390
	public override void OnCommandExecute(TISpaceShipState ship, CombatTargetableState target = null)
	{
		foreach (IWeapon weapon in GameControl.spaceCombat.combatantLookup[ship].ref_shipController.hull.IterateByClass<IWeapon>())
		{
			if (weapon.fireModes.Any<IFireMode>((IFireMode x) => x.mode == FireMode.Defense))
			{
				ship.faction.playerControl.StartAction(new SetWeaponModeAction(ship, weapon as Weapon, FireMode.Defense));
			}
			else if (weapon.fireModes.Any<IFireMode>((IFireMode x) => x.mode == FireMode.Offense))
			{
				ship.faction.playerControl.StartAction(new SetWeaponModeAction(ship, weapon as Weapon, FireMode.Offense));
			}
		}
	}
}
