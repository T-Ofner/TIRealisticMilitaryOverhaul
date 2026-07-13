using System;
using System.Collections;
using System.Collections.Generic;
using ModelShark;
using PavonisInteractive.TerraInvicta.Systems.GameTime;
using PavonisInteractive.TerraInvicta.Systems.UI;
using Unity.Entities;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020005B0 RID: 1456
	public abstract class CanvasControllerBase : MonoBehaviour, ICanvas, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
	{
		// Token: 0x1700058E RID: 1422
		// (get) Token: 0x06002789 RID: 10121 RVA: 0x000D846A File Offset: 0x000D666A
		public GameObject GameObject
		{
			get
			{
				return base.gameObject;
			}
		}

		// Token: 0x1700058F RID: 1423
		// (get) Token: 0x0600278A RID: 10122 RVA: 0x000D8472 File Offset: 0x000D6672
		// (set) Token: 0x0600278B RID: 10123 RVA: 0x000D847A File Offset: 0x000D667A
		public Canvas Canvas { get; private set; }

		// Token: 0x17000590 RID: 1424
		// (get) Token: 0x0600278C RID: 10124 RVA: 0x000D8483 File Offset: 0x000D6683
		// (set) Token: 0x0600278D RID: 10125 RVA: 0x000D848B File Offset: 0x000D668B
		private protected CanvasManager canvasManager { protected get; private set; }

		// Token: 0x17000591 RID: 1425
		// (get) Token: 0x0600278E RID: 10126 RVA: 0x000D8494 File Offset: 0x000D6694
		// (set) Token: 0x0600278F RID: 10127 RVA: 0x000D849C File Offset: 0x000D669C
		public GameTimeManager gameTime { get; private set; }

		// Token: 0x17000592 RID: 1426
		// (get) Token: 0x06002790 RID: 10128 RVA: 0x000D84A5 File Offset: 0x000D66A5
		// (set) Token: 0x06002791 RID: 10129 RVA: 0x000D84AD File Offset: 0x000D66AD
		private protected bool componentsCached { protected get; private set; }

		// Token: 0x17000593 RID: 1427
		// (get) Token: 0x06002792 RID: 10130 RVA: 0x000D84B6 File Offset: 0x000D66B6
		// (set) Token: 0x06002793 RID: 10131 RVA: 0x000D84BE File Offset: 0x000D66BE
		public TIFactionState activePlayer { get; private set; }

		// Token: 0x06002794 RID: 10132 RVA: 0x000D84C8 File Offset: 0x000D66C8
		public virtual void Initialize()
		{
			this.canvasManager = World.Active.GetExistingManager<CanvasManager>();
			this.Canvas = base.GetComponent<Canvas>();
			this.componentsToHide = new List<Behaviour>();
			this.gameTime = World.Active.GetExistingManager<GameTimeManager>();
			this.SetActivePlayer(true);
			if (this.Canvas == null)
			{
				throw new Exception("CanvasBase requires a Canvas component");
			}
			this.SetUltraWideScaling();
			this.UpdateUIScaling();
			Loc.SwapFonts(base.gameObject);
		}

		// Token: 0x06002795 RID: 10133 RVA: 0x000D8544 File Offset: 0x000D6744
		public virtual void Show()
		{
			if (this.Canvas != null)
			{
				if (this.componentsCached)
				{
					for (int i = 0; i < this.componentsToHide.Count; i++)
					{
						if (this.componentsToHide[i] != null)
						{
							this.componentsToHide[i].enabled = true;
						}
					}
					this.componentsToHide.Clear();
					this.componentsCached = false;
				}
				this.Canvas.enabled = true;
				this.SetUltraWideScaling();
			}
		}

		// Token: 0x06002796 RID: 10134 RVA: 0x000D85C8 File Offset: 0x000D67C8
		public virtual void Hide()
		{
			if (this.Canvas != null)
			{
				this.Canvas.enabled = false;
				if (!this.componentsCached)
				{
					foreach (Behaviour behaviour in base.GetComponentsInChildren<Behaviour>(true))
					{
						if (this.typesToHide.Contains(behaviour.GetType()) && behaviour.enabled)
						{
							this.componentsToHide.Add(behaviour);
							behaviour.enabled = false;
						}
					}
					this.componentsCached = true;
				}
			}
		}

		// Token: 0x06002797 RID: 10135 RVA: 0x000D8646 File Offset: 0x000D6846
		public virtual void HideNoCache()
		{
			if (this.Canvas != null)
			{
				this.Canvas.enabled = false;
			}
		}

		// Token: 0x06002798 RID: 10136 RVA: 0x000D8662 File Offset: 0x000D6862
		public virtual void OnDestroy()
		{
			CanvasManager canvasManager = this.canvasManager;
			if (canvasManager == null)
			{
				return;
			}
			canvasManager.ClearCanvas(this);
		}

		// Token: 0x06002799 RID: 10137 RVA: 0x000D8675 File Offset: 0x000D6875
		public virtual bool Visible()
		{
			return this.Canvas.enabled;
		}

		// Token: 0x17000594 RID: 1428
		// (get) Token: 0x0600279A RID: 10138 RVA: 0x000D8682 File Offset: 0x000D6882
		public bool Paused
		{
			get
			{
				return this.gameTime.Paused;
			}
		}

		// Token: 0x0600279B RID: 10139 RVA: 0x000D868F File Offset: 0x000D688F
		public virtual void Refresh()
		{
		}

		// Token: 0x0600279C RID: 10140 RVA: 0x000D8691 File Offset: 0x000D6891
		public void RefreshScaling()
		{
			this.UpdateUIScaling();
		}

		// Token: 0x0600279D RID: 10141 RVA: 0x000D8699 File Offset: 0x000D6899
		public void SetActivePlayer(bool startup)
		{
			this.activePlayer = GameControl.control.activePlayer;
			if (!startup)
			{
				this.UpdateActivePlayerUIElements(startup);
			}
		}

		// Token: 0x0600279E RID: 10142 RVA: 0x000D86B5 File Offset: 0x000D68B5
		public virtual void UpdateActivePlayerUIElements(bool startup)
		{
		}

		// Token: 0x0600279F RID: 10143 RVA: 0x000D86B7 File Offset: 0x000D68B7
		private IEnumerator ShuttingDownCanvas()
		{
			yield return CanvasControllerBase.delayPoint1;
			if (GameControl.canvasStack.IsVisible(base.name))
			{
				GameControl.canvasStack.Hide(base.name);
			}
			yield break;
		}

		// Token: 0x060027A0 RID: 10144 RVA: 0x000D86C8 File Offset: 0x000D68C8
		public void OnPointerEnter(PointerEventData eventData)
		{
			if (!GameControl.loadcycle100)
			{
				return;
			}
			if (GameControl.control.viewMgr == null)
			{
				return;
			}
			if (GameControl.control.viewMgr.earthObject != null)
			{
				GameControl.control.viewMgr.earthObject.GetComponent<SpaceObjectController>().mapController.DeactivateRegionTooltips();
			}
		}

		// Token: 0x060027A1 RID: 10145 RVA: 0x000D8728 File Offset: 0x000D6928
		public void OnPointerExit(PointerEventData eventData)
		{
			if (!GameControl.loadcycle100)
			{
				return;
			}
			if (GameControl.control.viewMgr == null)
			{
				return;
			}
			if (GameControl.control.viewMgr.earthObject != null && !GameControl.control._canvasStack.IsShowingInfoScreen() && !TIStandaloneInputModule.current.IsPointerOverUIGameObject() && !TutorialTip.TipVisible)
			{
				GameControl.control.viewMgr.earthObject.GetComponent<SpaceObjectController>().mapController.ActivateRegionTooltips();
			}
		}

		// Token: 0x060027A2 RID: 10146 RVA: 0x000D87AC File Offset: 0x000D69AC
		public void OnApplicationFocus(bool focus)
		{
			if (!GameControl.loadcycle100)
			{
				return;
			}
			if (GameControl.control.viewMgr == null)
			{
				return;
			}
			if (focus)
			{
				if (!GameControl.control._canvasStack.IsShowingInfoScreen() && !TIStandaloneInputModule.current.IsPointerOverUIGameObject() && !TutorialTip.TipVisible)
				{
					GameControl.control.viewMgr.earthObject.GetComponent<SpaceObjectController>().mapController.ActivateRegionTooltips();
					return;
				}
			}
			else
			{
				GameControl.control.viewMgr.earthObject.GetComponent<SpaceObjectController>().mapController.DeactivateRegionTooltips();
			}
		}

		// Token: 0x060027A3 RID: 10147 RVA: 0x000D8838 File Offset: 0x000D6A38
		public virtual void SetUltraWideScaling()
		{
			float screenRatio = TIUtilities.GetScreenRatio();
			CanvasScaler component = base.gameObject.GetComponent<CanvasScaler>();
			if (screenRatio > 2.3f)
			{
				if (screenRatio > 4.5f)
				{
					component.matchWidthOrHeight = 0.95f;
					return;
				}
				component.matchWidthOrHeight = 0.9f;
				return;
			}
			else
			{
				if (screenRatio < 1.51f)
				{
					component.matchWidthOrHeight = 0.6f;
					return;
				}
				if (component.matchWidthOrHeight == 0.9f)
				{
					component.matchWidthOrHeight = 0.6f;
				}
				return;
			}
		}

		// Token: 0x060027A4 RID: 10148 RVA: 0x000D88AB File Offset: 0x000D6AAB
		public virtual void UpdateUIScaling()
		{
			base.GetComponent<CanvasScaler>().referenceResolution = new Vector2(1920f, (TIPlayerProfileManager.uiScaleSetting > 0) ? this.VerticalScaleValueLimit() : 1080f);
		}

		// Token: 0x060027A5 RID: 10149 RVA: 0x000D88D8 File Offset: 0x000D6AD8
		public float VerticalScaleValueLimit()
		{
			return (float)((TIUtilities.GetScreenRatio() > 2.3f || TIUtilities.GetScreenRatio() < 1.7f) ? Mathf.Max(TemplateManager.global.uiScaleValues[TIPlayerProfileManager.uiScaleSetting], 1030) : TemplateManager.global.uiScaleValues[TIPlayerProfileManager.uiScaleSetting]);
		}

		// Token: 0x060027A6 RID: 10150 RVA: 0x000D892A File Offset: 0x000D6B2A
		public void OnClickOpenCodex(string topic = "codex_welcome")
		{
			CodexController.ShowCodexPanel(topic);
		}

		// Token: 0x04001D56 RID: 7510
		[Header("Canvas Controls")]
		public bool hideIfNotTopOfStack;

		// Token: 0x04001D5B RID: 7515
		protected List<Behaviour> componentsToHide;

		// Token: 0x04001D5C RID: 7516
		private readonly List<Type> typesToHide = new List<Type>
		{
			typeof(GraphicRaycaster),
			typeof(TooltipTrigger),
			typeof(LayoutGroup),
			typeof(ScrollRect),
			typeof(Scrollbar),
			typeof(HorizontalLayoutGroup),
			typeof(VerticalLayoutGroup),
			typeof(GridLayoutGroup),
			typeof(RectMask2D)
		};

		// Token: 0x04001D5E RID: 7518
		private static WaitForSeconds delayPoint1 = new WaitForSeconds(0.1f);
	}
}
