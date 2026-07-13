using System;
using UnityEngine;
using Zenject;

namespace PavonisInteractive.TerraInvicta.Debugging
{
	// Token: 0x0200090C RID: 2316
	public class TerminalInstaller : Installer<TerminalInstaller>
	{
		// Token: 0x06005869 RID: 22633 RVA: 0x00287334 File Offset: 0x00285534
		public override void InstallBindings()
		{
			base.Container.BindInterfacesAndSelfTo<Terminal>().AsSingle().NonLazy();
			GameObject gameObject = base.Container.InstantiatePrefabResource("Debugging/Terminal");
			base.Container.BindInstance<GameObject>(gameObject).WhenInjectedInto<Terminal>();
			base.Container.BindInterfacesAndSelfTo<TerminalButtonListener>().AsSingle().NonLazy();
			base.Container.Bind<TerminalController>().AsSingle();
			base.Container.Bind<TerminalResourceCommands>().AsSingle().NonLazy();
			base.Container.Bind<TerminalMusicCommands>().AsSingle().NonLazy();
			base.Container.Bind<TerminalTechProjectCommands>().AsSingle().NonLazy();
			base.Container.Bind<TerminalNarrativeEventsCommands>().AsSingle().NonLazy();
			base.Container.Bind<TerminalObjectiveCommands>().AsSingle().NonLazy();
			base.Container.Bind<TerminalCouncilorCommands>().AsSingle().NonLazy();
			base.Container.Bind<TerminalNationCommands>().AsSingle().NonLazy();
			base.Container.Bind<TerminalFleetCommands>().AsSingle().NonLazy();
			base.Container.Bind<TerminalAutopilotCommands>().AsSingle().NonLazy();
			base.Container.Bind<TerminalHistoricalDataCommands>().AsSingle().NonLazy();
		}
	}
}
