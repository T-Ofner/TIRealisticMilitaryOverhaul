using System;
using System.Linq;
using PavonisInteractive.TerraInvicta;
using PavonisInteractive.TerraInvicta.Actions;
using PavonisInteractive.TerraInvicta.Ship;
using PavonisInteractive.TerraInvicta.SpaceCombat;

// Token: 0x020003A1 RID: 929
public class SelectSalvoTargetCommand : TIShipCommandTemplate, IShipCommandWithTarget
{
	// Token: 0x0600112C RID: 4396 RVA: 0x000554C1 File Offset: 0x000536C1
	public override int IconPosition()
	{
		return 2;
	}

	// Token: 0x0600112D RID: 4397 RVA: 0x000554C4 File Offset: 0x000536C4
	public override bool ActorCanPerformCommand(TISpaceShipState ship)
	{
		return base.ActorCanPerformCommand(ship) && !ship.disengageFromCombat && ship.AnyOffensiveMissileWeaponCanFire();
	}

	// Token: 0x0600112E RID: 4398 RVA: 0x000554DF File Offset: 0x000536DF
	public override bool RequiresTarget()
	{
		return true;
	}

	// Token: 0x0600112F RID: 4399 RVA: 0x000554E2 File Offset: 0x000536E2
	public bool IncludeFriendlyTargets()
	{
		return false;
	}

	// Token: 0x06001130 RID: 4400 RVA: 0x000554E5 File Offset: 0x000536E5
	public bool OnlyFriendlyTargets()
	{
		return false;
	}

	// Token: 0x06001131 RID: 4401 RVA: 0x000554E8 File Offset: 0x000536E8
	public override void OnCommandExecute(TISpaceShipState ship, CombatTargetableState target)
	{
		CombatShipController ref_shipController = GameControl.spaceCombat.combatantLookup[ship].ref_shipController;
		ship.faction.playerControl.StartAction(new SetCombatPrimaryTargetAction(ship, target));
		foreach (IWeapon weapon in ref_shipController.hull.IterateByClass<IWeapon>())
		{
			if (weapon.fireModes.Any<IFireMode>((IFireMode x) => x.mode == FireMode.Salvo))
			{
				ship.faction.playerControl.StartAction(new SetWeaponModeAction(ship, weapon as Weapon, FireMode.Salvo));
			}
		}
		base.OnExecuteCommand(ship);
		this.EndTargeting(ship.faction);
	}

	// Token: 0x06001132 RID: 4402 RVA: 0x000555BC File Offset: 0x000537BC
	public Type GetTargetingMethod()
	{
		return typeof(TICommandTargetableTargeting);
	}

	// Token: 0x06001133 RID: 4403 RVA: 0x000555C8 File Offset: 0x000537C8
	public void InitiateTargeting(TISpaceShipState ship)
	{
		TICommandTargeting ticommandTargeting = Activator.CreateInstance(this.GetTargetingMethod()) as TICommandTargeting;
		ticommandTargeting.Initialize(ship, this);
		GeneralControlsController.SetUIGlobalTargetingMode(ship, ticommandTargeting);
	}

	// Token: 0x06001134 RID: 4404 RVA: 0x000555F5 File Offset: 0x000537F5
	public void EndTargeting(TIFactionState faction)
	{
		GeneralControlsController.ShutdownUIGlobalTargetingMode(faction);
	}
}
