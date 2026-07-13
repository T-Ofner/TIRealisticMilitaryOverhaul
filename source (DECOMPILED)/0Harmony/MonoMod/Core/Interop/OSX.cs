using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using MonoMod.Logs;
using MonoMod.Utils;

namespace MonoMod.Core.Interop
{
	// Token: 0x020005B5 RID: 1461
	internal static class OSX
	{
		// Token: 0x06001EC0 RID: 7872
		[DllImport("libSystem", EntryPoint = "getpagesize")]
		public static extern int GetPageSize();

		// Token: 0x06001EC1 RID: 7873
		[DllImport("libSystem")]
		public unsafe static extern void sys_icache_invalidate(void* start, [NativeInteger] UIntPtr size);

		// Token: 0x06001EC2 RID: 7874
		[DllImport("libSystem", CallingConvention = CallingConvention.Cdecl, EntryPoint = "mkstemp")]
		public unsafe static extern int MkSTemp(byte* template);

		// Token: 0x06001EC3 RID: 7875
		[DllImport("libSystem", CallingConvention = CallingConvention.Cdecl)]
		public unsafe static extern int* __error();

		// Token: 0x1700070A RID: 1802
		// (get) Token: 0x06001EC4 RID: 7876 RVA: 0x000634A2 File Offset: 0x000616A2
		public unsafe static int Errno
		{
			get
			{
				return *OSX.__error();
			}
		}

		// Token: 0x06001EC5 RID: 7877
		[DllImport("libSystem")]
		public unsafe static extern OSX.kern_return_t mach_vm_region_recurse(int targetTask, [In] [Out] ulong* address, [Out] ulong* size, [In] [Out] int* nestingDepth, [Out] OSX.vm_region_submap_short_info_64* info, [In] [Out] int* infoSize);

		// Token: 0x06001EC6 RID: 7878
		[DllImport("libSystem")]
		public static extern OSX.kern_return_t mach_vm_protect(int targetTask, ulong address, ulong size, OSX.boolean_t setMax, OSX.vm_prot_t protection);

		// Token: 0x06001EC7 RID: 7879
		[DllImport("libSystem")]
		public unsafe static extern OSX.kern_return_t mach_vm_allocate(int targetTask, [In] [Out] ulong* address, ulong size, OSX.vm_flags flags);

		// Token: 0x06001EC8 RID: 7880
		[DllImport("libSystem")]
		public unsafe static extern OSX.kern_return_t mach_vm_map(int targetTask, [In] [Out] ulong* address, ulong size, ulong mask, OSX.vm_flags flags, int @object, ulong offset, OSX.boolean_t copy, OSX.vm_prot_t curProt, OSX.vm_prot_t maxProt, OSX.vm_inherit_t inheritance);

		// Token: 0x06001EC9 RID: 7881
		[DllImport("libSystem")]
		public unsafe static extern OSX.kern_return_t mach_vm_remap(int targetTask, [In] [Out] ulong* targetAddress, ulong size, ulong offset, OSX.vm_flags flags, int srcTask, ulong srcAddress, OSX.boolean_t copy, [Out] OSX.vm_prot_t* curProt, [Out] OSX.vm_prot_t* maxProt, OSX.vm_inherit_t inherit);

		// Token: 0x06001ECA RID: 7882
		[DllImport("libSystem")]
		public unsafe static extern OSX.kern_return_t mach_make_memory_entry_64(int targetTask, [In] [Out] ulong* size, ulong offset, OSX.vm_prot_t permission, int* objectHandle, int parentHandle);

		// Token: 0x06001ECB RID: 7883
		[DllImport("libSystem")]
		public static extern OSX.kern_return_t mach_vm_deallocate(int targetTask, ulong address, ulong size);

		// Token: 0x06001ECC RID: 7884 RVA: 0x000634AC File Offset: 0x000616AC
		public unsafe static int mach_task_self()
		{
			int* ptr = OSX.mach_task_self_;
			if (ptr == null)
			{
				IntPtr intPtr = DynDll.OpenLibrary("libSystem");
				try
				{
					ptr = (OSX.mach_task_self_ = (int*)(void*)intPtr.GetExport("mach_task_self_"));
				}
				finally
				{
					DynDll.CloseLibrary(intPtr);
				}
			}
			return *ptr;
		}

