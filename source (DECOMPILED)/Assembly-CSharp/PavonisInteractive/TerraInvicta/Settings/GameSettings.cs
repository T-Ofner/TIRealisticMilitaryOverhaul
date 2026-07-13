using System;
using UnityEngine;
using Zenject;

namespace PavonisInteractive.TerraInvicta.Settings
{
	// Token: 0x02000958 RID: 2392
	[CreateAssetMenu(fileName = "GameSettings", menuName = "Installers/GameSettings")]
	public class GameSettings : ScriptableObjectInstaller<GameSettings>
	{
		// Token: 0x06005B15 RID: 23317 RVA: 0x002B3C11 File Offset: 0x002B1E11
		public override void InstallBindings()
		{
			base.Container.BindInstance<CameraConfig>(this.cameraConfig);
		}

		// Token: 0x040040FC RID: 16636
		public CameraConfig cameraConfig;
	}
}
