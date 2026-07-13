using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;
using UnityEngine;

// Token: 0x02000258 RID: 600
public abstract class TIMissionResolution
{
	// Token: 0x170000FE RID: 254
	// (get) Token: 0x060007B9 RID: 1977 RVA: 0x000247B6 File Offset: 0x000229B6
	public virtual bool automaticSuccess
	{
		get
		{
			return false;
		}
	}

	// Token: 0x060007BA RID: 1978
	public abstract float GetSuccessChance(TIMissionTemplate mission, TICouncilorState councilor = null, TIGameState target = null, float resourcesSpent = 0f, bool reValidateTarget = false);

	// Token: 0x060007BB RID: 1979
	public abstract TIMissionResult GetMissionOutcome(TIMissionTemplate mission, TICouncilorState councilor = null, TIGameState target = null, float resourcesSpent = 0f);

	// Token: 0x060007BC RID: 1980 RVA: 0x000247BC File Offset: 0x000229BC
	public string GetSuccessChanceString(TIMissionTemplate mission, out float successChance, TICouncilorState councilor = null, TIGameState target = null, float resourcesSpent = 0f, bool reValidateTarget = false, int digits = 2)
	{
		digits = Mathf.Max(2, digits);
		successChance = this.GetSuccessChance(mission, councilor, target, resourcesSpent, reValidateTarget);
		return Utilities.VariableTruncate(successChance, digits).ToPercent("P" + (digits - 2).ToString());
	}

	// Token: 0x060007BD RID: 1981 RVA: 0x00024808 File Offset: 0x00022A08
	public string GetSuccessChanceString(TIMissionTemplate mission, TICouncilorState councilor = null, TIGameState target = null, float resourcesSpent = 0f, bool reValidateTarget = false, int digits = 2)
	{
		digits = Mathf.Max(2, digits);
		return Utilities.VariableTruncate(this.GetSuccessChance(mission, councilor, target, resourcesSpent, reValidateTarget), digits).ToPercent("P" + (digits - 2).ToString());
	}

	// Token: 0x0400060D RID: 1549
	public List<TIMissionModifier> attackingModifiers;

	// Token: 0x0400060E RID: 1550
	public List<TIMissionModifier> defendingModifiers;

	// Token: 0x0400060F RID: 1551
	public float baseDifficulty;
}
