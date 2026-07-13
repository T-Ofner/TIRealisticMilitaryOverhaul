using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Threading;

namespace MonoMod.Core.Platforms.Memory
{
	// Token: 0x02000528 RID: 1320
	[NullableContext(1)]
	[Nullable(0)]
	internal abstract class PagedMemoryAllocator : IMemoryAllocator
	{
		// Token: 0x1700066B RID: 1643
		// (get) Token: 0x06001D18 RID: 7448 RVA: 0x0005F597 File Offset: 0x0005D797
		[NativeInteger]
		protected IntPtr PageSize
		{
			[return: NativeInteger]
			get
			{
				return this.pageSize;
			}
		}

		// Token: 0x06001D19 RID: 7449 RVA: 0x0005F5A0 File Offset: 0x0005D7A0
		protected PagedMemoryAllocator([NativeInteger] IntPtr pageSize)
		{
			this.pageSize = pageSize;
			this.pageSizeIsPow2 = BitOperationsEx.IsPow2(pageSize);
			this.pageBaseMask = ~(IntPtr)0 << (BitOperationsEx.TrailingZeroCount(pageSize) & (sizeof(IntPtr) * 8 - 1));
		}

		// Token: 0x06001D1A RID: 7450 RVA: 0x0005F604 File Offset: 0x0005D804
		[return: NativeInteger]
		public IntPtr RoundDownToPageBoundary([NativeInteger] IntPtr addr)
		{
			if (this.pageSizeIsPow2)
			{
				return addr & this.pageBaseMask;
			}
			return addr - addr % this.pageSize;
		}

		// Token: 0x06001D1B RID: 7451 RVA: 0x0005F624 File Offset: 0x0005D824
		protected unsafe void InsertAllocatedPage(PagedMemoryAllocator.Page page)
		{
			if (this.pageCount == this.allocationList.Length)
			{
				int num = (int)BitOperationsEx.RoundUpToPowerOf2((uint)(this.allocationList.Length + 1));
				Array.Resize<PagedMemoryAllocator.Page>(ref this.allocationList, num);
			}
			global::System.Span<PagedMemoryAllocator.Page> span = this.allocationList.AsSpan<PagedMemoryAllocator.Page>();
			int num2 = span.Slice(0, this.pageCount).BinarySearch(page, default(PagedMemoryAllocator.PageComparer));
			if (num2 >= 0)
			{
				return;
			}
			num2 = ~num2;
			if (num2 + 1 < span.Length)
			{
				span.Slice(num2, this.pageCount - num2).CopyTo(span.Slice(num2 + 1));
			}
			*span[num2] = page;
			this.pageCount++;
		}

		// Token: 0x06001D1C RID: 7452 RVA: 0x0005F6D8 File Offset: 0x0005D8D8
		private void RemoveAllocatedPage(PagedMemoryAllocator.Page page)
		{
			global::System.Span<PagedMemoryAllocator.Page> span = this.allocationList.AsSpan<PagedMemoryAllocator.Page>();
			int num = span.Slice(0, this.pageCount).BinarySearch(page, default(PagedMemoryAllocator.PageComparer));
			if (num < 0)
			{
				return;
			}
			span.Slice(num + 1).CopyTo(span.Slice(num));
			this.pageCount--;
		}

		// Token: 0x1700066C RID: 1644
		// (get) Token: 0x06001D1D RID: 7453 RVA: 0x0005F73C File Offset: 0x0005D93C
		[Nullable(new byte[] { 0, 1 })]
		private global::System.ReadOnlySpan<PagedMemoryAllocator.Page> AllocList
		{
			[return: Nullable(new byte[] { 0, 1 })]
			get
			{
				return this.allocationList.AsSpan<PagedMemoryAllocator.Page>().Slice(0, this.pageCount);
			}
		}

		// Token: 0x06001D1E RID: 7454 RVA: 0x0005F768 File Offset: 0x0005D968
		private int GetBoundIndex(IntPtr ptr)
		{
			int num = this.AllocList.BinarySearch(new PagedMemoryAllocator.PageAddrComparable(ptr));
			if (num < 0)
			{
				return ~num;
			}
			return num;
		}

		// Token: 0x06001D1F RID: 7455 RVA: 0x0005F790 File Offset: 0x0005D990
		protected void RegisterForCleanup(PagedMemoryAllocator.Page page)
		{
			if (Environment.HasShutdownStarted || AppDomain.CurrentDomain.IsFinalizingForUnload())
			{
				return;
			}
			this.pagesToClean.Add(page);
			if (Interlocked.CompareExchange(ref this.registeredForCleanup, 1, 0) == 0)
			{
				Gen2GcCallback.Register(new Func<bool>(this.DoCleanup));
			}
		}

