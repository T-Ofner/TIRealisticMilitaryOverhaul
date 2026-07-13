using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace MonoMod.Core.Interop
{
	// Token: 0x020005C6 RID: 1478
	internal static class Unix
	{
		// Token: 0x06001EEE RID: 7918
		[DllImport("libc", CallingConvention = CallingConvention.Cdecl, EntryPoint = "read")]
		[return: NativeInteger]
		public static extern IntPtr Read(int fd, IntPtr buf, [NativeInteger] IntPtr count);

		// Token: 0x06001EEF RID: 7919
		[DllImport("libc", CallingConvention = CallingConvention.Cdecl, EntryPoint = "write")]
		[return: NativeInteger]
		public static extern IntPtr Write(int fd, IntPtr buf, [NativeInteger] IntPtr count);

		// Token: 0x06001EF0 RID: 7920
		[DllImport("libc", CallingConvention = CallingConvention.Cdecl, EntryPoint = "pipe2")]
		public unsafe static extern int Pipe2(int* pipefd, Unix.PipeFlags flags);

		// Token: 0x06001EF1 RID: 7921
		[DllImport("libc", CallingConvention = CallingConvention.Cdecl, EntryPoint = "mmap")]
		[return: NativeInteger]
		public static extern IntPtr Mmap(IntPtr addr, [NativeInteger] UIntPtr length, Unix.Protection prot, Unix.MmapFlags flags, int fd, int offset);

		// Token: 0x06001EF2 RID: 7922
		[DllImport("libc", CallingConvention = CallingConvention.Cdecl, EntryPoint = "munmap")]
		public static extern int Munmap(IntPtr addr, [NativeInteger] UIntPtr length);

		// Token: 0x06001EF3 RID: 7923
		[DllImport("libc", CallingConvention = CallingConvention.Cdecl, EntryPoint = "mprotect")]
		public static extern int Mprotect(IntPtr addr, [NativeInteger] UIntPtr len, Unix.Protection prot);

		// Token: 0x06001EF4 RID: 7924
		[DllImport("libc", CallingConvention = CallingConvention.Cdecl, EntryPoint = "sysconf")]
		public static extern long Sysconf(Unix.SysconfName name);

		// Token: 0x06001EF5 RID: 7925
		[DllImport("libc", CallingConvention = CallingConvention.Cdecl, EntryPoint = "mincore")]
		public unsafe static extern int Mincore(IntPtr addr, [NativeInteger] UIntPtr len, byte* vec);

		// Token: 0x06001EF6 RID: 7926
		[DllImport("libc", CallingConvention = CallingConvention.Cdecl, EntryPoint = "mkstemp")]
		public unsafe static extern int MkSTemp(byte* template);

		// Token: 0x06001EF7 RID: 7927
		[DllImport("libc", CallingConvention = CallingConvention.Cdecl)]
		public unsafe static extern int* __errno_location();

		// Token: 0x17000712 RID: 1810
		// (get) Token: 0x06001EF8 RID: 7928 RVA: 0x000638CE File Offset: 0x00061ACE
		public unsafe static int Errno
		{
			get
			{
				return *Unix.__errno_location();
			}
		}

		// Token: 0x040014D0 RID: 5328
		[Nullable(1)]
		public const string LibC = "libc";

		// Token: 0x020005C7 RID: 1479
		[Flags]
		public enum PipeFlags
		{
			// Token: 0x040014D2 RID: 5330
			CloseOnExec = 524288
		}

		// Token: 0x020005C8 RID: 1480
		[Flags]
		public enum Protection
		{
			// Token: 0x040014D4 RID: 5332
			None = 0,
			// Token: 0x040014D5 RID: 5333
			Read = 1,
			// Token: 0x040014D6 RID: 5334
			Write = 2,
			// Token: 0x040014D7 RID: 5335
			Execute = 4
		}

		// Token: 0x020005C9 RID: 1481
		[Flags]
		public enum MmapFlags
		{
			// Token: 0x040014D9 RID: 5337
			Shared = 1,
			// Token: 0x040014DA RID: 5338
			Private = 2,
			// Token: 0x040014DB RID: 5339
			SharedValidate = 3,
			// Token: 0x040014DC RID: 5340
			Fixed = 16,
			// Token: 0x040014DD RID: 5341
			Anonymous = 32,
			// Token: 0x040014DE RID: 5342
			GrowsDown = 256,
			// Token: 0x040014DF RID: 5343
			DenyWrite = 2048,
			// Token: 0x040014E0 RID: 5344
			[Obsolete("Use Protection.Execute instead", true)]
			Executable = 4096,
			// Token: 0x040014E1 RID: 5345
			Locked = 8192,
			// Token: 0x040014E2 RID: 5346
			NoReserve = 16384,
			// Token: 0x040014E3 RID: 5347
			Populate = 32768,
			// Token: 0x040014E4 RID: 5348
			NonBlock = 65536,
			// Token: 0x040014E5 RID: 5349
			Stack = 131072,
			// Token: 0x040014E6 RID: 5350
			HugeTLB = 262144,
			// Token: 0x040014E7 RID: 5351
			Sync = 524288,
			// Token: 0x040014E8 RID: 5352
			FixedNoReplace = 1048576
		}

		// Token: 0x020005CA RID: 1482
		public enum SysconfName
		{
			// Token: 0x040014EA RID: 5354
			ArgMax,
			// Token: 0x040014EB RID: 5355
			ChildMax,
			// Token: 0x040014EC RID: 5356
			ClockTick,
			// Token: 0x040014ED RID: 5357
			NGroupsMax,
			// Token: 0x040014EE RID: 5358
			OpenMax,
			// Token: 0x040014EF RID: 5359
			StreamMax,
			// Token: 0x040014F0 RID: 5360
			TZNameMax,
			// Token: 0x040014F1 RID: 5361
			JobControl,
			// Token: 0x040014F2 RID: 5362
			SavedIds,
			// Token: 0x040014F3 RID: 5363
			RealtimeSignals,
			// Token: 0x040014F4 RID: 5364
			PriorityScheduling,
			// Token: 0x040014F5 RID: 5365
			Timers,
			// Token: 0x040014F6 RID: 5366
			AsyncIO,
			// Token: 0x040014F7 RID: 5367
			PrioritizedIO,
			// Token: 0x040014F8 RID: 5368
			SynchronizedIO,
			// Token: 0x040014F9 RID: 5369
			FSync,
			// Token: 0x040014FA RID: 5370
			MappedFiles,
			// Token: 0x040014FB RID: 5371
			MemLock,
			// Token: 0x040014FC RID: 5372
			MemLockRange,
			// Token: 0x040014FD RID: 5373
			MemoryProtection,
			// Token: 0x040014FE RID: 5374
			MessagePassing,
			// Token: 0x040014FF RID: 5375
			Semaphores,
			// Token: 0x04001500 RID: 5376
			SharedMemoryObjects,
			// Token: 0x04001501 RID: 5377
			AIOListIOMax,
			// Token: 0x04001502 RID: 5378
			AIOMax,
			// Token: 0x04001503 RID: 5379
			AIOPrioDeltaMax,
			// Token: 0x04001504 RID: 5380
			DelayTimerMax,
			// Token: 0x04001505 RID: 5381
			MQOpenMax,
			// Token: 0x04001506 RID: 5382
			MQPrioMax,
			// Token: 0x04001507 RID: 5383
			Version,
			// Token: 0x04001508 RID: 5384
			PageSize,
			// Token: 0x04001509 RID: 5385
			RTSigMax,
			// Token: 0x0400150A RID: 5386
			SemNSemsMax,
			// Token: 0x0400150B RID: 5387
			SemValueMax,
			// Token: 0x0400150C RID: 5388
			SigQueueMax,
			// Token: 0x0400150D RID: 5389
			TimerMax
		}
	}
}
