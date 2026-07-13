using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x0200010D RID: 269
	[NativeHeader("Runtime/Graphics/CustomRenderTextureManager.h")]
	public static class CustomRenderTextureManager
	{
		// Token: 0x1400000C RID: 12
		// (add) Token: 0x0600077B RID: 1915 RVA: 0x0000B7BC File Offset: 0x000099BC
		// (remove) Token: 0x0600077C RID: 1916 RVA: 0x0000B7F0 File Offset: 0x000099F0
		[field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public static event Action<CustomRenderTexture> textureLoaded;

		// Token: 0x0600077D RID: 1917 RVA: 0x0000B823 File Offset: 0x00009A23
		[RequiredByNativeCode]
		private static void InvokeOnTextureLoaded_Internal(CustomRenderTexture source)
		{
			Action<CustomRenderTexture> action = CustomRenderTextureManager.textureLoaded;
			if (action != null)
			{
				action(source);
			}
		}

		// Token: 0x1400000D RID: 13
		// (add) Token: 0x0600077E RID: 1918 RVA: 0x0000B838 File Offset: 0x00009A38
		// (remove) Token: 0x0600077F RID: 1919 RVA: 0x0000B86C File Offset: 0x00009A6C
		[field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public static event Action<CustomRenderTexture> textureUnloaded;

		// Token: 0x06000780 RID: 1920 RVA: 0x0000B89F File Offset: 0x00009A9F
		[RequiredByNativeCode]
		private static void InvokeOnTextureUnloaded_Internal(CustomRenderTexture source)
		{
			Action<CustomRenderTexture> action = CustomRenderTextureManager.textureUnloaded;
			if (action != null)
			{
				action(source);
			}
		}

		// Token: 0x06000781 RID: 1921
		[FreeFunction(Name = "CustomRenderTextureManagerScripting::GetAllCustomRenderTextures", HasExplicitThis = false)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern void GetAllCustomRenderTextures(List<CustomRenderTexture> currentCustomRenderTextures);

		// Token: 0x1400000E RID: 14
		// (add) Token: 0x06000782 RID: 1922 RVA: 0x0000B8B4 File Offset: 0x00009AB4
		// (remove) Token: 0x06000783 RID: 1923 RVA: 0x0000B8E8 File Offset: 0x00009AE8
		[field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public static event Action<CustomRenderTexture, int> updateTriggered;

		// Token: 0x06000784 RID: 1924 RVA: 0x0000B91B File Offset: 0x00009B1B
		internal static void InvokeTriggerUpdate(CustomRenderTexture crt, int updateCount)
		{
			Action<CustomRenderTexture, int> action = CustomRenderTextureManager.updateTriggered;
			if (action != null)
			{
				action(crt, updateCount);
			}
		}

		// Token: 0x1400000F RID: 15
		// (add) Token: 0x06000785 RID: 1925 RVA: 0x0000B930 File Offset: 0x00009B30
		// (remove) Token: 0x06000786 RID: 1926 RVA: 0x0000B964 File Offset: 0x00009B64
		[field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public static event Action<CustomRenderTexture> initializeTriggered;

		// Token: 0x06000787 RID: 1927 RVA: 0x0000B997 File Offset: 0x00009B97
		internal static void InvokeTriggerInitialize(CustomRenderTexture crt)
		{
			Action<CustomRenderTexture> action = CustomRenderTextureManager.initializeTriggered;
			if (action != null)
			{
				action(crt);
			}
		}
	}
}
