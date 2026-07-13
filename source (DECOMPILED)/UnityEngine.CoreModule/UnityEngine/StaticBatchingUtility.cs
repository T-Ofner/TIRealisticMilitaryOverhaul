using System;
using Unity.Profiling;

namespace UnityEngine
{
	// Token: 0x0200021D RID: 541
	public sealed class StaticBatchingUtility
	{
		// Token: 0x060016E9 RID: 5865 RVA: 0x00025614 File Offset: 0x00023814
		public static void Combine(GameObject staticBatchRoot)
		{
			using (StaticBatchingUtility.s_CombineMarker.Auto())
			{
				InternalStaticBatchingUtility.CombineRoot(staticBatchRoot, null);
			}
		}

		// Token: 0x060016EA RID: 5866 RVA: 0x00025658 File Offset: 0x00023858
		public static void Combine(GameObject[] gos, GameObject staticBatchRoot)
		{
			using (StaticBatchingUtility.s_CombineMarker.Auto())
			{
				InternalStaticBatchingUtility.CombineGameObjects(gos, staticBatchRoot, false, null);
			}
		}

		// Token: 0x040007AC RID: 1964
		internal static ProfilerMarker s_CombineMarker = new ProfilerMarker("StaticBatching.Combine");

		// Token: 0x040007AD RID: 1965
		internal static ProfilerMarker s_SortMarker = new ProfilerMarker("StaticBatching.SortObjects");

		// Token: 0x040007AE RID: 1966
		internal static ProfilerMarker s_MakeBatchMarker = new ProfilerMarker("StaticBatching.MakeBatch");
	}
}
