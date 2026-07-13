using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine.Internal;

namespace Unity.Collections
{
	// Token: 0x02000088 RID: 136
	[NativeContainerSupportsMinMaxWriteRestriction]
	[DebuggerTypeProxy(typeof(NativeSliceDebugView<>))]
	[NativeContainer]
	[DebuggerDisplay("Length = {Length}")]
	public struct NativeSlice<T> : IEnumerable<T>, IEnumerable, IEquatable<NativeSlice<T>> where T : struct
	{
		// Token: 0x06000255 RID: 597 RVA: 0x00004B6A File Offset: 0x00002D6A
		public NativeSlice(NativeSlice<T> slice, int start)
		{
			this = new NativeSlice<T>(slice, start, slice.Length - start);
		}

		// Token: 0x06000256 RID: 598 RVA: 0x00004B7F File Offset: 0x00002D7F
		public NativeSlice(NativeSlice<T> slice, int start, int length)
		{
			this.m_Stride = slice.m_Stride;
			this.m_Buffer = slice.m_Buffer + this.m_Stride * start;
			this.m_Length = length;
		}

		// Token: 0x06000257 RID: 599 RVA: 0x00004BAA File Offset: 0x00002DAA
		public NativeSlice(NativeArray<T> array)
		{
			this = new NativeSlice<T>(array, 0, array.Length);
		}

		// Token: 0x06000258 RID: 600 RVA: 0x00004BBD File Offset: 0x00002DBD
		public NativeSlice(NativeArray<T> array, int start)
		{
			this = new NativeSlice<T>(array, start, array.Length - start);
		}

		// Token: 0x06000259 RID: 601 RVA: 0x00004BD4 File Offset: 0x00002DD4
		public static implicit operator NativeSlice<T>(NativeArray<T> array)
		{
			return new NativeSlice<T>(array);
		}

		// Token: 0x0600025A RID: 602 RVA: 0x00004BEC File Offset: 0x00002DEC
		public unsafe NativeSlice(NativeArray<T> array, int start, int length)
		{
			this.m_Stride = UnsafeUtility.SizeOf<T>();
			byte* ptr = (byte*)array.m_Buffer + this.m_Stride * start;
			this.m_Buffer = ptr;
			this.m_Length = length;
		}

		// Token: 0x0600025B RID: 603 RVA: 0x00004C24 File Offset: 0x00002E24
		public NativeSlice<U> SliceConvert<U>() where U : struct
		{
			int num = UnsafeUtility.SizeOf<U>();
			NativeSlice<U> nativeSlice;
			nativeSlice.m_Buffer = this.m_Buffer;
			nativeSlice.m_Stride = num;
			nativeSlice.m_Length = this.m_Length * this.m_Stride / num;
			return nativeSlice;
		}

		// Token: 0x0600025C RID: 604 RVA: 0x00004C68 File Offset: 0x00002E68
		public NativeSlice<U> SliceWithStride<U>(int offset) where U : struct
		{
			NativeSlice<U> nativeSlice;
			nativeSlice.m_Buffer = this.m_Buffer + offset;
			nativeSlice.m_Stride = this.m_Stride;
			nativeSlice.m_Length = this.m_Length;
			return nativeSlice;
		}

		// Token: 0x0600025D RID: 605 RVA: 0x00004CA4 File Offset: 0x00002EA4
		public NativeSlice<U> SliceWithStride<U>() where U : struct
		{
			return this.SliceWithStride<U>(0);
		}

