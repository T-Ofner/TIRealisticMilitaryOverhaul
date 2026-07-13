using System;
using PavonisInteractive.TerraInvicta.Audio;
using PavonisInteractive.TerraInvicta.Systems.Camera;
using PavonisInteractive.TerraInvicta.Systems.GameTime;
using Unity.Entities;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.Systems.SolarSystem
{
	// Token: 0x02000999 RID: 2457
	[UpdateInGroup(typeof(PipelineStages.InputHandleStage))]
	[AlwaysUpdateSystem]
	public class SpaceObjectSelection : StrategyLayerComponentSystem
	{
		// Token: 0x17000FCD RID: 4045
		// (get) Token: 0x06005C86 RID: 23686 RVA: 0x002BA6A9 File Offset: 0x002B88A9
		// (set) Token: 0x06005C87 RID: 23687 RVA: 0x002BA6C6 File Offset: 0x002B88C6
		public GameObject ObjectSelected
		{
			get
			{
				if (!(this.SpaceObjectController == null))
				{
					return this.SpaceObjectController.gameObject;
				}
				return null;
			}
			set
			{
				this.SpaceObjectController = ((value != null) ? value.GetComponent<SpaceObjectController>() : null);
			}
		}

		// Token: 0x17000FCE RID: 4046
		// (get) Token: 0x06005C88 RID: 23688 RVA: 0x002BA6DA File Offset: 0x002B88DA
		// (set) Token: 0x06005C89 RID: 23689 RVA: 0x002BA6E2 File Offset: 0x002B88E2
		public TISpaceObjectState spaceObjectStateSelected { get; private set; }

		// Token: 0x17000FCF RID: 4047
		// (get) Token: 0x06005C8A RID: 23690 RVA: 0x002BA6EB File Offset: 0x002B88EB
		public bool HasSelection
		{
			get
			{
				return this.ObjectSelected != null;
			}
		}

		// Token: 0x06005C8B RID: 23691 RVA: 0x002BA6FC File Offset: 0x002B88FC
		protected override void OnUpdate()
		{
			if (this.BlockThisFrame)
			{
				this.BlockThisFrame = false;
				return;
			}
			if (TIStandaloneInputModule.current.IsPointerOverUIGameObject() || TIStandaloneInputModule.current.IsPointerOverSurfaceIcon())
			{
				return;
			}
			Physics.Raycast(this.camera.unityCamera.ScreenPointToRay(Input.mousePosition), out this.hit, 2000f, 2048);
			if (this.hit.collider != null)
			{
				GameObject gameObject = this.hit.collider.gameObject.transform.parent.gameObject;
				SpaceObjectController component = gameObject.GetComponent<SpaceObjectController>();
				TISpaceObjectState tispaceObjectState = null;
				if (component != null)
				{
					tispaceObjectState = component.spaceObjectState;
				}
				if (tispaceObjectState == null || (tispaceObjectState.isSpaceAssetState && !tispaceObjectState.ref_spaceAsset.VisibleToFaction(GameControl.control.activePlayer)))
				{
					return;
				}
				if (gameObject != this.objectHovered)
				{
					this.SetHoverObject(gameObject);
				}
				if (Input.GetMouseButtonUp(0) && !GameControl.control._canvasStack.IsShowingInfoScreen() && (GameControl.control.viewMgr.currentView != ViewType.PoliticalMap || gameObject != GameControl.control.viewMgr.earthObject))
				{
					bool flag = this.objectHovered == this.ObjectSelected && (this.SpaceObjectController.symbolController.visible || GeneralControlsController.UIOtherSelectedState == tispaceObjectState || GeneralControlsController.UISelectedAssetState == tispaceObjectState);
					this.SelectObject(this.objectHovered, true, false);
					if (this.spaceObjectStateSelected != null)
					{
						SoundEffectController.PlaySelectSound(this.spaceObjectStateSelected);
						TIUtilities.GotoGameState(this.spaceObjectStateSelected, true, true, true, flag, false, -1f);
						return;
					}
				}
			}
			else
			{
				this.SetHoverObject(null);
			}
		}

		// Token: 0x06005C8C RID: 23692 RVA: 0x002BA8BD File Offset: 0x002B8ABD
		public static void BlockSelectionFrame()
		{
			World.Active.GetExistingManager<SpaceObjectSelection>().BlockThisFrame = true;
		}

		// Token: 0x06005C8D RID: 23693 RVA: 0x002BA8CF File Offset: 0x002B8ACF
		public static TISpaceObjectState GetSelectedSpaceObject()
		{
			return World.Active.GetExistingManager<SpaceObjectSelection>().spaceObjectStateSelected;
		}

		// Token: 0x06005C8E RID: 23694 RVA: 0x002BA8E0 File Offset: 0x002B8AE0
		public static void SelectSpaceObject(GameObject selection, bool setAsGlobalSelectedGameState, bool blockFrame = false, bool barycenterFallback = false)
		{
			if (selection == null)
			{
				selection = GameStateManager.Sol().gameObjectLink;
			}
			SpaceObjectSelection existingManager = World.Active.GetExistingManager<SpaceObjectSelection>();
			if (barycenterFallback || existingManager.ObjectSelected != selection)
			{
				existingManager.SelectObject(selection, setAsGlobalSelectedGameState, barycenterFallback);
				existingManager.BlockThisFrame = blockFrame;
			}
		}

		// Token: 0x06005C8F RID: 23695 RVA: 0x002BA930 File Offset: 0x002B8B30
		public void SelectObject(GameObject newSelection, bool setAsGlobalSelectedGameState, bool barycenterFallback = false)
		{
			SpaceObjectController spaceObjectController = ((newSelection != null) ? newSelection.GetComponent<SpaceObjectController>() : null);
			if (spaceObjectController != null && double.IsNaN(spaceObjectController.SpaceObject.Position.magnitude))
			{
				return;
			}
			if (this.HasSelection && this.ObjectSelected.GetComponent<SpaceObjectController>().HasSymbol)
			{
				this.ObjectSelected.GetComponent<SpaceObjectController>().symbolController.SetSelected(false);
			}
			if (newSelection == null)
			{
				this.ObjectSelected = null;
				if (setAsGlobalSelectedGameState)
				{
					GeneralControlsController.SetSelectedState(null, false);
				}
				this.spaceObjectStateSelected = null;
				return;
			}
			if (spaceObjectController.HasSymbol)
			{
				newSelection.GetComponent<SpaceObjectController>().symbolController.SetSelected(true);
			}
			this.ObjectSelected = newSelection;
			if (setAsGlobalSelectedGameState)
			{
				GeneralControlsController.SetSelectedState(spaceObjectController.spaceObjectState, true);
			}
			this.spaceObjectStateSelected = this.ObjectSelected.GetComponent<SpaceObjectController>().spaceObjectState;
			this.gameTime.ResetSpeed(barycenterFallback);
			this.camera.OnSelectionChanged();
		}

		// Token: 0x06005C90 RID: 23696 RVA: 0x002BAA23 File Offset: 0x002B8C23
		private void SetHoverObject(GameObject go)
		{
			this.ToggleHover(false);
			this.objectHovered = go;
			this.ToggleHover(true);
		}

		// Token: 0x06005C91 RID: 23697 RVA: 0x002BAA3C File Offset: 0x002B8C3C
		private void ToggleHover(bool isHovered)
		{
			if (this.objectHovered == null)
			{
				return;
			}
			SpaceObjectController component = this.objectHovered.GetComponent<SpaceObjectController>();
			if (component != null && component.HasSymbol)
			{
				component.symbolController.hoverImage.enabled = isHovered;
				if (isHovered)
				{
					this.wasShowingDisplayName = component.symbolController.objectName.enabled;
					component.symbolController.ShowDisplayName();
					return;
				}
				if (this.wasShowingDisplayName)
				{
					component.symbolController.SetDisplayName();
					return;
				}
				component.symbolController.HideDisplayName();
			}
		}

		// Token: 0x040041F4 RID: 16884
		private const int SelectionLayer = 2048;

		// Token: 0x040041F5 RID: 16885
		private GameObject objectHovered;

		// Token: 0x040041F7 RID: 16887
		public SpaceObjectController SpaceObjectController;

		// Token: 0x040041F8 RID: 16888
		private RaycastHit hit;

		// Token: 0x040041F9 RID: 16889
		[Inject]
		private CameraManager camera;

		// Token: 0x040041FA RID: 16890
		[Inject]
		private GameTimeManager gameTime;

		// Token: 0x040041FB RID: 16891
		public bool BlockThisFrame;

		// Token: 0x040041FC RID: 16892
		private bool wasShowingDisplayName;
	}
}
