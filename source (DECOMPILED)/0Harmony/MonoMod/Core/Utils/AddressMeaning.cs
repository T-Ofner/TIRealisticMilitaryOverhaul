using System;
using System.Runtime.CompilerServices;
using MonoMod.Logs;

namespace MonoMod.Core.Utils
{
	// Token: 0x020004C6 RID: 1222
	internal readonly struct AddressMeaning : IEquatable<AddressMeaning>
	{
		// Token: 0x170005D5 RID: 1493
		// (get) Token: 0x06001AAE RID: 6830 RVA: 0x00055CF9 File Offset: 0x00053EF9
		public AddressKind Kind { get; }

		// Token: 0x170005D6 RID: 1494
		// (get) Token: 0x06001AAF RID: 6831 RVA: 0x00055D01 File Offset: 0x00053F01
		public int RelativeToOffset { get; }

		// Token: 0x06001AB0 RID: 6832 RVA: 0x00055D09 File Offset: 0x00053F09
		public AddressMeaning(AddressKind kind)
		{
			kind.Validate("kind");
			if (!kind.IsAbsolute())
			{
				throw new ArgumentOutOfRangeException("kind");
			}
			this.Kind = kind;
			this.RelativeToOffset = 0;
		}

		// Token: 0x06001AB1 RID: 6833 RVA: 0x00055D37 File Offset: 0x00053F37
		public AddressMeaning(AddressKind kind, int relativeOffset)
		{
			kind.Validate("kind");
			if (!kind.IsRelative())
			{
				throw new ArgumentOutOfRangeException("kind");
			}
			if (relativeOffset < 0)
			{
				throw new ArgumentOutOfRangeException("relativeOffset");
			}
			this.Kind = kind;
			this.RelativeToOffset = relativeOffset;
		}

		// Token: 0x06001AB2 RID: 6834 RVA: 0x00055D74 File Offset: 0x00053F74
		[return: NativeInteger]
		private unsafe static IntPtr DoProcessAddress(AddressKind kind, [NativeInteger] IntPtr basePtr, int offset, ulong address)
		{
			IntPtr intPtr;
			if (kind.IsAbsolute())
			{
				intPtr = (IntPtr)address;
			}
			else
			{
				long num = (kind.Is32Bit() ? ((long)(*Unsafe.As<ulong, int>(ref address))) : (*Unsafe.As<ulong, long>(ref address)));
				intPtr = (IntPtr)((long)(basePtr + (IntPtr)offset) + num);
			}
			if (kind.IsIndirect())
			{
				intPtr = *intPtr;
			}
			return intPtr;
		}

		// Token: 0x06001AB3 RID: 6835 RVA: 0x00055DBF File Offset: 0x00053FBF
		[return: NativeInteger]
		public IntPtr ProcessAddress([NativeInteger] IntPtr basePtr, int offset, ulong address)
		{
			return AddressMeaning.DoProcessAddress(this.Kind, basePtr, offset + this.RelativeToOffset, address);
		}

		// Token: 0x06001AB4 RID: 6836 RVA: 0x00055DD8 File Offset: 0x00053FD8
		[NullableContext(2)]
		public override bool Equals(object obj)
		{
			if (obj is AddressMeaning)
			{
				AddressMeaning addressMeaning = (AddressMeaning)obj;
				return this.Equals(addressMeaning);
			}
			return false;
		}

		// Token: 0x06001AB5 RID: 6837 RVA: 0x00055DFD File Offset: 0x00053FFD
		public bool Equals(AddressMeaning other)
		{
			return this.Kind == other.Kind && this.RelativeToOffset == other.RelativeToOffset;
		}

		// Token: 0x06001AB6 RID: 6838 RVA: 0x00055E20 File Offset: 0x00054020
		[NullableContext(1)]
		public override string ToString()
		{
			FormatInterpolatedStringHandler formatInterpolatedStringHandler = new FormatInterpolatedStringHandler(26, 2);
			formatInterpolatedStringHandler.AppendLiteral("AddressMeaning(");
			formatInterpolatedStringHandler.AppendFormatted(this.Kind.FastToString());
			formatInterpolatedStringHandler.AppendLiteral(", offset: ");
			formatInterpolatedStringHandler.AppendFormatted<int>(this.RelativeToOffset);
			formatInterpolatedStringHandler.AppendLiteral(")");
			return DebugFormatter.Format(ref formatInterpolatedStringHandler);
		}

		// Token: 0x06001AB7 RID: 6839 RVA: 0x00055E81 File Offset: 0x00054081
		public override int GetHashCode()
		{
			return HashCode.Combine<AddressKind, int>(this.Kind, this.RelativeToOffset);
		}

		// Token: 0x06001AB8 RID: 6840 RVA: 0x00055E94 File Offset: 0x00054094
		public static bool operator ==(AddressMeaning left, AddressMeaning right)
		{
			return left.Equals(right);
		}

		// Token: 0x06001AB9 RID: 6841 RVA: 0x00055E9E File Offset: 0x0005409E
		public static bool operator !=(AddressMeaning left, AddressMeaning right)
		{
			return !(left == right);
		}
	}
}
