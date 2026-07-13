using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta.Audio;
using PavonisInteractive.TerraInvicta.SpaceCombat.UI;
using PavonisInteractive.TerraInvicta.Systems.SolarSystem;
using TMPro;
using Unity.Entities;
using UnityEngine;
using UnityEngine.EventSystems;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000592 RID: 1426
	public class HabModuleUIElementController : SpaceCombatAssetUIController
	{
		// Token: 0x17000565 RID: 1381
		// (get) Token: 0x06002637 RID: 9783 RVA: 0x000CF2FA File Offset: 0x000CD4FA
		private TIHabState hab
		{
			get
			{
				return this.moduleController.hab;
			}
		}

		// Token: 0x06002638 RID: 9784 RVA: 0x000CF308 File Offset: 0x000CD508
		public void SetController(HabModuleController moduleController)
		{
			this.moduleController = moduleController;
			base.gameObject.SetActive(false);
			this.mainCamera = Camera.main;
			this.spaceObjectSelection = World.Active.GetExistingManager<SpaceObjectSelection>();
			this.canvas.enabled = false;
			Mesh sharedMesh = base.transform.parent.GetComponent<MeshFilter>().sharedMesh;
			if (sharedMesh != null)
			{
				Vector3 center = sharedMesh.bounds.center;
				this.collider.size = new Vector3(Mathf.Max(80f, sharedMesh.bounds.size.x), Mathf.Max(80f, sharedMesh.bounds.size.y), Mathf.Max(80f, sharedMesh.bounds.size.z));
				this.collider.center = center;
			}
		}

		// Token: 0x06002639 RID: 9785 RVA: 0x000CF3F3 File Offset: 0x000CD5F3
		public void Initialize(TIHabModuleState module)
		{
			this.module = module;
		}

		// Token: 0x0600263A RID: 9786 RVA: 0x000CF3FC File Offset: 0x000CD5FC
		public override void InitializeForCombat(CombatantController combatantController, CombatantListItemController combatantListItemController)
		{
			base.combatantListItemController = combatantListItemController;
		}

		// Token: 0x0600263B RID: 9787 RVA: 0x000CF405 File Offset: 0x000CD605
		private void OnEnable()
		{
			TMP_Text tmp_Text = this.moduleDisplayName;
			TIHabModuleState tihabModuleState = this.module;
			tmp_Text.SetText(((tihabModuleState != null) ? tihabModuleState.displayName : null) ?? "No module yet!");
		}

		// Token: 0x0600263C RID: 9788 RVA: 0x000CF42D File Offset: 0x000CD62D
		private void OnDisable()
		{
			this.canvas.enabled = false;
		}

		// Token: 0x0600263D RID: 9789 RVA: 0x000CF43C File Offset: 0x000CD63C
		private void OnMouseEnter()
		{
			if (this.moduleController.fullVisualization && !this.module.empty && !this.moduleController.habModelController.mouseOverHabUIIcon)
			{
				TIStandaloneInputModule current = TIStandaloneInputModule.current;
				if ((current == null || !current.IsPointerOverUIGameObject()) && (!TIGlobalValuesState.isSpaceCombatEnabled || this.module.isCombatModule))
				{
					this.canvas.enabled = true;
					List<MeshRenderer> renderers = this.moduleController.renderers;
					if (renderers != null)
					{
						renderers.ForEach(delegate(MeshRenderer x)
						{
							this.moduleController.SetHighlightColor(x);
						});
					}
					this.moduleController.highlighted = true;
					AudioManager.PlayOneShot("event:/SFX/UI_SFX/NEW_UI_SFX/trig_SFX_HoverIndividualSpaceHabitatModule", false, false);
				}
			}
		}

		// Token: 0x0600263E RID: 9790 RVA: 0x000CF4EC File Offset: 0x000CD6EC
		private void OnMouseOver()
		{
			if (this.moduleController.fullVisualization && this.moduleController.highlighted && this.moduleController.habModelController.mouseOverHabUIIcon)
			{
				this.OnMouseExit();
				return;
			}
			if (this.moduleController.fullVisualization && !this.moduleController.highlighted)
			{
				this.OnMouseEnter();
			}
		}

		// Token: 0x0600263F RID: 9791 RVA: 0x000CF54C File Offset: 0x000CD74C
		private void OnMouseExit()
		{
			if (this.moduleController.fullVisualization)
			{
				List<MeshRenderer> renderers = this.moduleController.renderers;
				if (renderers != null)
				{
					renderers.ForEach(delegate(MeshRenderer x)
					{
						this.moduleController.SetNormalColor(x);
					});
				}
				this.canvas.enabled = false;
				this.moduleController.highlighted = false;
			}
		}

		// Token: 0x06002640 RID: 9792 RVA: 0x000CF5A0 File Offset: 0x000CD7A0
		private void OnMouseUp()
		{
			if (!this.module.deleted && !this.hab.deleted && this.moduleController.fullVisualization && this.moduleController.highlighted && !this.module.empty && !this.moduleController.habModelController.mouseOverHabUIIcon && !TIStandaloneInputModule.current.IsPointerOverUIGameObject() && !EventSystem.current.IsPointerOverGameObject())
			{
				if (!TIGlobalValuesState.isSpaceCombatEnabled)
				{
					this.spaceObjectSelection.BlockThisFrame = true;
					SoundEffectController.PlaySelectSound(this.hab.sectors[this.moduleController.sector]);
					GameControl.eventManager.TriggerEvent(new HabModuleSelected(this.module), null, Array.Empty<object>());
					if (!GeneralControlsController.UIPlayerInTargetingMode && (GeneralControlsController.UIOtherSelectedState == this.hab || GeneralControlsController.UIOtherSelectedState == this.hab.sectors[this.moduleController.sector] || GeneralControlsController.UIOtherSelectedState == this.module))
					{
						GameControl.eventManager.TriggerEvent(new HabDetailRequested(this.hab, true), null, Array.Empty<object>());
						return;
					}
					TIUtilities.GotoSelectedStateUI(this.hab, true);
					if (GeneralControlsController.UIPlayerInTargetingMode && GeneralControlsController.CurrentlyTargetingStateType(typeof(TIHabState)))
					{
						GameControl.eventManager.TriggerEvent(new HabSelectedEvent(this.hab), null, Array.Empty<object>());
						return;
					}
				}
				else if (this.module.isCombatModule)
				{
					AudioManager.PlayOneShot(this.module.IsAlien() ? "event:/SFX/UI_SFX/trig_SFX_AlienFleetSelect" : "event:/SFX/UI_SFX/trig_SFX_OtherHumanFleetSelect", false, false);
					GameControl.eventManager.TriggerEvent(new CombatTargetedableStateSelected(this.module, false, false), null, Array.Empty<object>());
				}
			}
		}

		// Token: 0x06002641 RID: 9793 RVA: 0x000CF77C File Offset: 0x000CD97C
		private void Update()
		{
			if (this.canvas.enabled)
			{
				Vector2 vector = RectTransformUtility.WorldToScreenPoint(this.mainCamera, this.moduleController.transform.position);
				this.moduleDisplayName.transform.position = new Vector2(vector.x, vector.y - 45f);
			}
		}

		// Token: 0x04001C1A RID: 7194
		public Canvas canvas;

		// Token: 0x04001C1B RID: 7195
		public TMP_Text moduleDisplayName;

		// Token: 0x04001C1C RID: 7196
		private TIHabModuleState module;

		// Token: 0x04001C1D RID: 7197
		private Camera mainCamera;

		// Token: 0x04001C1E RID: 7198
		private HabModuleController moduleController;

		// Token: 0x04001C1F RID: 7199
		private SpaceObjectSelection spaceObjectSelection;

		// Token: 0x04001C20 RID: 7200
		public BoxCollider collider;
	}
}
