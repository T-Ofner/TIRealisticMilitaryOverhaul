using System;
using System.Buffers;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using Microsoft.Win32.SafeHandles;
using MonoMod.Core.Interop;
using MonoMod.Core.Platforms.Memory;
using MonoMod.Core.Utils;
using MonoMod.Utils;

namespace MonoMod.Core.Platforms.Systems
{
	// Token: 0x020004F7 RID: 1271
	[NullableContext(1)]
	[Nullable(0)]
	internal sealed class LinuxSystem : ISystem, IInitialize<IArchitecture>
	{
		// Token: 0x17000629 RID: 1577
		// (get) Token: 0x06001C0D RID: 7181 RVA: 0x0005A4BB File Offset: 0x000586BB
		public OSKind Target
		{
			get
			{
				return OSKind.Linux;
			}
		}

		// Token: 0x1700062A RID: 1578
		// (get) Token: 0x06001C0E RID: 7182 RVA: 0x0005A4BF File Offset: 0x000586BF
		public SystemFeature Features
		{
			get
			{
				return SystemFeature.RWXPages | SystemFeature.RXPages;
			}
		}

		// Token: 0x1700062B RID: 1579
		// (get) Token: 0x06001C0F RID: 7183 RVA: 0x0005A4C2 File Offset: 0x000586C2
		public Abi? DefaultAbi
		{
			get
			{
				return new Abi?(this.defaultAbi);
			}
		}

		// Token: 0x06001C10 RID: 7184 RVA: 0x0005A4CF File Offset: 0x000586CF
		[return: Nullable(new byte[] { 1, 2 })]
		public IEnumerable<string> EnumerateLoadedModuleFiles()
		{
			return from ProcessModule m in Process.GetCurrentProcess().Modules
				select m.FileName;
		}

		// Token: 0x1700062C RID: 1580
		// (get) Token: 0x06001C11 RID: 7185 RVA: 0x0005A504 File Offset: 0x00058704
		public IMemoryAllocator MemoryAllocator
		{
			get
			{
				return this.allocator;
			}
		}

		// Token: 0x06001C12 RID: 7186 RVA: 0x0005A50C File Offset: 0x0005870C
		public LinuxSystem()
		{
			this.PageSize = (IntPtr)Unix.Sysconf(Unix.SysconfName.PageSize);
			this.allocator = new LinuxSystem.MmapPagedMemoryAllocator(this.PageSize);
			if (PlatformDetection.Architecture == ArchitectureKind.x86_64)
			{
				global::System.ReadOnlyMemory<SpecialArgumentKind> readOnlyMemory = new SpecialArgumentKind[]
				{
					SpecialArgumentKind.ReturnBuffer,
					SpecialArgumentKind.ThisPointer,
					SpecialArgumentKind.UserArguments
				};
				Classifier classifier;
				if ((classifier = LinuxSystem.<>O.<0>__ClassifyAMD64) == null)
				{
					classifier = (LinuxSystem.<>O.<0>__ClassifyAMD64 = new Classifier(SystemVABI.ClassifyAMD64));
				}
				this.defaultAbi = new Abi(readOnlyMemory, classifier, true);
				return;
			}
			throw new NotImplementedException();
		}

		// Token: 0x06001C13 RID: 7187 RVA: 0x0005A588 File Offset: 0x00058788
		[return: NativeInteger]
		public IntPtr GetSizeOfReadableMemory(IntPtr start, [NativeInteger] IntPtr guess)
		{
			IntPtr intPtr = this.allocator.RoundDownToPageBoundary(start);
			if (!LinuxSystem.MmapPagedMemoryAllocator.PageReadable(intPtr))
			{
				return (IntPtr)0;
			}
			intPtr += this.PageSize;
			IntPtr intPtr2 = intPtr - start;
			while (intPtr2 < guess)
			{
				if (!LinuxSystem.MmapPagedMemoryAllocator.PageReadable(intPtr))
				{
					return intPtr2;
				}
				intPtr2 += this.PageSize;
				intPtr += this.PageSize;
			}
			return intPtr2;
		}

