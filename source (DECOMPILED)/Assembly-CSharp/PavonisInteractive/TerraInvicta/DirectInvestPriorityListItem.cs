using System;
using System.Collections.Generic;
using System.Linq;
using ModelShark;
using PavonisInteractive.TerraInvicta.Audio;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000887 RID: 2183
	public class DirectInvestPriorityListItem : MonoBehaviour
	{
		// Token: 0x17000EC4 RID: 3780
		// (get) Token: 0x06005173 RID: 20851 RVA: 0x0023BBB9 File Offset: 0x00239DB9
		// (set) Token: 0x06005174 RID: 20852 RVA: 0x0023BBC1 File Offset: 0x00239DC1
		public PriorityType priority { get; protected set; }

		// Token: 0x06005175 RID: 20853 RVA: 0x0023BBCA File Offset: 0x00239DCA
		public void Init(NationInfoController controller, PriorityType priority)
		{
			this.controller = controller;
			this.priority = priority;
			this.priorityName.SetText(TIUtilities.GetPriorityString(priority, true));
		}

		// Token: 0x06005176 RID: 20854 RVA: 0x0023BBEC File Offset: 0x00239DEC
		public void SetListItem(TINationState nation)
		{
			this.nation = nation;
			this.priorityQuickDescription.SetText(NationInfoController.PrioritySummaryString(this.priority, nation, false));
			this.DITooltip.SetDelegate("BodyText", () => PriorityListItemController.priorityTipStr(GameControl.control.activePlayer, nation, this.priority, TIUtilities.GetPriorityString(this.priority, true)));
			this.UpdateDIData();
		}

		// Token: 0x06005177 RID: 20855 RVA: 0x0023BC58 File Offset: 0x00239E58
		public void OnEditValue()
		{
			if (this.controller == null || !this.controller.enabled)
			{
				return;
			}
			string text = this.inputFieldIPs.text.Replace("-", "");
			if (text == null || text == string.Empty)
			{
				this.inputFieldIPs.SetTextWithoutNotify("0");
				return;
			}
			int num = int.Parse(text);
			using (List<PriorityType>.Enumerator enumerator = this.controller.plannedDirectInvestments.Keys.ToList<PriorityType>().GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current == this.priority)
					{
						this.controller.plannedDirectInvestments[this.priority] = 0f;
					}
				}
			}
			this.controller.IncreaseDirectInvestment(this.priority, num);
			this.UpdateDIData();
		}

		// Token: 0x06005178 RID: 20856 RVA: 0x0023BD4C File Offset: 0x00239F4C
		public void OnSelectInputField()
		{
			TIInputManager.BlockKeybindings();
		}

		// Token: 0x06005179 RID: 20857 RVA: 0x0023BD53 File Offset: 0x00239F53
		public void OnDeSelectInputField()
		{
			TIInputManager.RestoreKeybindings();
		}

		// Token: 0x0600517A RID: 20858 RVA: 0x0023BD5A File Offset: 0x00239F5A
		public void ClearValue()
		{
			this.inputFieldIPs.text = "0";
		}

		// Token: 0x0600517B RID: 20859 RVA: 0x0023BD6C File Offset: 0x00239F6C
		public void OnPressIncrease()
		{
			int num = 1;
			if (TIInputManager.IsShiftKeyDown)
			{
				if (TIInputManager.IsControlKeyDown)
				{
					num *= 100;
				}
				else
				{
					num *= 10;
				}
			}
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleForward", false, false);
			this.controller.IncreaseDirectInvestment(this.priority, num);
			this.UpdateDIData();
		}

		// Token: 0x0600517C RID: 20860 RVA: 0x0023BDBC File Offset: 0x00239FBC
		public void OnPressDecrease()
		{
			int num = 1;
			if (Input.GetKey(KeyCode.LeftShift))
			{
				if (Input.GetKey(KeyCode.LeftControl))
				{
					num *= 100;
				}
				else
				{
					num *= 10;
				}
			}
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleForward", false, false);
			this.controller.DecreaseDirectInvestment(this.priority, (float)num);
			this.UpdateDIData();
		}

		// Token: 0x0600517D RID: 20861 RVA: 0x0023BE14 File Offset: 0x0023A014
		private void UpdateDIData()
		{
			TIResourcesCost tiresourcesCost = this.nation.InvestmentPointDirectPurchasePrice(this.priority, this.controller.activePlayer);
			FactionResource factionResource = FactionResource.None;
			if (tiresourcesCost.GetSingleCostValue(FactionResource.Money) > 0f)
			{
				factionResource = FactionResource.Money;
			}
			else if (tiresourcesCost.GetSingleCostValue(FactionResource.Influence) > 0f)
			{
				factionResource = FactionResource.Influence;
			}
			else if (tiresourcesCost.GetSingleCostValue(FactionResource.Operations) > 0f)
			{
				factionResource = FactionResource.Operations;
			}
			this.inputFieldIPs.text = this.controller.plannedDirectInvestments[this.priority].ToString();
			this.perIPCost.SetText(tiresourcesCost.ToString("Relevant", false, false, this.controller.activePlayer, false, factionResource));
			TIResourcesCost tiresourcesCost2 = this.controller.CurrentSingleDirectInvestmentCost(this.priority);
			this.resourcesToSpend.SetText(tiresourcesCost2.ToString("Relevant", false, false, null, false, factionResource));
			this.UpdateDIButtonsInteractable();
		}

		// Token: 0x0600517E RID: 20862 RVA: 0x0023BEF8 File Offset: 0x0023A0F8
		public void UpdateDIButtonsInteractable()
		{
			TIResourcesCost tiresourcesCost = this.nation.InvestmentPointDirectPurchasePrice(this.priority, this.controller.activePlayer);
			int num;
			this.inputFieldIPs.interactable = this.nation.CanDirectInvest(this.controller.activePlayer, this.priority, out num);
			int num2;
			this.increaseButton.interactable = this.nation.CanDirectInvest(this.controller.activePlayer, this.priority, out num2) && this.controller.ProspectiveDirectInvestmentCosts(tiresourcesCost).CanAfford(this.controller.activePlayer, 1f, null, float.PositiveInfinity) && (float)num2 - this.controller.plannedDirectInvestments[this.priority] > 0f;
			this.decreaseButton.interactable = this.controller.plannedDirectInvestments[this.priority] > 0f;
		}

		// Token: 0x0400360F RID: 13839
		private NationInfoController controller;

		// Token: 0x04003610 RID: 13840
		private TINationState nation;

		// Token: 0x04003612 RID: 13842
		public TMP_Text priorityName;

		// Token: 0x04003613 RID: 13843
		public TMP_Text perIPCost;

		// Token: 0x04003614 RID: 13844
		public TMP_Text resourcesToSpend;

		// Token: 0x04003615 RID: 13845
		public TMP_Text priorityQuickDescription;

		// Token: 0x04003616 RID: 13846
		public TMP_InputField inputFieldIPs;

		// Token: 0x04003617 RID: 13847
		public Button increaseButton;

		// Token: 0x04003618 RID: 13848
		public Button decreaseButton;

		// Token: 0x04003619 RID: 13849
		public TooltipTrigger DITooltip;
	}
}
