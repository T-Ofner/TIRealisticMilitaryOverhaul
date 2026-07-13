using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000558 RID: 1368
	public class RegionClickHandler : MonoBehaviour
	{
		// Token: 0x0600242B RID: 9259 RVA: 0x000C0050 File Offset: 0x000BE250
		private void OnMouseUp()
		{
			if (Application.isFocused && !EventSystem.current.IsPointerOverGameObject() && !GameControl.control._canvasStack.IsShowingInfoScreen() && !TIStandaloneInputModule.current.IsPointerOverUIGameObject())
			{
				this.owner.MouseUp();
			}
		}

		// Token: 0x0600242C RID: 9260 RVA: 0x000C0090 File Offset: 0x000BE290
		private void OnMouseOver()
		{
			if (!Application.isFocused)
			{
				return;
			}
			if (EventSystem.current.IsPointerOverGameObject())
			{
				return;
			}
			if (TIStandaloneInputModule.current.IsPointerOverUIGameObject())
			{
				return;
			}
			if (Input.GetMouseButtonDown(0))
			{
				this.owner.mapVisualizer.lastLeftClickedRegion = this;
			}
			if (Input.GetMouseButtonDown(1))
			{
				this.owner.mapVisualizer.lastRightClickedRegion = this;
			}
			this.owner.MouseOver();
			if (this.owner.mapVisualizer.lastRightClickedRegion == this && Input.GetMouseButtonUp(1) && TIInputManager.IsShiftKeyDown)
			{
				TIGameState uiselectedAssetState = GeneralControlsController.UISelectedAssetState;
				if (uiselectedAssetState != null && uiselectedAssetState.isArmyState)
				{
					GameControl.eventManager.TriggerEvent(new DeployArmyToRegionRequested(GeneralControlsController.UISelectedAssetState.ref_army, this.owner.region, TIInputManager.IsControlKeyDown), null, Array.Empty<object>());
					return;
				}
			}
			else if (this.owner.mapVisualizer.lastLeftClickedRegion == this && Input.GetMouseButtonUp(0) && TIInputManager.IsControlKeyDown && TIMissionPhaseState.InMissionPhase())
			{
				TIGameState uiselectedAssetState2 = GeneralControlsController.UISelectedAssetState;
				if ((uiselectedAssetState2 == null || !uiselectedAssetState2.isArmyState) && TIMissionPhaseState.InMissionPhase())
				{
					GameControl.eventManager.TriggerEvent(new MissionOptionsForTargetRequested(this.owner.region), null, Array.Empty<object>());
				}
			}
		}

		// Token: 0x0600242D RID: 9261 RVA: 0x000C01D4 File Offset: 0x000BE3D4
		private void OnMouseExit()
		{
			this.owner.MouseExit();
		}

		// Token: 0x04001AEA RID: 6890
		public RegionController owner;

		// Token: 0x04001AEB RID: 6891
		public const float sensitivity = 0.01f;
	}
}