		// Token: 0x06001D20 RID: 7456 RVA: 0x0005F7E0 File Offset: 0x0005D9E0
		private bool DoCleanup()
		{
			if (Environment.HasShutdownStarted || AppDomain.CurrentDomain.IsFinalizingForUnload())
			{
				return false;
			}
			Volatile.Write(ref this.registeredForCleanup, 0);
			PagedMemoryAllocator.Page page;
			while (this.pagesToClean.TryTake(out page))
			{
				object obj = this.sync;
				lock (obj)
				{
					if (!page.IsEmpty)
					{
						continue;
					}
					this.RemoveAllocatedPage(page);
				}
				string text;
				if (!this.TryFreePage(page, out text))
				{
					bool flag;
					<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogErrorStringHandler debugLogErrorStringHandler = new <1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogErrorStringHandler(27, 1, out flag);
					if (flag)
					{
						debugLogErrorStringHandler.AppendLiteral("Could not deallocate page! ");
						debugLogErrorStringHandler.AppendFormatted(text);
					}
					<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.Error(ref debugLogErrorStringHandler);
				}
			}
			return false;
		}

		// Token: 0x06001D21 RID: 7457
		protected abstract bool TryFreePage(PagedMemoryAllocator.Page page, [Nullable(2)] [<1e2275ac-d19d-4a28-b6b9-9eaed3966103>NotNullWhen(false)] out string errorMsg);

		// Token: 0x1700066D RID: 1645
		// (get) Token: 0x06001D22 RID: 7458 RVA: 0x0005F894 File Offset: 0x0005DA94
		public int MaxSize
		{
			get
			{
				return (int)this.pageSize;
			}
		}

		// Token: 0x06001D23 RID: 7459 RVA: 0x0005F8A0 File Offset: 0x0005DAA0
		public unsafe bool TryAllocateInRange(PositionedAllocationRequest request, [<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MaybeNullWhen(false)] out IAllocatedMemory allocated)
		{
			if (request.Target < request.LowBound || request.Target > request.HighBound)
			{
				throw new ArgumentException("Target not between low and high", "request");
			}
			if (request.Base.Size < 0)
			{
				throw new ArgumentException("Size is negative", "request");
			}
			if (request.Base.Alignment <= 0)
			{
				throw new ArgumentException("Alignment is zero or negative", "request");
			}
			if ((IntPtr)request.Base.Size > this.pageSize)
			{
				throw new NotSupportedException("Single allocations cannot be larger than a page");
			}
			IntPtr intPtr = this.RoundDownToPageBoundary(request.LowBound + this.pageSize - (IntPtr)1);
			IntPtr intPtr2 = this.RoundDownToPageBoundary(request.HighBound);
			IntPtr intPtr3 = this.RoundDownToPageBoundary(request.Target);
			IntPtr target = request.Target;
			object obj = this.sync;
			bool flag2;
			lock (obj)
			{
				int boundIndex = this.GetBoundIndex(intPtr);
				int boundIndex2 = this.GetBoundIndex(intPtr2);
				if (boundIndex != boundIndex2)
				{
					int boundIndex3 = this.GetBoundIndex(intPtr3);
					int num = boundIndex3 - 1;
					int num2 = boundIndex3;
					while ((ulong)num2 <= (ulong)((long)this.AllocList.Length) && (ulong)num < (ulong)((long)this.AllocList.Length) && (num >= boundIndex || num2 < boundIndex2))
					{
						while ((ulong)num2 < (ulong)((long)this.AllocList.Length) && num2 < boundIndex2)
						{
							if (num >= boundIndex && target - this.AllocList[num]->BaseAddr <= this.AllocList[num2]->BaseAddr - target)
							{
								break;
							}
							if (PagedMemoryAllocator.TryAllocWithPage(*this.AllocList[num2], request, out allocated))
							{
								return true;
							}
							num2++;
						}
						while ((ulong)num < (ulong)((long)this.AllocList.Length) && num >= boundIndex && (num2 >= boundIndex2 || target - this.AllocList[num]->BaseAddr < this.AllocList[num2]->BaseAddr - target))
						{
							if (PagedMemoryAllocator.TryAllocWithPage(*this.AllocList[num], request, out allocated))
							{
								return true;
							}
							num++;
						}
					}
				}
				flag2 = this.TryAllocateNewPage(request, intPtr3, intPtr, intPtr2, out allocated);
			}
			return flag2;
		}