		// Token: 0x06001ECD RID: 7885
		[DllImport("libSystem")]
		public unsafe static extern OSX.kern_return_t task_info(int targetTask, OSX.task_flavor_t flavor, [Out] OSX.task_dyld_info* taskInfoOut, int* taskInfoCnt);

		// Token: 0x06001ECE RID: 7886 RVA: 0x00063504 File Offset: 0x00061704
		public static OSX.VmProtFmtProxy P(OSX.vm_prot_t prot)
		{
			return new OSX.VmProtFmtProxy(prot);
		}

		// Token: 0x04001471 RID: 5233
		[Nullable(1)]
		public const string LibSystem = "libSystem";

		// Token: 0x04001472 RID: 5234
		private unsafe static int* mach_task_self_;

		// Token: 0x020005B6 RID: 1462
		[StructLayout(LayoutKind.Sequential, Pack = 4)]
		public struct vm_region_submap_short_info_64
		{
			// Token: 0x1700070B RID: 1803
			// (get) Token: 0x06001ECF RID: 7887 RVA: 0x0006350C File Offset: 0x0006170C
			public unsafe static int Count
			{
				get
				{
					return sizeof(OSX.vm_region_submap_short_info_64) / 4;
				}
			}

			// Token: 0x04001473 RID: 5235
			public OSX.vm_prot_t protection;

			// Token: 0x04001474 RID: 5236
			public OSX.vm_prot_t max_protection;

			// Token: 0x04001475 RID: 5237
			public OSX.vm_inherit_t inheritance;

			// Token: 0x04001476 RID: 5238
			public ulong offset;

			// Token: 0x04001477 RID: 5239
			public uint user_tag;

			// Token: 0x04001478 RID: 5240
			public uint ref_count;

			// Token: 0x04001479 RID: 5241
			public ushort shadow_depth;

			// Token: 0x0400147A RID: 5242
			public byte external_pager;

			// Token: 0x0400147B RID: 5243
			public OSX.ShareMode share_mode;

			// Token: 0x0400147C RID: 5244
			public OSX.boolean_t is_submap;

			// Token: 0x0400147D RID: 5245
			public OSX.vm_behavior_t behavior;

			// Token: 0x0400147E RID: 5246
			public uint object_id;

			// Token: 0x0400147F RID: 5247
			public ushort user_wired_count;
		}

		// Token: 0x020005B7 RID: 1463
		public enum ShareMode : byte
		{
			// Token: 0x04001481 RID: 5249
			COW = 1,
			// Token: 0x04001482 RID: 5250
			Private,
			// Token: 0x04001483 RID: 5251
			Empty,
			// Token: 0x04001484 RID: 5252
			Shared,
			// Token: 0x04001485 RID: 5253
			TrueShared,
			// Token: 0x04001486 RID: 5254
			PrivateAliased,
			// Token: 0x04001487 RID: 5255
			SharedAliased,
			// Token: 0x04001488 RID: 5256
			LargePage
		}

		// Token: 0x020005B8 RID: 1464
		[StructLayout(LayoutKind.Sequential, Pack = 4)]
		public struct task_dyld_info
		{
			// Token: 0x1700070C RID: 1804
			// (get) Token: 0x06001ED0 RID: 7888 RVA: 0x00063516 File Offset: 0x00061716
			public unsafe OSX.dyld_all_image_infos* all_image_infos
			{
				get
				{
					return this.all_image_info_addr;
				}
			}

			// Token: 0x1700070D RID: 1805
			// (get) Token: 0x06001ED1 RID: 7889 RVA: 0x0006351F File Offset: 0x0006171F
			public unsafe static int Count
			{
				get
				{
					return sizeof(OSX.task_dyld_info) / 4;
				}
			}

			// Token: 0x04001489 RID: 5257
			public ulong all_image_info_addr;

