using System;
using Zenject;

namespace PavonisInteractive.TerraInvicta.Systems.Bootstrap
{
	// Token: 0x020009B3 RID: 2483
	public class StartScreenInstaller : MonoInstaller<StartScreenInstaller>
	{
		// Token: 0x17001006 RID: 4102
		// (get) Token: 0x06005D65 RID: 23909 RVA: 0x002BF3D1 File Offset: 0x002BD5D1
		// (set) Token: 0x06005D66 RID: 23910 RVA: 0x002BF3D8 File Offset: 0x002BD5D8
		public static DiContainer container { get; private set; }

		// Token: 0x06005D67 RID: 23911 RVA: 0x002BF3E0 File Offset: 0x002BD5E0
		public override void InstallBindings()
		{
			Log.Debug("StartScreen Install Bindings", Array.Empty<object>());
			StartScreenInstaller.container = base.Container;
			base.Container.BindInterfacesAndSelfTo<StartScreenBootstrap>().AsSingle();
			base.Container.BindExecutionOrder<StartScreenBootstrap>(-1000);
			base.Container.Bind<SceneManager>().AsSingle().NonLazy();
		}
	}
}
