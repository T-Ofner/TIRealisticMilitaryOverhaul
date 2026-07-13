using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta;
using PavonisInteractive.TerraInvicta.SpaceCombat;
using PavonisInteractive.TerraInvicta.Systems.UI;
using Unity.Entities;
using UnityEngine;

// Token: 0x02000441 RID: 1089
public class UITutorialController : MonoBehaviour
{
	// Token: 0x060016C9 RID: 5833 RVA: 0x000758DE File Offset: 0x00073ADE
	private void Start()
	{
		if (GameControl.control.activePlayer.MilestoneCompleted(CampaignMilestone.UITutorial_Intro))
		{
			UITutorialController.CanHoldTutorials = true;
		}
	}

	// Token: 0x060016CA RID: 5834 RVA: 0x000758FC File Offset: 0x00073AFC
	public static void SetTutorialMilestone(CampaignMilestone milestone)
	{
		UITutorialController.tutorialMilestone = milestone;
	}

	// Token: 0x060016CB RID: 5835 RVA: 0x00075904 File Offset: 0x00073B04
	public void InitTutorialTip(CampaignMilestone milestone)
	{
		UITutorialController.SetTutorialMilestone(milestone);
		this.tutorialTipObject = TutorialTip.Instance.gameObject;
		Loc.SwapFonts(this.tutorialTipObject);
		this.tutorialTip = TutorialTip.Instance;
		this.tutorialTip.transform.SetSiblingIndex(0);
		this.tutorialTip.transform.localScale = new Vector3(1f, 1f, 1f);
		this.tutorialTip.uiTutorialTipList = this.uiTutorialTip;
		this.tutorialTip.parentController = this;
		this.tutorialTip.currentTipIndex = 0;
		if (milestone == CampaignMilestone.UITutorial_GeneralControlsCanvas || milestone == CampaignMilestone.UITutorial_Intro || milestone == CampaignMilestone.UITutorial_SpaceCombatCanvas || milestone == CampaignMilestone.UITutorial_SpaceCombatCanvas_Formations || milestone == CampaignMilestone.UITutorial_SpaceCombatCanvas_FriendlyShipDetail || milestone == CampaignMilestone.UITutorial_SpaceCombatCanvas_Waypoints || milestone == CampaignMilestone.UITutorial_SpaceCombatCanvas_GroupSelection || milestone == CampaignMilestone.UITutorial_IntelScreenCanvas_AlienThreat)
		{
			this.tutorialTip.hideTipButton.gameObject.SetActive(false);
			return;
		}
		this.tutorialTip.hideTipButton.gameObject.SetActive(true);
	}

	// Token: 0x060016CC RID: 5836 RVA: 0x00075A08 File Offset: 0x00073C08
	public void ResetTutorial(bool showImmediate = false)
	{
		this.dontShowAgain = false;
		if (this.tutorialTip != null)
		{
			this.tutorialTip.currentTipIndex = 0;
		}
		if (showImmediate)
		{
			this.ShowTutorialTips(UITutorialController.tutorialMilestone, true, true);
		}
	}

	// Token: 0x060016CD RID: 5837 RVA: 0x00075A3C File Offset: 0x00073C3C
	public void HoldTutorial(CampaignMilestone milestone, bool overrideMilestone = false, bool nextFrame = true)
	{
		if (!UITutorialController.CanHoldTutorials)
		{
			return;
		}
		if (this.dontShowAgain || !TIGlobalValuesState.isTutorialActive)
		{
			return;
		}
		if (this.prereqMilestone != CampaignMilestone.None && !GameControl.control.activePlayer.MilestoneCompleted(this.prereqMilestone))
		{
			return;
		}
		if (GameControl.control.activePlayer.MilestoneCompleted(milestone) && !overrideMilestone)
		{
			return;
		}
		GeneralControlsController generalControlsController = World.Active.GetExistingManager<CanvasManager>().StrategyHud as GeneralControlsController;
		if (generalControlsController != null)
		{
			generalControlsController.HoldUITutorial(this, milestone, overrideMilestone, nextFrame);
		}
	}