			// Token: 0x0400148A RID: 5258
			public ulong all_image_info_size;

			// Token: 0x0400148B RID: 5259
			public OSX.task_dyld_all_image_info_format all_image_info_format;
		}

		// Token: 0x020005B9 RID: 1465
		public struct dyld_all_image_infos
		{
			// Token: 0x1700070E RID: 1806
			// (get) Token: 0x06001ED2 RID: 7890 RVA: 0x00063529 File Offset: 0x00061729
			public unsafe global::System.ReadOnlySpan<OSX.dyld_image_info> InfoArray
			{
				get
				{
					return new global::System.ReadOnlySpan<OSX.dyld_image_info>((void*)this.infoArray, (int)this.infoArrayCount);
				}
			}

			// Token: 0x0400148C RID: 5260
			public uint version;

			// Token: 0x0400148D RID: 5261
			public uint infoArrayCount;

			// Token: 0x0400148E RID: 5262
			public unsafe OSX.dyld_image_info* infoArray;
		}

		// Token: 0x020005BA RID: 1466
		public struct dyld_image_info
		{
			// Token: 0x0400148F RID: 5263
			public unsafe void* imageLoadAddress;

			// Token: 0x04001490 RID: 5264
			public PCSTR imageFilePath;

			// Token: 0x04001491 RID: 5265
			[NativeInteger]
			public UIntPtr imageFileModDate;
		}

		// Token: 0x020005BB RID: 1467
		public enum task_dyld_all_image_info_format
		{
			// Token: 0x04001493 RID: 5267
			Bits32,
			// Token: 0x04001494 RID: 5268
			Bits64
		}

		// Token: 0x020005BC RID: 1468
		public enum task_flavor_t : uint
		{
			// Token: 0x04001496 RID: 5270
			DyldInfo = 17U
		}

		// Token: 0x020005BD RID: 1469
		public enum vm_region_flavor_t
		{
			// Token: 0x04001498 RID: 5272
			BasicInfo64 = 9
		}

		// Token: 0x020005BE RID: 1470
		[Flags]
		public enum vm_prot_t
		{
			// Token: 0x0400149A RID: 5274
			None = 0,
			// Token: 0x0400149B RID: 5275
			Read = 1,
			// Token: 0x0400149C RID: 5276
			Write = 2,
			// Token: 0x0400149D RID: 5277
			Execute = 4,
			// Token: 0x0400149E RID: 5278
			Default = 3,
			// Token: 0x0400149F RID: 5279
			All = 7,
			// Token: 0x040014A0 RID: 5280
			[Obsolete("Only used for memory_object_lock_request. Invalid otherwise.")]
			NoChange = 8,
			// Token: 0x040014A1 RID: 5281
			Copy = 16,
			// Token: 0x040014A2 RID: 5282
			WantsCopy = 16,
			// Token: 0x040014A3 RID: 5283
			[Obsolete("Invalid value. Indicates that other bits are to be applied as mask to actual bits.")]
			IsMask = 64,
			// Token: 0x040014A4 RID: 5284
			[Obsolete("Invalid value. Tells mprotect to not set Read. Used for execute-only.")]
			StripRead = 128,
			// Token: 0x040014A5 RID: 5285
			[Obsolete("Invalid value. Use only for mprotect.")]
			ExecuteOnly = 132
		}

		// Token: 0x020005BF RID: 1471
		public struct VmProtFmtProxy : IDebugFormattable
		{
			// Token: 0x06001ED3 RID: 7891 RVA: 0x0006353C File Offset: 0x0006173C
			public VmProtFmtProxy(OSX.vm_prot_t value)
			{
				this.value = value;
			}

