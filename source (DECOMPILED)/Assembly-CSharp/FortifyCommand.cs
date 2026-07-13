using System;
using System.Linq;
using PavonisInteractive.TerraInvicta;
using PavonisInteractive.TerraInvicta.Actions;
using PavonisInteractive.TerraInvicta.Ship;

// Token: 0x020003AE RID: 942
public class FortifyCommand : TIShipCommandTemplate
{
	// Token: 0x06001179 RID: 4473 RVA: 0x00056294 File Offset: 0x00054494
	public override int IconPosition()
	{
		return 7;
	}

	// Token: 0x0600117A RID: 4474 RVA: 0x00056297 File Offset: 0x00054497
	public override bool CommandVisibleToActor(TISpaceShipState ship)
	{
		return base.CommandVisibleToActor(ship) && !ship.disengageFromCombat && ship.allWeaponTemplates.Count > 0;
	}

	// Token: 0x0600117B RID: 4475 RVA: 0x000562BC File Offset: 0x000544BC
	public override void OnCommandExecute(TISpaceShipState ship, CombatTargetableState target = null)
	{
		foreach (IWeapon weapon in GameControl.spaceCombat.combatantLookup[ship].ref_shipController.hull.IterateByClass<IWeapon>())
		{
			if (weapon.fireModes.Any<IFireMode>((IFireMode x) => x.mode == FireMode.Defense))
			{
				if (weapon.fireModes.Any<IFireMode>((IFireMode x) => x.mode == FireMode.Salvo))
				{
					ship.faction.playerControl.StartAction(new SetWeaponModeAction(ship, weapon as Weapon, FireMode.Idle));
				}
				else
				{
					ship.faction.playerControl.StartAction(new SetWeaponModeAction(ship, weapon as Weapon, FireMode.Defense));
				}
			}
			else
			{
				ship.faction.playerControl.StartAction(new SetWeaponModeAction(ship, weapon as Weapon, FireMode.Idle));
			}
		}
		base.OnExecuteCommand(ship);
	}
}