		// Token: 0x06001C14 RID: 7188 RVA: 0x0005A5E0 File Offset: 0x000587E0
		[NullableContext(0)]
		public unsafe void PatchData(PatchTargetKind patchKind, IntPtr patchTarget, global::System.ReadOnlySpan<byte> data, global::System.Span<byte> backup)
		{
			if (patchKind == PatchTargetKind.Executable)
			{
				this.ProtectRWX(patchTarget, (IntPtr)data.Length);
			}
			else
			{
				this.ProtectRW(patchTarget, (IntPtr)data.Length);
			}
			global::System.Span<byte> span = new global::System.Span<byte>((void*)patchTarget, data.Length);
			span.TryCopyTo(backup);
			data.CopyTo(span);
		}

		// Token: 0x06001C15 RID: 7189 RVA: 0x0005A638 File Offset: 0x00058838
		private void RoundToPageBoundary([NativeInteger] ref IntPtr addr, [NativeInteger] ref IntPtr size)
		{
			IntPtr intPtr = this.allocator.RoundDownToPageBoundary(addr);
			size += addr - intPtr;
			addr = intPtr;
		}

		// Token: 0x06001C16 RID: 7190 RVA: 0x0005A65F File Offset: 0x0005885F
		private void ProtectRW(IntPtr addr, [NativeInteger] IntPtr size)
		{
			this.RoundToPageBoundary(ref addr, ref size);
			if (Unix.Mprotect(addr, (UIntPtr)size, Unix.Protection.Read | Unix.Protection.Write) != 0)
			{
				throw new Win32Exception(Unix.Errno);
			}
		}

		// Token: 0x06001C17 RID: 7191 RVA: 0x0005A680 File Offset: 0x00058880
		private void ProtectRWX(IntPtr addr, [NativeInteger] IntPtr size)
		{
			this.RoundToPageBoundary(ref addr, ref size);
			if (Unix.Mprotect(addr, (UIntPtr)size, Unix.Protection.Read | Unix.Protection.Write | Unix.Protection.Execute) != 0)
			{
				throw new Win32Exception(Unix.Errno);
			}
		}

		// Token: 0x06001C18 RID: 7192 RVA: 0x0005A6A1 File Offset: 0x000588A1
		void IInitialize<IArchitecture>.Initialize(IArchitecture value)
		{
			this.arch = value;
		}

		// Token: 0x1700062D RID: 1581
		// (get) Token: 0x06001C19 RID: 7193 RVA: 0x0005A6AC File Offset: 0x000588AC
		[Nullable(2)]
		public INativeExceptionHelper NativeExceptionHelper
		{
			[NullableContext(2)]
			get
			{
				PosixExceptionHelper posixExceptionHelper;
				if ((posixExceptionHelper = this.lazyNativeExceptionHelper) == null)
				{
					posixExceptionHelper = (this.lazyNativeExceptionHelper = this.CreateNativeExceptionHelper());
				}
				return posixExceptionHelper;
			}
		}

		// Token: 0x1700062E RID: 1582
		// (get) Token: 0x06001C1A RID: 7194 RVA: 0x0005A6D2 File Offset: 0x000588D2
		[Nullable(0)]
		private unsafe static global::System.ReadOnlySpan<byte> NEHTempl
		{
			[NullableContext(0)]
			get
			{
				return new global::System.ReadOnlySpan<byte>((void*)(&<1e2275ac-d19d-4a28-b6b9-9eaed3966103><PrivateImplementationDetails>.93CA2598B856E56332AD9FCA06FE4AE26CF02ED7D37C8C4D790EDFC53FB9DA81), 26);
			}
		}

