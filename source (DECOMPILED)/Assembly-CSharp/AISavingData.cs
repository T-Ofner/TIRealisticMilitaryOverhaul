using System;
using System.Collections.Generic;
using System.Linq;
using FullSerializer;
using PavonisInteractive.TerraInvicta;
using UnityEngine;

// Token: 0x02000150 RID: 336
public class AISavingData
{
	// Token: 0x170000A0 RID: 160
	// (get) Token: 0x06000528 RID: 1320 RVA: 0x00016C7C File Offset: 0x00014E7C
	public int importance
	{
		get
		{
			return this.relatedGoal.importance;
		}
	}

	// Token: 0x170000A1 RID: 161
	// (get) Token: 0x06000529 RID: 1321 RVA: 0x00016C89 File Offset: 0x00014E89
	public TIDataTemplate desiredPurchase
	{
		get
		{
			if (this._desiredPurchase == null)
			{
				this._desiredPurchase = TemplateManager.Find<TIDataTemplate>(this.desiredPurchaseDataName, true);
			}
			return this._desiredPurchase;
		}
	}

	// Token: 0x0600052A RID: 1322 RVA: 0x00016CAB File Offset: 0x00014EAB
	public void ClearPurchaseData()
	{
		this._desiredPurchase = null;
		this.desiredPurchaseDataName = string.Empty;
		this.bankingPercentage = 0f;
		this.active = false;
		this.relatedGoal = null;
		this.location = null;
	}

	// Token: 0x0600052B RID: 1323 RVA: 0x00016CE0 File Offset: 0x00014EE0
	public AISavingData(TIFactionState faction, TIDataTemplate desiredPurchase, TIGameState location, TIFactionGoalState relatedGoal, float bankingPercentage)
	{
		this.faction = faction;
		this._desiredPurchase = desiredPurchase;
		this.desiredPurchaseDataName = ((desiredPurchase != null) ? desiredPurchase.dataName : null) ?? string.Empty;
		this.location = location;
		this.relatedGoal = relatedGoal;
		this.bankingPercentage = bankingPercentage;
		this.bankedResources = new Dictionary<FactionResource, float>();
		this.yesterdaysResources = new Dictionary<FactionResource, float>();
		this.active = true;
		foreach (ResourceValue resourceValue in this.GetResourcesToSave().resourceCosts)
		{
			if (resourceValue.value > 0f)
			{
				this.bankedResources.Add(resourceValue.resource, 0f);
				this.yesterdaysResources.Add(resourceValue.resource, faction.GetCurrentResourceAmount(resourceValue.resource));
				this.bankedResources[resourceValue.resource] = Mathf.Min(resourceValue.value, this.yesterdaysResources[resourceValue.resource] * bankingPercentage);
			}
		}
	}

	// Token: 0x0600052C RID: 1324 RVA: 0x00016E08 File Offset: 0x00015008
	public static float GetBankingPercentage(TIFactionGoalState goal)
	{
		return 0.5f + (float)goal.importance / 100f;
	}

	// Token: 0x0600052D RID: 1325 RVA: 0x00016E20 File Offset: 0x00015020
	public void DailySavingUpdate()
	{
		TIResourcesCost resourcesToSave = this.GetResourcesToSave();
		this.bankingPercentage = AISavingData.GetBankingPercentage(this.relatedGoal);
		foreach (ResourceValue resourceValue in resourcesToSave.resourceCosts)
		{
			if (resourceValue.value > 0f)
			{
				if (!this.bankedResources.ContainsKey(resourceValue.resource))
				{
					this.bankedResources.Add(resourceValue.resource, 0f);
					this.yesterdaysResources.Add(resourceValue.resource, 0f);
				}
				float num = Mathf.Max(this.faction.GetCurrentResourceAmount(resourceValue.resource) - this.yesterdaysResources[resourceValue.resource], 0f);
				this.bankedResources[resourceValue.resource] = Mathf.Min(resourceValue.value, this.bankedResources[resourceValue.resource] + num * this.bankingPercentage);
				this.yesterdaysResources[resourceValue.resource] = this.faction.GetCurrentResourceAmount(resourceValue.resource);
			}
		}
	}

