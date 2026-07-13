using System;
using System.Threading.Tasks;
using PavonisInteractive.TerraInvicta.Systems.GameTime;
using Unity.Entities;
using UnityEngine;
using UnityEngine.SceneManagement;
using Zenject;

namespace PavonisInteractive.TerraInvicta.Systems.Bootstrap
{
	// Token: 0x020009AF RID: 2479
	public class SceneManager
	{
		// Token: 0x17001003 RID: 4099
		// (get) Token: 0x06005D50 RID: 23888 RVA: 0x002BEF40 File Offset: 0x002BD140
		public string activeSceneName
		{
			get
			{
				return SceneManager.GetActiveScene().name;
			}
		}

		// Token: 0x17001004 RID: 4100
		// (get) Token: 0x06005D51 RID: 23889 RVA: 0x002BEF5A File Offset: 0x002BD15A
		public bool onStartScreen
		{
			get
			{
				return this.activeSceneName == "StartScreenScene";
			}
		}

		// Token: 0x17001005 RID: 4101
		// (get) Token: 0x06005D52 RID: 23890 RVA: 0x002BEF6C File Offset: 0x002BD16C
		public bool onSolarSystem
		{
			get
			{
				return this.activeSceneName == "SolarSystemScene";
			}
		}

		// Token: 0x06005D53 RID: 23891 RVA: 0x002BEF7E File Offset: 0x002BD17E
		public SceneManager()
		{
			SceneManager.self = this;
		}

		// Token: 0x06005D54 RID: 23892 RVA: 0x002BEF8C File Offset: 0x002BD18C
		public async void LoadScene(string name)
		{
			World.Active.GetExistingManager<GameTimeManager>().UnBlock();
			AsyncOperation asyncOperation = this.sceneLoader.LoadSceneAsync(name, LoadSceneMode.Single);
			await this.HandleLoadingScreen(asyncOperation);
		}

		// Token: 0x06005D55 RID: 23893 RVA: 0x002BEFD0 File Offset: 0x002BD1D0
		public async void LoadScene(string name, Action<DiContainer> inject)
		{
			World.Active.GetExistingManager<GameTimeManager>().UnBlock();
			AsyncOperation asyncOperation = this.sceneLoader.LoadSceneAsync(name, LoadSceneMode.Single, inject);
			await this.HandleLoadingScreen(asyncOperation);
		}

		// Token: 0x06005D56 RID: 23894 RVA: 0x002BF01C File Offset: 0x002BD21C
		private async Task HandleLoadingScreen(AsyncOperation sceneLoad)
		{
			while (!sceneLoad.isDone)
			{
				await Task.Delay(100);
			}
		}

		// Token: 0x0400427D RID: 17021
		public static SceneManager self;

		// Token: 0x0400427E RID: 17022
		[global::Zenject.Inject]
		private ZenjectSceneLoader sceneLoader;
	}
}