		// Token: 0x06001C1B RID: 7195 RVA: 0x0005A6E0 File Offset: 0x000588E0
		private unsafe PosixExceptionHelper CreateNativeExceptionHelper()
		{
			Helpers.Assert(this.arch != null, null, "arch is not null");
			if (this.arch.Target == ArchitectureKind.x86_64)
			{
				string text = "exhelper_linux_x86_64.so";
				string text2 = text;
				byte[] array = ArrayPool<byte>.Shared.Rent(LinuxSystem.NEHTempl.Length + 1);
				int num;
				string @string;
				try
				{
					array.AsSpan<byte>().Clear();
					LinuxSystem.NEHTempl.CopyTo(array);
					try
					{
						byte[] array2;
						byte* ptr;
						if ((array2 = array) == null || array2.Length == 0)
						{
							ptr = null;
						}
						else
						{
							ptr = &array2[0];
						}
						num = Unix.MkSTemp(ptr);
					}
					finally
					{
						byte[] array2 = null;
					}
					if (num == -1)
					{
						int errno = Unix.Errno;
						Win32Exception ex = new Win32Exception(errno);
						bool flag;
						<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogErrorStringHandler debugLogErrorStringHandler = new <1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogErrorStringHandler(55, 2, out flag);
						if (flag)
						{
							debugLogErrorStringHandler.AppendLiteral("Could not create temp file for NativeExceptionHelper: ");
							debugLogErrorStringHandler.AppendFormatted<int>(errno);
							debugLogErrorStringHandler.AppendLiteral(" ");
							debugLogErrorStringHandler.AppendFormatted<Win32Exception>(ex);
						}
						<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.Error(ref debugLogErrorStringHandler);
						throw ex;
					}
					@string = Encoding.UTF8.GetString(array, 0, LinuxSystem.NEHTempl.Length);
				}
				finally
				{
					ArrayPool<byte>.Shared.Return(array, false);
				}
				using (SafeFileHandle safeFileHandle = new SafeFileHandle((IntPtr)num, true))
				{
					using (FileStream fileStream = new FileStream(safeFileHandle, FileAccess.Write))
					{
						using (Stream manifestResourceStream = Assembly.GetExecutingAssembly().GetManifestResourceStream(text2))
						{
							Helpers.Assert(manifestResourceStream != null, null, "embedded is not null");
							manifestResourceStream.CopyTo(fileStream);
						}
					}
				}
				return PosixExceptionHelper.CreateHelper(this.arch, @string);
			}
			throw new NotImplementedException("No exception helper for current arch");
		}

		// Token: 0x0400116E RID: 4462
		private readonly Abi defaultAbi;

		// Token: 0x0400116F RID: 4463
		[NativeInteger]
		private readonly IntPtr PageSize;

		// Token: 0x04001170 RID: 4464
		private readonly LinuxSystem.MmapPagedMemoryAllocator allocator;

		// Token: 0x04001171 RID: 4465
		[Nullable(2)]
		private IArchitecture arch;

		// Token: 0x04001172 RID: 4466
		[Nullable(2)]
		private PosixExceptionHelper lazyNativeExceptionHelper;

		// Token: 0x020004F8 RID: 1272
		[Nullable(0)]
		private sealed class MmapPagedMemoryAllocator : PagedMemoryAllocator
		{
			// Token: 0x06001C1C RID: 7196 RVA: 0x0005A8C4 File Offset: 0x00058AC4
			public MmapPagedMemoryAllocator([NativeInteger] IntPtr pageSize)
				: base(pageSize)
			{
			}

			// Token: 0x06001C1D RID: 7197 RVA: 0x0005A8D4 File Offset: 0x00058AD4
			unsafe static MmapPagedMemoryAllocator()
			{
				IntPtr intPtr = stackalloc byte[(UIntPtr)8];
				if (Unix.Pipe2(intPtr, Unix.PipeFlags.CloseOnExec) == -1)
				{
					throw new Win32Exception(Unix.Errno, "Failed to create pipe for page probes");
				}
				LinuxSystem.MmapPagedMemoryAllocator.PageProbePipeReadFD = *intPtr;
				LinuxSystem.MmapPagedMemoryAllocator.PageProbePipeWriteFD = *(intPtr + 4);
			}

