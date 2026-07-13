using System;
using System.Collections.Generic;
using System.Text;
using PavonisInteractive.TerraInvicta;

// Token: 0x020002AC RID: 684
public abstract class TIPolicyOption : TIDataTemplate, IPolicyOption
{
	// Token: 0x06000979 RID: 2425
	public abstract PolicyType GetPolicyType();

	// Token: 0x0600097A RID: 2426 RVA: 0x0002FE8D File Offset: 0x0002E08D
	public string GetDisplayName()
	{
		return Loc.T(new StringBuilder(base.dataName).Append(".displayName").ToString());
	}

	// Token: 0x0600097B RID: 2427 RVA: 0x0002FEAE File Offset: 0x0002E0AE
	public virtual string GetDescription()
	{
		return Loc.T(new StringBuilder(base.dataName).Append(".description").ToString());
	}

	// Token: 0x0600097C RID: 2428 RVA: 0x0002FECF File Offset: 0x0002E0CF
	public string GetTargetSelectionHeaderText()
	{
		return Loc.T(new StringBuilder(base.dataName).Append(".targetHeader").ToString());
	}

	// Token: 0x0600097D RID: 2429 RVA: 0x0002FEF0 File Offset: 0x0002E0F0
	public string templateName()
	{
		return base.dataName;
	}

	// Token: 0x0600097E RID: 2430 RVA: 0x0002FEF8 File Offset: 0x0002E0F8
	public virtual string GetResponsePrompt(TINationState policyNation, TINationState respondingNation, TIGameState policyTarget)
	{
		return Loc.T(new StringBuilder(base.GetType().Name).Append(".responsePrompt").ToString(), new object[]
		{
			policyNation.displayNameWithArticleCapitalized,
			policyTarget.ref_nation.displayNameWithArticle
		});
	}

	// Token: 0x0600097F RID: 2431 RVA: 0x0002FF46 File Offset: 0x0002E146
	public virtual string GetConfirmPrompt(TINationState enactingNation, TIGameState target)
	{
		return Loc.T(new StringBuilder(base.dataName).Append(".confirmText").ToString(), new object[] { target.displayName });
	}

	// Token: 0x06000980 RID: 2432
	public abstract IList<TIGameState> GetPossibleTargets(TINationState policyNation);

	// Token: 0x06000981 RID: 2433
	public abstract void OnPassage(TINationState enactingNation, TIGameState policyTarget);

	// Token: 0x06000982 RID: 2434 RVA: 0x0002FF76 File Offset: 0x0002E176
	public virtual bool Allowed(TINationState nationState)
	{
		return true;
	}

	// Token: 0x06000983 RID: 2435 RVA: 0x0002FF79 File Offset: 0x0002E179
	public virtual bool RequiresTargets()
	{
		return true;
	}

	// Token: 0x06000984 RID: 2436 RVA: 0x0002FF7C File Offset: 0x0002E17C
	public virtual bool RequiresTargetConfirm()
	{
		return false;
	}

	// Token: 0x06000985 RID: 2437 RVA: 0x0002FF7F File Offset: 0x0002E17F
	public virtual bool DegradesRelations()
	{
		return false;
	}

	// Token: 0x06000986 RID: 2438 RVA: 0x0002FF82 File Offset: 0x0002E182
	public virtual bool ImprovesRelations()
	{
		return false;
	}

	// Token: 0x06000987 RID: 2439 RVA: 0x0002FF85 File Offset: 0x0002E185
	public virtual bool WeakensNation()
	{
		return false;
	}

	// Token: 0x06000988 RID: 2440 RVA: 0x0002FF88 File Offset: 0x0002E188
	public virtual bool HasTooltip()
	{
		return false;
	}

	// Token: 0x06000989 RID: 2441 RVA: 0x0002FF8B File Offset: 0x0002E18B
	public virtual string GetTooltipString()
	{
		return string.Empty;
	}

	// Token: 0x0600098A RID: 2442 RVA: 0x0002FF92 File Offset: 0x0002E192
	public virtual bool HandledAtFactionLevel()
	{
		return false;
	}

	// Token: 0x17000143 RID: 323
	// (get) Token: 0x0600098B RID: 2443 RVA: 0x0002FF95 File Offset: 0x0002E195
	public virtual bool EnactAgainstRelatedState
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000144 RID: 324
	// (get) Token: 0x0600098C RID: 2444 RVA: 0x0002FF98 File Offset: 0x0002E198
	public virtual bool TargetsMyFederation
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000145 RID: 325
	// (get) Token: 0x0600098D RID: 2445 RVA: 0x0002FF9B File Offset: 0x0002E19B
	public virtual RelationChange relationChange
	{
		get
		{
			return RelationChange.None;
		}
	}

	// Token: 0x0600098E RID: 2446 RVA: 0x0002FF9E File Offset: 0x0002E19E
	public TIPolicyOption()
	{
		base.dataName = base.GetType().ToString();
		this._displayName = this.GetDisplayName();
		TemplateManager.Add(this, typeof(TIPolicyOption), false);
	}

	// Token: 0x0600098F RID: 2447 RVA: 0x0002FFD4 File Offset: 0x0002E1D4
	public virtual void OnConfirm(TINationState enactingNation, TIGameState policyTarget)
	{
		this.EnactPolicy(enactingNation, policyTarget);
	}

	// Token: 0x06000990 RID: 2448 RVA: 0x0002FFDE File Offset: 0x0002E1DE
	public virtual void EnactPolicy(TINationState enactingNation, TIGameState policyTarget)
	{
		this.OnPassage(enactingNation, policyTarget);
		TINotificationQueueState.LogPolicyAdopted(this, enactingNation, policyTarget, null, this.Importance(enactingNation, policyTarget), "", "");
	}

	// Token: 0x06000991 RID: 2449 RVA: 0x00030003 File Offset: 0x0002E203
	public virtual void DeclinePolicy(TINationState enactingNation, TIGameState policyTarget)
	{
		TINotificationQueueState.LogPolicyDeclined(this, enactingNation, policyTarget as TINationState);
		if (this.ImprovesRelations())
		{
			policyTarget.ref_nation.DeclineImproveRelations(enactingNation);
		}
	}

	// Token: 0x06000992 RID: 2450 RVA: 0x00030026 File Offset: 0x0002E226
	public virtual int Importance(TINationState policyNation, TIGameState target)
	{
		return 1;
	}
}
