using System;
using UnityEngine.Bindings;

namespace UnityEngine
{
	// Token: 0x02000119 RID: 281
	[NativeHeader("Runtime/GfxDevice/FrameTiming.h")]
	public struct FrameTiming
	{
		// Token: 0x04000370 RID: 880
		[NativeName("m_CPUTimePresentCalled")]
		public ulong cpuTimePresentCalled;

		// Token: 0x04000371 RID: 881
		[NativeName("m_CPUFrameTime")]
		public double cpuFrameTime;

		// Token: 0x04000372 RID: 882
		[NativeName("m_CPUTimeFrameComplete")]
		public ulong cpuTimeFrameComplete;

		// Token: 0x04000373 RID: 883
		[NativeName("m_GPUFrameTime")]
		public double gpuFrameTime;

		// Token: 0x04000374 RID: 884
		[NativeName("m_HeightScale")]
		public float heightScale;

		// Token: 0x04000375 RID: 885
		[NativeName("m_WidthScale")]
		public float widthScale;

		// Token: 0x04000376 RID: 886
		[NativeName("m_SyncInterval")]
		public uint syncInterval;
	}
}
