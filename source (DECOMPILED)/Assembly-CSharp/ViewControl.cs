using System;
using System.Collections;
using System.Collections.Generic;
using ModelShark;
using PavonisInteractive.TerraInvicta;
using PavonisInteractive.TerraInvicta.Audio;
using PavonisInteractive.TerraInvicta.Systems;
using PavonisInteractive.TerraInvicta.Systems.Bootstrap;
using PavonisInteractive.TerraInvicta.Systems.SolarSystem;
using PavonisInteractive.TerraInvicta.Tasks;
using Unity.Collections;
using Unity.Entities;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.Video;
using Zenject;

// Token: 0x0200002E RID: 46
public class ViewControl : MonoBehaviour
{
	// Token: 0x17000025 RID: 37
	// (get) Token: 0x060001C2 RID: 450 RVA: 0x0000EB03 File Offset: 0x0000CD03
	// (set) Token: 0x060001C3 RID: 451 RVA: 0x0000EB0B File Offset: 0x0000CD0B
	public GameObject earthObject { get; private set; }

	// Token: 0x060001C4 RID: 452 RVA: 0x0000EB14 File Offset: 0x0000CD14
	public void Awake()
	{
		this.spaceCombat.enabled = false;
		TIGlobalValuesState.isSpaceCombatEnabled = false;
	}

	// Token: 0x060001C5 RID: 453 RVA: 0x0000EB28 File Offset: 0x0000CD28
	public void StartSession()
	{
		string name = global::UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
		if (name != null)
		{
			if (name == "SolarSystemScene")
			{
				this.currentView = ViewType.SolarSystem;
				return;
			}
			if (!(name == "StartScreenScene"))
			{
				return;
			}
			this.currentView = ViewType.MainMenu;
		}
	}

	// Token: 0x060001C6 RID: 454 RVA: 0x0000EB70 File Offset: 0x0000CD70
	public void Initialize()
	{
		this.globalRegionEffectRenderer = Camera.main.GetComponent<RegionEffectRenderer>();
		this.eventManager.AddListener<MapActivationChangedEvent>(new EventManager.EventDelegate<MapActivationChangedEvent>(this.MapChanged), null, null, false, false);
		foreach (ScriptBehaviourManager scriptBehaviourManager in World.Active.BehaviourManagers)
		{
			StrategyLayerComponentSystem strategyLayerComponentSystem = scriptBehaviourManager as StrategyLayerComponentSystem;
			if (strategyLayerComponentSystem != null)
			{
				strategyLayerComponentSystem.Initialize();
			}
		}
		this.SetAllStrategyLayerECSComponents(false);
	}

	// Token: 0x060001C7 RID: 455 RVA: 0x0000EBFC File Offset: 0x0000CDFC
	public void SetEarthObject(SpaceObjectController container)
	{
		this.earthObject = container.gameObject;
		this.globalRegionEffectRenderer.Initialize();
	}

	// Token: 0x060001C8 RID: 456 RVA: 0x0000EC18 File Offset: 0x0000CE18
	public void SetAllStrategyLayerECSComponents(bool enable)
	{
		if (enable != this.strategyLayerComponentsActive)
		{
			foreach (ScriptBehaviourManager scriptBehaviourManager in World.Active.BehaviourManagers)
			{
				StrategyLayerComponentSystem strategyLayerComponentSystem = scriptBehaviourManager as StrategyLayerComponentSystem;
				if (strategyLayerComponentSystem != null)
				{
					strategyLayerComponentSystem.Enabled = enable;
				}
			}
			this.strategyLayerComponentsActive = enable;
		}
	}

	// Token: 0x060001C9 RID: 457 RVA: 0x0000EC84 File Offset: 0x0000CE84
	private void SetNaturalSpaceSymbolTooltips(bool enable)
	{
		for (int i = 0; i < ViewControl.naturalSpaceSymbolTooltips.Count; i++)
		{
			ViewControl.naturalSpaceSymbolTooltips[i].enabled = enable;
		}
	}

