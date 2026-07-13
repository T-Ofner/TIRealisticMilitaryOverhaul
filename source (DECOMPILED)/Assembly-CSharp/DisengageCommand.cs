using System;
using System.Linq;
using System.Text;
using PavonisInteractive.TerraInvicta;
using PavonisInteractive.TerraInvicta.Actions;
using PavonisInteractive.TerraInvicta.Ship;

// Token: 0x020003A8 RID: 936
public class DisengageCommand : TIShipCommandTemplate
{
	// Token: 0x0600115A RID: 4442 RVA: 0x00055AF4 File Offset: 0x00053CF4
	public override int IconPosition()
	{
		return 10;
	}

	// Token: 0x170001F0 RID: 496
	// (get) Token: 0x0600115B RID: 4443 RVA: 0x00055AF8 File Offset: 0x00053CF8
	public override bool TriggersManeuver
	{
		get
		{
			return true;
		}
	}

	// Token: 0x0600115C RID: 4444 RVA: 0x00055AFC File Offset: 0x00053CFC
	public override string GetDescription(TISpaceShipState ship = null)
	{
		return Loc.T(new StringBuilder(base.GetType().Name).Append(".description").ToString(), new object[]
		{
			2000f.ToString("N0"),
			30f.ToString("N0")
		});
	}

	// Token: 0x0600115D RID: 4445 RVA: 0x00055B5D File Offset: 0x00053D5D
	public override bool CommandVisibleToActor(TISpaceShipState ship)
	{
		return !ship.combatAIControl && !ship.ShipDestroyed() && !ship.disengageFromCombat;
	}

	// Token: 0x0600115E RID: 4446 RVA: 0x00055B7A File Offset: 0x00053D7A
	public override bool ActorCanPerformCommand(TISpaceShipState ship)
	{
		return !ship.ShipDestroyed() && !ship.disengageFromCombat;
	}

	// Token: 0x0600115F RID: 4447 RVA: 0x00055B90 File Offset: 0x00053D90
	public override void OnCommandExecute(TISpaceShipState ship, CombatTargetableState target = null)
	{
		ship.faction.playerControl.StartAction(new SetDisengageStatus(ship, true));
		ship.faction.playerControl.StartAction(new ClearPrimaryTargetAction(ship));
		foreach (IWeapon weapon in GameControl.spaceCombat.combatantLookup[ship].ref_shipController.hull.IterateByClass<IWeapon>())
		{
			if (weapon.fireModes.Any<IFireMode>((IFireMode x) => x.mode == FireMode.Defense))
			{
				ship.faction.playerControl.StartAction(new SetWeaponModeAction(ship, weapon as Weapon, FireMode.Defense));
			}
		}
		base.OnExecuteCommand(ship);
	}

	// Token: 0x0400105D RID: 4189
	public const float combatDurationTillAllowed_min = 30f;

	// Token: 0x0400105E RID: 4190
	public const float minDistanceToTrigger_km = 2000f;
}
