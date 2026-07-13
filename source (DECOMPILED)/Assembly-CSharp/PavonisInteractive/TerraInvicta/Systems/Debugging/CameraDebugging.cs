using System;
using PavonisInteractive.TerraInvicta.Systems.GameTime;
using Unity.Entities;
using Zenject;

namespace PavonisInteractive.TerraInvicta.Systems.Debugging
{
	// Token: 0x020009A5 RID: 2469
	[UpdateInGroup(typeof(PipelineStages.EndFrameStage))]
	public class CameraDebugging : ComponentSystem
	{
		// Token: 0x06005CF9 RID: 23801 RVA: 0x002BD238 File Offset: 0x002BB438
		protected override void OnUpdate()
		{
		}

		// Token: 0x04004240 RID: 16960
		[global::Zenject.Inject]
		private TestSettings.DebugSettings debugSettings;

		// Token: 0x04004241 RID: 16961
		[Unity.Entities.Inject]
		private GameTimeManager gameTimeManager;

		// Token: 0x04004242 RID: 16962
		[Unity.Entities.Inject]
		private EntityManager entityManager;
	}
}
