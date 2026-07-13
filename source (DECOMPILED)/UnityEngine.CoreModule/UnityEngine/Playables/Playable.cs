using System;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine.Playables
{
	// Token: 0x020003F6 RID: 1014
	[RequiredByNativeCode]
	public struct Playable : IPlayable, IEquatable<Playable>
	{
		// Token: 0x170006AD RID: 1709
		// (get) Token: 0x06002297 RID: 8855 RVA: 0x0003A468 File Offset: 0x00038668
		public static Playable Null
		{
			get
			{
				return Playable.m_NullPlayable;
			}
		}

		// Token: 0x06002298 RID: 8856 RVA: 0x0003A480 File Offset: 0x00038680
		public static Playable Create(PlayableGraph graph, int inputCount = 0)
		{
			Playable playable = new Playable(graph.CreatePlayableHandle());
			playable.SetInputCount(inputCount);
			return playable;
		}

		// Token: 0x06002299 RID: 8857 RVA: 0x0003A4A9 File Offset: 0x000386A9
		[VisibleToOtherModules]
		internal Playable(PlayableHandle handle)
		{
			this.m_Handle = handle;
		}

		// Token: 0x0600229A RID: 8858 RVA: 0x0003A4B4 File Offset: 0x000386B4
		public PlayableHandle GetHandle()
		{
			return this.m_Handle;
		}

		// Token: 0x0600229B RID: 8859 RVA: 0x0003A4CC File Offset: 0x000386CC
		public bool IsPlayableOfType<T>() where T : struct, IPlayable
		{
			return this.GetHandle().IsPlayableOfType<T>();
		}

		// Token: 0x0600229C RID: 8860 RVA: 0x0003A4EC File Offset: 0x000386EC
		public Type GetPlayableType()
		{
			return this.GetHandle().GetPlayableType();
		}

		// Token: 0x0600229D RID: 8861 RVA: 0x0003A50C File Offset: 0x0003870C
		public bool Equals(Playable other)
		{
			return this.GetHandle() == other.GetHandle();
		}

		// Token: 0x04000CE8 RID: 3304
		private PlayableHandle m_Handle;

		// Token: 0x04000CE9 RID: 3305
		private static readonly Playable m_NullPlayable = new Playable(PlayableHandle.Null);
	}
}
