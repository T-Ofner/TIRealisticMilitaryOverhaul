using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;

namespace UnityEngine
{
	// Token: 0x02000196 RID: 406
	[NativeConditional("HOT_RELOAD_AVAILABLE")]
	[NativeType(Header = "Runtime/Export/HotReload/HotReload.bindings.h")]
	internal static class HotReloadDeserializer
	{
		// Token: 0x060011A1 RID: 4513
		[FreeFunction("HotReload::Prepare")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern void PrepareHotReload();

		// Token: 0x060011A2 RID: 4514
		[FreeFunction("HotReload::Finish")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern void FinishHotReload(Type[] typesToReset);

		// Token: 0x060011A3 RID: 4515
		[NativeThrows]
		[FreeFunction("HotReload::CreateEmptyAsset")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern Object CreateEmptyAsset(Type type);

		// Token: 0x060011A4 RID: 4516
		[FreeFunction("HotReload::DeserializeAsset")]
		[NativeThrows]
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern void DeserializeAsset(Object asset, byte[] data);

		// Token: 0x060011A5 RID: 4517
		[NativeThrows]
		[FreeFunction("HotReload::RemapInstanceIds")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void RemapInstanceIds(Object editorAsset, int[] editorToPlayerInstanceIdMapKeys, int[] editorToPlayerInstanceIdMapValues);

		// Token: 0x060011A6 RID: 4518 RVA: 0x00018CA7 File Offset: 0x00016EA7
		internal static void RemapInstanceIds(Object editorAsset, Dictionary<int, int> editorToPlayerInstanceIdMap)
		{
			HotReloadDeserializer.RemapInstanceIds(editorAsset, editorToPlayerInstanceIdMap.Keys.ToArray<int>(), editorToPlayerInstanceIdMap.Values.ToArray<int>());
		}

		// Token: 0x060011A7 RID: 4519
		[FreeFunction("HotReload::FinalizeAssetCreation")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern void FinalizeAssetCreation(Object asset);

		// Token: 0x060011A8 RID: 4520
		[FreeFunction("HotReload::GetDependencies")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern Object[] GetDependencies(Object asset);

		// Token: 0x060011A9 RID: 4521
		[FreeFunction("HotReload::GetNullDependencies")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern int[] GetNullDependencies(Object asset);
	}
}