		// Token: 0x0600025E RID: 606 RVA: 0x00004097 File Offset: 0x00002297
		[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
		private void CheckReadIndex(int index)
		{
		}

		// Token: 0x0600025F RID: 607 RVA: 0x00004097 File Offset: 0x00002297
		[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
		private void CheckWriteIndex(int index)
		{
		}

		// Token: 0x17000071 RID: 113
		public unsafe T this[int index]
		{
			get
			{
				return UnsafeUtility.ReadArrayElementWithStride<T>((void*)this.m_Buffer, index, this.m_Stride);
			}
			[WriteAccessRequired]
			set
			{
				UnsafeUtility.WriteArrayElementWithStride<T>((void*)this.m_Buffer, index, this.m_Stride, value);
			}
		}

		// Token: 0x06000262 RID: 610 RVA: 0x00004CFB File Offset: 0x00002EFB
		[WriteAccessRequired]
		public void CopyFrom(NativeSlice<T> slice)
		{
			UnsafeUtility.MemCpyStride(this.GetUnsafePtr<T>(), this.Stride, slice.GetUnsafeReadOnlyPtr<T>(), slice.Stride, UnsafeUtility.SizeOf<T>(), this.m_Length);
		}

		// Token: 0x06000263 RID: 611 RVA: 0x00004D30 File Offset: 0x00002F30
		[WriteAccessRequired]
		public unsafe void CopyFrom(T[] array)
		{
			GCHandle gchandle = GCHandle.Alloc(array, GCHandleType.Pinned);
			IntPtr intPtr = gchandle.AddrOfPinnedObject();
			int num = UnsafeUtility.SizeOf<T>();
			UnsafeUtility.MemCpyStride(this.GetUnsafePtr<T>(), this.Stride, (void*)intPtr, num, num, this.m_Length);
			gchandle.Free();
		}

		// Token: 0x06000264 RID: 612 RVA: 0x00004D84 File Offset: 0x00002F84
		public void CopyTo(NativeArray<T> array)
		{
			int num = UnsafeUtility.SizeOf<T>();
			UnsafeUtility.MemCpyStride(array.GetUnsafePtr<T>(), num, this.GetUnsafeReadOnlyPtr<T>(), this.Stride, num, this.m_Length);
		}

		// Token: 0x06000265 RID: 613 RVA: 0x00004DC0 File Offset: 0x00002FC0
		public unsafe void CopyTo(T[] array)
		{
			GCHandle gchandle = GCHandle.Alloc(array, GCHandleType.Pinned);
			IntPtr intPtr = gchandle.AddrOfPinnedObject();
			int num = UnsafeUtility.SizeOf<T>();
			UnsafeUtility.MemCpyStride((void*)intPtr, num, this.GetUnsafeReadOnlyPtr<T>(), this.Stride, num, this.m_Length);
			gchandle.Free();
		}

		// Token: 0x06000266 RID: 614 RVA: 0x00004E14 File Offset: 0x00003014
		public T[] ToArray()
		{
			T[] array = new T[this.Length];
			this.CopyTo(array);
			return array;
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x06000267 RID: 615 RVA: 0x00004E3B File Offset: 0x0000303B
		public int Stride
		{
			get
			{
				return this.m_Stride;
			}
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x06000268 RID: 616 RVA: 0x00004E44 File Offset: 0x00003044
		public int Length
		{
			get
			{
				return this.m_Length;
			}
		}

		// Token: 0x06000269 RID: 617 RVA: 0x00004E5C File Offset: 0x0000305C
		public NativeSlice<T>.Enumerator GetEnumerator()
		{
			return new NativeSlice<T>.Enumerator(ref this);
		}

		// Token: 0x0600026A RID: 618 RVA: 0x00004E74 File Offset: 0x00003074
		IEnumerator<T> IEnumerable<T>.GetEnumerator()
		{
			return new NativeSlice<T>.Enumerator(ref this);
		}

		// Token: 0x0600026B RID: 619 RVA: 0x00004E94 File Offset: 0x00003094
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x0600026C RID: 620 RVA: 0x00004EB4 File Offset: 0x000030B4
		public bool Equals(NativeSlice<T> other)
		{
			return this.m_Buffer == other.m_Buffer && this.m_Stride == other.m_Stride && this.m_Length == other.m_Length;
		}

		// Token: 0x0600026D RID: 621 RVA: 0x00004EF4 File Offset: 0x000030F4
		public override bool Equals(object obj)
		{
			bool flag = obj == null;
			return !flag && obj is NativeSlice<T> && this.Equals((NativeSlice<T>)obj);
		}

		// Token: 0x0600026E RID: 622 RVA: 0x00004F2C File Offset: 0x0000312C
		public override int GetHashCode()
		{
			int num = this.m_Buffer;
			num = (num * 397) ^ this.m_Stride;
			return (num * 397) ^ this.m_Length;
		}

		// Token: 0x0600026F RID: 623 RVA: 0x00004F68 File Offset: 0x00003168
		public static bool operator ==(NativeSlice<T> left, NativeSlice<T> right)
		{
			return left.Equals(right);
		}

		// Token: 0x06000270 RID: 624 RVA: 0x00004F84 File Offset: 0x00003184
		public static bool operator !=(NativeSlice<T> left, NativeSlice<T> right)
		{
			return !left.Equals(right);
		}

		// Token: 0x040001E0 RID: 480
		[NativeDisableUnsafePtrRestriction]
		internal unsafe byte* m_Buffer;

		// Token: 0x040001E1 RID: 481
		internal int m_Stride;

		// Token: 0x040001E2 RID: 482
		internal int m_Length;

		// Token: 0x02000089 RID: 137
		[ExcludeFromDocs]
		public struct Enumerator : IEnumerator<T>, IEnumerator, IDisposable
		{
			// Token: 0x06000271 RID: 625 RVA: 0x00004FA1 File Offset: 0x000031A1
			public Enumerator(ref NativeSlice<T> array)
			{
				this.m_Array = array;
				this.m_Index = -1;
			}

			// Token: 0x06000272 RID: 626 RVA: 0x00004097 File Offset: 0x00002297
			public void Dispose()
			{
			}

			// Token: 0x06000273 RID: 627 RVA: 0x00004FB8 File Offset: 0x000031B8
			public bool MoveNext()
			{
				this.m_Index++;
				return this.m_Index < this.m_Array.Length;
			}

			// Token: 0x06000274 RID: 628 RVA: 0x00004FEB File Offset: 0x000031EB
			public void Reset()
			{
				this.m_Index = -1;
			}

			// Token: 0x17000074 RID: 116
			// (get) Token: 0x06000275 RID: 629 RVA: 0x00004FF5 File Offset: 0x000031F5
			public T Current
			{
				get
				{
					return this.m_Array[this.m_Index];
				}
			}

			// Token: 0x17000075 RID: 117
			// (get) Token: 0x06000276 RID: 630 RVA: 0x00005008 File Offset: 0x00003208
			object IEnumerator.Current
			{
				get
				{
					return this.Current;
				}
			}

			// Token: 0x040001E3 RID: 483
			private NativeSlice<T> m_Array;

			// Token: 0x040001E4 RID: 484
			private int m_Index;
		}
	}
}
