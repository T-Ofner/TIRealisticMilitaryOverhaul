using System;
using Zenject;

namespace PavonisInteractive.TerraInvicta.Systems.Bootstrap
{
	// Token: 0x020009B1 RID: 2481
	public class SolarSystemInstaller : MonoInstaller<SolarSystemInstaller>
	{
		// Token: 0x06005D5E RID: 23902 RVA: 0x002BF214 File Offset: 0x002BD414
		public override void InstallBindings()
		{
			SolarSystemInstaller.container = base.Container;
			base.Container.BindInterfacesAndSelfTo<SolarSystemBootstrap>().AsSingle();
			base.Container.BindExecutionOrder<SolarSystemBootstrap>(-1000);
			base.Container.BindInterfacesAndSelfTo<EntityHelper>().AsSingle().NonLazy();
			base.Container.BindExecutionOrder<EntityHelper>(-1001);
			base.Container.Bind<SceneManager>().AsSingle().NonLazy();
			base.Container.Bind<AssetLoader>().AsSingle();
		}

		// Token: 0x04004284 RID: 17028
		public static DiContainer container;
	}
}