	// Token: 0x0600052E RID: 1326 RVA: 0x00016F60 File Offset: 0x00015160
	public float GetBankedQuantity(FactionResource resource)
	{
		if (!this.active)
		{
			return 0f;
		}
		float num;
		if (this.bankedResources.TryGetValue(resource, out num))
		{
			float currentResourceAmount = this.faction.GetCurrentResourceAmount(resource);
			if (currentResourceAmount < num)
			{
				num = (this.bankedResources[resource] = currentResourceAmount);
			}
			return num;
		}
		return 0f;
	}

	// Token: 0x0600052F RID: 1327 RVA: 0x00016FB4 File Offset: 0x000151B4
	public TIResourcesCost GetResourcesToSave()
	{
		TIResourcesCost tiresourcesCost = new TIResourcesCost();
		if (this.desiredPurchase != null)
		{
			TISpaceShipTemplate tispaceShipTemplate = this.desiredPurchase as TISpaceShipTemplate;
			if (tispaceShipTemplate != null)
			{
				tiresourcesCost = tispaceShipTemplate.spaceResourceConstructionCost(false, this.location.ref_habModule, true, false, false);
			}
			else
			{
				TIHabModuleTemplate tihabModuleTemplate = this.desiredPurchase as TIHabModuleTemplate;
				if (tihabModuleTemplate != null)
				{
					bool flag = this.location.ref_hab.ModuleUpgradePrereqModuleAlreadyOnHab(tihabModuleTemplate);
					tiresourcesCost = tihabModuleTemplate.CostFromSpace(this.faction, this.location, flag, false, 0, false);
				}
			}
		}
		return tiresourcesCost;
	}

	// Token: 0x170000A2 RID: 162
	// (get) Token: 0x06000530 RID: 1328 RVA: 0x0001702F File Offset: 0x0001522F
	public bool CanSaveFor
	{
		get
		{
			return this.GetResourcesToSave().resourceCosts.All<ResourceValue>((ResourceValue x) => this.faction.GetDailyIncome(x.resource, false, false) > 0f);
		}
	}

	// Token: 0x06000531 RID: 1329 RVA: 0x00017050 File Offset: 0x00015250
	public void LogSavingData()
	{
		if (this.desiredPurchase != null)
		{
			string text = TITimeState.Now().ToCustomDateString();
			TISpaceShipTemplate tispaceShipTemplate = this.desiredPurchase as TISpaceShipTemplate;
			if (tispaceShipTemplate != null)
			{
				text = string.Concat(new string[]
				{
					": Saving Log: ",
					this.faction.displayName,
					" ",
					tispaceShipTemplate.fullClassName,
					" ",
					this.location.ref_hab.displayName,
					" ",
					this.relatedGoal.description
				});
			}
			else
			{
				text = string.Concat(new string[]
				{
					": Saving Log: ",
					this.faction.displayName,
					" ",
					this.desiredPurchase.displayName,
					" ",
					this.location.ref_hab.displayName,
					" ",
					this.relatedGoal.description
				});
			}
			string[] array = new string[5];
			array[0] = text;
			array[1] = "\n     Cost: ";
			array[2] = this.GetResourcesToSave().resourceCosts.ToDictionary<ResourceValue, FactionResource, float>((ResourceValue x) => x.resource, (ResourceValue x) => x.value).ToDetailedString<FactionResource, float>();
			array[3] = "\n   Banked: ";
			array[4] = this.bankedResources.ToDetailedString<FactionResource, float>();
			text = string.Concat(array);
			TIFactionState.LogAI(text, false);
		}
	}

	// Token: 0x04000260 RID: 608
	public TIFactionState faction;

	// Token: 0x04000261 RID: 609
	public string desiredPurchaseDataName;

	// Token: 0x04000262 RID: 610
	public TIGameState location;

	// Token: 0x04000263 RID: 611
	public TIFactionGoalState relatedGoal;

	// Token: 0x04000264 RID: 612
	public float bankingPercentage;

	// Token: 0x04000265 RID: 613
	public Dictionary<FactionResource, float> bankedResources;

	// Token: 0x04000266 RID: 614
	public Dictionary<FactionResource, float> yesterdaysResources;

	// Token: 0x04000267 RID: 615
	public bool active;

	// Token: 0x04000268 RID: 616
	[fsIgnore]
	private TIDataTemplate _desiredPurchase;
}
