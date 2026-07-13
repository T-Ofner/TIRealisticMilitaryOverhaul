using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ModelShark;
using PavonisInteractive.TerraInvicta.Audio;
using PavonisInteractive.TerraInvicta.UI;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000860 RID: 2144
	public abstract class HabGridCell : DragDestination
	{
		// Token: 0x17000EAA RID: 3754
		// (get) Token: 0x06004F4D RID: 20301 RVA: 0x00222D0C File Offset: 0x00220F0C
		// (set) Token: 0x06004F4E RID: 20302 RVA: 0x00222D14 File Offset: 0x00220F14
		public TIHabModuleState habModule { get; protected set; }

		// Token: 0x06004F4F RID: 20303
		public abstract void SetPreviewer(IHabitatsPreviewer previewer);

		// Token: 0x06004F50 RID: 20304
		protected abstract void CacheComponents();

		// Token: 0x06004F51 RID: 20305
		protected abstract void AddListeners();

		// Token: 0x06004F52 RID: 20306
		public abstract void SetModule(string imageName, bool playerControlled, bool alien, TIHabModuleState module, TIHabState hab);

		// Token: 0x06004F53 RID: 20307 RVA: 0x00222D1D File Offset: 0x00220F1D
		private void Awake()
		{
			this.Init();
		}

		// Token: 0x06004F54 RID: 20308 RVA: 0x00222D25 File Offset: 0x00220F25
		private void Start()
		{
			this.Init();
		}

		// Token: 0x06004F55 RID: 20309 RVA: 0x00222D30 File Offset: 0x00220F30
		private void Init()
		{
			if (this.hasInit)
			{
				return;
			}
			this.CacheComponents();
			this.AddListeners();
			this.hasInit = true;
			this.cellImage.color = this.hiddenColor;
			this.tooltip = base.gameObject.GetComponent<TooltipTrigger>();
			if (this.tooltip != null)
			{
				this.tooltip.maxTextWidth = 450;
			}
		}

		// Token: 0x06004F56 RID: 20310 RVA: 0x00222D9C File Offset: 0x00220F9C
		protected string SetTooltip()
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (this.isEmpty)
			{
				if (this.habType == HabType.Base)
				{
					if (TIHabState.IsMineSlot(this.sector, this.module, this.habType))
					{
						stringBuilder.AppendLine(Loc.T("UI.Habs.MineSlot"));
					}
					else
					{
						stringBuilder.AppendLine(Loc.T("UI.Habs.EmptyBase"));
					}
				}
				else
				{
					stringBuilder.AppendLine(Loc.T("UI.Habs.EmptyStation"));
				}
			}
			else if (this.connectionSectorOnly)
			{
				stringBuilder.AppendLine("");
			}
			else
			{
				stringBuilder.AppendLine(TIHabModuleState.FullSummary(this.habModule, true));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06004F57 RID: 20311 RVA: 0x00222E44 File Offset: 0x00221044
		protected void CommonCacheComponents()
		{
			string[] array = base.name.Split(new char[] { '_' });
			if (array[0] == "C")
			{
				this.connectionSectorOnly = true;
				this.sector = (this.module = -1);
			}
			else
			{
				this.sector = int.Parse(array[0].Replace("S", ""));
				this.module = int.Parse(array[1].Replace("M", ""));
			}
			this.gridLayoutGroup = base.GetComponent<GridLayoutGroup>();
			this.cellButton = base.GetComponent<Button>();
			this.cellImage = base.GetComponent<Image>();
			this.moduleImage = base.gameObject.GetComponentOnChild<Image>("ModuleImage");
			this.factionIcon = base.gameObject.GetComponentOnChild<Image>("FactionIcon");
			this.powerIcon = base.gameObject.GetComponentOnChild<Image>("PowerIcon");
			if (this.moduleImage != null)
			{
				this.moduleCellRectTransform = this.moduleImage.rectTransform;
			}
			this.moduleCellConnectorImage = base.gameObject.GetComponentOnChild<Image>("Module");
			this.N2 = base.gameObject.GetComponentOnChild<Image>("N2");
			this.N1 = base.gameObject.GetComponentOnChild<Image>("N1");
			this.W2 = base.gameObject.GetComponentOnChild<Image>("W2");
			this.W1 = base.gameObject.GetComponentOnChild<Image>("W1");
			this.E2 = base.gameObject.GetComponentOnChild<Image>("E2");
			this.E1 = base.gameObject.GetComponentOnChild<Image>("E1");
			this.S2 = base.gameObject.GetComponentOnChild<Image>("S2");
			this.S1 = base.gameObject.GetComponentOnChild<Image>("S1");
			this.dragTarget = base.transform;
			this.dragItemType = DragItemType.HAB;
		}

		// Token: 0x06004F58 RID: 20312 RVA: 0x00223028 File Offset: 0x00221228
		public virtual void SetInteractable(bool interactable)
		{
			if (this.cellButton != null)
			{
				this.cellButton.interactable = interactable;
			}
		}

		// Token: 0x06004F59 RID: 20313 RVA: 0x00223044 File Offset: 0x00221244
		protected void OnSelected()
		{
			if (this.sectorIsPlayerControlled)
			{
				if (!this.Previewer.IsManaging())
				{
					this.Previewer.ManageHab();
				}
				this.Previewer.SelectModule(this);
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_MyHabSelect", false, false);
			}
		}

		// Token: 0x06004F5A RID: 20314 RVA: 0x0022307E File Offset: 0x0022127E
		public virtual void SetGridCellSize(Vector2 size)
		{
			this.gridLayoutGroup.cellSize = size;
			if (this.moduleCellRectTransform != null)
			{
				this.moduleCellRectTransform.sizeDelta = size;
			}
		}

		// Token: 0x06004F5B RID: 20315 RVA: 0x002230A6 File Offset: 0x002212A6
		protected int GetTier(string imageName)
		{
			if (imageName.Contains("T1"))
			{
				return 1;
			}
			if (imageName.Contains("T2"))
			{
				return 2;
			}
			if (imageName.Contains("T3"))
			{
				return 3;
			}
			Debug.Log("cannot parse tier from module imageName " + imageName);
			return 0;
		}

		// Token: 0x06004F5C RID: 20316 RVA: 0x002230E8 File Offset: 0x002212E8
		public void SetConnectionSprite(Image connectionImage, bool alien)
		{
			if (connectionImage != null)
			{
				if (alien && !connectionImage.sprite.name.Contains("alien") && !connectionImage.sprite.name.Contains("Alien"))
				{
					string text = this.habitatsController.connectorSwaps[connectionImage.sprite.name];
					connectionImage.sprite = this.habitatsController.connectors[text];
					return;
				}
				if ((!alien && connectionImage.sprite.name.Contains("alien")) || connectionImage.sprite.name.Contains("Alien"))
				{
					string key = this.habitatsController.connectorSwaps.FirstOrDefault<KeyValuePair<string, string>>((KeyValuePair<string, string> x) => x.Value == connectionImage.sprite.name).Key;
					connectionImage.sprite = this.habitatsController.connectors[key];
				}
			}
		}

		// Token: 0x06004F5D RID: 20317 RVA: 0x00223208 File Offset: 0x00221408
		public void SetAllConnectionSprites(bool alien)
		{
			this.SetConnectionSprite(this.N1, alien);
			this.SetConnectionSprite(this.N2, alien);
			this.SetConnectionSprite(this.W1, alien);
			this.SetConnectionSprite(this.W2, alien);
			this.SetConnectionSprite(this.E1, alien);
			this.SetConnectionSprite(this.E2, alien);
			this.SetConnectionSprite(this.S1, alien);
			this.SetConnectionSprite(this.S2, alien);
			this.SetConnectionSprite(this.moduleCellConnectorImage, alien);
		}

		// Token: 0x06004F5E RID: 20318 RVA: 0x0022328C File Offset: 0x0022148C
		public void UpdateConnections(bool hide = false)
		{
			if (this.connectionSectorOnly)
			{
				if (this.N1 != null)
				{
					this.N1.enabled = !hide;
				}
				if (this.N2 != null)
				{
					this.N2.enabled = !hide;
				}
				if (this.W1 != null)
				{
					this.W1.enabled = !hide;
				}
				if (this.W2 != null)
				{
					this.W2.enabled = !hide;
				}
				if (this.S1 != null)
				{
					this.S1.enabled = !hide;
				}
				if (this.S2 != null)
				{
					this.S2.enabled = !hide;
				}
				if (this.E1 != null)
				{
					this.E1.enabled = !hide;
				}
				if (this.E2 != null)
				{
					this.E2.enabled = !hide;
				}
				if (this.moduleCellConnectorImage != null)
				{
					this.moduleCellConnectorImage.enabled = !hide;
					return;
				}
			}
			else
			{
				if (this.N1 != null)
				{
					this.N1.enabled = !hide && this.habModule.N1;
				}
				if (this.N2 != null)
				{
					this.N2.enabled = !hide && this.habModule.N2;
				}
				if (this.W1 != null)
				{
					this.W1.enabled = !hide && this.habModule.W1;
				}
				if (this.W2 != null)
				{
					this.W2.enabled = !hide && this.habModule.W2;
				}
				if (this.S1 != null)
				{
					this.S1.enabled = !hide && this.habModule.S1;
				}
				if (this.S2 != null)
				{
					this.S2.enabled = !hide && this.habModule.S2;
				}
				if (this.E1 != null)
				{
					this.E1.enabled = !hide && this.habModule.E1;
				}
				if (this.E2 != null)
				{
					this.E2.enabled = !hide && this.habModule.E2;
				}
				if (this.moduleCellConnectorImage != null)
				{
					this.moduleCellConnectorImage.enabled = !hide && this.habModule.C0;
				}
			}
		}

		// Token: 0x06004F5F RID: 20319 RVA: 0x00223528 File Offset: 0x00221728
		public void Show()
		{
			this.sectorEnabled = true;
			if (this.isEmpty && !this.sectorIsPlayerControlled)
			{
				this.cellImage.enabled = false;
				this.moduleImage.enabled = false;
			}
			else
			{
				this.moduleImage.enabled = true;
				this.cellImage.enabled = true;
			}
			this.SetPowerIcon(false);
			this.SetDecommissioningVisuals();
			this.UpdateConnections(false);
		}

		// Token: 0x06004F60 RID: 20320 RVA: 0x00223594 File Offset: 0x00221794
		public void SetDecommissioningVisuals()
		{
			if (this.habModule != null)
			{
				if (this.habModule.decommissioning || (this.habModule.hab != null && this.habModule.hab.decommissioning))
				{
					this.moduleImage.color = new Color(0.5f, 0.5f, 0.5f, 0.5f);
					this.SetPowerIcon(false);
					return;
				}
				this.moduleImage.color = Color.white;
			}
		}

		// Token: 0x06004F61 RID: 20321 RVA: 0x00223620 File Offset: 0x00221820
		public void Hide()
		{
			this.sectorEnabled = false;
			this.SetPowerIcon(true);
			this.factionIcon.enabled = false;
			if (this.moduleImage != null)
			{
				this.moduleImage.enabled = false;
			}
			this.cellImage.enabled = false;
			if (this.moduleCellConnectorImage != null)
			{
				this.moduleCellConnectorImage.enabled = false;
			}
			this.UpdateConnections(true);
		}

		// Token: 0x06004F62 RID: 20322 RVA: 0x00223690 File Offset: 0x00221890
		public void SetPowerIcon(bool forceOff)
		{
			if (this.habModule == null || this.habModule.empty || this.habModule.active || forceOff)
			{
				if (this.habModule != null && this.habModule.active && (this.habModule.AtrocitiesToDestroy() > 0 || (this.habModule.hab.faction == GameControl.control.activePlayer && this.habModule.AtrocitiesToLose() > 0)))
				{
					GameControl.assetLoader.LoadAssetForImageAssignment(TemplateManager.global.pathLoyaltyIcon, this.powerIcon);
					this.powerIcon.enabled = true;
					return;
				}
				this.powerIcon.enabled = false;
				return;
			}
			else
			{
				if (this.habModule.underConstruction)
				{
					GameControl.assetLoader.LoadAssetForImageAssignment(TemplateManager.global.pathUnderConstructionIcon, this.powerIcon);
					this.powerIcon.enabled = true;
					return;
				}
				if (this.habModule.decommissioning)
				{
					GameControl.assetLoader.LoadAssetForImageAssignment(TemplateManager.global.pathNoneIcon, this.powerIcon);
					this.powerIcon.enabled = true;
					return;
				}
				if (this.habModule.functional && !this.habModule.powered)
				{
					GameControl.assetLoader.LoadAssetForImageAssignment(TemplateManager.global.pathHabPowerAlertIcon, this.powerIcon);
					this.powerIcon.enabled = true;
					return;
				}
				this.powerIcon.enabled = false;
				return;
			}
		}

		// Token: 0x06004F63 RID: 20323 RVA: 0x0022380E File Offset: 0x00221A0E
		public override void SetControllerBase(CanvasControllerBase canvasControllerBase)
		{
			this.habitatsController = (HabitatsScreenController)canvasControllerBase;
		}

		// Token: 0x06004F64 RID: 20324 RVA: 0x0022381C File Offset: 0x00221A1C
		public override void OnDrop(PointerEventData eventData)
		{
			if (!base.gameObject.activeInHierarchy || !DragManager.canDropCurrentItem)
			{
				return;
			}
			DragItem currentItem = DragManager.currentItem;
			if (currentItem == null)
			{
				return;
			}
			this.habitatsController.StartModulePlacement(((HabModuleListItem)currentItem).GetModuleTemplate(), this.sector, this.module);
			currentItem.Reset();
		}

		// Token: 0x06004F65 RID: 20325 RVA: 0x00223878 File Offset: 0x00221A78
		public override void OnPointerEnter(PointerEventData eventData)
		{
			if (this.sectorIsPlayerControlled)
			{
				this.cellImage.color = this.visibleColor;
				base.OnPointerEnter(eventData);
				if (DragManager.currentItem == null)
				{
					return;
				}
				HabModuleListItem habModuleListItem = DragManager.currentItem as HabModuleListItem;
				if (habModuleListItem != null && habModuleListItem.draggable)
				{
					this.SetInteractable(false);
				}
			}
		}

		// Token: 0x06004F66 RID: 20326 RVA: 0x002238D0 File Offset: 0x00221AD0
		public override void OnPointerExit(PointerEventData eventData)
		{
			this.cellImage.color = this.hiddenColor;
			if (this.sectorIsPlayerControlled)
			{
				base.OnPointerExit(eventData);
				this.SetInteractable(true);
			}
		}

		// Token: 0x06004F67 RID: 20327 RVA: 0x002238F9 File Offset: 0x00221AF9
		protected override bool CanDropItemHere()
		{
			return base.gameObject.activeSelf && DragManager.currentDragItemType == this.dragItemType && this.sectorIsPlayerControlled;
		}

		// Token: 0x06004F68 RID: 20328 RVA: 0x0022391D File Offset: 0x00221B1D
		protected void OnDestroy()
		{
			this.RemoveListeners();
		}

		// Token: 0x06004F69 RID: 20329 RVA: 0x00223925 File Offset: 0x00221B25
		protected void RemoveListeners()
		{
			this.cellButton.onClick.RemoveListener(new UnityAction(this.OnSelected));
		}

		// Token: 0x040032A2 RID: 12962
		public bool isEmpty;

		// Token: 0x040032A3 RID: 12963
		public int sector;

		// Token: 0x040032A4 RID: 12964
		public int module;

		// Token: 0x040032A5 RID: 12965
		public IHabitatsPreviewer Previewer;

		// Token: 0x040032A6 RID: 12966
		protected HabType habType;

		// Token: 0x040032A7 RID: 12967
		protected GridLayoutGroup gridLayoutGroup;

		// Token: 0x040032A8 RID: 12968
		protected Button cellButton;

		// Token: 0x040032A9 RID: 12969
		protected Image cellImage;

		// Token: 0x040032AA RID: 12970
		protected RectTransform moduleCellRectTransform;

		// Token: 0x040032AB RID: 12971
		protected Image moduleImage;

		// Token: 0x040032AC RID: 12972
		protected Image moduleCellConnectorImage;

		// Token: 0x040032AD RID: 12973
		protected int tier;

		// Token: 0x040032AE RID: 12974
		protected bool sectorEnabled;

		// Token: 0x040032AF RID: 12975
		protected bool sectorIsPlayerControlled;

		// Token: 0x040032B0 RID: 12976
		protected bool underConstruction;

		// Token: 0x040032B1 RID: 12977
		protected Image factionIcon;

		// Token: 0x040032B2 RID: 12978
		protected Image powerIcon;

		// Token: 0x040032B3 RID: 12979
		protected Image N2;

		// Token: 0x040032B4 RID: 12980
		protected Image N1;

		// Token: 0x040032B5 RID: 12981
		protected Image W2;

		// Token: 0x040032B6 RID: 12982
		protected Image W1;

		// Token: 0x040032B7 RID: 12983
		protected Image E2;

		// Token: 0x040032B8 RID: 12984
		protected Image E1;

		// Token: 0x040032B9 RID: 12985
		protected Image S2;

		// Token: 0x040032BA RID: 12986
		protected Image S1;

		// Token: 0x040032BC RID: 12988
		public bool connectionSectorOnly;

		// Token: 0x040032BD RID: 12989
		private bool hasInit;

		// Token: 0x040032BE RID: 12990
		private HabitatsScreenController habitatsController;

		// Token: 0x040032BF RID: 12991
		protected Color visibleColor = new Color(255f, 255f, 255f, 255f);

		// Token: 0x040032C0 RID: 12992
		protected Color hiddenColor = new Color(255f, 255f, 255f, 0f);

		// Token: 0x040032C1 RID: 12993
		public TooltipTrigger tooltip;
	}
}
