using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using UnityEngine;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace Unity.Profiling.LowLevel.Unsafe
{
	// Token: 0x02000048 RID: 72
	[UsedByNativeCode]
	[NativeHeader("Runtime/Profiler/ScriptBindings/ProfilerMarker.bindings.h")]
	public static class ProfilerUnsafeUtility
	{
		// Token: 0x06000105 RID: 261
		[ThreadSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern ushort GetCategoryByName(string name);

		// Token: 0x06000106 RID: 262
		[ThreadSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal unsafe static extern ushort GetCategoryByName__Unmanaged(byte* name, int nameLen);

		// Token: 0x06000107 RID: 263 RVA: 0x00002F50 File Offset: 0x00001150
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe static ushort GetCategoryByName(char* name, int nameLen)
		{
			return ProfilerUnsafeUtility.GetCategoryByName_Unsafe(name, nameLen);
		}

		// Token: 0x06000108 RID: 264
		[ThreadSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private unsafe static extern ushort GetCategoryByName_Unsafe(char* name, int nameLen);

		// Token: 0x06000109 RID: 265 RVA: 0x00002F6C File Offset: 0x0000116C
		[ThreadSafe]
		public static ProfilerCategoryDescription GetCategoryDescription(ushort categoryId)
		{
			ProfilerCategoryDescription profilerCategoryDescription;
			ProfilerUnsafeUtility.GetCategoryDescription_Injected(categoryId, out profilerCategoryDescription);
			return profilerCategoryDescription;
		}

		// Token: 0x0600010A RID: 266
		[ThreadSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern IntPtr CreateMarker(string name, ushort categoryId, MarkerFlags flags, int metadataCount);

		// Token: 0x0600010B RID: 267
		[ThreadSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal unsafe static extern IntPtr CreateMarker__Unmanaged(byte* name, int nameLen, ushort categoryId, MarkerFlags flags, int metadataCount);

		// Token: 0x0600010C RID: 268 RVA: 0x00002F84 File Offset: 0x00001184
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe static IntPtr CreateMarker(char* name, int nameLen, ushort categoryId, MarkerFlags flags, int metadataCount)
		{
			return ProfilerUnsafeUtility.CreateMarker_Unsafe(name, nameLen, categoryId, flags, metadataCount);
		}

		// Token: 0x0600010D RID: 269
		[ThreadSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private unsafe static extern IntPtr CreateMarker_Unsafe(char* name, int nameLen, ushort categoryId, MarkerFlags flags, int metadataCount);

		// Token: 0x0600010E RID: 270
		[ThreadSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern void SetMarkerMetadata(IntPtr markerPtr, int index, string name, byte type, byte unit);

		// Token: 0x0600010F RID: 271
		[ThreadSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal unsafe static extern void SetMarkerMetadata__Unmanaged(IntPtr markerPtr, int index, byte* name, int nameLen, byte type, byte unit);

		// Token: 0x06000110 RID: 272 RVA: 0x00002FA1 File Offset: 0x000011A1
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe static void SetMarkerMetadata(IntPtr markerPtr, int index, char* name, int nameLen, byte type, byte unit)
		{
			ProfilerUnsafeUtility.SetMarkerMetadata_Unsafe(markerPtr, index, name, nameLen, type, unit);
		}

		// Token: 0x06000111 RID: 273
		[ThreadSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private unsafe static extern void SetMarkerMetadata_Unsafe(IntPtr markerPtr, int index, char* name, int nameLen, byte type, byte unit);

		// Token: 0x06000112 RID: 274
		[ThreadSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern void BeginSample(IntPtr markerPtr);

		// Token: 0x06000113 RID: 275
		[ThreadSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public unsafe static extern void BeginSampleWithMetadata(IntPtr markerPtr, int metadataCount, void* metadata);

		// Token: 0x06000114 RID: 276
		[ThreadSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern void EndSample(IntPtr markerPtr);

		// Token: 0x06000115 RID: 277
		[ThreadSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public unsafe static extern void SingleSampleWithMetadata(IntPtr markerPtr, int metadataCount, void* metadata);

		// Token: 0x06000116 RID: 278
		[ThreadSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public unsafe static extern void* CreateCounterValue(out IntPtr counterPtr, string name, ushort categoryId, MarkerFlags flags, byte dataType, byte dataUnit, int dataSize, ProfilerCounterOptions counterOptions);

		// Token: 0x06000117 RID: 279
		[ThreadSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal unsafe static extern void* CreateCounterValue__Unmanaged(out IntPtr counterPtr, byte* name, int nameLen, ushort categoryId, MarkerFlags flags, byte dataType, byte dataUnit, int dataSize, ProfilerCounterOptions counterOptions);

		// Token: 0x06000118 RID: 280 RVA: 0x00002FB4 File Offset: 0x000011B4
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe static void* CreateCounterValue(out IntPtr counterPtr, char* name, int nameLen, ushort categoryId, MarkerFlags flags, byte dataType, byte dataUnit, int dataSize, ProfilerCounterOptions counterOptions)
		{
			return ProfilerUnsafeUtility.CreateCounterValue_Unsafe(out counterPtr, name, nameLen, categoryId, flags, dataType, dataUnit, dataSize, counterOptions);
		}

		// Token: 0x06000119 RID: 281
		[ThreadSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private unsafe static extern void* CreateCounterValue_Unsafe(out IntPtr counterPtr, char* name, int nameLen, ushort categoryId, MarkerFlags flags, byte dataType, byte dataUnit, int dataSize, ProfilerCounterOptions counterOptions);

		// Token: 0x0600011A RID: 282
		[ThreadSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public unsafe static extern void FlushCounterValue(void* counterValuePtr);

		// Token: 0x0600011B RID: 283 RVA: 0x00002FDC File Offset: 0x000011DC
		internal unsafe static string Utf8ToString(byte* chars, int charsLen)
		{
			bool flag = chars == null;
			string text;
			if (flag)
			{
				text = null;
			}
			else
			{
				byte[] array = new byte[charsLen];
				Marshal.Copy((IntPtr)((void*)chars), array, 0, charsLen);
				text = Encoding.UTF8.GetString(array, 0, charsLen);
			}
			return text;
		}

		// Token: 0x0600011C RID: 284
		[ThreadSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern uint CreateFlow(ushort categoryId);

		// Token: 0x0600011D RID: 285
		[ThreadSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern void FlowEvent(uint flowId, ProfilerFlowEventType flowEventType);

		// Token: 0x0600011E RID: 286
		[ThreadSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern void Internal_BeginWithObject(IntPtr markerPtr, global::UnityEngine.Object contextUnityObject);

		// Token: 0x0600011F RID: 287
		[NativeConditional("ENABLE_PROFILER")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern string Internal_GetName(IntPtr markerPtr);

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x06000120 RID: 288
		public static extern long Timestamp
		{
			[ThreadSafe]
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x06000121 RID: 289 RVA: 0x00003020 File Offset: 0x00001220
		public static ProfilerUnsafeUtility.TimestampConversionRatio TimestampToNanosecondsConversionRatio
		{
			[ThreadSafe]
			get
			{
				ProfilerUnsafeUtility.TimestampConversionRatio timestampConversionRatio;
				ProfilerUnsafeUtility.get_TimestampToNanosecondsConversionRatio_Injected(out timestampConversionRatio);
				return timestampConversionRatio;
			}
		}

		// Token: 0x06000122 RID: 290
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void GetCategoryDescription_Injected(ushort categoryId, out ProfilerCategoryDescription ret);

		// Token: 0x06000123 RID: 291
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void get_TimestampToNanosecondsConversionRatio_Injected(out ProfilerUnsafeUtility.TimestampConversionRatio ret);

		// Token: 0x04000128 RID: 296
		public const ushort CategoryRender = 0;

		// Token: 0x04000129 RID: 297
		public const ushort CategoryScripts = 1;

		// Token: 0x0400012A RID: 298
		public const ushort CategoryGUI = 4;

		// Token: 0x0400012B RID: 299
		public const ushort CategoryPhysics = 5;

		// Token: 0x0400012C RID: 300
		public const ushort CategoryAnimation = 6;

		// Token: 0x0400012D RID: 301
		public const ushort CategoryAi = 7;

		// Token: 0x0400012E RID: 302
		public const ushort CategoryAudio = 8;

		// Token: 0x0400012F RID: 303
		public const ushort CategoryVideo = 11;

		// Token: 0x04000130 RID: 304
		public const ushort CategoryParticles = 12;

		// Token: 0x04000131 RID: 305
		public const ushort CategoryLighting = 13;

		// Token: 0x04000132 RID: 306
		[Obsolete("CategoryLightning has been renamed. Use CategoryLighting instead (UnityUpgradable) -> CategoryLighting", false)]
		public const ushort CategoryLightning = 13;

		// Token: 0x04000133 RID: 307
		public const ushort CategoryNetwork = 14;

		// Token: 0x04000134 RID: 308
		public const ushort CategoryLoading = 15;

		// Token: 0x04000135 RID: 309
		public const ushort CategoryOther = 16;

		// Token: 0x04000136 RID: 310
		public const ushort CategoryVr = 22;

		// Token: 0x04000137 RID: 311
		public const ushort CategoryAllocation = 23;

		// Token: 0x04000138 RID: 312
		public const ushort CategoryInternal = 24;

		// Token: 0x04000139 RID: 313
		public const ushort CategoryInput = 30;

		// Token: 0x0400013A RID: 314
		public const ushort CategoryVirtualTexturing = 31;

		// Token: 0x0400013B RID: 315
		internal const ushort CategoryAny = 65535;

		// Token: 0x02000049 RID: 73
		public struct TimestampConversionRatio
		{
			// Token: 0x0400013C RID: 316
			public long Numerator;

			// Token: 0x0400013D RID: 317
			public long Denominator;
		}
	}
}