	// Token: 0x060001CA RID: 458 RVA: 0x0000ECB8 File Offset: 0x0000CEB8
	public static void SetEnableAllStrategyShipModels(bool enable)
	{
		foreach (TISpaceFleetState tispaceFleetState in GameStateManager.IterateByClass<TISpaceFleetState>(false))
		{
			StrategyShipController[] componentsInChildren = tispaceFleetState.gameObjectLink.GetComponentsInChildren<StrategyShipController>(true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].gameObject.SetActive(enable);
			}
		}
	}

	// Token: 0x060001CB RID: 459 RVA: 0x0000ED28 File Offset: 0x0000CF28
	private void MapChanged(MapActivationChangedEvent e)
	{
		if (e.active)
		{
			if (this.currentView != ViewType.PoliticalMap)
			{
				this.currentView = ViewType.PoliticalMap;
				this.SetNaturalSpaceSymbolTooltips(false);
				this.globalRegionEffectRenderer.enabled = true;
				return;
			}
		}
		else if (this.currentView == ViewType.PoliticalMap)
		{
			this.currentView = ViewType.SolarSystem;
			this.SetNaturalSpaceSymbolTooltips(true);
			this.globalRegionEffectRenderer.enabled = false;
		}
	}

	// Token: 0x060001CC RID: 460 RVA: 0x0000ED84 File Offset: 0x0000CF84
	public void GotoView(ViewType newView)
	{
		if (!this.assigned)
		{
			this.selection = World.Active.GetExistingManager<SpaceObjectSelection>();
			this.assigned = true;
		}
		switch (newView)
		{
		case ViewType.MainMenu:
			TooltipManager.Instance.HideAll();
			this.solarSystem.enabled = false;
			this.selection.SelectObject(null, true, false);
			this.SetAllStrategyLayerECSComponents(false);
			TIArmyState.FinishBakingJourneyHeuristic();
			this.ClearGameData(false);
			global::UnityEngine.SceneManagement.SceneManager.LoadSceneAsync("StartScreenScene");
			if (this.globalRegionEffectRenderer != null)
			{
				this.globalRegionEffectRenderer.enabled = false;
			}
			break;
		case ViewType.SolarSystem:
			TooltipManager.Instance.HideAll();
			if (global::UnityEngine.SceneManagement.SceneManager.GetActiveScene().name == "SolarSystemScene")
			{
				this.spaceCombat.enabled = false;
				TIGlobalValuesState.isSpaceCombatEnabled = false;
			}
			else
			{
				global::UnityEngine.SceneManagement.SceneManager.LoadScene("SolarSystemScene");
			}
			this.SetAllStrategyLayerECSComponents(true);
			this.currentView = ViewType.SolarSystem;
			this.solarSystem.enabled = true;
			this.SetNaturalSpaceSymbolTooltips(true);
			this.globalRegionEffectRenderer.enabled = false;
			break;
		case ViewType.PoliticalMap:
			TooltipManager.Instance.HideAll();
			this.SetAllStrategyLayerECSComponents(true);
			this.selection.SelectObject(this.earthObject, false, false);
			TIUtilities.GotoGameState(GameStateManager.Earth(), true, false, false, true, false, -1f);
			this.SetNaturalSpaceSymbolTooltips(false);
			this.currentView = ViewType.PoliticalMap;
			this.globalRegionEffectRenderer.enabled = true;
			break;
		case ViewType.SpaceCombat:
			this.selection.SelectObject(null, true, false);
			this.solarSystem.enabled = false;
			ViewControl.SetEnableAllStrategyShipModels(false);
			this.SetAllStrategyLayerECSComponents(false);
			TooltipManager.Instance.HideAll();
			this.spaceCombat.Initialize();
			this.spaceCombat.enabled = true;
			TIGlobalValuesState.isSpaceCombatEnabled = true;
			this.globalRegionEffectRenderer.enabled = false;
			GameControl.eventManager.TriggerEvent(new CombatStarts(this.spaceCombat.combatState), null, Array.Empty<object>());
			break;
		}
		this.currentView = newView;
	}

	// Token: 0x060001CD RID: 461 RVA: 0x0000EF78 File Offset: 0x0000D178
	public void ClearGameData(bool loadGame = false)
	{
		Log.Info("Clearing GameData", Array.Empty<object>());
		GameControl.gameStartedUnloading = true;
		CoroutineDummy.Singleton.StopAll();
		if (!loadGame)
		{
			this.CleanupTextures();
			TemplateManager.ClearAllTemplates();
			SolarSystemInstaller.container.Resolve<TemplateManager>().Initialize(Application.streamingAssetsPath + "/Templates");
		}
		base.StartCoroutine(this.CleanupData());
	}

	// Token: 0x060001CE RID: 462 RVA: 0x0000EFDD File Offset: 0x0000D1DD
	private IEnumerator CleanupData()
	{
		yield return null;
		ArchetypeDecision.ClearTemplates();
		World.Active.GetExistingManager<SpaceObjectPositioning>().ResetCounts();
		this.spaceCombat.enabled = false;
		TIGlobalValuesState.isSpaceCombatEnabled = false;
		this.solarSystem.DestroySolarSystem();
		this.solarSystem.enabled = false;
		if (TooltipManager.Instance != null)
		{
			TooltipManager.Instance.HideAll();
		}
		if (this.eventManager != null)
		{
			this.eventManager.ClearAllEvents();
		}
		GameStateManager.ClearAllGameStates();
		this.ClearAllEntities();
		List<TooltipTrigger> list = ViewControl.naturalSpaceSymbolTooltips;
		if (list != null)
		{
			list.Clear();
		}
		AudioManager.StopAllEvents();
		GeneralControlsController generalControlsController = global::UnityEngine.Object.FindObjectOfType<GeneralControlsController>();
		if (generalControlsController != null)
		{
			generalControlsController.Cleanup();
		}
		GameControl.ResetLoadingState();
		yield break;
	}

	// Token: 0x060001CF RID: 463 RVA: 0x0000EFEC File Offset: 0x0000D1EC
	private void CleanupTextures()
	{
		if (!GameControl.control.skirmishMode)
		{
			NotificationScreenController notificationScreenController = global::UnityEngine.Object.FindObjectOfType<NotificationScreenController>();
			if (notificationScreenController != null)
			{
				notificationScreenController.CleanupTextures();
			}
			FleetsScreenController fleetsScreenController = global::UnityEngine.Object.FindObjectOfType<FleetsScreenController>();
			if (fleetsScreenController != null)
			{
				fleetsScreenController.CleanupTextures();
			}
			SpaceObjectDetailController spaceObjectDetailController = global::UnityEngine.Object.FindObjectOfType<SpaceObjectDetailController>();
			if (spaceObjectDetailController != null)
			{
				spaceObjectDetailController.CleanupTextures();
			}
			GeneralControlsController generalControlsController = global::UnityEngine.Object.FindObjectOfType<GeneralControlsController>();
			if (generalControlsController != null)
			{
				generalControlsController.Cleanup();
			}
		}
		foreach (Camera camera in global::UnityEngine.Object.FindObjectsOfType<Camera>())
		{
			if (camera.targetTexture != null)
			{
				RenderTexture targetTexture = camera.targetTexture;
				camera.targetTexture = null;
				targetTexture.Release();
			}
		}
		foreach (VideoPlayer videoPlayer in global::UnityEngine.Object.FindObjectsOfType<VideoPlayer>())
		{
			if (videoPlayer.targetTexture != null)
			{
				RenderTexture targetTexture2 = videoPlayer.targetTexture;
				videoPlayer.targetTexture = null;
				targetTexture2.Release();
			}
		}
		foreach (RawImage rawImage in global::UnityEngine.Object.FindObjectsOfType<RawImage>())
		{
			if (rawImage.texture != null)
			{
				RenderTexture renderTexture = (RenderTexture)rawImage.texture;
				rawImage.texture = null;
				renderTexture.Release();
			}
		}
		Resources.UnloadUnusedAssets();
	}

	// Token: 0x060001D0 RID: 464 RVA: 0x0000F13C File Offset: 0x0000D33C
	private void ClearAllEntities()
	{
		EntityManager existingManager = World.Active.GetExistingManager<EntityManager>();
		NativeArray<Entity> allEntities = existingManager.GetAllEntities(Allocator.Temp);
		foreach (Entity entity in allEntities)
		{
			existingManager.DestroyEntity(entity);
		}
		allEntities.Dispose();
	}

	// Token: 0x060001D1 RID: 465 RVA: 0x0000F1A8 File Offset: 0x0000D3A8
	public void DisableSolarSystemForSkirmishMode(IScenario scenario)
	{
		this.solarSystem.DisableSolarSystemObjectsForSkirmishMode(scenario);
	}

	// Token: 0x040001E2 RID: 482
	public ViewType currentView;

	// Token: 0x040001E4 RID: 484
	private SpaceObjectSelection selection;

	// Token: 0x040001E5 RID: 485
	[global::Zenject.Inject]
	private EventManager eventManager;

	// Token: 0x040001E6 RID: 486
	[global::Zenject.Inject]
	private SolarSystemControl solarSystem;

	// Token: 0x040001E7 RID: 487
	[global::Zenject.Inject]
	private SpaceCombatManager spaceCombat;

	// Token: 0x040001E8 RID: 488
	private RegionEffectRenderer globalRegionEffectRenderer;

	// Token: 0x040001E9 RID: 489
	public static List<TooltipTrigger> naturalSpaceSymbolTooltips = new List<TooltipTrigger>();

	// Token: 0x040001EA RID: 490
	private bool strategyLayerComponentsActive;

	// Token: 0x040001EB RID: 491
	private bool assigned;
}