		// Token: 0x06001D24 RID: 7460 RVA: 0x0005FB38 File Offset: 0x0005DD38
		private static bool TryAllocWithPage(PagedMemoryAllocator.Page page, PositionedAllocationRequest request, [<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MaybeNullWhen(false)] out IAllocatedMemory allocated)
		{
			PagedMemoryAllocator.PageAllocation pageAllocation;
			if (page.IsExecutable == request.Base.Executable && page.BaseAddr >= request.LowBound && page.BaseAddr < request.HighBound && page.TryAllocate((uint)request.Base.Size, (uint)request.Base.Alignment, out pageAllocation))
			{
				if (pageAllocation.BaseAddress >= request.LowBound && pageAllocation.BaseAddress < request.HighBound)
				{
					allocated = pageAllocation;
					return true;
				}
				pageAllocation.Dispose();
			}
			allocated = null;
			return false;
		}

		// Token: 0x06001D25 RID: 7461 RVA: 0x0005FBD0 File Offset: 0x0005DDD0
		public unsafe bool TryAllocate(AllocationRequest request, [<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MaybeNullWhen(false)] out IAllocatedMemory allocated)
		{
			if (request.Size < 0)
			{
				throw new ArgumentException("Size is negative", "request");
			}
			if (request.Alignment <= 0)
			{
				throw new ArgumentException("Alignment is zero or negative", "request");
			}
			if ((IntPtr)request.Size > this.pageSize)
			{
				throw new NotSupportedException("Single allocations cannot be larger than a page");
			}
			object obj = this.sync;
			bool flag2;
			lock (obj)
			{
				global::System.ReadOnlySpan<PagedMemoryAllocator.Page> allocList = this.AllocList;
				for (int i = 0; i < allocList.Length; i++)
				{
					PagedMemoryAllocator.Page page = *allocList[i];
					PagedMemoryAllocator.PageAllocation pageAllocation;
					if (page.IsExecutable == request.Executable && page.TryAllocate((uint)request.Size, (uint)request.Alignment, out pageAllocation))
					{
						allocated = pageAllocation;
						return true;
					}
				}
				flag2 = this.TryAllocateNewPage(request, out allocated);
			}
			return flag2;
		}

		// Token: 0x06001D26 RID: 7462
		protected abstract bool TryAllocateNewPage(AllocationRequest request, [<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MaybeNullWhen(false)] out IAllocatedMemory allocated);

		// Token: 0x06001D27 RID: 7463
		protected abstract bool TryAllocateNewPage(PositionedAllocationRequest request, [NativeInteger] IntPtr targetPage, [NativeInteger] IntPtr lowPageBound, [NativeInteger] IntPtr highPageBound, [<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MaybeNullWhen(false)] out IAllocatedMemory allocated);

		// Token: 0x040011F5 RID: 4597
		[NativeInteger]
		private readonly IntPtr pageBaseMask;

		// Token: 0x040011F6 RID: 4598
		[NativeInteger]
		private readonly IntPtr pageSize;

		// Token: 0x040011F7 RID: 4599
		private readonly bool pageSizeIsPow2;

		// Token: 0x040011F8 RID: 4600
		[Nullable(new byte[] { 1, 2 })]
		private PagedMemoryAllocator.Page[] allocationList = new PagedMemoryAllocator.Page[16];

		// Token: 0x040011F9 RID: 4601
		private int pageCount;

		// Token: 0x040011FA RID: 4602
		private readonly ConcurrentBag<PagedMemoryAllocator.Page> pagesToClean = new ConcurrentBag<PagedMemoryAllocator.Page>();

		// Token: 0x040011FB RID: 4603
		private int registeredForCleanup;

		// Token: 0x040011FC RID: 4604
		private readonly object sync = new object();

		// Token: 0x02000529 RID: 1321
		[NullableContext(0)]
		private sealed class FreeMem
		{
			// Token: 0x040011FD RID: 4605
			public uint BaseOffset;

			// Token: 0x040011FE RID: 4606
			public uint Size;

			// Token: 0x040011FF RID: 4607
			[Nullable(2)]
			public PagedMemoryAllocator.FreeMem NextFree;
		}