	// Token: 0x060016CE RID: 5838 RVA: 0x00075AC0 File Offset: 0x00073CC0
	public void CompleteTutorial(bool dontShowAgain = false)
	{
		if (UITutorialController.tutorialMilestone == CampaignMilestone.UITutorial_GeneralControlsCanvas || UITutorialController.tutorialMilestone == CampaignMilestone.UITutorial_Intro || UITutorialController.tutorialMilestone == CampaignMilestone.UITutorial_SpaceCombatCanvas || UITutorialController.tutorialMilestone == CampaignMilestone.UITutorial_SpaceCombatCanvas_Formations || UITutorialController.tutorialMilestone == CampaignMilestone.UITutorial_SpaceCombatCanvas_FriendlyShipDetail || UITutorialController.tutorialMilestone == CampaignMilestone.UITutorial_SpaceCombatCanvas_Waypoints || UITutorialController.tutorialMilestone == CampaignMilestone.UITutorial_SpaceCombatCanvas_GroupSelection || UITutorialController.tutorialMilestone == CampaignMilestone.UITutorial_IntelScreenCanvas_AlienThreat)
		{
			dontShowAgain = true;
		}
		if (dontShowAgain)
		{
			GameControl.control.activePlayer.CompleteMilestone(UITutorialController.tutorialMilestone);
		}
		else
		{
			this.tutorialTip.currentTipIndex = 0;
		}
		if (!this.is3D)
		{
			TIInputManager.RestoreKeybindings();
		}
		this.ClearHeldTutorial();
		UITutorialController.SetTutorialMilestone(CampaignMilestone.None);
	}

	// Token: 0x060016CF RID: 5839 RVA: 0x00075B70 File Offset: 0x00073D70
	public void ShowTutorialTips(CampaignMilestone milestone, bool overrideMilestone = false, bool nextFrame = true)
	{
		if (this.dontShowAgain || !TIGlobalValuesState.isTutorialActive)
		{
			return;
		}
		if (UITutorialController.tutorialMilestone == CampaignMilestone.UITutorial_Intro)
		{
			this.CompleteTutorial(true);
		}
		UITutorialController.SetTutorialMilestone(milestone);
		if (this.prereqMilestone != CampaignMilestone.None && !GameControl.control.activePlayer.MilestoneCompleted(this.prereqMilestone))
		{
			return;
		}
		if (GameControl.control.activePlayer.MilestoneCompleted(milestone) && !overrideMilestone)
		{
			return;
		}
		if (TIGlobalValuesState.isSpaceCombatEnabled)
		{
			if (GameControl.spaceCombat.activeShips == null)
			{
				return;
			}
			List<CombatShipController> list = GameControl.spaceCombat.activeShips.Where<CombatShipController>((CombatShipController x) => x.activePlayerShip).ToList<CombatShipController>();
			if ((UITutorialController.tutorialMilestone == CampaignMilestone.UITutorial_SpaceCombatCanvas_Waypoints || UITutorialController.tutorialMilestone == CampaignMilestone.UITutorial_SpaceCombatCanvas_FriendlyShipDetail || UITutorialController.tutorialMilestone == CampaignMilestone.UITutorial_SpaceCombatCanvas_GroupSelection || UITutorialController.tutorialMilestone == CampaignMilestone.UITutorial_SpaceCombatCanvas) && list.Count < 1)
			{
				return;
			}
		}
		if (!this.is3D)
		{
			TIInputManager.BlockKeybindings();
		}
		this.InitTutorialTip(milestone);
		if (this.uiTutorialTip.Count > 0)
		{
			Canvas canvas;
			if (this.tutorialTipObject.TryGetComponent<Canvas>(out canvas) && !canvas.enabled)
			{
				canvas.enabled = true;
			}
			if (!this.tutorialTipObject.activeSelf)
			{
				this.tutorialTipObject.SetActive(true);
			}
			if (!this.is3D && this.tutorialTip.currentTipIndex < this.tutorialTip.uiTutorialTipList.Count)
			{
				this.tutorialTip.SetupTip(this.uiTutorialTip[this.tutorialTip.currentTipIndex].tipLOCName, this.uiTutorialTip[this.tutorialTip.currentTipIndex].tipLOCDesc, this.uiTutorialTip[this.tutorialTip.currentTipIndex].targetElement, this.uiTutorialTip[this.tutorialTip.currentTipIndex].tipAction, this.uiTutorialTip[this.tutorialTip.currentTipIndex].disableHighlightBlocker, nextFrame, this.uiTutorialTip[this.tutorialTip.currentTipIndex].arrowDirectionOverride, this.uiTutorialTip[this.tutorialTip.currentTipIndex].FallbackTargetElement, this.uiTutorialTip[this.tutorialTip.currentTipIndex].tutorialImage, this.uiTutorialTip[this.tutorialTip.currentTipIndex].controlIDs, null);
			}
			if (this.is3D)
			{
				this.FindAndDisplay3DTipTarget();
			}
		}
	}

