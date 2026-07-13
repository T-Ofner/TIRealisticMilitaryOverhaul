using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine.U2D
{
	// Token: 0x02000250 RID: 592
	[NativeHeader("Runtime/2D/SpriteAtlas/SpriteAtlas.h")]
	[NativeHeader("Runtime/2D/SpriteAtlas/SpriteAtlasManager.h")]
	[StaticAccessor("GetSpriteAtlasManager()", StaticAccessorType.Dot)]
	public class SpriteAtlasManager
	{
		// Token: 0x14000015 RID: 21
		// (add) Token: 0x0600197B RID: 6523 RVA: 0x00028F74 File Offset: 0x00027174
		// (remove) Token: 0x0600197C RID: 6524 RVA: 0x00028FA8 File Offset: 0x000271A8
		[field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public static event Action<string, Action<SpriteAtlas>> atlasRequested;

		// Token: 0x0600197D RID: 6525 RVA: 0x00028FDC File Offset: 0x000271DC
		[RequiredByNativeCode]
		private static bool RequestAtlas(string tag)
		{
			bool flag = SpriteAtlasManager.atlasRequested != null;
			bool flag2;
			if (flag)
			{
				SpriteAtlasManager.atlasRequested(tag, new Action<SpriteAtlas>(SpriteAtlasManager.Register));
				flag2 = true;
			}
			else
			{
				flag2 = false;
			}
			return flag2;
		}

		// Token: 0x14000016 RID: 22
		// (add) Token: 0x0600197E RID: 6526 RVA: 0x00029018 File Offset: 0x00027218
		// (remove) Token: 0x0600197F RID: 6527 RVA: 0x0002904C File Offset: 0x0002724C
		[field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public static event Action<SpriteAtlas> atlasRegistered;

		// Token: 0x06001980 RID: 6528 RVA: 0x0002907F File Offset: 0x0002727F
		[RequiredByNativeCode]
		private static void PostRegisteredAtlas(SpriteAtlas spriteAtlas)
		{
			Action<SpriteAtlas> action = SpriteAtlasManager.atlasRegistered;
			if (action != null)
			{
				action(spriteAtlas);
			}
		}

		// Token: 0x06001981 RID: 6529
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern void Register(SpriteAtlas spriteAtlas);

		// Token: 0x06001983 RID: 6531 RVA: 0x00029094 File Offset: 0x00027294
		// Note: this type is marked as 'beforefieldinit'.
		static SpriteAtlasManager()
		{
			SpriteAtlasManager.atlasRequested = null;
			SpriteAtlasManager.atlasRegistered = null;
		}
	}
}