			// Token: 0x06001ED4 RID: 7892 RVA: 0x00063548 File Offset: 0x00061748
			public unsafe bool TryFormatInto(global::System.Span<char> span, out int wrote)
			{
				int num = 0;
				if (this.value.Has(OSX.vm_prot_t.NoChange))
				{
					if (span.Slice(num).Length < 1)
					{
						wrote = num;
						return false;
					}
					*span[num++] = '~';
				}
				if (span.Slice(num).Length < 3)
				{
					wrote = 0;
					return false;
				}
				*span[num++] = (this.value.Has(OSX.vm_prot_t.Read) ? 'r' : '-');
				*span[num++] = (this.value.Has(OSX.vm_prot_t.Write) ? 'w' : '-');
				*span[num++] = (this.value.Has(OSX.vm_prot_t.Execute) ? 'x' : '-');
				if (this.value.Has(OSX.vm_prot_t.StripRead))
				{
					if (span.Slice(num).Length < 1)
					{
						wrote = num;
						return false;
					}
					*span[num++] = '!';
				}
				if (this.value.Has(OSX.vm_prot_t.Copy))
				{
					if (span.Slice(num).Length < 1)
					{
						wrote = num;
						return false;
					}
					*span[num++] = 'c';
				}
				if (this.value.Has(OSX.vm_prot_t.IsMask))
				{
					if (span.Slice(num).Length < " (mask)".Length)
					{
						wrote = num;
						return false;
					}
					" (mask)".AsSpan().CopyTo(span.Slice(num));
					num += " (mask)".Length;
				}
				wrote = num;
				return true;
			}

			// Token: 0x040014A6 RID: 5286
			private readonly OSX.vm_prot_t value;
		}

		// Token: 0x020005C0 RID: 1472
		[Flags]
		public enum vm_flags
		{
			// Token: 0x040014A8 RID: 5288
			Fixed = 0,
			// Token: 0x040014A9 RID: 5289
			Anywhere = 1,
			// Token: 0x040014AA RID: 5290
			Purgable = 2,
			// Token: 0x040014AB RID: 5291
			Chunk4GB = 4,
			// Token: 0x040014AC RID: 5292
			RandomAddr = 8,
			// Token: 0x040014AD RID: 5293
			NoCache = 16,
			// Token: 0x040014AE RID: 5294
			Overwrite = 16384,
			// Token: 0x040014AF RID: 5295
			SuperpageMask = 458752,
			// Token: 0x040014B0 RID: 5296
			SuperpageSizeAny = 65536,
			// Token: 0x040014B1 RID: 5297
			SuperpageWSize2MB = 131072,
			// Token: 0x040014B2 RID: 5298
			AliasMask = -16777216
		}

		// Token: 0x020005C1 RID: 1473
		public enum vm_inherit_t : uint
		{
			// Token: 0x040014B4 RID: 5300
			Share,
			// Token: 0x040014B5 RID: 5301
			Copy,
			// Token: 0x040014B6 RID: 5302
			None,
			// Token: 0x040014B7 RID: 5303
			DonateCopy,
			// Token: 0x040014B8 RID: 5304
			Default = 1U,
			// Token: 0x040014B9 RID: 5305
			LastValid
		}

		// Token: 0x020005C2 RID: 1474
		public enum vm_behavior_t
		{
			// Token: 0x040014BB RID: 5307
			Default,
			// Token: 0x040014BC RID: 5308
			Random,
			// Token: 0x040014BD RID: 5309
			Sequential,
			// Token: 0x040014BE RID: 5310
			ReverseSequential,
			// Token: 0x040014BF RID: 5311
			WillNeed,
			// Token: 0x040014C0 RID: 5312
			DontNeed,
			// Token: 0x040014C1 RID: 5313
			Free,
			// Token: 0x040014C2 RID: 5314
			ZeroWiredPages,
			// Token: 0x040014C3 RID: 5315
			Reusable,
			// Token: 0x040014C4 RID: 5316
			Reuse,
			// Token: 0x040014C5 RID: 5317
			CanReuse,
			// Token: 0x040014C6 RID: 5318
			PageOut
		}

		// Token: 0x020005C3 RID: 1475
		[DebuggerDisplay("{ToString(),nq}")]
		public struct boolean_t
		{
			// Token: 0x06001ED5 RID: 7893 RVA: 0x000636D1 File Offset: 0x000618D1
			public boolean_t(bool value)
			{
				this.value = ((value > false) ? 1 : 0);
			}

