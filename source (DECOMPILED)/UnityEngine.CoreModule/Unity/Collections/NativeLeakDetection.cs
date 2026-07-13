using System;
using UnityEngine;

namespace Unity.Collections
{
	// Token: 0x0200007E RID: 126
	public static class NativeLeakDetection
	{
		// Token: 0x060001FF RID: 511 RVA: 0x00003ED9 File Offset: 0x000020D9
		[RuntimeInitializeOnLoadMethod]
		private static void Initialize()
		{
			NativeLeakDetection.s_NativeLeakDetectionMode = 1;
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x06000200 RID: 512 RVA: 0x00003EE4 File Offset: 0x000020E4
		// (set) Token: 0x06000201 RID: 513 RVA: 0x00003F10 File Offset: 0x00002110
		public static NativeLeakDetectionMode Mode
		{
			get
			{
				bool flag = NativeLeakDetection.s_NativeLeakDetectionMode == 0;
				if (flag)
				{
					NativeLeakDetection.Initialize();
				}
				return (NativeLeakDetectionMode)NativeLeakDetection.s_NativeLeakDetectionMode;
			}
			set
			{
				bool flag = NativeLeakDetection.s_NativeLeakDetectionMode != (int)value;
				if (flag)
				{
					NativeLeakDetection.s_NativeLeakDetectionMode = (int)value;
				}
			}
		}

		// Token: 0x040001CF RID: 463
		private static int s_NativeLeakDetectionMode;

		// Token: 0x040001D0 RID: 464
		private const string kNativeLeakDetectionModePrefsString = "Unity.Colletions.NativeLeakDetection.Mode";
	}
}
