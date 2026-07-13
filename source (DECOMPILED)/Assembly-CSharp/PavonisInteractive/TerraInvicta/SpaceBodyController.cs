using System;
using System.Collections.Generic;
using FMOD.Studio;
using PavonisInteractive.TerraInvicta.Audio;
using PavonisInteractive.TerraInvicta.Systems.Camera;
using UnityEngine;
using UnityEngine.EventSystems;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000599 RID: 1433
	public class SpaceBodyController : SolarSysModelController
	{
		// Token: 0x17000569 RID: 1385
		// (get) Token: 0x06002690 RID: 9872 RVA: 0x000D1EB8 File Offset: 0x000D00B8
		// (set) Token: 0x06002691 RID: 9873 RVA: 0x000D1EC0 File Offset: 0x000D00C0
		public TISpaceBodyState spaceBody { get; protected set; }

		// Token: 0x06002692 RID: 9874 RVA: 0x000D1ECC File Offset: 0x000D00CC
		public override void InitializeModel(SpaceObjectController container)
		{
			base.InitializeModel(container);
			this.template = container.spaceObjectState.GetMyTemplate<TISpaceBodyTemplate>();
			this.spaceBody = container.spaceObjectState as TISpaceBodyState;
			this.spaceBodyCollider = base.GetComponent<SphereCollider>();
			this.activeShotEffects = new Dictionary<BeamWeaponController, SpaceBodyController.ActiveSTOEffect>();
			if (this.spaceBody.isEarth)
			{
				GameControl.control.viewMgr.SetEarthObject(container);
			}
			this.habSiteControllers = new List<HabSiteController>();
			foreach (TIHabSiteState tihabSiteState in this.spaceBody.habSites)
			{
				GameObject gameObject = GameControl.assetLoader.InstantiatePrefab("planets/HabSiteSymbol", base.transform);
				gameObject.transform.SetLayer(8, true);
				HabSiteController component = gameObject.GetComponent<HabSiteController>();
				this.habSiteControllers.Add(component);
				component.Initialize(tihabSiteState, this);
			}
			if (this.spaceBodyCollider != null)
			{
				this.spaceBodyCollider.radius = this.spaceBody.template.ModelScale;
			}
			base.SetShadowBehavior();
		}

		// Token: 0x06002693 RID: 9875 RVA: 0x000D1FCC File Offset: 0x000D01CC
		public BeamWeaponController RequestSTOBeam(Func<TISpaceFleetState, Vector3> origin, TIRegionState originState, TISpaceShipState targetShip, TISpaceObjectState modelState, TIDateTime time, TIBeamWeaponTemplate weaponTemplate)
		{
			SpaceBodyController.ActiveSTOEffect activeSTOEffect = new SpaceBodyController.ActiveSTOEffect
			{
				Prefab = GameControl.assetLoader.LoadAsset<GameObject>((weaponTemplate == null) ? "spacecombat/Standard Laser Beam Red" : weaponTemplate.effectResource),
				TargetShip = targetShip,
				ModelState = modelState,
				Origin = origin
			};
			Vector3 vector = CameraManager.Singleton.ScaledPosition_DoNotTouchCache(originState.GetGlobalPosition(time));
			Vector3 position = targetShip.fleet.controller.transform.position;
			GameObject gameObject;
			BeamWeaponController beamWeaponController;
			if (this.TryGetInActiveSTOBeamInstance(out gameObject))
			{
				gameObject.transform.position = vector;
				gameObject.transform.rotation = Quaternion.LookRotation((position - vector).normalized);
				gameObject.transform.localScale = Vector3.one * (1f / modelState.modelScale);
				gameObject.SetActive(true);
				activeSTOEffect.Instance = gameObject;
				beamWeaponController = gameObject.GetComponent<BeamWeaponController>();
				beamWeaponController.EnableLaser();
				beamWeaponController.Initialize(originState, targetShip, time, LayerMask.NameToLayer("Solar System"));
				gameObject.GetComponent<LineRenderer>().endWidth = 0f;
			}
			else
			{
				GameObject gameObject2 = global::UnityEngine.Object.Instantiate<GameObject>(GameControl.assetLoader.LoadAsset<GameObject>((weaponTemplate == null) ? "spacecombat/Standard Laser Beam Red" : weaponTemplate.effectResource), vector, Quaternion.LookRotation((position - vector).normalized));
				gameObject2.transform.SetParent(modelState.gameObjectLink.transform);
				gameObject2.transform.localScale = Vector3.one * (1f / modelState.modelScale);
				gameObject2.SetActive(true);
				activeSTOEffect.Instance = gameObject2;
				beamWeaponController = gameObject2.GetComponent<BeamWeaponController>();
				beamWeaponController.EnableLaser();
				beamWeaponController.Initialize(originState, targetShip, time, LayerMask.NameToLayer("Solar System"));
				gameObject2.GetComponent<LineRenderer>().endWidth = 0f;
				this.activeShotEffects.Add(beamWeaponController, activeSTOEffect);
			}
			if (base.gameObject.activeInHierarchy)
			{
				string text = ((weaponTemplate == null) ? "event:/SFX/Game_SFX/Lasers/trig_SFX_Charged_Particle_Turret" : weaponTemplate.fireSoundFXResource);
				if (!this.eventInstance.isValid())
				{
					this.eventInstance = AudioManager.CreateFMODInstance(text);
				}
				this.eventInstance.Play(base.gameObject);
			}
			return beamWeaponController;
		}

		// Token: 0x06002694 RID: 9876 RVA: 0x000D2208 File Offset: 0x000D0408
		public void ReleaseSTOBeamController(BeamWeaponController controller)
		{
			SpaceBodyController.ActiveSTOEffect activeSTOEffect;
			if (controller != null && this.activeShotEffects.TryGetValue(controller, out activeSTOEffect))
			{
				controller.DisableLaser();
				activeSTOEffect.Instance.SetActive(false);
			}
		}

		// Token: 0x06002695 RID: 9877 RVA: 0x000D2240 File Offset: 0x000D0440
		public void OnMouseEnter()
		{
			if (GeneralControlsController.UITargetingMode != null && GameControl.control.viewMgr.currentView != ViewType.PoliticalMap && !EventSystem.current.IsPointerOverGameObject())
			{
				if (this.OrbitValidation(GeneralControlsController.UITargetingMode.GetPossibleTargets, this.spaceBody.ref_naturalSpaceObject.orbits))
				{
					TIInputManager.SetCursor(TIInputManager.targetCursorValid, true);
					return;
				}
				TIInputManager.SetCursor(TIInputManager.targetCursor, true);
			}
		}

		// Token: 0x06002696 RID: 9878 RVA: 0x000D22AB File Offset: 0x000D04AB
		public void OnMouseExit()
		{
			if (GeneralControlsController.UITargetingMode != null && GameControl.control.viewMgr.currentView != ViewType.PoliticalMap && !EventSystem.current.IsPointerOverGameObject())
			{
				TIInputManager.SetCursor(TIInputManager.targetCursor, true);
			}
		}

		// Token: 0x06002697 RID: 9879 RVA: 0x000D22E0 File Offset: 0x000D04E0
		public void LateUpdate()
		{
			if (!base.gameObject.activeSelf)
			{
				return;
			}
			foreach (KeyValuePair<BeamWeaponController, SpaceBodyController.ActiveSTOEffect> keyValuePair in this.activeShotEffects)
			{
				if (keyValuePair.Value.Instance.activeInHierarchy)
				{
					keyValuePair.Value.Instance.transform.position = keyValuePair.Value.Origin(keyValuePair.Value.TargetShip.fleet);
				}
			}
		}

		// Token: 0x06002698 RID: 9880 RVA: 0x000D2388 File Offset: 0x000D0588
		private bool OrbitValidation(IList<TIGameState> targetList, List<TIOrbitState> orbitList)
		{
			for (int i = 0; i < orbitList.Count; i++)
			{
				if (targetList.Contains(orbitList[i]))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06002699 RID: 9881 RVA: 0x000D23B8 File Offset: 0x000D05B8
		private bool TryGetInActiveSTOBeamInstance(out GameObject beamEffect)
		{
			foreach (SpaceBodyController.ActiveSTOEffect activeSTOEffect in this.activeShotEffects.Values)
			{
				if (!activeSTOEffect.Instance.activeSelf)
				{
					beamEffect = activeSTOEffect.Instance;
					return true;
				}
			}
			beamEffect = null;
			return false;
		}

		// Token: 0x04001C5A RID: 7258
		protected TISpaceBodyTemplate template;

		// Token: 0x04001C5C RID: 7260
		public List<HabSiteController> habSiteControllers;

		// Token: 0x04001C5D RID: 7261
		private SphereCollider spaceBodyCollider;

		// Token: 0x04001C5E RID: 7262
		private EventInstance eventInstance;

		// Token: 0x04001C5F RID: 7263
		private Dictionary<BeamWeaponController, SpaceBodyController.ActiveSTOEffect> activeShotEffects;

		// Token: 0x02000CF3 RID: 3315
		private struct ActiveSTOEffect
		{
			// Token: 0x04004F8C RID: 20364
			public GameObject Prefab;

			// Token: 0x04004F8D RID: 20365
			public GameObject Instance;

			// Token: 0x04004F8E RID: 20366
			public TISpaceShipState TargetShip;

			// Token: 0x04004F8F RID: 20367
			public TISpaceObjectState ModelState;

			// Token: 0x04004F90 RID: 20368
			public Func<TISpaceFleetState, Vector3> Origin;
		}
	}
}
