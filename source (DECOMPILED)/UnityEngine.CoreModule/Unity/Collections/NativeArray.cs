using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Unity.Burst;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using UnityEngine.Internal;

namespace Unity.Collections
{
	// Token: 0x02000080 RID: 128
	[NativeContainerSupportsDeferredConvertListToArray]
	[DebuggerTypeProxy(typeof(NativeArrayDebugView<>))]
	[DebuggerDisplay("Length = {Length}")]
	[NativeContainerSupportsDeallocateOnJobCompletion]
	[NativeContainerSupportsMinMaxWriteRestriction]
	[NativeContainer]
	public struct NativeArray<T> : IDisposable, IEnumerable<T>, IEnumerable, IEquatable<NativeArray<T>> where T : struct
	{
		// Token: 0x06000202 RID: 514 RVA: 0x00003F38 File Offset: 0x00002138
		public NativeArray(int length, Allocator allocator, NativeArrayOptions options = NativeArrayOptions.ClearMemory)
		{
			NativeArray<T>.Allocate(length, allocator, out this);
			bool flag = (options & NativeArrayOptions.ClearMemory) == NativeArrayOptions.ClearMemory;
			if (flag)
			{
				UnsafeUtility.MemClear(this.m_Buffer, (long)this.Length * (long)UnsafeUtility.SizeOf<T>());
			}
		}

		// Token: 0x06000203 RID: 515 RVA: 0x00003F73 File Offset: 0x00002173
		public NativeArray(T[] array, Allocator allocator)
		{
			NativeArray<T>.Allocate(array.Length, allocator, out this);
			NativeArray<T>.Copy(array, this);
		}

		// Token: 0x06000204 RID: 516 RVA: 0x00003F8E File Offset: 0x0000218E
		public NativeArray(NativeArray<T> array, Allocator allocator)
		{
			NativeArray<T>.Allocate(array.Length, allocator, out this);
			NativeArray<T>.Copy(array, 0, this, 0, array.Length);
		}