		// Token: 0x0200052A RID: 1322
		[NullableContext(0)]
		protected sealed class PageAllocation : IAllocatedMemory, IDisposable
		{
			// Token: 0x1700066E RID: 1646
			// (get) Token: 0x06001D29 RID: 7465 RVA: 0x0005FCBC File Offset: 0x0005DEBC
			public bool IsExecutable
			{
				get
				{
					return this.owner.IsExecutable;
				}
			}

			// Token: 0x06001D2A RID: 7466 RVA: 0x0005FCC9 File Offset: 0x0005DEC9
			[NullableContext(1)]
			public PageAllocation(PagedMemoryAllocator.Page page, uint offset, int size)
			{
				this.owner = page;
				this.offset = offset;
				this.Size = size;
			}

			// Token: 0x1700066F RID: 1647
			// (get) Token: 0x06001D2B RID: 7467 RVA: 0x0005FCE6 File Offset: 0x0005DEE6
			public IntPtr BaseAddress
			{
				get
				{
					return this.owner.BaseAddr + (IntPtr)((UIntPtr)this.offset);
				}
			}

			// Token: 0x17000670 RID: 1648
			// (get) Token: 0x06001D2C RID: 7468 RVA: 0x0005FCFB File Offset: 0x0005DEFB
			public int Size { get; }

			// Token: 0x17000671 RID: 1649
			// (get) Token: 0x06001D2D RID: 7469 RVA: 0x0005FD03 File Offset: 0x0005DF03
			public unsafe global::System.Span<byte> Memory
			{
				get
				{
					return new global::System.Span<byte>((void*)this.BaseAddress, this.Size);
				}
			}

			// Token: 0x06001D2E RID: 7470 RVA: 0x0005FD1B File Offset: 0x0005DF1B
			private void Dispose(bool disposing)
			{
				if (!this.disposedValue)
				{
					this.owner.FreeMem(this.offset, (uint)this.Size);
					this.disposedValue = true;
				}
			}

			// Token: 0x06001D2F RID: 7471 RVA: 0x0005FD44 File Offset: 0x0005DF44
			~PageAllocation()
			{
				this.Dispose(false);
			}

			// Token: 0x06001D30 RID: 7472 RVA: 0x0005FD74 File Offset: 0x0005DF74
			public void Dispose()
			{
				this.Dispose(true);
				GC.SuppressFinalize(this);
			}

			// Token: 0x04001200 RID: 4608
			[Nullable(1)]
			private readonly PagedMemoryAllocator.Page owner;

			// Token: 0x04001201 RID: 4609
			private readonly uint offset;

			// Token: 0x04001203 RID: 4611
			private bool disposedValue;
		}

		// Token: 0x0200052B RID: 1323
		[Nullable(0)]
		protected sealed class Page
		{
			// Token: 0x17000672 RID: 1650
			// (get) Token: 0x06001D31 RID: 7473 RVA: 0x0005FD84 File Offset: 0x0005DF84
			public bool IsEmpty
			{
				get
				{
					PagedMemoryAllocator.FreeMem freeMem = this.freeList;
					return freeMem != null && freeMem.BaseOffset == 0U && freeMem.Size == this.Size;
				}
			}

			// Token: 0x17000673 RID: 1651
			// (get) Token: 0x06001D32 RID: 7474 RVA: 0x0005FDB3 File Offset: 0x0005DFB3
			public IntPtr BaseAddr { get; }

			// Token: 0x17000674 RID: 1652
			// (get) Token: 0x06001D33 RID: 7475 RVA: 0x0005FDBB File Offset: 0x0005DFBB
			public uint Size { get; }

			// Token: 0x17000675 RID: 1653
			// (get) Token: 0x06001D34 RID: 7476 RVA: 0x0005FDC3 File Offset: 0x0005DFC3
			public bool IsExecutable { get; }

			// Token: 0x06001D35 RID: 7477 RVA: 0x0005FDCC File Offset: 0x0005DFCC
			public Page(PagedMemoryAllocator owner, IntPtr baseAddr, uint size, bool isExecutable)
			{
				this.owner = owner;
				this.BaseAddr = baseAddr;
				this.Size = size;
				this.IsExecutable = isExecutable;
				this.freeList = new PagedMemoryAllocator.FreeMem
				{
					BaseOffset = 0U,
					Size = size,
					NextFree = null
				};
			}