	// Token: 0x060016D0 RID: 5840 RVA: 0x00075DF4 File Offset: 0x00073FF4
	public void FindAndDisplay3DTipTarget()
	{
		GameObject gameObject = GameControl.spaceCombat.activeShips[0].gameObject;
		switch (this.findTipTarget[this.tutorialTip.currentTipIndex])
		{
		case UITutorialController.FindTipTarget.FriendlyWaypoint1:
			gameObject = GameControl.spaceCombat.activeShips[0]._waypointNavigationController.WaypointContainer.transform.GetChild(1).gameObject;
			break;
		case UITutorialController.FindTipTarget.FriendlyWaypoint2:
			gameObject = GameControl.spaceCombat.activeShips[0]._waypointNavigationController.WaypointContainer.transform.GetChild(2).gameObject;
			break;
		case UITutorialController.FindTipTarget.FriendlyWaypoint3:
			gameObject = GameControl.spaceCombat.activeShips[0]._waypointNavigationController.WaypointContainer.transform.GetChild(3).gameObject;
			break;
		case UITutorialController.FindTipTarget.MiddleShip:
			gameObject = GameControl.spaceCombat.activeShips[0].gameObject;
			break;
		}
		this.tutorialTip.SetupTip(this.uiTutorialTip[this.tutorialTip.currentTipIndex].tipLOCName, this.uiTutorialTip[this.tutorialTip.currentTipIndex].tipLOCDesc, this.uiTutorialTip[this.tutorialTip.currentTipIndex].targetElement, this.uiTutorialTip[this.tutorialTip.currentTipIndex].tipAction, this.uiTutorialTip[this.tutorialTip.currentTipIndex].disableHighlightBlocker, false, this.uiTutorialTip[this.tutorialTip.currentTipIndex].arrowDirectionOverride, this.uiTutorialTip[this.tutorialTip.currentTipIndex].FallbackTargetElement, this.uiTutorialTip[this.tutorialTip.currentTipIndex].tutorialImage, this.uiTutorialTip[this.tutorialTip.currentTipIndex].controlIDs, gameObject);
	}

	// Token: 0x060016D1 RID: 5841 RVA: 0x00075FEA File Offset: 0x000741EA
	public void HideTutorial()
	{
		if (!UITutorialController.disallowHidingTutorialTipObject && this.tutorialTipObject != null)
		{
			this.tutorialTipObject.SetActive(false);
		}
		this.ClearHeldTutorial();
	}

	// Token: 0x060016D2 RID: 5842 RVA: 0x00076014 File Offset: 0x00074214
	private void ClearHeldTutorial()
	{
		if (this.generalControlsController != null)
		{
			this.generalControlsController.ClearHeldTutorial(this);
			return;
		}
		this.generalControlsController = World.Active.GetExistingManager<CanvasManager>().StrategyHud as GeneralControlsController;
		if (this.generalControlsController != null)
		{
			this.generalControlsController.ClearHeldTutorial(this);
		}
	}

	// Token: 0x04001505 RID: 5381
	[Tooltip("Setup the UI tutorial here. Each tip requires 2 LOC entries(Name & Description), as well as a UI element to point to. There is currently a position value bug with anchored elements, so I am using a blank UI element as the pointer")]
	public List<UITutorial> uiTutorialTip;

	// Token: 0x04001506 RID: 5382
	private GameObject tutorialTipObject;

	// Token: 0x04001507 RID: 5383
	private TutorialTip tutorialTip;

	// Token: 0x04001508 RID: 5384
	public static CampaignMilestone tutorialMilestone;

	// Token: 0x04001509 RID: 5385
	public static bool disallowHidingTutorialTipObject;

	// Token: 0x0400150A RID: 5386
	[Tooltip("tutorial won't show unless this milestone has been met first")]
	public CampaignMilestone prereqMilestone;

	// Token: 0x0400150B RID: 5387
	[Tooltip("used for combat tutorial, 3d space tooltip, not ui canvas")]
	public bool is3D;

	// Token: 0x0400150C RID: 5388
	[Tooltip("used for finding tooltip placement target during runtime i.e. ship waypoint")]
	public List<UITutorialController.FindTipTarget> findTipTarget = new List<UITutorialController.FindTipTarget>();

	// Token: 0x0400150D RID: 5389
	public UITutorialController transitionToTutorial;

	// Token: 0x0400150E RID: 5390
	public CampaignMilestone transitionToMilestone;

	// Token: 0x0400150F RID: 5391
	[HideInInspector]
	public bool dontShowAgain;

	// Token: 0x04001510 RID: 5392
	private GeneralControlsController generalControlsController;

	// Token: 0x04001511 RID: 5393
	public UITutorialActionType closeTutorialAction;

	// Token: 0x04001512 RID: 5394
	public static bool CanHoldTutorials;

	// Token: 0x02000C36 RID: 3126
	public enum FindTipTarget
	{
		// Token: 0x04004D3E RID: 19774
		None,
		// Token: 0x04004D3F RID: 19775
		FriendlyWaypoint1,
		// Token: 0x04004D40 RID: 19776
		FriendlyWaypoint2,
		// Token: 0x04004D41 RID: 19777
		FriendlyWaypoint3,
		// Token: 0x04004D42 RID: 19778
		MiddleShip
	}
}
