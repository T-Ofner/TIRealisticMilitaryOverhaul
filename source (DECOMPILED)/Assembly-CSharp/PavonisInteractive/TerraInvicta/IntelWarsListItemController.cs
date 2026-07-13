using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Microsoft.CSharp.RuntimeBinder;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200087C RID: 2172
	public class IntelWarsListItemController : MonoBehaviour
	{
		// Token: 0x06005124 RID: 20772 RVA: 0x00239E0C File Offset: 0x0023800C
		public void SetListItem(TIWarState warData)
		{
			this.warName.SetText(warData.displayName);
			this.warActiveText.SetText(Loc.T("UI.Intel.WarActive"));
			this.warDurationText.SetText(Loc.T("UI.Intel.WarDuration", new object[] { Mathf.FloorToInt((float)GameStateManager.Time().Time_Now().DifferenceInDays(warData.startDate)) }));
			TINationState attackingAllianceLeader = warData.attackingAllianceLeader;
			TINationState defendingAllianceLeader = warData.defendingAllianceLeader;
			if (warData.attackingAlliance.Count > 1)
			{
				this.attackerLeaderNation.SetText(Loc.T("UI.Intel.AllianceLeader", new object[] { attackingAllianceLeader.displayName }));
			}
			else
			{
				this.attackerLeaderNation.SetText(attackingAllianceLeader.displayName);
			}
			if (warData.defendingAlliance.Count > 1)
			{
				this.defenderLeaderNation.SetText(Loc.T("UI.Intel.AllianceLeader", new object[] { defendingAllianceLeader.displayName }));
			}
			else
			{
				this.defenderLeaderNation.SetText(defendingAllianceLeader.displayName);
			}
			if (attackingAllianceLeader.executiveFaction != null)
			{
				this.attackerFactionObject.SetActive(true);
				this.attackerFactionIcon.sprite = attackingAllianceLeader.executiveFaction.factionIcon64UI;
			}
			else
			{
				this.attackerFactionObject.SetActive(false);
			}
			if (defendingAllianceLeader.executiveFaction != null)
			{
				this.defenderFactionObject.SetActive(true);
				this.defenderFactionIcon.sprite = defendingAllianceLeader.executiveFaction.factionIcon64UI;
			}
			else
			{
				this.defenderFactionObject.SetActive(false);
			}
			int num = warData.attackingAlliance.SelectMany<TINationState, TIArmyState>((TINationState x) => x.armies.Where<TIArmyState>((TIArmyState x) => !x.AlienMegafaunaArmy)).Count<TIArmyState>();
			int num2 = warData.defendingAlliance.SelectMany<TINationState, TIArmyState>((TINationState x) => x.armies.Where<TIArmyState>((TIArmyState x) => !x.AlienMegafaunaArmy)).Count<TIArmyState>();
			if (num > 0)
			{
				this.attackerArmiesObject.SetActive(true);
				this.attackerArmiesText.SetText(num.ToString("N0"));
			}
			else
			{
				this.attackerArmiesObject.SetActive(false);
			}
			if (num2 > 0)
			{
				this.defenderArmiesObject.SetActive(true);
				this.defenderArmiesText.SetText(num2.ToString("N0"));
			}
			else
			{
				this.defenderArmiesObject.SetActive(false);
			}
			this.attackerNuclearObject.SetActive(warData.attackingAlliance.Sum<TINationState>((TINationState x) => x.numNuclearWeapons) > 0);
			this.defenderNuclearObject.SetActive(warData.defendingAlliance.Sum<TINationState>((TINationState x) => x.numNuclearWeapons) > 0);
			this.attackerNavalObject.SetActive(attackingAllianceLeader.navalFreedom);
			this.defenderNavalObject.SetActive(defendingAllianceLeader.navalFreedom);
			this.attackerFlagsList.SetListSize<ClaimListItemController>(warData.attackingAlliance.Count, false, false);
			int num3 = 0;
			using (IEnumerator<object> enumerator = this.attackerFlagsList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (IntelWarsListItemController.<>o__21.<>p__0 == null)
					{
						IntelWarsListItemController.<>o__21.<>p__0 = CallSite<Func<CallSite, object, ClaimListItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(ClaimListItemController), typeof(IntelWarsListItemController)));
					}
					IntelWarsListItemController.<>o__21.<>p__0.Target(IntelWarsListItemController.<>o__21.<>p__0, enumerator.Current).UpdateListItem(warData.attackingAlliance[num3++], null);
				}
			}
			this.attackerFlagsLayout.spacing = (float)this.GetFlagSpacing(warData.attackingAlliance.Count);
			this.defenderFlagsList.SetListSize<ClaimListItemController>(warData.defendingAlliance.Count, false, false);
			num3 = 0;
			using (IEnumerator<object> enumerator = this.defenderFlagsList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (IntelWarsListItemController.<>o__21.<>p__1 == null)
					{
						IntelWarsListItemController.<>o__21.<>p__1 = CallSite<Func<CallSite, object, ClaimListItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(ClaimListItemController), typeof(IntelWarsListItemController)));
					}
					IntelWarsListItemController.<>o__21.<>p__1.Target(IntelWarsListItemController.<>o__21.<>p__1, enumerator.Current).UpdateListItem(warData.defendingAlliance[num3++], null);
				}
			}
			this.defenderFlagsLayout.spacing = (float)this.GetFlagSpacing(warData.defendingAlliance.Count);
		}

		// Token: 0x06005125 RID: 20773 RVA: 0x0023A284 File Offset: 0x00238484
		public int GetFlagSpacing(int allianceSize)
		{
			return Mathf.Clamp(allianceSize * -4 + 28, -46, -14);
		}

		// Token: 0x0400359A RID: 13722
		public TMP_Text warName;

		// Token: 0x0400359B RID: 13723
		public TMP_Text warActiveText;

		// Token: 0x0400359C RID: 13724
		public TMP_Text warDurationText;

		// Token: 0x0400359D RID: 13725
		public TMP_Text attackerLeaderNation;

		// Token: 0x0400359E RID: 13726
		public TMP_Text defenderLeaderNation;

		// Token: 0x0400359F RID: 13727
		public GameObject attackerFactionObject;

		// Token: 0x040035A0 RID: 13728
		public Image attackerFactionIcon;

		// Token: 0x040035A1 RID: 13729
		public GameObject attackerNuclearObject;

		// Token: 0x040035A2 RID: 13730
		public GameObject attackerNavalObject;

		// Token: 0x040035A3 RID: 13731
		public GameObject attackerArmiesObject;

		// Token: 0x040035A4 RID: 13732
		public TMP_Text attackerArmiesText;

		// Token: 0x040035A5 RID: 13733
		public GameObject defenderFactionObject;

		// Token: 0x040035A6 RID: 13734
		public Image defenderFactionIcon;

		// Token: 0x040035A7 RID: 13735
		public GameObject defenderNuclearObject;

		// Token: 0x040035A8 RID: 13736
		public GameObject defenderNavalObject;

		// Token: 0x040035A9 RID: 13737
		public GameObject defenderArmiesObject;

		// Token: 0x040035AA RID: 13738
		public TMP_Text defenderArmiesText;

		// Token: 0x040035AB RID: 13739
		public ListManagerBase attackerFlagsList;

		// Token: 0x040035AC RID: 13740
		public ListManagerBase defenderFlagsList;

		// Token: 0x040035AD RID: 13741
		public HorizontalLayoutGroup attackerFlagsLayout;

		// Token: 0x040035AE RID: 13742
		public HorizontalLayoutGroup defenderFlagsLayout;
	}
}