			// Token: 0x06001C1E RID: 7198 RVA: 0x0005A914 File Offset: 0x00058B14
			public unsafe static bool PageAllocated([NativeInteger] IntPtr page)
			{
				byte b;
				if (Unix.Mincore(page, (UIntPtr)((IntPtr)1), &b) != -1)
				{
					return true;
				}
				int errno = Unix.Errno;
				if (errno == 12)
				{
					return false;
				}
				if (errno == 38)
				{
					throw new LinuxSystem.MmapPagedMemoryAllocator.SyscallNotImplementedException();
				}
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(48, 1);
				defaultInterpolatedStringHandler.AppendLiteral("Got unimplemented errno for mincore(2); errno = ");
				defaultInterpolatedStringHandler.AppendFormatted<int>(errno);
				throw new NotImplementedException(defaultInterpolatedStringHandler.ToStringAndClear());
			}

			// Token: 0x06001C1F RID: 7199 RVA: 0x0005A974 File Offset: 0x00058B74
			public unsafe static bool PageReadable([NativeInteger] IntPtr page)
			{
				if (Unix.Write(LinuxSystem.MmapPagedMemoryAllocator.PageProbePipeWriteFD, page, (IntPtr)1) == (IntPtr)(-1))
				{
					int errno = Unix.Errno;
					if (errno == 14)
					{
						return false;
					}
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(46, 1);
					defaultInterpolatedStringHandler.AppendLiteral("Got unimplemented errno for write(2); errno = ");
					defaultInterpolatedStringHandler.AppendFormatted<int>(errno);
					throw new NotImplementedException(defaultInterpolatedStringHandler.ToStringAndClear());
				}
				else
				{
					byte b;
					if (Unix.Read(LinuxSystem.MmapPagedMemoryAllocator.PageProbePipeReadFD, new IntPtr((void*)(&b)), (IntPtr)1) == (IntPtr)(-1))
					{
						throw new Win32Exception("Failed to clean up page probe pipe after successful page probe");
					}
					return true;
				}
			}

			// Token: 0x06001C20 RID: 7200 RVA: 0x0005A9F0 File Offset: 0x00058BF0
			protected override bool TryAllocateNewPage(AllocationRequest request, [<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MaybeNullWhen(false)] out IAllocatedMemory allocated)
			{
				Unix.Protection protection = (request.Executable ? Unix.Protection.Execute : Unix.Protection.None);
				protection |= Unix.Protection.Read | Unix.Protection.Write;
				IntPtr intPtr = Unix.Mmap(IntPtr.Zero, (UIntPtr)base.PageSize, protection, Unix.MmapFlags.Private | Unix.MmapFlags.Anonymous, -1, 0);
				long num = (long)intPtr;
				bool flag = num - -1L <= 1L;
				if (flag)
				{
					int errno = Unix.Errno;
					<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogErrorStringHandler debugLogErrorStringHandler = new <1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogErrorStringHandler(28, 2, out flag);
					if (flag)
					{
						debugLogErrorStringHandler.AppendLiteral("Error creating allocation: ");
						debugLogErrorStringHandler.AppendFormatted<int>(errno);
						debugLogErrorStringHandler.AppendLiteral(" ");
						debugLogErrorStringHandler.AppendFormatted(new Win32Exception(errno).Message);
					}
					<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.Error(ref debugLogErrorStringHandler);
					allocated = null;
					return false;
				}
				PagedMemoryAllocator.Page page = new PagedMemoryAllocator.Page(this, intPtr, (uint)base.PageSize, request.Executable);
				base.InsertAllocatedPage(page);
				PagedMemoryAllocator.PageAllocation pageAllocation;
				if (!page.TryAllocate((uint)request.Size, (uint)request.Alignment, out pageAllocation))
				{
					base.RegisterForCleanup(page);
					allocated = null;
					return false;
				}
				allocated = pageAllocation;
				return true;
			}

