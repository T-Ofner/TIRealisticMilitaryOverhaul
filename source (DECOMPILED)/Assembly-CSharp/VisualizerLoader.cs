using System;
using System.Collections;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;
using PavonisInteractive.TerraInvicta.Systems;
using PavonisInteractive.TerraInvicta.Systems.Bootstrap;
using PavonisInteractive.TerraInvicta.Systems.SolarSystem;
using Unity.Entities;
using UnityEngine;

// Token: 0x02000030 RID: 48
public class VisualizerLoader : MonoBehaviour
{
	// Token: 0x17000026 RID: 38
	// (get) Token: 0x060001D4 RID: 468 RVA: 0x0000F1CA File Offset: 0x0000D3CA
	private GameControl control
	{
		get
		{
			return GameControl.control;
		}
	}

	// Token: 0x060001D5 RID: 469 RVA: 0x0000F1D1 File Offset: 0x0000D3D1
	public void Initialize(bool loadingSave, IScenario scenario)
	{
		this.loadingSave = loadingSave;
		this.scenario = scenario;
		if (this.control.skirmishMode)
		{
			this.InitVisualizersSkirmish();
			return;
		}
		base.StartCoroutine(this.InitVisualizersCampaign());
	}

	// Token: 0x060001D6 RID: 470 RVA: 0x0000F204 File Offset: 0x0000D404
	private void Update()
	{
		if (GameControl.loadcycle100)
		{
			foreach (ScriptBehaviourManager scriptBehaviourManager in World.Active.BehaviourManagers)
			{
				ComponentSystemBase componentSystemBase = scriptBehaviourManager as ComponentSystemBase;
				if (componentSystemBase != null)
				{
					componentSystemBase.Enabled = !GameControl.control.skirmishMode || !(scriptBehaviourManager is StrategyLayerComponentSystem);
				}
			}
			base.StartCoroutine(this.CatchUp());
			if (!this.loadingSave && !this.control.skirmishMode)
			{
				World.Active.GetExistingManager<SpaceObjectPositioning>().TriggerForceUpdate();
			}
			base.StartCoroutine(this.CatchUp());
			this.control.CompleteInit(this.loadingSave, this.scenario);
		}
	}

	// Token: 0x060001D7 RID: 471 RVA: 0x0000F2D8 File Offset: 0x0000D4D8
	private IEnumerator CatchUp()
	{
		int num;
		for (int i = 0; i < 5; i = num + 1)
		{
			yield return this.frameWait;
			num = i;
		}
		yield break;
	}

	// Token: 0x060001D8 RID: 472 RVA: 0x0000F2E8 File Offset: 0x0000D4E8
	private void InitVisualizersCampaign_Editor()
	{
		foreach (TIGameState tigameState in GameStateManager.IterateByClass<TIGameState>(true))
		{
			IGameStateVisualizer gameStateVisualizer = tigameState as IGameStateVisualizer;
			if (gameStateVisualizer != null && gameStateVisualizer != null)
			{
				gameStateVisualizer.CreateVisualizer(tigameState.GetMyTemplate<TIDataTemplate>());
			}
		}
		this.CompleteInitVisualizer();
		Debug.Log("Initial Loading Cycle Completed");
	}

	// Token: 0x060001D9 RID: 473 RVA: 0x0000F358 File Offset: 0x0000D558
	private IEnumerator InitVisualizersCampaign()
	{
		foreach (TIGameState gameState in GameStateManager.IterateByClass<TIGameState>(true))
		{
			IGameStateVisualizer gameStateVis = gameState as IGameStateVisualizer;
			if (gameStateVis != null)
			{
				yield return this.smallWait;
				IGameStateVisualizer gameStateVisualizer = gameStateVis;
				if (gameStateVisualizer != null)
				{
					gameStateVisualizer.CreateVisualizer(gameState.GetMyTemplate<TIDataTemplate>());
				}
			}
			gameStateVis = null;
			gameState = null;
		}
		IEnumerator<TIGameState> enumerator = null;
		this.CompleteInitVisualizer();
		Debug.Log("Initial Loading Cycle Completed");
		yield break;
		yield break;
	}

	// Token: 0x060001DA RID: 474 RVA: 0x0000F368 File Offset: 0x0000D568
	private void InitVisualizersSkirmish()
	{
		foreach (TIGameState tigameState in GameStateManager.IterateByClass<TIGameState>(true))
		{
			IGameStateVisualizer gameStateVisualizer = tigameState as IGameStateVisualizer;
			if (gameStateVisualizer != null && gameStateVisualizer != null)
			{
				gameStateVisualizer.CreateVisualizer(tigameState.GetMyTemplate<TIDataTemplate>());
			}
		}
		this.CompleteInitVisualizer();
		Debug.Log("Initial Skirmish Loading Cycle Completed");
	}

	// Token: 0x060001DB RID: 475 RVA: 0x0000F3D8 File Offset: 0x0000D5D8
	private void CompleteInitVisualizer()
	{
		Shader.WarmupAllShaders();
		Log.Time("<color=#00cc00>LoadTime:</color> PostVisualizerInit6", delegate
		{
			foreach (TIGameState tigameState in GameStateManager.IterateByClass<TIGameState>(true))
			{
				tigameState.PostVisualizerCreationInit_6();
			}
		}, true, true);
		Log.Time("<color=#00cc00>LoadTime:</color> PostVisualizerInit7", delegate
		{
			foreach (TIGameState tigameState2 in GameStateManager.IterateByClass<TIGameState>(true))
			{
				tigameState2.PostVisualizerCreationInit_7();
			}
		}, true, true);
		GameControl.CreateAndDestroyStartupGameStates();
		Log.Info("Number of GameStates: " + GameStateManager.GetAllGameStates<TIGameState>(true).Length.ToString(), Array.Empty<object>());
		this.control.UpdateLoading(100f);
		GameControl.loadcycle100 = true;
	}

	// Token: 0x040001F2 RID: 498
	private bool loadingSave;

	// Token: 0x040001F3 RID: 499
	private IScenario scenario;

	// Token: 0x040001F4 RID: 500
	private readonly WaitForSeconds smallWait = new WaitForSeconds(0.001f);

	// Token: 0x040001F5 RID: 501
	private readonly WaitForEndOfFrame frameWait = new WaitForEndOfFrame();
}
