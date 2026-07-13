using System;
using System.Text;
using ModelShark;
using PavonisInteractive.TerraInvicta.Audio;
using PavonisInteractive.TerraInvicta.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000832 RID: 2098
	public class OrgItemView : MonoBehaviour
	{
		// Token: 0x17000E81 RID: 3713
		// (get) Token: 0x06004BD1 RID: 19409 RVA: 0x001FF0C7 File Offset: 0x001FD2C7
		private Button Button
		{
			get
			{
				if (this.button == null)
				{
					this.button = base.GetComponent<Button>();
				}
				return this.button;
			}
		}

		// Token: 0x06004BD2 RID: 19410 RVA: 0x001FF0EC File Offset: 0x001FD2EC
		public void UpdateOrgItem(TIOrgState org, TICouncilorState councilor)
		{
			this.org = org;
			StringBuilder stringBuilder = new StringBuilder(org.displayName).Append("\n");
			this.SetStatus();
			stringBuilder.Append(org.QuickDescription(true)).Append("\n");
			switch (this.status)
			{
			case OrgItemView.OrgStatus.ASSIGNED:
				if (this.councilorController.orgCouncilTabActive)
				{
					this.dragDestination = this.councilorController.councilDragDestination;
				}
				else
				{
					this.dragDestination = this.councilorController.availableDragDestination;
				}
				break;
			case OrgItemView.OrgStatus.UNASSIGNED:
				this.dragDestination = this.councilorController.councilorDragDestination;
				stringBuilder.Append(org.GetTransferCost().ToString("N0", false, false, null, false, FactionResource.None));
				break;
			case OrgItemView.OrgStatus.AVAILABLE:
				stringBuilder.Append(org.GetPurchaseCost(councilor.faction).ToString("N0", false, false, null, false, FactionResource.None));
				this.dragDestination = this.councilorController.councilorDragDestination;
				break;
			}
			this.orgName.SetText(stringBuilder.ToString());
			if (org.requiresNationInterest)
			{
				this.flagIcon.sprite = org.requiredNationInterest.flag;
				this.flagIcon.enabled = true;
			}
			else
			{
				this.flagIcon.enabled = false;
			}
			this.SetAssignable(councilor);
			if (this.tooltip != null)
			{
				this.tooltip.SetDelegate("BodyText", () => org.description(true, GameControl.control.activePlayer, false, false));
			}
			this.orgIcon.sprite = this.org.icon;
			this.tierData.text = org.tierStarsInline;
		}

		// Token: 0x06004BD3 RID: 19411 RVA: 0x001FF2BD File Offset: 0x001FD4BD
		private bool IsAssignable(TICouncilorState councilor)
		{
			return this.org.CouncilorCanAcquire(councilor) && councilor.SufficientCapacityForOrg(this.org) && councilor.faction.CanPurchaseOrg(this.org);
		}

		// Token: 0x06004BD4 RID: 19412 RVA: 0x001FF2F0 File Offset: 0x001FD4F0
		private void SetAssignable(TICouncilorState councilor)
		{
			if (this.canvasGroup == null)
			{
				this.canvasGroup = base.GetComponent<CanvasGroup>();
			}
			if (this.canvasGroup != null)
			{
				OrgItemView.OrgStatus orgStatus = this.status;
				if (orgStatus != OrgItemView.OrgStatus.ASSIGNED)
				{
					if (orgStatus - OrgItemView.OrgStatus.UNASSIGNED <= 1)
					{
						this.canvasGroup.alpha = (this.IsAssignable(councilor) ? 1f : 0.3f);
						return;
					}
				}
				else
				{
					this.canvasGroup.alpha = (this.org.applyingBonuses ? 1f : 0.3f);
				}
			}
		}

		// Token: 0x06004BD5 RID: 19413 RVA: 0x001FF37A File Offset: 0x001FD57A
		private void SetStatus()
		{
			if (this.org.hasCouncilor)
			{
				this.status = OrgItemView.OrgStatus.ASSIGNED;
				return;
			}
			if (this.org.hasFactionbutNoCouncilor)
			{
				this.status = OrgItemView.OrgStatus.UNASSIGNED;
				return;
			}
			this.status = OrgItemView.OrgStatus.AVAILABLE;
		}

		// Token: 0x06004BD6 RID: 19414 RVA: 0x001FF3AD File Offset: 0x001FD5AD
		public TIOrgState GetOrg()
		{
			return this.org;
		}

		// Token: 0x06004BD7 RID: 19415 RVA: 0x001FF3B8 File Offset: 0x001FD5B8
		public void OnLeftClickItem()
		{
			if (this.dragDestination == this.councilorController.availableDragDestination || this.dragDestination == this.councilorController.councilDragDestination)
			{
				StringBuilder stringBuilder = new StringBuilder();
				for (int i = 0; i < this.org.tier; i++)
				{
					stringBuilder.Append(TIGlobalConfig.globalConfig.starInlineSpritePath);
				}
				this.councilorController.ShowInfoMyOrg(this.orgName.text, this.org.description(false, GameControl.control.activePlayer, false, false), this.orgIcon.sprite, stringBuilder.ToString());
				this.councilorController.selectedOrgTop = this;
				this.councilorController.orgActionButtonTextTop.SetText(Loc.T("UI.Council.UnequipOrg"));
				this.councilorController.orgActionButtonTextTop2.SetText(Loc.T("UI.Council.SellOrg"));
				this.councilorController.SetOrgSelected(this, true);
			}
			if (this.dragDestination == this.councilorController.councilorDragDestination)
			{
				StringBuilder stringBuilder2 = new StringBuilder();
				for (int j = 0; j < this.org.tier; j++)
				{
					stringBuilder2.Append(TIGlobalConfig.globalConfig.starInlineSpritePath);
				}
				this.councilorController.ShowInfoEquipOrg(this.org.displayName, this.org.hasFactionbutNoCouncilor ? this.org.GetSalePrice(false).ToString("Relevant", false, false, null, false, FactionResource.Money) : this.org.GetPurchaseCost(GameControl.control.activePlayer).ToString("Relevant", false, false, null, false, FactionResource.None), this.org.description(false, GameControl.control.activePlayer, false, false), this.orgIcon.sprite, stringBuilder2.ToString(), !this.org.hasFactionbutNoCouncilor);
				this.councilorController.selectedOrgBottom = this;
				if (this.org.hasFactionbutNoCouncilor)
				{
					this.councilorController.orgActionButtonTextBottom.SetText(Loc.T("UI.Council.EquipOrg"));
					this.councilorController.orgActionButtonTextBottom2.SetText(Loc.T("UI.Council.SellOrg"));
					this.councilorController.orgActionButtonBottom2.gameObject.SetActive(true);
				}
				else
				{
					this.councilorController.orgActionButtonTextBottom.SetText(Loc.T("UI.Council.PurchaseOrg"));
					this.councilorController.orgActionButtonBottom2.gameObject.SetActive(false);
				}
				this.councilorController.SetOrgSelected(this, false);
			}
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_DropModuleInShipDesignSlot", false, false);
		}

		// Token: 0x06004BD8 RID: 19416 RVA: 0x001FF644 File Offset: 0x001FD844
		public void OnRightClickItem()
		{
			if (this.dragDestination != null && !this.councilorController.lookingAtTurnedCouncilor)
			{
				if (this.dragDestination == this.councilorController.councilorDragDestination)
				{
					this.councilorController.StartOrgPurchase(base.GetComponent<OrgItemView>().GetOrg());
				}
				if (this.dragDestination == this.councilorController.availableDragDestination)
				{
					this.councilorController.StartSellOrg(base.GetComponent<OrgItemView>().GetOrg(), false);
				}
				if (this.dragDestination == this.councilorController.councilDragDestination)
				{
					this.councilorController.StartMoveToCouncilOrgs(base.GetComponent<OrgItemView>().GetOrg());
				}
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_DropModuleInShipDesignSlot", false, false);
				return;
			}
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_BadUI", false, false);
		}

		// Token: 0x06004BD9 RID: 19417 RVA: 0x001FF718 File Offset: 0x001FD918
		public void SetButtonHighlight(bool highlight)
		{
			if (this.background == null || this.Button == null)
			{
				return;
			}
			this.background.sprite = (highlight ? this.selectedSprite : this.Button.spriteState.pressedSprite);
		}

		// Token: 0x04002D98 RID: 11672
		public TMP_Text orgName;

		// Token: 0x04002D99 RID: 11673
		public Image orgIcon;

		// Token: 0x04002D9A RID: 11674
		public OrgItemView.OrgStatus status;

		// Token: 0x04002D9B RID: 11675
		public TooltipTrigger tooltip;

		// Token: 0x04002D9C RID: 11676
		public Image flagIcon;

		// Token: 0x04002D9D RID: 11677
		public TMP_Text tierData;

		// Token: 0x04002D9E RID: 11678
		public Image background;

		// Token: 0x04002D9F RID: 11679
		public Sprite selectedSprite;

		// Token: 0x04002DA0 RID: 11680
		private Button button;

		// Token: 0x04002DA1 RID: 11681
		public CouncilGridController councilorController;

		// Token: 0x04002DA2 RID: 11682
		private TIOrgState org;

		// Token: 0x04002DA3 RID: 11683
		private CanvasGroup canvasGroup;

		// Token: 0x04002DA4 RID: 11684
		private DragDestination dragDestination;

		// Token: 0x0200102C RID: 4140
		public enum OrgStatus
		{
			// Token: 0x04006127 RID: 24871
			ASSIGNED,
			// Token: 0x04006128 RID: 24872
			UNASSIGNED,
			// Token: 0x04006129 RID: 24873
			AVAILABLE
		}
	}
}