			// Token: 0x06001C21 RID: 7201 RVA: 0x0005AADC File Offset: 0x00058CDC
			protected override bool TryAllocateNewPage(PositionedAllocationRequest request, [NativeInteger] IntPtr targetPage, [NativeInteger] IntPtr lowPageBound, [NativeInteger] IntPtr highPageBound, [<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MaybeNullWhen(false)] out IAllocatedMemory allocated)
			{
				if (!this.canTestPageAllocation)
				{
					allocated = null;
					return false;
				}
				Unix.Protection protection = (request.Base.Executable ? Unix.Protection.Execute : Unix.Protection.None);
				protection |= Unix.Protection.Read | Unix.Protection.Write;
				IntPtr intPtr = (IntPtr)request.Base.Size / base.PageSize + (IntPtr)1;
				IntPtr intPtr2 = targetPage - base.PageSize;
				IntPtr intPtr3 = targetPage;
				IntPtr intPtr4 = (IntPtr)(-1);
				try
				{
					IL_00C5:
					while (intPtr2 >= lowPageBound || intPtr3 <= highPageBound)
					{
						if (intPtr3 <= highPageBound)
						{
							for (IntPtr intPtr5 = (IntPtr)0; intPtr5 < intPtr; intPtr5++)
							{
								if (LinuxSystem.MmapPagedMemoryAllocator.PageAllocated(intPtr3 + base.PageSize * intPtr5))
								{
									intPtr3 += base.PageSize;
									goto IL_008E;
								}
							}
							intPtr4 = intPtr3;
							break;
						}
						IL_008E:
						if (intPtr2 >= lowPageBound)
						{
							for (IntPtr intPtr6 = (IntPtr)0; intPtr6 < intPtr; intPtr6++)
							{
								if (LinuxSystem.MmapPagedMemoryAllocator.PageAllocated(intPtr2 + base.PageSize * intPtr6))
								{
									intPtr2 -= base.PageSize;
									goto IL_00C5;
								}
							}
							intPtr4 = intPtr2;
							break;
						}
					}
				}
				catch (LinuxSystem.MmapPagedMemoryAllocator.SyscallNotImplementedException)
				{
					this.canTestPageAllocation = false;
					allocated = null;
					return false;
				}
				if (intPtr4 == (IntPtr)(-1))
				{
					allocated = null;
					return false;
				}
				IntPtr intPtr7 = Unix.Mmap(intPtr4, (UIntPtr)base.PageSize, protection, Unix.MmapFlags.Private | Unix.MmapFlags.Anonymous | Unix.MmapFlags.FixedNoReplace, -1, 0);
				long num = (long)intPtr7;
				bool flag = num - -1L <= 1L;
				if (flag)
				{
					allocated = null;
					return false;
				}
				PagedMemoryAllocator.Page page = new PagedMemoryAllocator.Page(this, intPtr7, (uint)base.PageSize, request.Base.Executable);
				base.InsertAllocatedPage(page);
				PagedMemoryAllocator.PageAllocation pageAllocation;
				if (!page.TryAllocate((uint)request.Base.Size, (uint)request.Base.Alignment, out pageAllocation))
				{
					base.RegisterForCleanup(page);
					allocated = null;
					return false;
				}
				if (pageAllocation.BaseAddress < request.LowBound || pageAllocation.BaseAddress + (IntPtr)pageAllocation.Size >= request.HighBound)
				{
					pageAllocation.Dispose();
					allocated = null;
					return false;
				}
				allocated = pageAllocation;
				return true;
			}

			// Token: 0x06001C22 RID: 7202 RVA: 0x0005ACC4 File Offset: 0x00058EC4
			protected override bool TryFreePage(PagedMemoryAllocator.Page page, [Nullable(2)] [<1e2275ac-d19d-4a28-b6b9-9eaed3966103>NotNullWhen(false)] out string errorMsg)
			{
				if (Unix.Munmap(page.BaseAddr, (UIntPtr)page.Size) != 0)
				{
					errorMsg = new Win32Exception(Unix.Errno).Message;
					return false;
				}
				errorMsg = null;
				return true;
			}

			// Token: 0x04001173 RID: 4467
			private static int PageProbePipeReadFD;

			// Token: 0x04001174 RID: 4468
			private static int PageProbePipeWriteFD;

			// Token: 0x04001175 RID: 4469
			private bool canTestPageAllocation = true;

			// Token: 0x020004F9 RID: 1273
			[NullableContext(0)]
			private sealed class SyscallNotImplementedException : Exception
			{
			}
		}

		// Token: 0x020004FA RID: 1274
		[CompilerGenerated]
		private static class <>O
		{
			// Token: 0x04001176 RID: 4470
			[Nullable(0)]
			public static Classifier <0>__ClassifyAMD64;
		}
	}
}
