using System;
using PavonisInteractive.TerraInvicta;
using UnityEngine;

// Token: 0x020001FB RID: 507
public class TIMissionModifier_ResourceSpent : TIMissionModifier
{
	// Token: 0x060006E7 RID: 1767 RVA: 0x00021AB4 File Offset: 0x0001FCB4
	public override float GetModifier(TICouncilorState attackingCouncilor, TIGameState target = null, float resourcesSpent = 0f, FactionResource resource = FactionResource.None)
	{
		this.heldResource = resource;
		float num = 0f;
		if (resourcesSpent > 0f)
		{
			if (resourcesSpent < 1f)
			{
				num = resourcesSpent;
			}
			else if (resource == FactionResource.Money)
			{
				num = 1f + Mathf.Log(resourcesSpent / TemplateManager.global.missionMoneyMultiplier) / 0.6931472f;
			}
			else
			{
				num = 1f + Mathf.Log(resourcesSpent) / 0.6931472f;
			}
		}
		return num;
	}

	// Token: 0x170000F4 RID: 244
	// (get) Token: 0x060006E8 RID: 1768 RVA: 0x00021B1C File Offset: 0x0001FD1C
	public override string displayName
	{
		get
		{
			return TIUtilities.GetResourceString(this.heldResource);
		}
	}

	// Token: 0x04000606 RID: 1542
	private FactionResource heldResource;
}
