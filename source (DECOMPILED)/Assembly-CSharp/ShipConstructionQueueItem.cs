using System;
using FullSerializer;
using PavonisInteractive.TerraInvicta;
using UnityEngine;

// Token: 0x0200014A RID: 330
public class ShipConstructionQueueItem
{
	// Token: 0x1700009B RID: 155
	// (get) Token: 0x0600050C RID: 1292 RVA: 0x0001634A File Offset: 0x0001454A
	// (set) Token: 0x0600050D RID: 1293 RVA: 0x0001636C File Offset: 0x0001456C
	[fsIgnore]
	public TISpaceShipTemplate shipDesign
	{
		get
		{
			if (this._shipDesign == null)
			{
				this._shipDesign = TemplateManager.Find<TISpaceShipTemplate>(this.shipDesignTemplateName, false);
			}
			return this._shipDesign;
		}
		private set
		{
		}
	}

	// Token: 0x1700009C RID: 156
	// (get) Token: 0x0600050E RID: 1294 RVA: 0x0001636E File Offset: 0x0001456E
	public TISpaceShipTemplate refit_originalShipDesign
	{
		get
		{
			if (this._originalShipDesign == null)
			{
				this._originalShipDesign = TemplateManager.Find<TISpaceShipTemplate>(this.refit_originalShipDesignTemplateName, false);
			}
			return this._originalShipDesign;
		}
	}

	// Token: 0x1700009D RID: 157
	// (get) Token: 0x0600050F RID: 1295 RVA: 0x00016390 File Offset: 0x00014590
	public float durationInDays
	{
		get
		{
			return this.resourcesCost.completionTime_days;
		}
	}

	// Token: 0x1700009E RID: 158
	// (get) Token: 0x06000510 RID: 1296 RVA: 0x0001639D File Offset: 0x0001459D
	public float progressFraction
	{
		get
		{
			return Mathf.Clamp((this.durationInDays > 0f) ? ((this.durationInDays - this.daysToCompletion) / this.durationInDays) : 0f, 0f, 1f);
		}
	}

	// Token: 0x06000511 RID: 1297 RVA: 0x000163D8 File Offset: 0x000145D8
	public ShipConstructionQueueItem(TISpaceShipTemplate shipDesign, TIHabModuleState shipyard, TIDateTime startDate, TIResourcesCost resourcesCost, FactionGoal_Fleet goal, bool isRefit = false, TISpaceShipTemplate originalShipDesign = null, TISpaceShipState originalSpaceShipState = null, TIResourcesCost refundCost = null)
	{
		this.shipDesign = shipDesign;
		this.shipDesignTemplateName = shipDesign.dataName;
		this.shipyard = shipyard;
		this.startDate = startDate;
		this.daysToCompletion = resourcesCost.completionTime_days;
		this.resourcesCost = new TIResourcesCost(resourcesCost);
		this.AIFactionGoal = goal;
		this.isRefit = isRefit;
		this.refit_originalShipDesignTemplateName = ((originalShipDesign != null) ? originalShipDesign.dataName : null);
		this.originalSpaceShipState = originalSpaceShipState;
		this.resourcesRefund = refundCost;
		this.costPaid = false;
	}

	// Token: 0x06000512 RID: 1298 RVA: 0x00016461 File Offset: 0x00014661
	public void UpdateResourcesCost(TIResourcesCost cost)
	{
		this.resourcesCost = cost;
		this.daysToCompletion = this.resourcesCost.completionTime_days;
	}

	// Token: 0x04000237 RID: 567
	public string shipDesignTemplateName;

	// Token: 0x04000238 RID: 568
	public TIDateTime startDate;

	// Token: 0x04000239 RID: 569
	public TIHabModuleState shipyard;

	// Token: 0x0400023A RID: 570
	public float daysToCompletion;

	// Token: 0x0400023B RID: 571
	public TIResourcesCost resourcesCost;

	// Token: 0x0400023C RID: 572
	public TIResourcesCost resourcesRefund;

	// Token: 0x0400023D RID: 573
	public bool costPaid;

	// Token: 0x0400023E RID: 574
	private TISpaceShipTemplate _shipDesign;

	// Token: 0x0400023F RID: 575
	public FactionGoal_Fleet AIFactionGoal;

	// Token: 0x04000240 RID: 576
	public bool isRefit;

	// Token: 0x04000241 RID: 577
	public string refit_originalShipDesignTemplateName;

	// Token: 0x04000242 RID: 578
	private TISpaceShipTemplate _originalShipDesign;

	// Token: 0x04000243 RID: 579
	public TISpaceShipState originalSpaceShipState;

	// Token: 0x04000244 RID: 580
	[Obsolete]
	public TISpaceShipTemplate originalShipDesign;
}