			// Token: 0x06001ED6 RID: 7894 RVA: 0x000636DD File Offset: 0x000618DD
			public static implicit operator bool(OSX.boolean_t v)
			{
				return v.value != 0;
			}

			// Token: 0x06001ED7 RID: 7895 RVA: 0x000636E8 File Offset: 0x000618E8
			public static implicit operator OSX.boolean_t(bool v)
			{
				return new OSX.boolean_t(v);
			}

			// Token: 0x06001ED8 RID: 7896 RVA: 0x000636F0 File Offset: 0x000618F0
			public static bool operator true(OSX.boolean_t v)
			{
				return v;
			}

			// Token: 0x06001ED9 RID: 7897 RVA: 0x000636F8 File Offset: 0x000618F8
			public static bool operator false(OSX.boolean_t v)
			{
				return !v;
			}

			// Token: 0x06001EDA RID: 7898 RVA: 0x00063703 File Offset: 0x00061903
			[NullableContext(1)]
			public override string ToString()
			{
				if (!this)
				{
					return "false";
				}
				return "true";
			}

			// Token: 0x040014C7 RID: 5319
			private int value;
		}

		// Token: 0x020005C4 RID: 1476
		[DebuggerDisplay("{Value}")]
		public struct kern_return_t : IEquatable<OSX.kern_return_t>
		{
			// Token: 0x1700070F RID: 1807
			// (get) Token: 0x06001EDB RID: 7899 RVA: 0x0006371D File Offset: 0x0006191D
			public int Value
			{
				get
				{
					return this.value;
				}
			}

			// Token: 0x06001EDC RID: 7900 RVA: 0x00063725 File Offset: 0x00061925
			public kern_return_t(int value)
			{
				this.value = value;
			}

			// Token: 0x06001EDD RID: 7901 RVA: 0x0006372E File Offset: 0x0006192E
			public static implicit operator bool(OSX.kern_return_t v)
			{
				return v.value == 0;
			}

			// Token: 0x06001EDE RID: 7902 RVA: 0x00063739 File Offset: 0x00061939
			public static bool operator ==(OSX.kern_return_t x, OSX.kern_return_t y)
			{
				return x.value == y.value;
			}

			// Token: 0x06001EDF RID: 7903 RVA: 0x00063749 File Offset: 0x00061949
			public static bool operator !=(OSX.kern_return_t x, OSX.kern_return_t y)
			{
				return x.value != y.value;
			}

			// Token: 0x06001EE0 RID: 7904 RVA: 0x0006375C File Offset: 0x0006195C
			[NullableContext(2)]
			public override bool Equals(object obj)
			{
				if (obj is OSX.kern_return_t)
				{
					OSX.kern_return_t kern_return_t = (OSX.kern_return_t)obj;
					return this.Equals(kern_return_t);
				}
				return false;
			}

			// Token: 0x06001EE1 RID: 7905 RVA: 0x00063739 File Offset: 0x00061939
			public bool Equals(OSX.kern_return_t other)
			{
				return this.value == other.value;
			}

			// Token: 0x06001EE2 RID: 7906 RVA: 0x00063781 File Offset: 0x00061981
			public override int GetHashCode()
			{
				return HashCode.Combine<int>(this.value);
			}

			// Token: 0x040014C8 RID: 5320
			private int value;

			// Token: 0x040014C9 RID: 5321
			public static OSX.kern_return_t Success = new OSX.kern_return_t(0);

			// Token: 0x040014CA RID: 5322
			public static OSX.kern_return_t InvalidAddress = new OSX.kern_return_t(1);

			// Token: 0x040014CB RID: 5323
			public static OSX.kern_return_t ProtectionFailure = new OSX.kern_return_t(2);

			// Token: 0x040014CC RID: 5324
			public static OSX.kern_return_t NoSpace = new OSX.kern_return_t(3);

			// Token: 0x040014CD RID: 5325
			public static OSX.kern_return_t InvalidArgument = new OSX.kern_return_t(4);

			// Token: 0x040014CE RID: 5326
			public static OSX.kern_return_t Failure = new OSX.kern_return_t(5);
		}
	}
}