			// Token: 0x06001D36 RID: 7478 RVA: 0x0005FE2C File Offset: 0x0005E02C
			public bool TryAllocate(uint size, uint align, [<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MaybeNullWhen(false)] out PagedMemoryAllocator.PageAllocation alloc)
			{
				object obj = this.sync;
				bool flag2;
				lock (obj)
				{
					ref PagedMemoryAllocator.FreeMem ptr = ref this.freeList;
					uint num = 0U;
					while (ptr != null)
					{
						uint num2 = ptr.BaseOffset % align;
						num2 = ((num2 != 0U) ? (align - num2) : num2);
						if (ptr.Size >= num2 + size)
						{
							num = num2;
							break;
						}
						ptr = ref ptr.NextFree;
					}
					if (ptr == null)
					{
						alloc = null;
						flag2 = false;
					}
					else
					{
						uint num3 = ptr.BaseOffset + num;
						if (num == 0U)
						{
							ptr.BaseOffset += size;
							ptr.Size -= size;
						}
						else
						{
							PagedMemoryAllocator.FreeMem freeMem = new PagedMemoryAllocator.FreeMem
							{
								BaseOffset = ptr.BaseOffset,
								Size = num,
								NextFree = ptr
							};
							ptr.BaseOffset += num + size;
							ptr.Size -= num + size;
							ptr = freeMem;
						}
						this.NormalizeFreeList();
						alloc = new PagedMemoryAllocator.PageAllocation(this, num3, (int)size);
						flag2 = true;
					}
				}
				return flag2;
			}

			// Token: 0x06001D37 RID: 7479 RVA: 0x0005FF44 File Offset: 0x0005E144
			private void NormalizeFreeList()
			{
				ref PagedMemoryAllocator.FreeMem ptr = ref this.freeList;
				while (ptr != null)
				{
					if (ptr.Size <= 0U)
					{
						ptr = ptr.NextFree;
					}
					else
					{
						PagedMemoryAllocator.FreeMem nextFree = ptr.NextFree;
						if (nextFree != null && nextFree.BaseOffset == ptr.BaseOffset + ptr.Size)
						{
							ptr.Size += nextFree.Size;
							ptr.NextFree = nextFree.NextFree;
						}
						else
						{
							ptr = ref ptr.NextFree;
						}
					}
				}
			}

			// Token: 0x06001D38 RID: 7480 RVA: 0x0005FFC0 File Offset: 0x0005E1C0
			internal void FreeMem(uint offset, uint size)
			{
				object obj = this.sync;
				lock (obj)
				{
					ref PagedMemoryAllocator.FreeMem ptr = ref this.freeList;
					while (ptr != null && ptr.BaseOffset <= offset)
					{
						ptr = ref ptr.NextFree;
					}
					ptr = new PagedMemoryAllocator.FreeMem
					{
						BaseOffset = offset,
						Size = size,
						NextFree = ptr
					};
					this.NormalizeFreeList();
					if (this.IsEmpty)
					{
						this.owner.RegisterForCleanup(this);
					}
				}
			}

			// Token: 0x04001204 RID: 4612
			private readonly PagedMemoryAllocator owner;

			// Token: 0x04001205 RID: 4613
			private readonly object sync = new object();

			// Token: 0x04001206 RID: 4614
			[Nullable(2)]
			private PagedMemoryAllocator.FreeMem freeList;
		}

		// Token: 0x0200052C RID: 1324
		[NullableContext(0)]
		private readonly struct PageComparer : IComparer<PagedMemoryAllocator.Page>
		{
			// Token: 0x06001D39 RID: 7481 RVA: 0x00060050 File Offset: 0x0005E250
			[NullableContext(2)]
			public int Compare(PagedMemoryAllocator.Page x, PagedMemoryAllocator.Page y)
			{
				if (x == y)
				{
					return 0;
				}
				if (x == null)
				{
					return 1;
				}
				if (y == null)
				{
					return -1;
				}
				return ((long)x.BaseAddr).CompareTo((long)y.BaseAddr);
			}
		}

		// Token: 0x0200052D RID: 1325
		[NullableContext(0)]
		private readonly struct PageAddrComparable : IComparable<PagedMemoryAllocator.Page>
		{
			// Token: 0x06001D3A RID: 7482 RVA: 0x0006008B File Offset: 0x0005E28B
			public PageAddrComparable(IntPtr addr)
			{
				this.addr = addr;
			}

			// Token: 0x06001D3B RID: 7483 RVA: 0x00060094 File Offset: 0x0005E294
			[NullableContext(2)]
			public int CompareTo(PagedMemoryAllocator.Page other)
			{
				if (other == null)
				{
					return 1;
				}
				return ((long)this.addr).CompareTo((long)other.BaseAddr);
			}

			// Token: 0x0400120A RID: 4618
			private readonly IntPtr addr;
		}
	}
}
