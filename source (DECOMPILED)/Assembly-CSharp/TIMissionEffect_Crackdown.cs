using System;
using System.Threading;
using PavonisInteractive.TerraInvicta;
using PavonisInteractive.TerraInvicta.Systems.GameTime;
using Unity.Entities;
using UnityEngine;

// Token: 0x020001C9 RID: 457
public class TIMissionEffect_Crackdown : TIMissionEffect
{
	// Token: 0x0600066D RID: 1645 RVA: 0x0001D927 File Offset: 0x0001BB27
	public TIMissionEffect_Crackdown()
	{
		if (TIUtilities.IsMainThread(Thread.CurrentThread) && Application.isPlaying)
		{
			this.gameTime = World.Active.GetExistingManager<GameTimeManager>();
		}
	}

	// Token: 0x0600066E RID: 1646 RVA: 0x0001D954 File Offset: 0x0001BB54
	public override string ApplyEffect(TIMissionState mission, TIGameState target, TIMissionOutcome outcome = TIMissionOutcome.Success)
	{
		if (target.isControlPointState)
		{
			TIControlPoint ref_controlPoint = target.ref_controlPoint;
			if (base.MissionSuccess(outcome))
			{
				DateTime now = this.gameTime.Now;
				TIDateTime crackdownExpiration = ref_controlPoint.crackdownExpiration;
				if (now >= ((crackdownExpiration != null) ? new DateTime?(crackdownExpiration.ExportTime()) : null))
				{
					ref_controlPoint.EnableBenefits();
				}
				TIDateTime tidateTime = ref_controlPoint.ResolveCrackdownEffect((outcome == TIMissionOutcome.CriticalSuccess) ? 2 : 1, mission.councilor.faction, false, false, mission.missionTemplate.hate[(int)outcome]);
				return ((tidateTime != null) ? tidateTime.ToCustomDateString() : null) ?? string.Empty;
			}
			if (outcome == TIMissionOutcome.CriticalFailure)
			{
				ref_controlPoint.nation.PropagandaOnPop(mission.councilor.faction.ideology, (float)Mathf.Min(-1, mission.councilor.GetAttribute(CouncilorAttribute.Persuasion, true, true, true, false, false, false) - 11), false);
			}
		}
		return string.Empty;
	}

	// Token: 0x040005FD RID: 1533
	private readonly GameTimeManager gameTime;
}
