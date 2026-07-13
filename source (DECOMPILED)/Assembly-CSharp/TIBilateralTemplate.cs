using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000299 RID: 665
public class TIBilateralTemplate : TIDataTemplate
{
	// Token: 0x17000128 RID: 296
	// (get) Token: 0x0600091F RID: 2335 RVA: 0x0002C613 File Offset: 0x0002A813
	public TIProjectTemplate projectUnlock
	{
		get
		{
			return TemplateManager.Find<TIProjectTemplate>(this.projectUnlockName, false);
		}
	}

	// Token: 0x17000129 RID: 297
	// (get) Token: 0x06000920 RID: 2336 RVA: 0x0002C621 File Offset: 0x0002A821
	public TINationState nationState1
	{
		get
		{
			if (this._nationState1 == null)
			{
				this._nationState1 = GameStateManager.FindByTemplate<TINationState>(this.nation1, false);
			}
			return this._nationState1;
		}
	}

	// Token: 0x1700012A RID: 298
	// (get) Token: 0x06000921 RID: 2337 RVA: 0x0002C649 File Offset: 0x0002A849
	public TINationState nationState2
	{
		get
		{
			if (this._nationState2 == null)
			{
				this._nationState2 = GameStateManager.FindByTemplate<TINationState>(this.nation2, false);
			}
			return this._nationState2;
		}
	}

	// Token: 0x1700012B RID: 299
	// (get) Token: 0x06000922 RID: 2338 RVA: 0x0002C674 File Offset: 0x0002A874
	public TIRegionState regionState1
	{
		get
		{
			if (this._regionState1 == null)
			{
				this._regionState1 = GameStateManager.MapRegionLookup(this.region1);
				if (this._regionState1 == null)
				{
					this._regionState1 = GameStateManager.FindByTemplate<TIRegionState>(this.region1, false);
				}
			}
			return this._regionState1;
		}
	}

	// Token: 0x1700012C RID: 300
	// (get) Token: 0x06000923 RID: 2339 RVA: 0x0002C6C8 File Offset: 0x0002A8C8
	public TIRegionState regionState2
	{
		get
		{
			if (this._regionState2 == null)
			{
				this._regionState2 = GameStateManager.MapRegionLookup(this.region2);
				if (this._regionState2 == null)
				{
					this._regionState2 = GameStateManager.FindByTemplate<TIRegionState>(this.region2, false);
				}
			}
			return this._regionState2;
		}
	}

	// Token: 0x06000924 RID: 2340 RVA: 0x0002C71C File Offset: 0x0002A91C
	public TIGameState CheckToCreateGameState()
	{
		BilateralRelationType bilateralRelationType = this.relationType;
		if (bilateralRelationType != BilateralRelationType.Federation)
		{
			if (bilateralRelationType == BilateralRelationType.War)
			{
				foreach (TIWarState tiwarState in GameStateManager.IterateByClass<TIWarState>(false))
				{
					TINationState attacker = tiwarState.attacker;
					if (((attacker != null) ? attacker.templateName : null) == this.nation1)
					{
						TINationState defender = tiwarState.defender;
						if (((defender != null) ? defender.templateName : null) == this.nation2)
						{
							return null;
						}
					}
				}
				GameStateManager.CreateNewGameState<TIWarState>();
			}
		}
		else
		{
			using (IEnumerator<TIFederationState> enumerator2 = GameStateManager.IterateByClass<TIFederationState>(false).GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					if (enumerator2.Current.federationName == this.federation)
					{
						return null;
					}
				}
			}
			GameStateManager.CreateNewGameState<TIFederationState>().federationName = this.federation;
		}
		return null;
	}

	// Token: 0x06000925 RID: 2341 RVA: 0x0002C824 File Offset: 0x0002AA24
	public bool BilateralIsInScenario()
	{
		if (!this._currentScenarioSet)
		{
			switch (this.relationType)
			{
			case BilateralRelationType.Federation:
				this._inCurrentScenario = this.nationState1 != null && !string.IsNullOrEmpty(this.federation);
				break;
			case BilateralRelationType.Alliance:
			case BilateralRelationType.Rivalry:
			case BilateralRelationType.War:
			case BilateralRelationType.Breakaway:
				this._inCurrentScenario = this.nationState1 != null && this.nationState2 != null;
				break;
			case BilateralRelationType.PhysicalAdjacency:
				this._inCurrentScenario = this.regionState1 != null && this.regionState2 != null;
				break;
			case BilateralRelationType.Claim:
				this._inCurrentScenario = this.nationState1 != null && this.regionState1 != null;
				break;
			}
			this._currentScenarioSet = true;
		}
		return this._inCurrentScenario;
	}

	// Token: 0x06000926 RID: 2342 RVA: 0x0002C910 File Offset: 0x0002AB10
	public bool BilateralIsInScenario_FromTemplates(List<TINationTemplate> nationsInScenario, List<string> completedProjects, bool includingGatedByTech)
	{
		if (this._currentScenarioSet)
		{
			return this._inCurrentScenario;
		}
		bool flag = includingGatedByTech || string.IsNullOrEmpty(this.projectUnlockName) || completedProjects.Contains(this.projectUnlockName);
		IEnumerable<string> enumerable = nationsInScenario.Select<TINationTemplate, string>((TINationTemplate x) => x.dataName);
		if (this.nation1 != string.Empty && enumerable.Contains(this.nation1))
		{
			return flag;
		}
		return this.nation2 != string.Empty && enumerable.Contains(this.nation2) && flag;
	}

	// Token: 0x06000927 RID: 2343 RVA: 0x0002C9B7 File Offset: 0x0002ABB7
	public bool BilateralIsActive()
	{
		if (this.BilateralCanBeActive)
		{
			TIProjectTemplate projectUnlock = this.projectUnlock;
			return projectUnlock == null || projectUnlock.SomeoneHasDoneIt();
		}
		return false;
	}

	// Token: 0x1700012D RID: 301
	// (get) Token: 0x06000928 RID: 2344 RVA: 0x0002C9D4 File Offset: 0x0002ABD4
	public bool BilateralCanBeActive
	{
		get
		{
			return this.BilateralIsInScenario();
		}
	}

	// Token: 0x04000742 RID: 1858
	public BilateralRelationType relationType;

	// Token: 0x04000743 RID: 1859
	public string federation;

	// Token: 0x04000744 RID: 1860
	public string nation1;

	// Token: 0x04000745 RID: 1861
	public string nation2;

	// Token: 0x04000746 RID: 1862
	public string region1;

	// Token: 0x04000747 RID: 1863
	public string region2;

	// Token: 0x04000748 RID: 1864
	public string projectUnlockName;

	// Token: 0x04000749 RID: 1865
	public bool capitalClaim;

	// Token: 0x0400074A RID: 1866
	public bool initialOwner;

	// Token: 0x0400074B RID: 1867
	public bool initialColony;

	// Token: 0x0400074C RID: 1868
	public bool friendlyOnly;

	// Token: 0x0400074D RID: 1869
	public bool hostileClaim;

	// Token: 0x0400074E RID: 1870
	private bool _currentScenarioSet;

	// Token: 0x0400074F RID: 1871
	private bool _inCurrentScenario;

	// Token: 0x04000750 RID: 1872
	private TINationState _nationState1;

	// Token: 0x04000751 RID: 1873
	private TINationState _nationState2;

	// Token: 0x04000752 RID: 1874
	private TIRegionState _regionState1;

	// Token: 0x04000753 RID: 1875
	private TIRegionState _regionState2;
}
