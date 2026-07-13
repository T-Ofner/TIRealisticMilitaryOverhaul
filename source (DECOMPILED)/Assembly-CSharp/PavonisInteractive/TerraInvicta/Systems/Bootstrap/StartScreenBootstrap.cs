using System;
using System.Threading.Tasks;
using Unity.Entities;
using UnityEngine;
using UnityEngine.SceneManagement;
using Zenject;

namespace PavonisInteractive.TerraInvicta.Systems.Bootstrap
{
	// Token: 0x020009B2 RID: 2482
	public class StartScreenBootstrap : IInitializable
	{
		// Token: 0x06005D60 RID: 23904 RVA: 0x002BF2A0 File Offset: 0x002BD4A0
		public void Initialize()
		{
			foreach (ScriptBehaviourManager scriptBehaviourManager in World.Active.BehaviourManagers)
			{
				ComponentSystemBase componentSystemBase = scriptBehaviourManager as ComponentSystemBase;
				if (componentSystemBase != null)
				{
					componentSystemBase.Enabled = false;
				}
			}
		}

		// Token: 0x06005D61 RID: 23905 RVA: 0x002BF2FC File Offset: 0x002BD4FC
		public async void LoadSolarSystemScene(string savefile)
		{
			if (!string.IsNullOrEmpty(savefile))
			{
				AsyncOperation asyncOperation = this.sceneLoader.LoadSceneAsync("SolarSystemScene", LoadSceneMode.Single, delegate(DiContainer container)
				{
					container.BindInstance<string>(savefile).WhenInjectedInto<SolarSystemBootstrap>();
				});
				await this.HandleLoadingScreen(asyncOperation);
				return;
			}
			throw new Exception("No savefile provided to load gamestates from");
		}

		// Token: 0x06005D62 RID: 23906 RVA: 0x002BF340 File Offset: 0x002BD540
		public async void LoadSolarSystemScene(string[] templates)
		{
			if (templates.IsNotNullOrEmpty())
			{
				AsyncOperation asyncOperation = this.sceneLoader.LoadSceneAsync("SolarSystemScene", LoadSceneMode.Additive, delegate(DiContainer container)
				{
					container.BindInstance<string[]>(templates).WhenInjectedInto<SolarSystemBootstrap>();
				});
				await this.HandleLoadingScreen(asyncOperation);
				return;
			}
			throw new Exception("No templates provided to load gamestates from");
		}

		// Token: 0x06005D63 RID: 23907 RVA: 0x002BF384 File Offset: 0x002BD584
		private async Task HandleLoadingScreen(AsyncOperation sceneLoad)
		{
			while (!sceneLoad.isDone)
			{
				await Task.Delay(100);
			}
		}

		// Token: 0x04004285 RID: 17029
		[global::Zenject.Inject]
		private ZenjectSceneLoader sceneLoader;
	}
}
