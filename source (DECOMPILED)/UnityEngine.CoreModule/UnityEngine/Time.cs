using System;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;

namespace UnityEngine
{
	// Token: 0x0200022D RID: 557
	[NativeHeader("Runtime/Input/TimeManager.h")]
	[StaticAccessor("GetTimeManager()", StaticAccessorType.Dot)]
	public class Time
	{
		// Token: 0x170004BA RID: 1210
		// (get) Token: 0x060017CF RID: 6095
		[NativeProperty("CurTime")]
		public static extern float time
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x170004BB RID: 1211
		// (get) Token: 0x060017D0 RID: 6096
		[NativeProperty("CurTime")]
		public static extern double timeAsDouble
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x170004BC RID: 1212
		// (get) Token: 0x060017D1 RID: 6097
		[NativeProperty("TimeSinceSceneLoad")]
		public static extern float timeSinceLevelLoad
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x170004BD RID: 1213
		// (get) Token: 0x060017D2 RID: 6098
		[NativeProperty("TimeSinceSceneLoad")]
		public static extern double timeSinceLevelLoadAsDouble
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x170004BE RID: 1214
		// (get) Token: 0x060017D3 RID: 6099
		public static extern float deltaTime
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x170004BF RID: 1215
		// (get) Token: 0x060017D4 RID: 6100
		public static extern float fixedTime
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x170004C0 RID: 1216
		// (get) Token: 0x060017D5 RID: 6101
		[NativeProperty("FixedTime")]
		public static extern double fixedTimeAsDouble
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x170004C1 RID: 1217
		// (get) Token: 0x060017D6 RID: 6102
		public static extern float unscaledTime
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x170004C2 RID: 1218
		// (get) Token: 0x060017D7 RID: 6103
		[NativeProperty("UnscaledTime")]
		public static extern double unscaledTimeAsDouble
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x170004C3 RID: 1219
		// (get) Token: 0x060017D8 RID: 6104
		public static extern float fixedUnscaledTime
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x170004C4 RID: 1220
		// (get) Token: 0x060017D9 RID: 6105
		[NativeProperty("FixedUnscaledTime")]
		public static extern double fixedUnscaledTimeAsDouble
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x170004C5 RID: 1221
		// (get) Token: 0x060017DA RID: 6106
		public static extern float unscaledDeltaTime
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x170004C6 RID: 1222
		// (get) Token: 0x060017DB RID: 6107
		public static extern float fixedUnscaledDeltaTime
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x170004C7 RID: 1223
		// (get) Token: 0x060017DC RID: 6108
		// (set) Token: 0x060017DD RID: 6109
		public static extern float fixedDeltaTime
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x170004C8 RID: 1224
		// (get) Token: 0x060017DE RID: 6110
		// (set) Token: 0x060017DF RID: 6111
		public static extern float maximumDeltaTime
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x170004C9 RID: 1225
		// (get) Token: 0x060017E0 RID: 6112
		public static extern float smoothDeltaTime
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x170004CA RID: 1226
		// (get) Token: 0x060017E1 RID: 6113
		// (set) Token: 0x060017E2 RID: 6114
		public static extern float maximumParticleDeltaTime
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x170004CB RID: 1227
		// (get) Token: 0x060017E3 RID: 6115
		// (set) Token: 0x060017E4 RID: 6116
		public static extern float timeScale
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x170004CC RID: 1228
		// (get) Token: 0x060017E5 RID: 6117
		public static extern int frameCount
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x170004CD RID: 1229
		// (get) Token: 0x060017E6 RID: 6118
		[NativeProperty("RenderFrameCount")]
		public static extern int renderedFrameCount
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x170004CE RID: 1230
		// (get) Token: 0x060017E7 RID: 6119
		[NativeProperty("Realtime")]
		public static extern float realtimeSinceStartup
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x170004CF RID: 1231
		// (get) Token: 0x060017E8 RID: 6120
		[NativeProperty("Realtime")]
		public static extern double realtimeSinceStartupAsDouble
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x170004D0 RID: 1232
		// (get) Token: 0x060017E9 RID: 6121
		// (set) Token: 0x060017EA RID: 6122
		public static extern float captureDeltaTime
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x170004D1 RID: 1233
		// (get) Token: 0x060017EB RID: 6123 RVA: 0x00026B9C File Offset: 0x00024D9C
		// (set) Token: 0x060017EC RID: 6124 RVA: 0x00026BCE File Offset: 0x00024DCE
		public static int captureFramerate
		{
			get
			{
				return (Time.captureDeltaTime == 0f) ? 0 : ((int)Mathf.Round(1f / Time.captureDeltaTime));
			}
			set
			{
				Time.captureDeltaTime = ((value == 0) ? 0f : (1f / (float)value));
			}
		}

		// Token: 0x170004D2 RID: 1234
		// (get) Token: 0x060017ED RID: 6125
		public static extern bool inFixedTimeStep
		{
			[NativeName("IsUsingFixedTimeStep")]
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}
	}
}
