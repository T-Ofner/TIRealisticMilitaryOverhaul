using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using Microsoft.CSharp.RuntimeBinder;
using ModelShark;
using PavonisInteractive.TerraInvicta.Actions;
using PavonisInteractive.TerraInvicta.Audio;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000853 RID: 2131
	public class ShipyardGridItemController : MonoBehaviour
	{
		// Token: 0x17000E93 RID: 3731
		// (get) Token: 0x06004DF8 RID: 19960 RVA: 0x00217792 File Offset: 0x00215992
		public bool allowPayFromEarth
		{
			get
			{
				return this.shipyardIdx.shipyardAllowPayFromEarth;
			}
		}

		// Token: 0x06004DF9 RID: 19961 RVA: 0x002177A0 File Offset: 0x002159A0
		public void Init(FleetsScreenController controller, TIHabModuleState shipyardIdx)
		{
			this.controller = controller;
			this.shipyardIdx = shipyardIdx;
			this.ClearQueueButtonText.SetText(Loc.T("UI.Fleets.ClearQueueButton"));
			this.payFromEarthTooltip.SetText("BodyText", Loc.T("UI.Fleets.PayFromEarthTooltip"));
			this.currentConstructionTitle.SetText(Loc.T("UI.Fleets.CurrentlyBuildingTitle"));
			this.constructionQueueTitle.SetText(Loc.T("UI.Fleets.ConstructionQueueTitle"));
			this.allowPayFromEarthToggle.SetIsOnWithoutNotify(shipyardIdx.shipyardAllowPayFromEarth);
		}

		// Token: 0x06004DFA RID: 19962 RVA: 0x00217828 File Offset: 0x00215A28
		public void UpdateGridItem()
		{
			this.habName.SetText(this.shipyardIdx.sector.hab.displayName);
			this.shipyardDetails.SetText(Loc.T("UI.Fleets.ShipyardDetails", new object[]
			{
				this.shipyardIdx.moduleTemplate.displayName,
				this.shipyardIdx.sector.shortSectorString,
				this.shipyardIdx.active ? string.Empty : TIUtilities.RedLine(Loc.T("UI.Fleets.Inactive"))
			}));
			this.habLocation.SetText(this.shipyardIdx.sector.hab.LocationName);
			GameControl.assetLoader.LoadAssetForImageAssignment(this.shipyardIdx.moduleTemplate.iconResource(this.shipyardIdx.sector.hab.habType), this.moduleImage);
			this.UpdateShipyardTierPips();
			GameControl.assetLoader.LoadAssetForImageAssignment(this.shipyardIdx.ref_faction.template.gradientPath, this.backgroundFactionGradient);
			List<ShipConstructionQueueItem> shipyardQueue = this.controller.activePlayer.GetShipyardQueue(this.shipyardIdx);
			if (shipyardQueue != null && shipyardQueue.Count > 0)
			{
				if (shipyardQueue[0].costPaid || shipyardQueue[0].resourcesCost.CanAfford(GameControl.control.activePlayer, 1f, null, float.PositiveInfinity))
				{
					string text = Loc.T("UI.Fleets.CurrentlyBuildingValue", new object[]
					{
						shipyardQueue[0].shipDesign.fullClassName,
						shipyardQueue[0].daysToCompletion.ToString("N0")
					});
					if (!this.shipyardIdx.active)
					{
						TIUtilities.RedLine(text);
					}
					this.currentConstruction.SetText(text);
				}
				else
				{
					List<ResourceValue> list = shipyardQueue[0].resourcesCost.LackingResources(this.controller.activePlayer);
					StringBuilder stringBuilder = new StringBuilder();
					foreach (ResourceValue resourceValue in list)
					{
						stringBuilder.Append(resourceValue.ToString()).Append(" ");
					}
					this.currentConstruction.SetText(Loc.T("UI.Fleets.CurrentlyWaitingForResources", new object[]
					{
						shipyardQueue[0].shipDesign.fullClassName,
						stringBuilder.ToString().TrimEnd(Array.Empty<char>())
					}));
				}
			}
			else
			{
				this.currentConstruction.SetText(Loc.T("UI.Fleets.ShipyardIdle"));
			}
			this.UpdateGravityIcon();
			this.UpdateConstructionQueue();
			this.SetButtons();
		}

		// Token: 0x06004DFB RID: 19963 RVA: 0x00217AE4 File Offset: 0x00215CE4
		public void UpdateShipyardTierPips()
		{
			switch (this.shipyardIdx.sector.hab.tier)
			{
			default:
				GameControl.assetLoader.LoadAssetForImageAssignment(TIGlobalConfig.globalConfig.pathMaxTier1Hab, this.shipyardTier);
				return;
			case 2:
				GameControl.assetLoader.LoadAssetForImageAssignment(TIGlobalConfig.globalConfig.pathMaxTier2Hab, this.shipyardTier);
				return;
			case 3:
				GameControl.assetLoader.LoadAssetForImageAssignment(TIGlobalConfig.globalConfig.pathMaxTier3Hab, this.shipyardTier);
				return;
			case 4:
				GameControl.assetLoader.LoadAssetForImageAssignment(TIGlobalConfig.globalConfig.pathMaxTier4Hab, this.shipyardTier);
				return;
			}
		}

		// Token: 0x06004DFC RID: 19964 RVA: 0x00217B8A File Offset: 0x00215D8A
		private string GravityText(string str)
		{
			return new StringBuilder(TemplateManager.global.gravityInlineSpritePath).Append(str).ToString();
		}

		// Token: 0x06004DFD RID: 19965 RVA: 0x00217BA8 File Offset: 0x00215DA8
		public void UpdateGravityIcon()
		{
			if (this.shipyardIdx.hab.IsStation)
			{
				if (this.shipyardIdx.hab.ref_orbit.localGravity_gs >= 1E-06)
				{
					this.gravity_gs.SetText(this.GravityText(FleetsScreenController.accelerationStr(this.shipyardIdx.hab.orbitState.localGravity_gs, false, false, true)));
					this.gravityTip.SetText("BodyText", Loc.T("UI.Space.OrbitAccelGs"));
					this.gravityTip.enabled = true;
					return;
				}
				this.gravity_gs.SetText(this.GravityText(Loc.T("UI.Space.Negligible")));
				this.gravityTip.enabled = false;
				return;
			}
			else
			{
				if (this.shipyardIdx.hab.ref_habSite.surfaceGravity_g >= 1E-06)
				{
					if (this.controller.constructionManagerSelectedDesign == null || this.controller.constructionManagerSelectedDesign.CanTakeOffFromSurfaceShipyard(this.shipyardIdx))
					{
						this.gravity_gs.SetText(this.GravityText(FleetsScreenController.accelerationStr(this.shipyardIdx.hab.ref_habSite.surfaceGravity_g, false, false, true)));
					}
					else
					{
						this.gravity_gs.SetText(this.GravityText(TIUtilities.RedLine(FleetsScreenController.accelerationStr(this.shipyardIdx.hab.ref_habSite.surfaceGravity_g, false, false, true))));
					}
					this.gravityTip.SetText("BodyText", Loc.T("UI.Fleets.ShipyardShipMinimums", new object[]
					{
						FleetsScreenController.accelerationStr(this.shipyardIdx.hab.ref_habSite.surfaceGravity_g, false, false, true),
						TIUtilities.FormatSmallNumber(this.shipyardIdx.sector.hab.habSite.MinDeltaVToLaunch_kps((this.controller.constructionManagerSelectedDesign == null) ? ((float)this.shipyardIdx.hab.ref_habSite.surfaceGravity_mps2) : this.controller.constructionManagerSelectedDesign.baseCombatAcceleration_mps2), 7, 0, true, false)
					}));
					this.gravityTip.enabled = true;
					return;
				}
				this.gravity_gs.SetText(this.GravityText(Loc.T("UI.Space.Negligible")));
				this.gravityTip.enabled = false;
				return;
			}
		}

		// Token: 0x06004DFE RID: 19966 RVA: 0x00217DE4 File Offset: 0x00215FE4
		public void UpdateConstructionQueue()
		{
			List<ShipConstructionQueueItem> shipyardQueue = this.controller.activePlayer.GetShipyardQueue(this.shipyardIdx);
			this.queueList.SetListSize<ShipConstructionQueueListItemController>(shipyardQueue.Count, false, false);
			if (this.defaultButtonSprite == null && shipyardQueue.Count > 0)
			{
				this.defaultButtonSprite = this.queueList.transform.GetChild(0).GetComponent<ShipConstructionQueueListItemController>().button.image.sprite;
			}
			int num = 0;
			using (IEnumerator<object> enumerator = this.queueList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (ShipyardGridItemController.<>o__32.<>p__0 == null)
					{
						ShipyardGridItemController.<>o__32.<>p__0 = CallSite<Func<CallSite, object, ShipConstructionQueueListItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(ShipConstructionQueueListItemController), typeof(ShipyardGridItemController)));
					}
					ShipConstructionQueueListItemController shipConstructionQueueListItemController = ShipyardGridItemController.<>o__32.<>p__0.Target(ShipyardGridItemController.<>o__32.<>p__0, enumerator.Current);
					shipConstructionQueueListItemController.Init(this, this.defaultButtonSprite);
					shipConstructionQueueListItemController.UpdateListItem(shipyardQueue[num], num);
					num++;
				}
			}
			if (base.gameObject.activeSelf)
			{
				base.StartCoroutine(this.SetQueueScrollRect(shipyardQueue.Count > 4));
			}
		}

		// Token: 0x06004DFF RID: 19967 RVA: 0x00217F18 File Offset: 0x00216118
		private void SetAddClearShipButtons()
		{
			this.AddShipButton.interactable = this.CanAddShip();
			bool flag = this.controller.activePlayer.GetShipyardQueue(this.shipyardIdx).Count > 0;
			if (this.AddShipButton.interactable)
			{
				float num = -1f;
				if (this.refitting)
				{
					num = this.controller.designToRefitTo.RefitResourceCost(this.shipyardIdx, this.controller.shipSelectedForRefit.template, true, true, this.controller.shipSelectedForRefit).completionTime_days;
				}
				else if (this.controller.constructionManagerSelectedDesign != null)
				{
					num = this.controller.constructionManagerSelectedDesign.hullTemplate.constructionTime_Days(this.shipyardIdx);
				}
				if (num != -1f)
				{
					if (flag)
					{
						this.AddToQueueButtonText.SetText(Loc.T("UI.Fleets.AddToConstructionQueueButtonDays", new object[] { num.ToString("N0") }));
					}
					else if (this.refitting)
					{
						this.AddToQueueButtonText.SetText(Loc.T("UI.Fleets.RefitDays", new object[] { num.ToString("N0") }));
					}
					else
					{
						this.AddToQueueButtonText.SetText(Loc.T("UI.Fleets.BuildDays", new object[] { num.ToString("N0") }));
					}
				}
				else
				{
					this.AddToQueueButtonText.SetText(Loc.T("UI.Fleets.AddToConstructionQueueButton"));
				}
			}
			else
			{
				this.AddToQueueButtonText.SetText(Loc.T("UI.Fleets.AddToConstructionQueueButton"));
			}
			this.ClearQueueButton.interactable = flag;
		}

		// Token: 0x06004E00 RID: 19968 RVA: 0x002180AC File Offset: 0x002162AC
		public void SetButtons()
		{
			this.SetAddClearShipButtons();
			this.RemoveShipButton.interactable = this.CanRemoveFromQueue;
			this.MoveUpinQueueButton.interactable = this.CanMoveUpInQueue;
			this.MoveDownInQueueButton.interactable = this.CanMoveDownInQueue;
		}

		// Token: 0x06004E01 RID: 19969 RVA: 0x002180E7 File Offset: 0x002162E7
		public void SetSelectedQueueItem(ShipConstructionQueueItem item)
		{
			this.controller.SetSelectedConstructionQueueItem(item);
			this.SetButtons();
		}

		// Token: 0x17000E94 RID: 3732
		// (get) Token: 0x06004E02 RID: 19970 RVA: 0x002180FB File Offset: 0x002162FB
		private bool refitting
		{
			get
			{
				return this.controller.refitScrollviews.activeSelf && this.controller.designToRefitTo != null && TIGameState.Valid(this.controller.shipSelectedForRefit);
			}
		}

		// Token: 0x06004E03 RID: 19971 RVA: 0x00218130 File Offset: 0x00216330
		public bool CanAddShip()
		{
			if (!this.controller.refitScrollviews.activeSelf)
			{
				return this.controller.constructionManagerSelectedDesign != null && this.controller.constructionManagerSelectedDesign.CanBuildAtShipyard(this.shipyardIdx.sector.habModules[this.shipyardIdx.slot]);
			}
			return this.controller.shipSelectedForRefit != null && this.controller.designToRefitTo != null;
		}

		// Token: 0x06004E04 RID: 19972 RVA: 0x002181B4 File Offset: 0x002163B4
		public void OnAddToQueueButtonClicked()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_InitiateBuildShip", false, false);
			bool refitting = this.refitting;
			TISpaceShipTemplate tispaceShipTemplate = null;
			TISpaceShipState tispaceShipState = null;
			List<TISpaceShipState> list = new List<TISpaceShipState>();
			List<TIHabModuleState> list2 = new List<TIHabModuleState>();
			bool flag = refitting && this.controller.multiSelectedRefitShips.Count > 1;
			if (refitting)
			{
				tispaceShipTemplate = this.controller.originalShipTemplate;
				tispaceShipState = this.controller.shipSelectedForRefit;
				if (flag)
				{
					list2 = (from o in this.shipyardIdx.hab.CompletedShipyards()
						where !o.underConstruction && o.currentShipConstructionQueueItem == null
						select o).ToList<TIHabModuleState>();
					if (list2.Count == 0)
					{
						list2.Add(this.shipyardIdx);
					}
					foreach (TISpaceShipState tispaceShipState2 in this.controller.multiSelectedRefitShips)
					{
						list.Add(tispaceShipState2);
					}
				}
				this.controller.multiSelectedRefitShips.Clear();
				this.controller.designToRefitTo = null;
				this.controller.shipSelectedForRefit = null;
				this.controller.DeSelectRefitClasses();
			}
			if (flag)
			{
				int num = 0;
				using (List<TISpaceShipState>.Enumerator enumerator = list.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						TISpaceShipState tispaceShipState3 = enumerator.Current;
						this.controller.activePlayer.playerControl.StartAction(new AddShipDesignToConstructionQueueAction(list2[num++], this.controller.constructionManagerSelectedDesign, this.allowPayFromEarth, 1f, null, refitting, tispaceShipTemplate, tispaceShipState3));
						if (num > list2.Count - 1)
						{
							num = 0;
						}
					}
					goto IL_01E9;
				}
			}
			this.controller.activePlayer.playerControl.StartAction(new AddShipDesignToConstructionQueueAction(this.shipyardIdx, this.controller.constructionManagerSelectedDesign, this.allowPayFromEarth, 1f, null, refitting, tispaceShipTemplate, tispaceShipState));
			IL_01E9:
			this.UpdateGridItem();
			if (this.controller.activePlayer.nShipyardQueues[this.shipyardIdx].Count > 0)
			{
				this.SetSelectedQueueItem(this.controller.activePlayer.nShipyardQueues[this.shipyardIdx].Last<ShipConstructionQueueItem>());
			}
			this.controller.RefreshConstructionManager();
		}

		// Token: 0x06004E05 RID: 19973 RVA: 0x00218420 File Offset: 0x00216620
		public void OnNewClassSelectedInFleetController()
		{
			this.SetAddClearShipButtons();
			this.UpdateGravityIcon();
		}

		// Token: 0x06004E06 RID: 19974 RVA: 0x0021842E File Offset: 0x0021662E
		public void OnNewConstructionQueueItemSelected()
		{
			this.UpdateConstructionQueue();
			this.SetButtons();
		}

		// Token: 0x06004E07 RID: 19975 RVA: 0x0021843C File Offset: 0x0021663C
		public void ToggleUseEarthResources()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleForward", false, false);
			this.controller.activePlayer.playerControl.StartAction(new UpdatePayMethodForConstructionQueueAction(this.shipyardIdx, this.allowPayFromEarthToggle.isOn));
			this.UpdateGridItem();
		}

		// Token: 0x06004E08 RID: 19976 RVA: 0x0021847C File Offset: 0x0021667C
		public void OnClearQueueButtonClicked()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_GenericConfirm", false, false);
			List<RemoveShipFromShipyardQueueAction> list = new List<RemoveShipFromShipyardQueueAction>();
			List<ShipConstructionQueueItem> shipyardQueue = this.controller.activePlayer.GetShipyardQueue(this.shipyardIdx);
			for (int i = ((shipyardQueue.Count == 1) ? 0 : 1); i < shipyardQueue.Count; i++)
			{
				list.Add(new RemoveShipFromShipyardQueueAction(this.shipyardIdx, shipyardQueue[i]));
				if (shipyardQueue[i] == this.selectedQueueItem)
				{
					this.SetSelectedQueueItem(null);
				}
			}
			foreach (RemoveShipFromShipyardQueueAction removeShipFromShipyardQueueAction in list)
			{
				this.controller.activePlayer.playerControl.StartAction(removeShipFromShipyardQueueAction);
			}
			this.UpdateGridItem();
		}

		// Token: 0x06004E09 RID: 19977 RVA: 0x00218558 File Offset: 0x00216758
		public void OnHabModuleClicked()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_GenericSelect", false, false);
			GameControl.eventManager.TriggerEvent(new HabDetailRequested(this.shipyardIdx.ref_hab, true), null, Array.Empty<object>());
		}

		// Token: 0x17000E95 RID: 3733
		// (get) Token: 0x06004E0A RID: 19978 RVA: 0x00218587 File Offset: 0x00216787
		public ShipConstructionQueueItem selectedQueueItem
		{
			get
			{
				return this.controller.constructionManagerSelectedQueueItem;
			}
		}

		// Token: 0x17000E96 RID: 3734
		// (get) Token: 0x06004E0B RID: 19979 RVA: 0x00218594 File Offset: 0x00216794
		public int selectedItemIndex
		{
			get
			{
				if (this.selectedQueueItem == null)
				{
					return -1;
				}
				return this.controller.activePlayer.GetShipyardQueue(this.shipyardIdx).IndexOf(this.selectedQueueItem);
			}
		}

		// Token: 0x17000E97 RID: 3735
		// (get) Token: 0x06004E0C RID: 19980 RVA: 0x002185C4 File Offset: 0x002167C4
		public bool CanMoveDownInQueue
		{
			get
			{
				return this.selectedQueueItem != null && this.selectedItemIndex >= 0 && this.selectedItemIndex < this.controller.activePlayer.GetShipyardQueue(this.shipyardIdx).Count - 1 && !this.selectedQueueItem.costPaid;
			}
		}

		// Token: 0x17000E98 RID: 3736
		// (get) Token: 0x06004E0D RID: 19981 RVA: 0x00218618 File Offset: 0x00216818
		public bool CanMoveUpInQueue
		{
			get
			{
				return this.selectedQueueItem != null && (this.selectedItemIndex > 1 || (this.selectedItemIndex == 1 && !this.controller.activePlayer.GetShipyardQueue(this.shipyardIdx)[0].costPaid));
			}
		}

		// Token: 0x06004E0E RID: 19982 RVA: 0x0021866C File Offset: 0x0021686C
		public void OnMoveUpInQueueClicked()
		{
			if (this.CanMoveUpInQueue)
			{
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleForward", false, false);
				this.controller.activePlayer.playerControl.StartAction(new RepositionShipinConstructionQueueAction(this.shipyardIdx, this.selectedQueueItem, this.selectedItemIndex - 1));
				this.UpdateGridItem();
				return;
			}
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_BadUI", false, false);
		}

		// Token: 0x06004E0F RID: 19983 RVA: 0x002186D0 File Offset: 0x002168D0
		public void OnMoveDowninQueueClicked()
		{
			if (this.CanMoveDownInQueue)
			{
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleForward", false, false);
				this.controller.activePlayer.playerControl.StartAction(new RepositionShipinConstructionQueueAction(this.shipyardIdx, this.selectedQueueItem, this.selectedItemIndex + 1));
				this.UpdateGridItem();
				return;
			}
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_BadUI", false, false);
		}

		// Token: 0x17000E99 RID: 3737
		// (get) Token: 0x06004E10 RID: 19984 RVA: 0x00218732 File Offset: 0x00216932
		public bool CanRemoveFromQueue
		{
			get
			{
				return this.selectedQueueItem != null && this.selectedItemIndex != -1;
			}
		}

		// Token: 0x06004E11 RID: 19985 RVA: 0x0021874C File Offset: 0x0021694C
		public void OnRemoveFromQueueClicked()
		{
			if (this.CanRemoveFromQueue)
			{
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleForward", false, false);
				this.controller.activePlayer.playerControl.StartAction(new RemoveShipFromShipyardQueueAction(this.shipyardIdx, this.selectedQueueItem));
				this.SetSelectedQueueItem(null);
				this.UpdateGridItem();
				return;
			}
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_BadUI", false, false);
		}

		// Token: 0x06004E12 RID: 19986 RVA: 0x002187AD File Offset: 0x002169AD
		private IEnumerator SetQueueScrollRect(bool enable)
		{
			yield return null;
			yield return null;
			this.shipQueueScrollRect.enabled = enable;
			yield break;
		}

		// Token: 0x0400317F RID: 12671
		public FleetsScreenController controller;

		// Token: 0x04003180 RID: 12672
		public TMP_Text habName;

		// Token: 0x04003181 RID: 12673
		public TMP_Text habLocation;

		// Token: 0x04003182 RID: 12674
		public TMP_Text shipyardDetails;

		// Token: 0x04003183 RID: 12675
		public Image shipyardTier;

		// Token: 0x04003184 RID: 12676
		public TMP_Text currentConstructionTitle;

		// Token: 0x04003185 RID: 12677
		public TMP_Text constructionQueueTitle;

		// Token: 0x04003186 RID: 12678
		public TMP_Text currentConstruction;

		// Token: 0x04003187 RID: 12679
		public Image moduleImage;

		// Token: 0x04003188 RID: 12680
		public TIHabModuleState shipyardIdx;

		// Token: 0x04003189 RID: 12681
		public Image backgroundFactionGradient;

		// Token: 0x0400318A RID: 12682
		public TMP_Text AddToQueueButtonText;

		// Token: 0x0400318B RID: 12683
		public TMP_Text ClearQueueButtonText;

		// Token: 0x0400318C RID: 12684
		public ListManagerBase queueList;

		// Token: 0x0400318D RID: 12685
		public ScrollRect shipQueueScrollRect;

		// Token: 0x0400318E RID: 12686
		public Button AddShipButton;

		// Token: 0x0400318F RID: 12687
		public Button RemoveShipButton;

		// Token: 0x04003190 RID: 12688
		public Button ClearQueueButton;

		// Token: 0x04003191 RID: 12689
		public Button MoveUpinQueueButton;

		// Token: 0x04003192 RID: 12690
		public Button MoveDownInQueueButton;

		// Token: 0x04003193 RID: 12691
		public Toggle allowPayFromEarthToggle;

		// Token: 0x04003194 RID: 12692
		public TooltipTrigger payFromEarthTooltip;

		// Token: 0x04003195 RID: 12693
		public TMP_Text gravity_gs;

		// Token: 0x04003196 RID: 12694
		public TooltipTrigger gravityTip;

		// Token: 0x04003197 RID: 12695
		private Sprite defaultButtonSprite;
	}
}
