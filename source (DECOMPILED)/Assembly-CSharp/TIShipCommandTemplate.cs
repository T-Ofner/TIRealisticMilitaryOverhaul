using System;
using System.Text;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200039D RID: 925
public abstract class TIShipCommandTemplate : TIDataTemplate, IShipCommand
{
	// Token: 0x06001108 RID: 4360 RVA: 0x00055262 File Offset: 0x00053462
	public string GetDisplayName()
	{
		return Loc.T(new StringBuilder(base.GetType().Name).Append(".displayName").ToString());
	}

	// Token: 0x06001109 RID: 4361 RVA: 0x00055288 File Offset: 0x00053488
	public virtual string GetDescription(TISpaceShipState ship = null)
	{
		return Loc.T(new StringBuilder(base.GetType().Name).Append(".description").ToString());
	}

	// Token: 0x0600110A RID: 4362 RVA: 0x000552AE File Offset: 0x000534AE
	public virtual string GetTooltipText(TISpaceShipState ship = null)
	{
		return new StringBuilder(this.GetDisplayName()).AppendLine().AppendLine(this.GetDescription(ship)).ToString();
	}

	// Token: 0x0600110B RID: 4363
	public abstract int IconPosition();

	// Token: 0x170001EC RID: 492
	// (get) Token: 0x0600110C RID: 4364 RVA: 0x000552D1 File Offset: 0x000534D1
	public string commandIconImagePath
	{
		get
		{
			return new StringBuilder("ui_spacecombat/ICO_").Append(base.GetType().Name).ToString();
		}
	}

	// Token: 0x0600110D RID: 4365 RVA: 0x000552F2 File Offset: 0x000534F2
	public virtual string GetCommandIconImagePath_On()
	{
		return new StringBuilder(this.commandIconImagePath).Append("_on").ToString();
	}

	// Token: 0x0600110E RID: 4366 RVA: 0x0005530E File Offset: 0x0005350E
	public string GetCommandIconImagePath_Off()
	{
		return new StringBuilder(this.commandIconImagePath).Append("_off").ToString();
	}

	// Token: 0x0600110F RID: 4367 RVA: 0x0005532A File Offset: 0x0005352A
	public virtual bool RequiresTarget()
	{
		return false;
	}

	// Token: 0x06001110 RID: 4368 RVA: 0x0005532D File Offset: 0x0005352D
	public TIShipCommandTemplate GetTemplate()
	{
		return this;
	}

	// Token: 0x06001111 RID: 4369 RVA: 0x00055330 File Offset: 0x00053530
	public virtual bool CommandVisibleToActor(TISpaceShipState ship)
	{
		return !ship.combatAIControl && ship.CanPerformShipCommands();
	}

	// Token: 0x06001112 RID: 4370 RVA: 0x00055342 File Offset: 0x00053542
	public virtual bool ActorCanPerformCommand(TISpaceShipState ship)
	{
		return ship.CanPerformShipCommands();
	}

	// Token: 0x06001113 RID: 4371
	public abstract void OnCommandExecute(TISpaceShipState ship, CombatTargetableState target = null);

	// Token: 0x06001114 RID: 4372 RVA: 0x0005534A File Offset: 0x0005354A
	public virtual TIResourcesCost GetResourcesCost(TISpaceShipState ship)
	{
		return null;
	}

	// Token: 0x170001ED RID: 493
	// (get) Token: 0x06001115 RID: 4373 RVA: 0x0005534D File Offset: 0x0005354D
	public virtual bool TriggersManeuver
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06001116 RID: 4374 RVA: 0x00055350 File Offset: 0x00053550
	public TIShipCommandTemplate()
	{
		base.dataName = base.GetType().ToString();
		this._displayName = this.GetDisplayName();
		base.friendlyName = this._displayName;
		TemplateManager.Add(this, typeof(TIFleetCommandTemplate), false);
	}

	// Token: 0x06001117 RID: 4375 RVA: 0x0005539D File Offset: 0x0005359D
	public void OnExecuteCommand(TISpaceShipState ship)
	{
		GameControl.eventManager.TriggerEvent(new ShipCommandExecuted(ship, this), null, new object[] { ship });
	}
}