		// Token: 0x06000205 RID: 517 RVA: 0x00003FB8 File Offset: 0x000021B8
		[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
		private static void CheckAllocateArguments(int length, Allocator allocator, long totalSize)
		{
			bool flag = allocator <= Allocator.None;
			if (flag)
			{
				throw new ArgumentException("Allocator must be Temp, TempJob or Persistent", "allocator");
			}
			bool flag2 = length < 0;
			if (flag2)
			{
				throw new ArgumentOutOfRangeException("length", "Length must be >= 0");
			}
			NativeArray<T>.IsUnmanagedAndThrow();
		}

		// Token: 0x06000206 RID: 518 RVA: 0x00004000 File Offset: 0x00002200
		private static void Allocate(int length, Allocator allocator, out NativeArray<T> array)
		{
			long num = (long)UnsafeUtility.SizeOf<T>() * (long)length;
			array = default(NativeArray<T>);
			array.m_Buffer = UnsafeUtility.Malloc(num, UnsafeUtility.AlignOf<T>(), allocator);
			array.m_Length = length;
			array.m_AllocatorLabel = allocator;
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x06000207 RID: 519 RVA: 0x00004040 File Offset: 0x00002240
		public int Length
		{
			get
			{
				return this.m_Length;
			}
		}

		// Token: 0x06000208 RID: 520 RVA: 0x00004058 File Offset: 0x00002258
		[BurstDiscard]
		internal static void IsUnmanagedAndThrow()
		{
			bool flag = !UnsafeUtility.IsValidNativeContainerElementType<T>();
			if (flag)
			{
				throw new InvalidOperationException(string.Format("{0} used in NativeArray<{1}> must be unmanaged (contain no managed types) and cannot itself be a native container type.", typeof(T), typeof(T)));
			}
		}

		// Token: 0x06000209 RID: 521 RVA: 0x00004097 File Offset: 0x00002297
		[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
		private void CheckElementReadAccess(int index)
		{
		}

		// Token: 0x0600020A RID: 522 RVA: 0x00004097 File Offset: 0x00002297
		[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
		private void CheckElementWriteAccess(int index)
		{
		}

		// Token: 0x17000068 RID: 104
		public T this[int index]
		{
			get
			{
				return UnsafeUtility.ReadArrayElement<T>(this.m_Buffer, index);
			}
			[WriteAccessRequired]
			set
			{
				UnsafeUtility.WriteArrayElement<T>(this.m_Buffer, index, value);
			}
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x0600020D RID: 525 RVA: 0x000040CB File Offset: 0x000022CB
		public bool IsCreated
		{
			get
			{
				return this.m_Buffer != null;
			}
		}

		// Token: 0x0600020E RID: 526 RVA: 0x000040DC File Offset: 0x000022DC
		[WriteAccessRequired]
		public void Dispose()
		{
			bool flag = this.m_Buffer == null;
			if (flag)
			{
				throw new ObjectDisposedException("The NativeArray is already disposed.");
			}
			bool flag2 = this.m_AllocatorLabel == Allocator.Invalid;
			if (flag2)
			{
				throw new InvalidOperationException("The NativeArray can not be Disposed because it was not allocated with a valid allocator.");
			}
			bool flag3 = this.m_AllocatorLabel > Allocator.None;
			if (flag3)
			{
				UnsafeUtility.Free(this.m_Buffer, this.m_AllocatorLabel);
				this.m_AllocatorLabel = Allocator.Invalid;
			}
			this.m_Buffer = null;
			this.m_Length = 0;
		}

		// Token: 0x0600020F RID: 527 RVA: 0x00004154 File Offset: 0x00002354
		public JobHandle Dispose(JobHandle inputDeps)
		{
			bool flag = this.m_AllocatorLabel == Allocator.Invalid;
			if (flag)
			{
				throw new InvalidOperationException("The NativeArray can not be Disposed because it was not allocated with a valid allocator.");
			}
			bool flag2 = this.m_Buffer == null;
			if (flag2)
			{
				throw new InvalidOperationException("The NativeArray is already disposed.");
			}
			bool flag3 = this.m_AllocatorLabel > Allocator.None;
			JobHandle jobHandle2;
			if (flag3)
			{
				JobHandle jobHandle = new NativeArrayDisposeJob
				{
					Data = new NativeArrayDispose
					{
						m_Buffer = this.m_Buffer,
						m_AllocatorLabel = this.m_AllocatorLabel
					}
				}.Schedule(inputDeps);
				this.m_Buffer = null;
				this.m_Length = 0;
				this.m_AllocatorLabel = Allocator.Invalid;
				jobHandle2 = jobHandle;
			}
			else
			{
				this.m_Buffer = null;
				this.m_Length = 0;
				jobHandle2 = inputDeps;
			}
			return jobHandle2;
		}

		// Token: 0x06000210 RID: 528 RVA: 0x00004210 File Offset: 0x00002410
		[WriteAccessRequired]
		public void CopyFrom(T[] array)
		{
			NativeArray<T>.Copy(array, this);
		}

		// Token: 0x06000211 RID: 529 RVA: 0x00004220 File Offset: 0x00002420
		[WriteAccessRequired]
		public void CopyFrom(NativeArray<T> array)
		{
			NativeArray<T>.Copy(array, this);
		}

		// Token: 0x06000212 RID: 530 RVA: 0x00004230 File Offset: 0x00002430
		public void CopyTo(T[] array)
		{
			NativeArray<T>.Copy(this, array);
		}

		// Token: 0x06000213 RID: 531 RVA: 0x00004240 File Offset: 0x00002440
		public void CopyTo(NativeArray<T> array)
		{
			NativeArray<T>.Copy(this, array);
		}

		// Token: 0x06000214 RID: 532 RVA: 0x00004250 File Offset: 0x00002450
		public T[] ToArray()
		{
			T[] array = new T[this.Length];
			NativeArray<T>.Copy(this, array, this.Length);
			return array;
		}

		// Token: 0x06000215 RID: 533 RVA: 0x00004284 File Offset: 0x00002484
		public NativeArray<T>.Enumerator GetEnumerator()
		{
			return new NativeArray<T>.Enumerator(ref this);
		}

		// Token: 0x06000216 RID: 534 RVA: 0x0000429C File Offset: 0x0000249C
		IEnumerator<T> IEnumerable<T>.GetEnumerator()
		{
			return new NativeArray<T>.Enumerator(ref this);
		}

		// Token: 0x06000217 RID: 535 RVA: 0x000042BC File Offset: 0x000024BC
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x06000218 RID: 536 RVA: 0x000042DC File Offset: 0x000024DC
		public bool Equals(NativeArray<T> other)
		{
			return this.m_Buffer == other.m_Buffer && this.m_Length == other.m_Length;
		}

		// Token: 0x06000219 RID: 537 RVA: 0x00004310 File Offset: 0x00002510
		public override bool Equals(object obj)
		{
			bool flag = obj == null;
			return !flag && obj is NativeArray<T> && this.Equals((NativeArray<T>)obj);
		}

		// Token: 0x0600021A RID: 538 RVA: 0x00004348 File Offset: 0x00002548
		public override int GetHashCode()
		{
			return (this.m_Buffer * 397) ^ this.m_Length;
		}

		// Token: 0x0600021B RID: 539 RVA: 0x00004370 File Offset: 0x00002570
		public static bool operator ==(NativeArray<T> left, NativeArray<T> right)
		{
			return left.Equals(right);
		}

		// Token: 0x0600021C RID: 540 RVA: 0x0000438C File Offset: 0x0000258C
		public static bool operator !=(NativeArray<T> left, NativeArray<T> right)
		{
			return !left.Equals(right);
		}

		// Token: 0x0600021D RID: 541 RVA: 0x000043AC File Offset: 0x000025AC
		[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
		private static void CheckCopyLengths(int srcLength, int dstLength)
		{
			bool flag = srcLength != dstLength;
			if (flag)
			{
				throw new ArgumentException("source and destination length must be the same");
			}
		}

		// Token: 0x0600021E RID: 542 RVA: 0x000043D0 File Offset: 0x000025D0
		public static void Copy(NativeArray<T> src, NativeArray<T> dst)
		{
			NativeArray<T>.Copy(src, 0, dst, 0, src.Length);
		}

		// Token: 0x0600021F RID: 543 RVA: 0x000043E4 File Offset: 0x000025E4
		public static void Copy(NativeArray<T>.ReadOnly src, NativeArray<T> dst)
		{
			NativeArray<T>.Copy(src, 0, dst, 0, src.Length);
		}

		// Token: 0x06000220 RID: 544 RVA: 0x000043F8 File Offset: 0x000025F8
		public static void Copy(T[] src, NativeArray<T> dst)
		{
			NativeArray<T>.Copy(src, 0, dst, 0, src.Length);
		}

		// Token: 0x06000221 RID: 545 RVA: 0x00004408 File Offset: 0x00002608
		public static void Copy(NativeArray<T> src, T[] dst)
		{
			NativeArray<T>.Copy(src, 0, dst, 0, src.Length);
		}

		// Token: 0x06000222 RID: 546 RVA: 0x0000441C File Offset: 0x0000261C
		public static void Copy(NativeArray<T>.ReadOnly src, T[] dst)
		{
			NativeArray<T>.Copy(src, 0, dst, 0, src.Length);
		}

		// Token: 0x06000223 RID: 547 RVA: 0x00004430 File Offset: 0x00002630
		public static void Copy(NativeArray<T> src, NativeArray<T> dst, int length)
		{
			NativeArray<T>.Copy(src, 0, dst, 0, length);
		}

		// Token: 0x06000224 RID: 548 RVA: 0x0000443E File Offset: 0x0000263E
		public static void Copy(NativeArray<T>.ReadOnly src, NativeArray<T> dst, int length)
		{
			NativeArray<T>.Copy(src, 0, dst, 0, length);
		}

		// Token: 0x06000225 RID: 549 RVA: 0x0000444C File Offset: 0x0000264C
		public static void Copy(T[] src, NativeArray<T> dst, int length)
		{
			NativeArray<T>.Copy(src, 0, dst, 0, length);
		}

		// Token: 0x06000226 RID: 550 RVA: 0x0000445A File Offset: 0x0000265A
		public static void Copy(NativeArray<T> src, T[] dst, int length)
		{
			NativeArray<T>.Copy(src, 0, dst, 0, length);
		}

		// Token: 0x06000227 RID: 551 RVA: 0x00004468 File Offset: 0x00002668
		public static void Copy(NativeArray<T>.ReadOnly src, T[] dst, int length)
		{
			NativeArray<T>.Copy(src, 0, dst, 0, length);
		}

		// Token: 0x06000228 RID: 552 RVA: 0x00004478 File Offset: 0x00002678
		[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
		private static void CheckCopyArguments(int srcLength, int srcIndex, int dstLength, int dstIndex, int length)
		{
			bool flag = length < 0;
			if (flag)
			{
				throw new ArgumentOutOfRangeException("length", "length must be equal or greater than zero.");
			}
			bool flag2 = srcIndex < 0 || srcIndex > srcLength || (srcIndex == srcLength && srcLength > 0);
			if (flag2)
			{
				throw new ArgumentOutOfRangeException("srcIndex", "srcIndex is outside the range of valid indexes for the source NativeArray.");
			}
			bool flag3 = dstIndex < 0 || dstIndex > dstLength || (dstIndex == dstLength && dstLength > 0);
			if (flag3)
			{
				throw new ArgumentOutOfRangeException("dstIndex", "dstIndex is outside the range of valid indexes for the destination NativeArray.");
			}
			bool flag4 = srcIndex + length > srcLength;
			if (flag4)
			{
				throw new ArgumentException("length is greater than the number of elements from srcIndex to the end of the source NativeArray.", "length");
			}
			bool flag5 = dstIndex + length > dstLength;
			if (flag5)
			{
				throw new ArgumentException("length is greater than the number of elements from dstIndex to the end of the destination NativeArray.", "length");
			}
		}

		// Token: 0x06000229 RID: 553 RVA: 0x0000452B File Offset: 0x0000272B
		public unsafe static void Copy(NativeArray<T> src, int srcIndex, NativeArray<T> dst, int dstIndex, int length)
		{
			UnsafeUtility.MemCpy((void*)((byte*)dst.m_Buffer + dstIndex * UnsafeUtility.SizeOf<T>()), (void*)((byte*)src.m_Buffer + srcIndex * UnsafeUtility.SizeOf<T>()), (long)(length * UnsafeUtility.SizeOf<T>()));
		}

		// Token: 0x0600022A RID: 554 RVA: 0x00004559 File Offset: 0x00002759
		public unsafe static void Copy(NativeArray<T>.ReadOnly src, int srcIndex, NativeArray<T> dst, int dstIndex, int length)
		{
			UnsafeUtility.MemCpy((void*)((byte*)dst.m_Buffer + dstIndex * UnsafeUtility.SizeOf<T>()), (void*)((byte*)src.m_Buffer + srcIndex * UnsafeUtility.SizeOf<T>()), (long)(length * UnsafeUtility.SizeOf<T>()));
		}

		// Token: 0x0600022B RID: 555 RVA: 0x00004588 File Offset: 0x00002788
		public unsafe static void Copy(T[] src, int srcIndex, NativeArray<T> dst, int dstIndex, int length)
		{
			GCHandle gchandle = GCHandle.Alloc(src, GCHandleType.Pinned);
			IntPtr intPtr = gchandle.AddrOfPinnedObject();
			UnsafeUtility.MemCpy((void*)((byte*)dst.m_Buffer + dstIndex * UnsafeUtility.SizeOf<T>()), (void*)((byte*)(void*)intPtr + srcIndex * UnsafeUtility.SizeOf<T>()), (long)(length * UnsafeUtility.SizeOf<T>()));
			gchandle.Free();
		}

		// Token: 0x0600022C RID: 556 RVA: 0x000045DC File Offset: 0x000027DC
		public unsafe static void Copy(NativeArray<T> src, int srcIndex, T[] dst, int dstIndex, int length)
		{
			GCHandle gchandle = GCHandle.Alloc(dst, GCHandleType.Pinned);
			IntPtr intPtr = gchandle.AddrOfPinnedObject();
			UnsafeUtility.MemCpy((void*)((byte*)(void*)intPtr + dstIndex * UnsafeUtility.SizeOf<T>()), (void*)((byte*)src.m_Buffer + srcIndex * UnsafeUtility.SizeOf<T>()), (long)(length * UnsafeUtility.SizeOf<T>()));
			gchandle.Free();
		}

		// Token: 0x0600022D RID: 557 RVA: 0x00004630 File Offset: 0x00002830
		public unsafe static void Copy(NativeArray<T>.ReadOnly src, int srcIndex, T[] dst, int dstIndex, int length)
		{
			GCHandle gchandle = GCHandle.Alloc(dst, GCHandleType.Pinned);
			IntPtr intPtr = gchandle.AddrOfPinnedObject();
			UnsafeUtility.MemCpy((void*)((byte*)(void*)intPtr + dstIndex * UnsafeUtility.SizeOf<T>()), (void*)((byte*)src.m_Buffer + srcIndex * UnsafeUtility.SizeOf<T>()), (long)(length * UnsafeUtility.SizeOf<T>()));
			gchandle.Free();
		}

		// Token: 0x0600022E RID: 558 RVA: 0x00004097 File Offset: 0x00002297
		[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
		private void CheckReinterpretLoadRange<U>(int sourceIndex) where U : struct
		{
		}

		// Token: 0x0600022F RID: 559 RVA: 0x00004097 File Offset: 0x00002297
		[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
		private void CheckReinterpretStoreRange<U>(int destIndex) where U : struct
		{
		}

		// Token: 0x06000230 RID: 560 RVA: 0x00004684 File Offset: 0x00002884
		public unsafe U ReinterpretLoad<U>(int sourceIndex) where U : struct
		{
			byte* ptr = (byte*)this.m_Buffer + (long)UnsafeUtility.SizeOf<T>() * (long)sourceIndex;
			return UnsafeUtility.ReadArrayElement<U>((void*)ptr, 0);
		}

		// Token: 0x06000231 RID: 561 RVA: 0x000046B0 File Offset: 0x000028B0
		public unsafe void ReinterpretStore<U>(int destIndex, U data) where U : struct
		{
			byte* ptr = (byte*)this.m_Buffer + (long)UnsafeUtility.SizeOf<T>() * (long)destIndex;
			UnsafeUtility.WriteArrayElement<U>((void*)ptr, 0, data);
		}

		// Token: 0x06000232 RID: 562 RVA: 0x000046DC File Offset: 0x000028DC
		private NativeArray<U> InternalReinterpret<U>(int length) where U : struct
		{
			return NativeArrayUnsafeUtility.ConvertExistingDataToNativeArray<U>(this.m_Buffer, length, this.m_AllocatorLabel);
		}

		// Token: 0x06000233 RID: 563 RVA: 0x00004704 File Offset: 0x00002904
		[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
		private static void CheckReinterpretSize<U>() where U : struct
		{
			bool flag = UnsafeUtility.SizeOf<T>() != UnsafeUtility.SizeOf<U>();
			if (flag)
			{
				throw new InvalidOperationException(string.Format("Types {0} and {1} are different sizes - direct reinterpretation is not possible. If this is what you intended, use Reinterpret(<type size>)", typeof(T), typeof(U)));
			}
		}

		// Token: 0x06000234 RID: 564 RVA: 0x0000474C File Offset: 0x0000294C
		public NativeArray<U> Reinterpret<U>() where U : struct
		{
			return this.InternalReinterpret<U>(this.Length);
		}

		// Token: 0x06000235 RID: 565 RVA: 0x0000476C File Offset: 0x0000296C
		[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
		private void CheckReinterpretSize<U>(long tSize, long uSize, int expectedTypeSize, long byteLen, long uLen)
		{
			bool flag = tSize != (long)expectedTypeSize;
			if (flag)
			{
				throw new InvalidOperationException(string.Format("Type {0} was expected to be {1} but is {2} bytes", typeof(T), expectedTypeSize, tSize));
			}
			bool flag2 = uLen * uSize != byteLen;
			if (flag2)
			{
				throw new InvalidOperationException(string.Format("Types {0} (array length {1}) and {2} cannot be aliased due to size constraints. The size of the types and lengths involved must line up.", typeof(T), this.Length, typeof(U)));
			}
		}

		// Token: 0x06000236 RID: 566 RVA: 0x000047EC File Offset: 0x000029EC
		public NativeArray<U> Reinterpret<U>(int expectedTypeSize) where U : struct
		{
			long num = (long)UnsafeUtility.SizeOf<T>();
			long num2 = (long)UnsafeUtility.SizeOf<U>();
			long num3 = (long)this.Length * num;
			long num4 = num3 / num2;
			return this.InternalReinterpret<U>((int)num4);
		}

		// Token: 0x06000237 RID: 567 RVA: 0x00004824 File Offset: 0x00002A24
		[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
		private void CheckGetSubArrayArguments(int start, int length)
		{
			bool flag = start < 0;
			if (flag)
			{
				throw new ArgumentOutOfRangeException("start", "start must be >= 0");
			}
			bool flag2 = start + length > this.Length;
			if (flag2)
			{
				throw new ArgumentOutOfRangeException("length", string.Format("sub array range {0}-{1} is outside the range of the native array 0-{2}", start, start + length - 1, this.Length - 1));
			}
		}

		// Token: 0x06000238 RID: 568 RVA: 0x00004890 File Offset: 0x00002A90
		public unsafe NativeArray<T> GetSubArray(int start, int length)
		{
			return NativeArrayUnsafeUtility.ConvertExistingDataToNativeArray<T>((void*)((byte*)this.m_Buffer + (long)UnsafeUtility.SizeOf<T>() * (long)start), length, Allocator.None);
		}

		// Token: 0x06000239 RID: 569 RVA: 0x000048BC File Offset: 0x00002ABC
		public NativeArray<T>.ReadOnly AsReadOnly()
		{
			return new NativeArray<T>.ReadOnly(this.m_Buffer, this.m_Length);
		}

		// Token: 0x040001D4 RID: 468
		[NativeDisableUnsafePtrRestriction]
		internal unsafe void* m_Buffer;

		// Token: 0x040001D5 RID: 469
		internal int m_Length;

		// Token: 0x040001D6 RID: 470
		internal Allocator m_AllocatorLabel;

		// Token: 0x02000081 RID: 129
		[ExcludeFromDocs]
		public struct Enumerator : IEnumerator<T>, IEnumerator, IDisposable
		{
			// Token: 0x0600023A RID: 570 RVA: 0x000048DF File Offset: 0x00002ADF
			public Enumerator(ref NativeArray<T> array)
			{
				this.m_Array = array;
				this.m_Index = -1;
			}

			// Token: 0x0600023B RID: 571 RVA: 0x00004097 File Offset: 0x00002297
			public void Dispose()
			{
			}

			// Token: 0x0600023C RID: 572 RVA: 0x000048F8 File Offset: 0x00002AF8
			public bool MoveNext()
			{
				this.m_Index++;
				return this.m_Index < this.m_Array.Length;
			}

			// Token: 0x0600023D RID: 573 RVA: 0x0000492B File Offset: 0x00002B2B
			public void Reset()
			{
				this.m_Index = -1;
			}

			// Token: 0x1700006A RID: 106
			// (get) Token: 0x0600023E RID: 574 RVA: 0x00004935 File Offset: 0x00002B35
			public T Current
			{
				get
				{
					return this.m_Array[this.m_Index];
				}
			}

			// Token: 0x1700006B RID: 107
			// (get) Token: 0x0600023F RID: 575 RVA: 0x00004948 File Offset: 0x00002B48
			object IEnumerator.Current
			{
				get
				{
					return this.Current;
				}
			}

			// Token: 0x040001D7 RID: 471
			private NativeArray<T> m_Array;

			// Token: 0x040001D8 RID: 472
			private int m_Index;
		}

		// Token: 0x02000082 RID: 130
		[DebuggerDisplay("Length = {Length}")]
		[NativeContainerIsReadOnly]
		[NativeContainer]
		[DebuggerTypeProxy(typeof(NativeArrayReadOnlyDebugView<>))]
		public struct ReadOnly
		{
			// Token: 0x06000240 RID: 576 RVA: 0x00004955 File Offset: 0x00002B55
			internal unsafe ReadOnly(void* buffer, int length)
			{
				this.m_Buffer = buffer;
				this.m_Length = length;
			}

			// Token: 0x1700006C RID: 108
			// (get) Token: 0x06000241 RID: 577 RVA: 0x00004968 File Offset: 0x00002B68
			public int Length
			{
				get
				{
					return this.m_Length;
				}
			}

			// Token: 0x06000242 RID: 578 RVA: 0x00004980 File Offset: 0x00002B80
			public void CopyTo(T[] array)
			{
				NativeArray<T>.Copy(this, array);
			}

			// Token: 0x06000243 RID: 579 RVA: 0x0000498F File Offset: 0x00002B8F
			public void CopyTo(NativeArray<T> array)
			{
				NativeArray<T>.Copy(this, array);
			}

			// Token: 0x06000244 RID: 580 RVA: 0x000049A0 File Offset: 0x00002BA0
			public T[] ToArray()
			{
				T[] array = new T[this.m_Length];
				NativeArray<T>.Copy(this, array, this.m_Length);
				return array;
			}

			// Token: 0x06000245 RID: 581 RVA: 0x000049D4 File Offset: 0x00002BD4
			public NativeArray<U>.ReadOnly Reinterpret<U>() where U : struct
			{
				return new NativeArray<U>.ReadOnly(this.m_Buffer, this.m_Length);
			}

			// Token: 0x1700006D RID: 109
			public T this[int index]
			{
				get
				{
					return UnsafeUtility.ReadArrayElement<T>(this.m_Buffer, index);
				}
			}

			// Token: 0x06000247 RID: 583 RVA: 0x00004A18 File Offset: 0x00002C18
			[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
			private void CheckElementReadAccess(int index)
			{
				bool flag = index < 0 || index >= this.m_Length;
				if (flag)
				{
					throw new IndexOutOfRangeException(string.Format("Index {0} is out of range (must be between 0 and {1}).", index, this.m_Length - 1));
				}
			}

			// Token: 0x1700006E RID: 110
			// (get) Token: 0x06000248 RID: 584 RVA: 0x00004A61 File Offset: 0x00002C61
			public bool IsCreated
			{
				get
				{
					return this.m_Buffer != null;
				}
			}

			// Token: 0x040001D9 RID: 473
			[NativeDisableUnsafePtrRestriction]
			internal unsafe void* m_Buffer;

			// Token: 0x040001DA RID: 474
			internal int m_Length;
		}
	}
}
