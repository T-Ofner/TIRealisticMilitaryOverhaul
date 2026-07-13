using System;
using PavonisInteractive.TerraInvicta.Entities;
using PavonisInteractive.TerraInvicta.Tasks;
using Zenject;

namespace PavonisInteractive.TerraInvicta.Installers
{
	// Token: 0x02000955 RID: 2389
	internal sealed class PlayerInstaller : MonoInstaller<PlayerInstaller>
	{
		// Token: 0x06005AC9 RID: 23241 RVA: 0x002B3310 File Offset: 0x002B1510
		[Inject]
		public void Construct(TIPlayerState playerState, Council.Factory councilFactory)
		{
			this.playerState = playerState;
			this.councilFactory = councilFactory;
		}

		// Token: 0x06005ACA RID: 23242 RVA: 0x002B3320 File Offset: 0x002B1520
		public override void InstallBindings()
		{
			base.Container.ShouldCheckForInstallWarning = false;
			TIFactionState faction = this.playerState.faction;
			Player component = base.GetComponent<Player>();
			base.Container.BindInterfacesAndSelfTo<Player>().FromInstance(component).AsSingle();
			base.Container.BindInstance<TIPlayerState>(this.playerState).AsSingle();
			base.Container.BindInstance<TIFactionState>(faction).AsSingle();
			base.Container.BindInstance<Council>(this.councilFactory.Create(faction));
			base.Container.Bind<IProjectSelectionStrategy>().To<StratProjectSelector>().AsSingle();
			base.Container.Bind<ITechSelectionStrategy>().To<StratTechSelector>().AsSingle();
			base.Container.Bind<ICalledAllyResponseSelectionStrategy>().To<StratCalledAllyResponseSelector>().AsSingle();
			base.Container.Bind<IPolicyResponseSelectionStrategy>().To<StratPolicyResponseSelector>().AsSingle();
			bool isAI = this.playerState.isAI;
		}

		// Token: 0x040040F2 RID: 16626
		private TIPlayerState playerState;

		// Token: 0x040040F3 RID: 16627
		private Council.Factory councilFactory;
	}
}
