using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x020001D9 RID: 473
public class TIMissionEffect_GoToGround : TIMissionEffect
{
	// Token: 0x06000697 RID: 1687 RVA: 0x0001FC68 File Offset: 0x0001DE68
	public override string ApplyEffect(TIMissionState mission, TIGameState target, TIMissionOutcome outcome = TIMissionOutcome.Success)
	{
		TIMissionEffect_GoToGround.ApplyEffect_Static(mission.councilor);
		if (mission.councilor.faction != null && mission.councilor.faction.isActivePlayer)
		{
			mission.councilor.faction.UnlockAchievement("councilorIntoGround");
		}
		return string.Empty;
	}

	// Token: 0x06000698 RID: 1688 RVA: 0x0001FCC0 File Offset: 0x0001DEC0
	public static void ApplyEffect_Static(TICouncilorState councilor)
	{
		foreach (TIFactionState tifactionState in GameStateManager.AllFactions())
		{
			if (tifactionState == councilor.agentForFaction)
			{
				councilor.knowsIveBeenSeenBy.Remove(tifactionState);
			}
			else if (tifactionState == councilor.faction)
			{
				tifactionState.SetIntel(councilor, TemplateManager.global.myCouncilorBaselineIntel, null, true);
			}
			else
			{
				tifactionState.GainIntel(councilor, -0.5f - 0.03f * (float)councilor.GetAttribute(CouncilorAttribute.Espionage, true, true, true, false, false, false), null, true);
				councilor.knowsIveBeenSeenBy.Remove(tifactionState);
			}
		}
		TIFactionState[] array = GameStateManager.AllFactions();
		for (int i = 0; i < array.Length; i++)
		{
			array[i].GainIntel(councilor, -1E-45f, null, false);
		}
	}
}
