using System;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine.Playables
{
	// Token: 0x02000403 RID: 1027
	[RequiredByNativeCode]
	public struct PlayableOutput : IPlayableOutput, IEquatable<PlayableOutput>
	{
		// Token: 0x170006B8 RID: 1720
		// (get) Token: 0x06002396 RID: 9110 RVA: 0x0003B524 File Offset: 0x00039724
		public static PlayableOutput Null
		{
			get
			{
				return PlayableOutput.m_NullPlayableOutput;
			}
		}

		// Token: 0x06002397 RID: 9111 RVA: 0x0003B53B File Offset: 0x0003973B
		[VisibleToOtherModules]
		internal PlayableOutput(PlayableOutputHandle handle)
		{
			this.m_Handle = handle;
		}

		// Token: 0x06002398 RID: 9112 RVA: 0x0003B548 File Offset: 0x00039748
		public PlayableOutputHandle GetHandle()
		{
			return this.m_Handle;
		}

		// Token: 0x06002399 RID: 9113 RVA: 0x0003B560 File Offset: 0x00039760
		public bool IsPlayableOutputOfType<T>() where T : struct, IPlayableOutput
		{
			return this.GetHandle().IsPlayableOutputOfType<T>();
		}

		// Token: 0x0600239A RID: 9114 RVA: 0x0003B580 File Offset: 0x00039780
		public Type GetPlayableOutputType()
		{
			return this.GetHandle().GetPlayableOutputType();
		}

		// Token: 0x0600239B RID: 9115 RVA: 0x0003B5A0 File Offset: 0x000397A0
		public bool Equals(PlayableOutput other)
		{
			return this.GetHandle() == other.GetHandle();
		}

		// Token: 0x04000D06 RID: 3334
		private PlayableOutputHandle m_Handle;

		// Token: 0x04000D07 RID: 3335
		private static readonly PlayableOutput m_NullPlayableOutput = new PlayableOutput(PlayableOutputHandle.Null);
	}
}
