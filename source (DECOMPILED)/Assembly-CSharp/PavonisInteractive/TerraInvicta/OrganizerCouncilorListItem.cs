using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Microsoft.CSharp.RuntimeBinder;
using ModelShark;
using PavonisInteractive.TerraInvicta.Audio;
using PavonisInteractive.TerraInvicta.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000833 RID: 2099
	public class OrganizerCouncilorListItem : MonoBehaviour
	{
		// Token: 0x06004BDB RID: 19419 RVA: 0x001FF773 File Offset: 0x001FD973
		public void SetListItem(TICouncilorState councilor, CouncilGridController controller)
		{
			this.councilor = councilor;
			this.gridController = controller;
			this.activePlayer = GameControl.control.activePlayer;
			this.dragDestination.SetCouncilor(councilor, controller);
		}

		// Token: 0x06004BDC RID: 19420 RVA: 0x001FF7A0 File Offset: 0x001FD9A0
		public void UpdateListItem()
		{
			if (this.councilor == null)
			{
				return;
			}
			this.councilor.prospectiveOrgs = (from x in this.gridController.tempFactionCouncilorOrgs
				where x.Value == this.councilor
				select x.Key).ToList<TIOrgState>();
			this.councilorImage.sprite = this.councilor.GetIcon(false);
			this.councilorHomeFlag.sprite = this.councilor.homeNation.flag;
			this.councilorNameText.SetText(this.councilor.GetDisplayName(this.activePlayer));
			this.professionText.SetText(this.councilor.typeTemplate.displayName);
			this.adminValueText.SetText(Loc.T("UI.Council.OrgManagement.AdminUsedByOrgs", new object[]
			{
				this.councilor.prospectiveOrgsWeight,
				this.councilor.GetAttribute(CouncilorAttribute.Administration, true, true, true, false, true, false).ToString()
			}));
			this.adminValue2Text.SetText(this.councilor.GetAttribute(CouncilorAttribute.Administration, true, true, true, false, true, false).ToString());
			this.persuasionValueText.SetText(this.councilor.GetAttribute(CouncilorAttribute.Persuasion, true, true, true, false, true, false).ToString());
			this.investigationValueText.SetText(this.councilor.GetAttribute(CouncilorAttribute.Investigation, true, true, true, false, true, false).ToString());
			this.espionageValueText.SetText(this.councilor.GetAttribute(CouncilorAttribute.Espionage, true, true, true, false, true, false).ToString());
			this.commandValueText.SetText(this.councilor.GetAttribute(CouncilorAttribute.Command, true, true, true, false, true, false).ToString());
			this.scienceValueText.SetText(this.councilor.GetAttribute(CouncilorAttribute.Science, true, true, true, false, true, false).ToString());
			this.securityValueText.SetText(this.councilor.GetAttribute(CouncilorAttribute.Security, true, true, true, false, true, false).ToString());
			this.loyaltyValueText.SetText(this.councilor.GetAttribute(CouncilorAttribute.ApparentLoyalty, true, true, false, true, true, false).ToString());
			this.adminTooltip.SetDelegate("BodyText", () => CouncilGridController.StatDetail(this.councilor, CouncilorAttribute.Administration));
			this.persuasionTooltip.SetDelegate("BodyText", () => CouncilGridController.StatDetail(this.councilor, CouncilorAttribute.Persuasion));
			this.investigationTooltip.SetDelegate("BodyText", () => CouncilGridController.StatDetail(this.councilor, CouncilorAttribute.Investigation));
			this.espionageTooltip.SetDelegate("BodyText", () => CouncilGridController.StatDetail(this.councilor, CouncilorAttribute.Espionage));
			this.commandTooltip.SetDelegate("BodyText", () => CouncilGridController.StatDetail(this.councilor, CouncilorAttribute.Command));
			this.scienceTooltip.SetDelegate("BodyText", () => CouncilGridController.StatDetail(this.councilor, CouncilorAttribute.Science));
			this.securityTooltip.SetDelegate("BodyText", () => CouncilGridController.StatDetail(this.councilor, CouncilorAttribute.Security));
			this.loyaltyTooltip.SetText("BodyText", Loc.T("UI.Councilor.LoyaltyTip"));
			this.orgTotalText.SetText(Loc.T("UI.Councilor.Orgs"));
			this.orgLimitText.SetText(this.councilor.prospectiveOrgs.Count.ToString());
			int num = 0;
			this.councilorTraitsList.SetListSize<OrganizerCouncilorTraitListItem>(this.councilor.traits.Count, false, false);
			using (IEnumerator<object> enumerator = this.councilorTraitsList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (OrganizerCouncilorListItem.<>o__36.<>p__0 == null)
					{
						OrganizerCouncilorListItem.<>o__36.<>p__0 = CallSite<Func<CallSite, object, OrganizerCouncilorTraitListItem>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(OrganizerCouncilorTraitListItem), typeof(OrganizerCouncilorListItem)));
					}
					OrganizerCouncilorListItem.<>o__36.<>p__0.Target(OrganizerCouncilorListItem.<>o__36.<>p__0, enumerator.Current).SetListItem(this.councilor.traits[num++]);
				}
			}
			num = 0;
			List<TIMissionTemplate> possibleMissionList = this.councilor.GetPossibleMissionList(false, true, true, null, true);
			this.councilorMissionsList.SetListSize<OrganizerCouncilorMissionListItem>(possibleMissionList.Count, false, false);
			using (IEnumerator<object> enumerator = this.councilorMissionsList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (OrganizerCouncilorListItem.<>o__36.<>p__1 == null)
					{
						OrganizerCouncilorListItem.<>o__36.<>p__1 = CallSite<Func<CallSite, object, OrganizerCouncilorMissionListItem>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(OrganizerCouncilorMissionListItem), typeof(OrganizerCouncilorListItem)));
					}
					OrganizerCouncilorListItem.<>o__36.<>p__1.Target(OrganizerCouncilorListItem.<>o__36.<>p__1, enumerator.Current).SetListItem(possibleMissionList[num++]);
				}
			}
			num = 0;
			List<TIOrgState> list = new List<TIOrgState>();
			foreach (KeyValuePair<TIOrgState, TICouncilorState> keyValuePair in this.gridController.tempFactionCouncilorOrgs.Where<KeyValuePair<TIOrgState, TICouncilorState>>((KeyValuePair<TIOrgState, TICouncilorState> o) => o.Value == this.councilor).ToList<KeyValuePair<TIOrgState, TICouncilorState>>())
			{
				list.Add(keyValuePair.Key);
			}
			base.StartCoroutine(this.UpdateScrollRectEnabled(this.orgScrollRect, list.Count > 15));
			base.StartCoroutine(this.UpdateScrollRectEnabled(this.traitScrollRect, this.councilor.traits.Count > 15));
			base.StartCoroutine(this.UpdateScrollRectEnabled(this.missionScrollRect, possibleMissionList.Count > 18));
			this.councilorOrgsList.SetListSize<OrganizerOrgListItem>(list.Count, false, false);
			using (IEnumerator<object> enumerator = this.councilorOrgsList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (OrganizerCouncilorListItem.<>o__36.<>p__2 == null)
					{
						OrganizerCouncilorListItem.<>o__36.<>p__2 = CallSite<Func<CallSite, object, OrganizerOrgListItem>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(OrganizerOrgListItem), typeof(OrganizerCouncilorListItem)));
					}
					OrganizerCouncilorListItem.<>o__36.<>p__2.Target(OrganizerCouncilorListItem.<>o__36.<>p__2, enumerator.Current).SetListItem(list[num++], OrganizerOrgListItem.OrgStatus.ASSIGNED, this.gridController, this);
				}
			}
		}

		// Token: 0x06004BDD RID: 19421 RVA: 0x001FFDD8 File Offset: 0x001FDFD8
		public void ToggleMinimize()
		{
			this.minimized = !this.minimized;
			AudioManager.PlayOneShot(this.minimized ? "event:/SFX/UI_SFX/trig_SFX_CycleBack" : "event:/SFX/UI_SFX/trig_SFX_CycleForward", false, false);
			this.orgScrollRect.gameObject.SetActive(!this.minimized);
			base.GetComponent<RectTransform>().sizeDelta = new Vector2(base.GetComponent<RectTransform>().sizeDelta.x, (float)(this.minimized ? 100 : 344));
			base.transform.parent.GetComponent<ContentSizeFitter>().enabled = false;
			base.transform.parent.GetComponent<ContentSizeFitter>().enabled = true;
			TIUtilities.UpdateButtonSpritesPlusMinusAlt(this.minimizeButton, this.minimized);
		}

		// Token: 0x06004BDE RID: 19422 RVA: 0x001FFE97 File Offset: 0x001FE097
		public void PushToTop()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleForward", false, false);
			base.transform.SetSiblingIndex(0);
		}

		// Token: 0x06004BDF RID: 19423 RVA: 0x001FFEB4 File Offset: 0x001FE0B4
		public void UpdateOrgIsValid(TIOrgState org)
		{
			if (this.councilor == null)
			{
				this.borderImage.color = ((org.AllowedOnFactionMarket(GameControl.control.activePlayer) && (org.ref_councilor == null || !org.ref_councilor.OrgProvidingActiveMission(org))) ? TIUtilities.UIColorIndicatorPositive : TIUtilities.UIColorIndicatorNegative);
				return;
			}
			this.borderImage.color = ((org.CouncilorCanAcquire(this.councilor) && (org.ref_councilor == null || !org.ref_councilor.OrgProvidingActiveMission(org))) ? TIUtilities.UIColorIndicatorPositive : TIUtilities.UIColorIndicatorNegative);
		}

		// Token: 0x06004BE0 RID: 19424 RVA: 0x001FFF56 File Offset: 0x001FE156
		public void ResetBorder()
		{
			this.borderImage.color = TIUtilities.UITextColor;
		}

		// Token: 0x06004BE1 RID: 19425 RVA: 0x001FFF68 File Offset: 0x001FE168
		public void UpdateBorderForValidCouncilor()
		{
			string text;
			this.borderImage.color = (this.councilor.AreProspectiveOrgsValid(out text) ? TIUtilities.UIColorIndicatorPositive : TIUtilities.UIColorIndicatorNegative);
		}

		// Token: 0x06004BE2 RID: 19426 RVA: 0x001FFF9B File Offset: 0x001FE19B
		public IEnumerator UpdateScrollRectEnabled(ScrollRect scrollRect, bool enabled)
		{
			yield return null;
			scrollRect.verticalNormalizedPosition = 1f;
			scrollRect.enabled = enabled;
			yield break;
		}

		// Token: 0x04002DA5 RID: 11685
		public Image councilorImage;

		// Token: 0x04002DA6 RID: 11686
		public Image councilorHomeFlag;

		// Token: 0x04002DA7 RID: 11687
		public TMP_Text councilorNameText;

		// Token: 0x04002DA8 RID: 11688
		public TMP_Text professionText;

		// Token: 0x04002DA9 RID: 11689
		public TMP_Text adminValueText;

		// Token: 0x04002DAA RID: 11690
		public TMP_Text adminValue2Text;

		// Token: 0x04002DAB RID: 11691
		public TMP_Text persuasionValueText;

		// Token: 0x04002DAC RID: 11692
		public TMP_Text investigationValueText;

		// Token: 0x04002DAD RID: 11693
		public TMP_Text espionageValueText;

		// Token: 0x04002DAE RID: 11694
		public TMP_Text commandValueText;

		// Token: 0x04002DAF RID: 11695
		public TMP_Text scienceValueText;

		// Token: 0x04002DB0 RID: 11696
		public TMP_Text securityValueText;

		// Token: 0x04002DB1 RID: 11697
		public TMP_Text loyaltyValueText;

		// Token: 0x04002DB2 RID: 11698
		public TMP_Text orgTotalText;

		// Token: 0x04002DB3 RID: 11699
		public TMP_Text orgLimitText;

		// Token: 0x04002DB4 RID: 11700
		public TooltipTrigger adminTooltip;

		// Token: 0x04002DB5 RID: 11701
		public TooltipTrigger persuasionTooltip;

		// Token: 0x04002DB6 RID: 11702
		public TooltipTrigger investigationTooltip;

		// Token: 0x04002DB7 RID: 11703
		public TooltipTrigger espionageTooltip;

		// Token: 0x04002DB8 RID: 11704
		public TooltipTrigger commandTooltip;

		// Token: 0x04002DB9 RID: 11705
		public TooltipTrigger scienceTooltip;

		// Token: 0x04002DBA RID: 11706
		public TooltipTrigger securityTooltip;

		// Token: 0x04002DBB RID: 11707
		public TooltipTrigger loyaltyTooltip;

		// Token: 0x04002DBC RID: 11708
		public ListManagerBase councilorOrgsList;

		// Token: 0x04002DBD RID: 11709
		public ListManagerBase councilorTraitsList;

		// Token: 0x04002DBE RID: 11710
		public ListManagerBase councilorMissionsList;

		// Token: 0x04002DBF RID: 11711
		public ScrollRect orgScrollRect;

		// Token: 0x04002DC0 RID: 11712
		public ScrollRect traitScrollRect;

		// Token: 0x04002DC1 RID: 11713
		public ScrollRect missionScrollRect;

		// Token: 0x04002DC2 RID: 11714
		public CouncilorOrgsDragDestination dragDestination;

		// Token: 0x04002DC3 RID: 11715
		public Button minimizeButton;

		// Token: 0x04002DC4 RID: 11716
		private CouncilGridController gridController;

		// Token: 0x04002DC5 RID: 11717
		private TICouncilorState councilor;

		// Token: 0x04002DC6 RID: 11718
		private TIFactionState activePlayer;

		// Token: 0x04002DC7 RID: 11719
		public Image borderImage;

		// Token: 0x04002DC8 RID: 11720
		private bool minimized;
	}
}
