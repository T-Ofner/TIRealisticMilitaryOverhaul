using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Microsoft.CSharp.RuntimeBinder;
using ModelShark;
using PavonisInteractive.TerraInvicta.Audio;
using TMPro;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200088D RID: 2189
	public class RegionListItemController : MonoBehaviour
	{
		// Token: 0x06005289 RID: 21129 RVA: 0x00248CE4 File Offset: 0x00246EE4
		public void UpdateListItem(RegionListItem_Data data)
		{
			this.region = data.regionState;
			TIFactionState activePlayer = GameControl.control.activePlayer;
			this.regionName.SetText(data.regionNameString);
			this.regionPop.text = this.region.populationInMillions.ToString("N2");
			this.regionBoost.text = (this.region.canLaunch ? TIUtilities.FormatBigOrSmallNumber(this.region.boostPerMonth_dekatons, 1, 2, 0, false, false) : "-");
			this.regionMC.text = Loc.T("UI.Nation.MissionControlValue", new object[]
			{
				(this.region.missionControl > 0) ? this.region.missionControl.ToString("N0") : "-",
				this.region.maxMissionControl.ToString("N0")
			});
			this.regionTooltip.SetDelegate("BodyText", () => NationInfoController.BuildRegionDataTooltip(this.region, activePlayer, data.viewingNation));
			if (this.region.isBeingAnnexed)
			{
				GameControl.assetLoader.LoadAssetForImageAssignment(OperationsManager.operationsLookup[typeof(AnnexRegionOperation)].GetOperationIconImagePath_Off(), this.occupierFlag);
				this.occupationPct.SetText(Loc.T("UI.Nation.ExecutiveConsolidationTimer", new object[] { this.region.annexationDaysLeft.ToString("N0") }));
				this.occupierFlag.enabled = true;
				this.occupationPct.enabled = true;
			}
			else if (this.region.OccupiedOrOccupationUnderway())
			{
				TINationState tinationState;
				List<TINationState> list;
				float highestWarAllianceOccupationValue = this.region.GetHighestWarAllianceOccupationValue(out tinationState, out list);
				if (tinationState != null)
				{
					this.occupierFlag.sprite = tinationState.flag;
					string text = highestWarAllianceOccupationValue.ToPercent("P0");
					this.occupationPct.SetText(text);
					this.occupierFlag.enabled = true;
					this.occupationPct.enabled = true;
				}
				else
				{
					this.occupierFlag.enabled = false;
					this.occupationPct.enabled = false;
				}
			}
			else
			{
				this.occupierFlag.enabled = false;
				this.occupationPct.enabled = false;
			}
			if (data.abductionsEnabled)
			{
				this.abductions.enabled = true;
				this.abductions.SetText(data.abductionsText);
			}
			else
			{
				this.abductions.enabled = false;
			}
			this.regionName.enabled = true;
			this.regionPop.enabled = true;
			this.regionBoost.enabled = true;
			this.regionMC.enabled = true;
			this.regionTooltip.enabled = true;
			this.backgroundImage.color = (data.claim ? (data.hostileClaim_perm ? RegionListItemController.hostileClaimColor : (data.hostileClaim_temp ? RegionListItemController.tempHostileClaimColor : RegionListItemController.friendlyClaimColor)) : Color.clear);
			List<TINationState> claimsOnRegion = data.claimsOnRegion;
			int num = math.min(claimsOnRegion.Count, 6);
			this.claimsList.SetListSize<ClaimListItemController>(num, false, false);
			int num2 = 0;
			float num3 = ((claimsOnRegion.Count == 1) ? 30f : 22f);
			float num4 = (float)(60 / math.max(num, 1));
			using (IEnumerator<object> enumerator = this.claimsList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (RegionListItemController.<>o__15.<>p__0 == null)
					{
						RegionListItemController.<>o__15.<>p__0 = CallSite<Func<CallSite, object, ClaimListItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(ClaimListItemController), typeof(RegionListItemController)));
					}
					ClaimListItemController claimListItemController = RegionListItemController.<>o__15.<>p__0.Target(RegionListItemController.<>o__15.<>p__0, enumerator.Current);
					if (num2 < claimsOnRegion.Count)
					{
						claimListItemController.UpdateListItem(claimsOnRegion[num2], this.region);
						claimListItemController.transform.localPosition = new Vector3(num3 + num4 * (float)num2, 0f, 0f);
						claimListItemController.gameObject.SetActive(true);
					}
					else
					{
						claimListItemController.gameObject.SetActive(false);
					}
					num2++;
				}
			}
		}

		// Token: 0x0600528A RID: 21130 RVA: 0x00249138 File Offset: 0x00247338
		public void OnRegionButtonPressed()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_RegionSelect", false, false);
			TIUtilities.GotoGameState(this.region, true, true, true, true, false, -1f);
		}

		// Token: 0x04003768 RID: 14184
		private TIRegionState region;

		// Token: 0x04003769 RID: 14185
		public TMP_Text regionName;

		// Token: 0x0400376A RID: 14186
		public TMP_Text regionPop;

		// Token: 0x0400376B RID: 14187
		public TMP_Text regionBoost;

		// Token: 0x0400376C RID: 14188
		public TMP_Text regionMC;

		// Token: 0x0400376D RID: 14189
		public LayoutGroup ClaimsPanel;

		// Token: 0x0400376E RID: 14190
		public TooltipTrigger regionTooltip;

		// Token: 0x0400376F RID: 14191
		public Image occupierFlag;

		// Token: 0x04003770 RID: 14192
		public TMP_Text occupationPct;

		// Token: 0x04003771 RID: 14193
		public Image backgroundImage;

		// Token: 0x04003772 RID: 14194
		public ListManagerBase claimsList;

		// Token: 0x04003773 RID: 14195
		public TMP_Text abductions;

		// Token: 0x04003774 RID: 14196
		public static readonly Color friendlyClaimColor = new Color(0f, 0.67058825f, 0.4f, 0.1254902f);

		// Token: 0x04003775 RID: 14197
		public static readonly Color tempHostileClaimColor = new Color(1f, 0.25f, 0f, 0.1254902f);

		// Token: 0x04003776 RID: 14198
		public static readonly Color hostileClaimColor = new Color(0.17254902f, 0f, 0.043137256f, 0.49803922f);
	}
}
