using System;
using System.Runtime.CompilerServices;
using JetBrains.Annotations;
using Unity.Profiling.LowLevel;
using Unity.Profiling.LowLevel.Unsafe;

namespace Unity.Profiling
{
	// Token: 0x0200003A RID: 58
	internal struct ProfilerMarkerWithStringData
	{
		// Token: 0x060000A8 RID: 168 RVA: 0x00002730 File Offset: 0x00000930
		public static ProfilerMarkerWithStringData Create(string name, string parameterName)
		{
			IntPtr intPtr = ProfilerUnsafeUtility.CreateMarker(name, 16, MarkerFlags.Default, 1);
			ProfilerUnsafeUtility.SetMarkerMetadata(intPtr, 0, parameterName, 9, 0);
			return new ProfilerMarkerWithStringData
			{
				_marker = intPtr
			};
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x0000276C File Offset: 0x0000096C
		[Pure]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public ProfilerMarkerWithStringData.AutoScope Auto(bool enabled, Func<string> parameterValue)
		{
			ProfilerMarkerWithStringData.AutoScope autoScope;
			if (enabled)
			{
				autoScope = this.Auto(parameterValue());
			}
			else
			{
				autoScope = new ProfilerMarkerWithStringData.AutoScope(IntPtr.Zero);
			}
			return autoScope;
		}

		// Token: 0x060000AA RID: 170 RVA: 0x000027A0 File Offset: 0x000009A0
		[Pure]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe ProfilerMarkerWithStringData.AutoScope Auto(string value)
		{
			bool flag = value == null;
			if (flag)
			{
				throw new ArgumentNullException("value");
			}
			fixed (string text = value)
			{
				char* ptr = text;
				if (ptr != null)
				{
					ptr += RuntimeHelpers.OffsetToStringData / 2;
				}
				ProfilerMarkerData profilerMarkerData = new ProfilerMarkerData
				{
					Type = 9,
					Size = (uint)(value.Length * 2 + 2)
				};
				profilerMarkerData.Ptr = (void*)ptr;
				ProfilerUnsafeUtility.BeginSampleWithMetadata(this._marker, 1, (void*)(&profilerMarkerData));
			}
			return new ProfilerMarkerWithStringData.AutoScope(this._marker);
		}

		// Token: 0x040000EC RID: 236
		private const MethodImplOptions AggressiveInlining = MethodImplOptions.AggressiveInlining;

		// Token: 0x040000ED RID: 237
		private IntPtr _marker;

		// Token: 0x0200003B RID: 59
		public struct AutoScope : IDisposable
		{
			// Token: 0x060000AB RID: 171 RVA: 0x00002826 File Offset: 0x00000A26
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal AutoScope(IntPtr marker)
			{
				this._marker = marker;
			}

			// Token: 0x060000AC RID: 172 RVA: 0x00002830 File Offset: 0x00000A30
			[Pure]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public void Dispose()
			{
				bool flag = this._marker != IntPtr.Zero;
				if (flag)
				{
					ProfilerUnsafeUtility.EndSample(this._marker);
				}
			}

			// Token: 0x040000EE RID: 238
			private IntPtr _marker;
		}
	}
}
