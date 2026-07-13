using System;

namespace Unity.Profiling
{
	// Token: 0x02000041 RID: 65
	internal sealed class ProfilerRecorderDebugView
	{
		// Token: 0x060000EC RID: 236 RVA: 0x00002D9F File Offset: 0x00000F9F
		public ProfilerRecorderDebugView(ProfilerRecorder r)
		{
			this.m_Recorder = r;
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x060000ED RID: 237 RVA: 0x00002DB0 File Offset: 0x00000FB0
		public ProfilerRecorderSample[] Items
		{
			get
			{
				return this.m_Recorder.ToArray();
			}
		}

		// Token: 0x04000103 RID: 259
		private ProfilerRecorder m_Recorder;
	}
}
