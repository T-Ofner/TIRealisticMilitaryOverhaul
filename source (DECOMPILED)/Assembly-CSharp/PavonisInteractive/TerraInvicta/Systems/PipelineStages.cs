using System;
using Unity.Entities;
using UnityEngine.PlayerLoop;

namespace PavonisInteractive.TerraInvicta.Systems
{
	// Token: 0x02000990 RID: 2448
	public static class PipelineStages
	{
		// Token: 0x02001314 RID: 4884
		public class InputHandleStage
		{
		}

		// Token: 0x02001315 RID: 4885
		[UpdateAfter(typeof(PipelineStages.InputHandleStage))]
		public class InputProcessStage
		{
		}

		// Token: 0x02001316 RID: 4886
		[UpdateAfter(typeof(PipelineStages.InputProcessStage))]
		public class SimulationStage
		{
		}

		// Token: 0x02001317 RID: 4887
		[UpdateAfter(typeof(PipelineStages.SimulationStage))]
		public class RenderStage
		{
		}

		// Token: 0x02001318 RID: 4888
		[UpdateAfter(typeof(PipelineStages.RenderStage))]
		[UpdateBefore(typeof(Update))]
		public class FinalizationStage
		{
		}

		// Token: 0x02001319 RID: 4889
		[UpdateAfter(typeof(PostLateUpdate))]
		public class EndFrameStage
		{
		}
	}
}
