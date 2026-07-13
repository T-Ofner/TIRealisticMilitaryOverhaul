using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using MonoMod.Utils;

namespace MonoMod.Core.Utils
{
	// Token: 0x020004C7 RID: 1223
	internal sealed class BytePattern
	{
		// Token: 0x170005D7 RID: 1495
		// (get) Token: 0x06001ABA RID: 6842 RVA: 0x00055EAA File Offset: 0x000540AA
		public int AddressBytes { get; }

		// Token: 0x170005D8 RID: 1496
		// (get) Token: 0x06001ABB RID: 6843 RVA: 0x00055EB2 File Offset: 0x000540B2
		public int MinLength { get; }

		// Token: 0x170005D9 RID: 1497
		// (get) Token: 0x06001ABC RID: 6844 RVA: 0x00055EBA File Offset: 0x000540BA
		public AddressMeaning AddressMeaning { get; }

		// Token: 0x170005DA RID: 1498
		// (get) Token: 0x06001ABD RID: 6845 RVA: 0x00055EC2 File Offset: 0x000540C2
		public bool MustMatchAtStart { get; }

		// Token: 0x06001ABE RID: 6846 RVA: 0x00055ECA File Offset: 0x000540CA
		[NullableContext(1)]
		public BytePattern(AddressMeaning meaning, params ushort[] pattern)
			: this(meaning, false, pattern.AsMemory<ushort>())
		{
		}

		// Token: 0x06001ABF RID: 6847 RVA: 0x00055EDF File Offset: 0x000540DF
		[NullableContext(1)]
		public BytePattern(AddressMeaning meaning, bool mustMatchAtStart, params ushort[] pattern)
			: this(meaning, mustMatchAtStart, pattern.AsMemory<ushort>())
		{
		}

		// Token: 0x06001AC0 RID: 6848 RVA: 0x00055EF4 File Offset: 0x000540F4
		public BytePattern(AddressMeaning meaning, global::System.ReadOnlyMemory<ushort> pattern)
			: this(meaning, false, pattern)
		{
		}

		// Token: 0x06001AC1 RID: 6849 RVA: 0x00055F00 File Offset: 0x00054100
		public unsafe BytePattern(AddressMeaning meaning, bool mustMatchAtStart, global::System.ReadOnlyMemory<ushort> pattern)
		{
			this.AddressMeaning = meaning;
			this.MustMatchAtStart = mustMatchAtStart;
			BytePattern.PatternSegment[] array;
			int num;
			int num2;
			BytePattern.ComputeSegmentsFromShort(pattern).Deconstruct(out array, out num, out num2);
			this.segments = array;
			this.MinLength = num;
			this.AddressBytes = num2;
			global::System.Memory<byte> memory = new byte[pattern.Length * 2].AsMemory<byte>();
			global::System.Memory<byte> memory2 = memory.Slice(0, pattern.Length);
			global::System.Memory<byte> memory3 = memory.Slice(pattern.Length);
			for (int i = 0; i < pattern.Length; i++)
			{
				ushort num3 = *pattern.Span[i];
				byte b = (byte)((num3 & 65280) >> 8);
				byte b2 = (byte)((int)num3 & -65281);
				bool flag = b == 0 || b == byte.MaxValue;
				if (flag)
				{
					b = ~b;
				}
				*memory2.Span[i] = b2 & b;
				*memory3.Span[i] = b;
			}
			this.pattern = memory2;
			this.bitmask = memory3;
		}

		// Token: 0x06001AC2 RID: 6850 RVA: 0x00056026 File Offset: 0x00054226
		public BytePattern(AddressMeaning meaning, global::System.ReadOnlyMemory<byte> mask, global::System.ReadOnlyMemory<byte> pattern)
			: this(meaning, false, mask, pattern)
		{
		}

		// Token: 0x06001AC3 RID: 6851 RVA: 0x00056034 File Offset: 0x00054234
		public BytePattern(AddressMeaning meaning, bool mustMatchAtStart, global::System.ReadOnlyMemory<byte> mask, global::System.ReadOnlyMemory<byte> pattern)
		{
			this.AddressMeaning = meaning;
			this.MustMatchAtStart = mustMatchAtStart;
			BytePattern.PatternSegment[] array;
			int num;
			int num2;
			BytePattern.ComputeSegmentsFromMaskPattern(mask, pattern).Deconstruct(out array, out num, out num2);
			this.segments = array;
			this.MinLength = num;
			this.AddressBytes = num2;
			this.pattern = pattern;
			this.bitmask = mask;
		}

		// Token: 0x06001AC4 RID: 6852 RVA: 0x0005608F File Offset: 0x0005428F
		private static BytePattern.ComputeSegmentsResult ComputeSegmentsFromShort(global::System.ReadOnlyMemory<ushort> pattern)
		{
			return BytePattern.ComputeSegmentsCore<global::System.ReadOnlyMemory<ushort>>(ldftn(<ComputeSegmentsFromShort>g__KindForShort|31_0), pattern.Length, pattern);
		}

		// Token: 0x06001AC5 RID: 6853 RVA: 0x000560A4 File Offset: 0x000542A4
		private static BytePattern.ComputeSegmentsResult ComputeSegmentsFromMaskPattern(global::System.ReadOnlyMemory<byte> mask, global::System.ReadOnlyMemory<byte> pattern)
		{
			if (mask.Length < pattern.Length)
			{
				throw new ArgumentException("Mask buffer shorter than pattern", "mask");
			}
			return BytePattern.ComputeSegmentsCore<ValueTuple<global::System.ReadOnlyMemory<byte>, global::System.ReadOnlyMemory<byte>>>(ldftn(<ComputeSegmentsFromMaskPattern>g__KindForIdx|32_0), pattern.Length, new ValueTuple<global::System.ReadOnlyMemory<byte>, global::System.ReadOnlyMemory<byte>>(mask, pattern));
		}

		// Token: 0x06001AC6 RID: 6854 RVA: 0x000560E0 File Offset: 0x000542E0
		[NullableContext(1)]
		private unsafe static BytePattern.ComputeSegmentsResult ComputeSegmentsCore<[Nullable(2)] TPattern>([Nullable(new byte[] { 0, 1 })] delegate*<TPattern, int, BytePattern.SegmentKind> kindForIdx, int patternLength, TPattern pattern)
		{
			if (patternLength == 0)
			{
				throw new ArgumentException("Pattern cannot be empty", "pattern");
			}
			int num = 0;
			BytePattern.SegmentKind segmentKind = BytePattern.SegmentKind.AnyRepeating;
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			int num5 = -1;
			for (int i = 0; i < patternLength; i++)
			{
				BytePattern.SegmentKind segmentKind2 = calli(MonoMod.Core.Utils.BytePattern/SegmentKind(TPattern,System.Int32), pattern, i, kindForIdx);
				int num6 = num4;
				int num7;
				switch (segmentKind2)
				{
				case BytePattern.SegmentKind.Literal:
					num7 = 1;
					break;
				case BytePattern.SegmentKind.MaskedLiteral:
					num7 = 1;
					break;
				case BytePattern.SegmentKind.Any:
					num7 = 1;
					break;
				case BytePattern.SegmentKind.AnyRepeating:
					num7 = 0;
					break;
				case BytePattern.SegmentKind.Address:
					num7 = 1;
					break;
				default:
					num7 = 0;
					break;
				}
				num4 = num6 + num7;
				if (segmentKind2 != segmentKind)
				{
					if (num5 < 0)
					{
						num5 = i;
					}
					num++;
					num2 = 1;
				}
				else
				{
					num2++;
				}
				if (segmentKind2 == BytePattern.SegmentKind.Address)
				{
					num3++;
				}
				segmentKind = segmentKind2;
			}
			if (num > 0 && segmentKind == BytePattern.SegmentKind.AnyRepeating)
			{
				num--;
			}
			if (num == 0 || num4 <= 0)
			{
				throw new ArgumentException("Pattern has no meaningful segments", "pattern");
			}
			BytePattern.PatternSegment[] array = new BytePattern.PatternSegment[num];
			num = 0;
			segmentKind = BytePattern.SegmentKind.AnyRepeating;
			num2 = 0;
			int num8 = num5;
			while (num8 < patternLength && num <= array.Length)
			{
				BytePattern.SegmentKind segmentKind3 = calli(MonoMod.Core.Utils.BytePattern/SegmentKind(TPattern,System.Int32), pattern, num8, kindForIdx);
				if (segmentKind3 != segmentKind)
				{
					if (num > 0)
					{
						array[num - 1] = new BytePattern.PatternSegment(num8 - num2, num2, segmentKind);
						if (num > 1 && segmentKind == BytePattern.SegmentKind.Any && array[num - 2].Kind == BytePattern.SegmentKind.AnyRepeating)
						{
							Helpers.Swap<BytePattern.PatternSegment>(ref array[num - 2], ref array[num - 1]);
						}
					}
					num++;
					num2 = 1;
				}
				else
				{
					num2++;
				}
				segmentKind = segmentKind3;
				num8++;
			}
			if (segmentKind != BytePattern.SegmentKind.AnyRepeating && num > 0)
			{
				array[num - 1] = new BytePattern.PatternSegment(patternLength - num2, num2, segmentKind);
			}
			return new BytePattern.ComputeSegmentsResult(array, num4, num3);
		}

		// Token: 0x06001AC7 RID: 6855 RVA: 0x00056274 File Offset: 0x00054474
		public unsafe bool TryMatchAt(global::System.ReadOnlySpan<byte> data, out ulong address, out int length)
		{
			if (data.Length < this.MinLength)
			{
				length = 0;
				address = 0UL;
				return false;
			}
			global::System.ReadOnlySpan<byte> span = this.pattern.Span;
			global::System.Span<byte> span2 = new global::System.Span<byte>(stackalloc byte[(UIntPtr)8], 8);
			bool flag = this.TryMatchAtImpl(span, data, span2, out length, 0);
			address = Unsafe.ReadUnaligned<ulong>(span2[0]);
			return flag;
		}

		// Token: 0x06001AC8 RID: 6856 RVA: 0x000562CC File Offset: 0x000544CC
		public bool TryMatchAt(global::System.ReadOnlySpan<byte> data, global::System.Span<byte> addrBuf, out int length)
		{
			if (data.Length < this.MinLength)
			{
				length = 0;
				return false;
			}
			global::System.ReadOnlySpan<byte> span = this.pattern.Span;
			return this.TryMatchAtImpl(span, data, addrBuf, out length, 0);
		}

		// Token: 0x06001AC9 RID: 6857 RVA: 0x00056304 File Offset: 0x00054504
		private bool TryMatchAtImpl(global::System.ReadOnlySpan<byte> patternSpan, global::System.ReadOnlySpan<byte> data, global::System.Span<byte> addrBuf, out int length, int startAtSegment)
		{
			int num = 0;
			int i = startAtSegment;
			while (i < this.segments.Length)
			{
				BytePattern.PatternSegment patternSegment = this.segments[i];
				switch (patternSegment.Kind)
				{
				case BytePattern.SegmentKind.Literal:
				{
					if (data.Length - num < patternSegment.Length)
					{
						goto IL_01AA;
					}
					global::System.ReadOnlySpan<byte> readOnlySpan = patternSegment.SliceOf<byte>(patternSpan);
					if (!readOnlySpan.SequenceEqual<byte>(data.Slice(num, readOnlySpan.Length)))
					{
						goto IL_01AA;
					}
					num += patternSegment.Length;
					break;
				}
				case BytePattern.SegmentKind.MaskedLiteral:
				{
					if (data.Length - num < patternSegment.Length)
					{
						goto IL_01AA;
					}
					global::System.ReadOnlySpan<byte> readOnlySpan2 = patternSegment.SliceOf<byte>(patternSpan);
					global::System.ReadOnlySpan<byte> readOnlySpan3 = patternSegment.SliceOf<byte>(this.bitmask.Span);
					if (!Helpers.MaskedSequenceEqual(readOnlySpan2, data.Slice(num, readOnlySpan2.Length), readOnlySpan3))
					{
						goto IL_01AA;
					}
					num += patternSegment.Length;
					break;
				}
				case BytePattern.SegmentKind.Any:
					if (data.Length - num < patternSegment.Length)
					{
						goto IL_01AA;
					}
					num += patternSegment.Length;
					break;
				case BytePattern.SegmentKind.AnyRepeating:
				{
					int num2;
					int num3;
					bool flag = this.ScanForNextLiteral(patternSpan, data.Slice(num), addrBuf, out num2, out num3, i);
					length = num + num2 + num3;
					return flag;
				}
				case BytePattern.SegmentKind.Address:
				{
					if (data.Length - num < patternSegment.Length)
					{
						goto IL_01AA;
					}
					global::System.ReadOnlySpan<byte> readOnlySpan4 = data.Slice(num, Math.Min(patternSegment.Length, addrBuf.Length));
					readOnlySpan4.CopyTo(addrBuf);
					addrBuf = addrBuf.Slice(Math.Min(addrBuf.Length, readOnlySpan4.Length));
					num += patternSegment.Length;
					break;
				}
				default:
					throw new InvalidOperationException();
				}
				i++;
				continue;
				IL_01AA:
				length = 0;
				return false;
			}
			length = num;
			return true;
		}

		// Token: 0x06001ACA RID: 6858 RVA: 0x000564C0 File Offset: 0x000546C0
		public unsafe bool TryFindMatch(global::System.ReadOnlySpan<byte> data, out ulong address, out int offset, out int length)
		{
			if (data.Length < this.MinLength)
			{
				length = (offset = 0);
				address = 0UL;
				return false;
			}
			global::System.ReadOnlySpan<byte> span = this.pattern.Span;
			global::System.Span<byte> span2 = new global::System.Span<byte>(stackalloc byte[(UIntPtr)8], 8);
			bool flag;
			if (this.MustMatchAtStart)
			{
				offset = 0;
				flag = this.TryMatchAtImpl(span, data, span2, out length, 0);
			}
			else
			{
				flag = this.ScanForNextLiteral(span, data, span2, out offset, out length, 0);
			}
			address = Unsafe.ReadUnaligned<ulong>(span2[0]);
			return flag;
		}

		// Token: 0x06001ACB RID: 6859 RVA: 0x0005653C File Offset: 0x0005473C
		public bool TryFindMatch(global::System.ReadOnlySpan<byte> data, global::System.Span<byte> addrBuf, out int offset, out int length)
		{
			if (data.Length < this.MinLength)
			{
				length = (offset = 0);
				return false;
			}
			global::System.ReadOnlySpan<byte> span = this.pattern.Span;
			if (this.MustMatchAtStart)
			{
				offset = 0;
				return this.TryMatchAtImpl(span, data, addrBuf, out length, 0);
			}
			return this.ScanForNextLiteral(span, data, addrBuf, out offset, out length, 0);
		}

		// Token: 0x06001ACC RID: 6860 RVA: 0x00056594 File Offset: 0x00054794
		private bool ScanForNextLiteral(global::System.ReadOnlySpan<byte> patternSpan, global::System.ReadOnlySpan<byte> data, global::System.Span<byte> addrBuf, out int offset, out int length, int segmentIndex)
		{
			ValueTuple<BytePattern.PatternSegment, int> nextLiteralSegment = this.GetNextLiteralSegment(segmentIndex);
			BytePattern.PatternSegment item = nextLiteralSegment.Item1;
			int item2 = nextLiteralSegment.Item2;
			if (item2 + item.Length > data.Length)
			{
				offset = (length = 0);
				return false;
			}
			int num = 0;
			for (;;)
			{
				int num2 = data.Slice(item2 + num).IndexOf<byte>(item.SliceOf<byte>(patternSpan));
				if (num2 < 0)
				{
					break;
				}
				if (this.TryMatchAtImpl(patternSpan, data.Slice(offset = num + num2), addrBuf, out length, segmentIndex))
				{
					return true;
				}
				num += num2 + 1;
			}
			offset = (length = 0);
			return false;
		}

		// Token: 0x170005DB RID: 1499
		// (get) Token: 0x06001ACD RID: 6861 RVA: 0x0005662C File Offset: 0x0005482C
		[TupleElementNames(new string[] { "Bytes", "Offset" })]
		public ValueTuple<global::System.ReadOnlyMemory<byte>, int> FirstLiteralSegment
		{
			[return: TupleElementNames(new string[] { "Bytes", "Offset" })]
			get
			{
				ValueTuple<global::System.ReadOnlyMemory<byte>, int> valueTuple = this.lazyFirstLiteralSegment.GetValueOrDefault();
				if (this.lazyFirstLiteralSegment == null)
				{
					valueTuple = this.GetFirstLiteralSegment();
					this.lazyFirstLiteralSegment = new ValueTuple<global::System.ReadOnlyMemory<byte>, int>?(valueTuple);
					return valueTuple;
				}
				return valueTuple;
			}
		}

		// Token: 0x06001ACE RID: 6862 RVA: 0x00056668 File Offset: 0x00054868
		[return: TupleElementNames(new string[] { "Bytes", "Offset" })]
		private ValueTuple<global::System.ReadOnlyMemory<byte>, int> GetFirstLiteralSegment()
		{
			ValueTuple<BytePattern.PatternSegment, int> nextLiteralSegment = this.GetNextLiteralSegment(0);
			BytePattern.PatternSegment item = nextLiteralSegment.Item1;
			int item2 = nextLiteralSegment.Item2;
			return new ValueTuple<global::System.ReadOnlyMemory<byte>, int>(item.SliceOf<byte>(this.pattern), item2);
		}

		// Token: 0x06001ACF RID: 6863 RVA: 0x0005669C File Offset: 0x0005489C
		[return: TupleElementNames(new string[] { "Segment", "LiteralOffset" })]
		private ValueTuple<BytePattern.PatternSegment, int> GetNextLiteralSegment(int segmentIndexId)
		{
			if (segmentIndexId < 0 || segmentIndexId >= this.segments.Length)
			{
				throw new ArgumentOutOfRangeException("segmentIndexId");
			}
			int num = 0;
			while (segmentIndexId < this.segments.Length)
			{
				BytePattern.PatternSegment patternSegment = this.segments[segmentIndexId];
				if (patternSegment.Kind == BytePattern.SegmentKind.Literal)
				{
					return new ValueTuple<BytePattern.PatternSegment, int>(patternSegment, num);
				}
				BytePattern.SegmentKind kind = patternSegment.Kind;
				bool flag = kind - BytePattern.SegmentKind.MaskedLiteral <= 1 || kind == BytePattern.SegmentKind.Address;
				if (flag)
				{
					num += patternSegment.Length;
				}
				else if (patternSegment.Kind != BytePattern.SegmentKind.AnyRepeating)
				{
					throw new InvalidOperationException("Unknown segment kind");
				}
				segmentIndexId++;
			}
			return new ValueTuple<BytePattern.PatternSegment, int>(default(BytePattern.PatternSegment), num);
		}

		// Token: 0x06001AD0 RID: 6864 RVA: 0x00056744 File Offset: 0x00054944
		[CompilerGenerated]
		internal unsafe static BytePattern.SegmentKind <ComputeSegmentsFromShort>g__KindForShort|31_0(global::System.ReadOnlyMemory<ushort> pattern, int idx)
		{
			ushort num = *pattern.Span[idx];
			int num2 = (int)(num & 65280);
			BytePattern.SegmentKind segmentKind;
			if (num2 != 0)
			{
				if (num2 != 65280)
				{
					segmentKind = BytePattern.SegmentKind.MaskedLiteral;
				}
				else
				{
					int num3 = (int)(num & 255);
					BytePattern.SegmentKind segmentKind2;
					switch (num3)
					{
					case 0:
						segmentKind2 = BytePattern.SegmentKind.Any;
						break;
					case 1:
						segmentKind2 = BytePattern.SegmentKind.AnyRepeating;
						break;
					case 2:
						segmentKind2 = BytePattern.SegmentKind.Address;
						break;
					default:
					{
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(40, 1);
						defaultInterpolatedStringHandler.AppendLiteral("Pattern contained unknown special value ");
						defaultInterpolatedStringHandler.AppendFormatted<int>(num3, "x2");
						throw new ArgumentException(defaultInterpolatedStringHandler.ToStringAndClear(), "pattern");
					}
					}
					segmentKind = segmentKind2;
				}
			}
			else
			{
				segmentKind = BytePattern.SegmentKind.Literal;
			}
			return segmentKind;
		}

		// Token: 0x06001AD1 RID: 6865 RVA: 0x000567E8 File Offset: 0x000549E8
		[CompilerGenerated]
		internal unsafe static BytePattern.SegmentKind <ComputeSegmentsFromMaskPattern>g__KindForIdx|32_0([TupleElementNames(new string[] { "mask", "pattern" })] ValueTuple<global::System.ReadOnlyMemory<byte>, global::System.ReadOnlyMemory<byte>> t, int idx)
		{
			byte b = *t.Item1.Span[idx];
			BytePattern.SegmentKind segmentKind;
			if (b != 0)
			{
				if (b != 255)
				{
					segmentKind = BytePattern.SegmentKind.MaskedLiteral;
				}
				else
				{
					segmentKind = BytePattern.SegmentKind.Literal;
				}
			}
			else
			{
				byte b2 = *t.Item2.Span[idx];
				BytePattern.SegmentKind segmentKind2;
				switch (b2)
				{
				case 0:
					segmentKind2 = BytePattern.SegmentKind.Any;
					break;
				case 1:
					segmentKind2 = BytePattern.SegmentKind.AnyRepeating;
					break;
				case 2:
					segmentKind2 = BytePattern.SegmentKind.Address;
					break;
				default:
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(40, 1);
					defaultInterpolatedStringHandler.AppendLiteral("Pattern contained unknown special value ");
					defaultInterpolatedStringHandler.AppendFormatted<byte>(b2, "x2");
					throw new ArgumentException(defaultInterpolatedStringHandler.ToStringAndClear(), "pattern");
				}
				}
				segmentKind = segmentKind2;
			}
			return segmentKind;
		}

		// Token: 0x040010D9 RID: 4313
		private const ushort MaskMask = 65280;

		// Token: 0x040010DA RID: 4314
		public const byte BAnyValue = 0;

		// Token: 0x040010DB RID: 4315
		public const ushort SAnyValue = 65280;

		// Token: 0x040010DC RID: 4316
		public const byte BAnyRepeatingValue = 1;

		// Token: 0x040010DD RID: 4317
		public const ushort SAnyRepeatingValue = 65281;

		// Token: 0x040010DE RID: 4318
		public const byte BAddressValue = 2;

		// Token: 0x040010DF RID: 4319
		public const ushort SAddressValue = 65282;

		// Token: 0x040010E0 RID: 4320
		private readonly global::System.ReadOnlyMemory<byte> pattern;

		// Token: 0x040010E1 RID: 4321
		private readonly global::System.ReadOnlyMemory<byte> bitmask;

		// Token: 0x040010E2 RID: 4322
		[Nullable(1)]
		private readonly BytePattern.PatternSegment[] segments;

		// Token: 0x040010E7 RID: 4327
		[TupleElementNames(new string[] { "Bytes", "Offset" })]
		private ValueTuple<global::System.ReadOnlyMemory<byte>, int>? lazyFirstLiteralSegment;

		// Token: 0x020004C8 RID: 1224
		private enum SegmentKind
		{
			// Token: 0x040010E9 RID: 4329
			Literal,
			// Token: 0x040010EA RID: 4330
			MaskedLiteral,
			// Token: 0x040010EB RID: 4331
			Any,
			// Token: 0x040010EC RID: 4332
			AnyRepeating,
			// Token: 0x040010ED RID: 4333
			Address
		}

		// Token: 0x020004C9 RID: 1225
		private struct PatternSegment : IEquatable<BytePattern.PatternSegment>
		{
			// Token: 0x06001AD2 RID: 6866 RVA: 0x00056894 File Offset: 0x00054A94
			public PatternSegment(int Start, int Length, BytePattern.SegmentKind Kind)
			{
				this.Start = Start;
				this.Length = Length;
				this.Kind = Kind;
			}

			// Token: 0x170005DC RID: 1500
			// (get) Token: 0x06001AD3 RID: 6867 RVA: 0x000568AB File Offset: 0x00054AAB
			// (set) Token: 0x06001AD4 RID: 6868 RVA: 0x000568B3 File Offset: 0x00054AB3
			public int Start { readonly get; set; }

			// Token: 0x170005DD RID: 1501
			// (get) Token: 0x06001AD5 RID: 6869 RVA: 0x000568BC File Offset: 0x00054ABC
			// (set) Token: 0x06001AD6 RID: 6870 RVA: 0x000568C4 File Offset: 0x00054AC4
			public int Length { readonly get; set; }

			// Token: 0x170005DE RID: 1502
			// (get) Token: 0x06001AD7 RID: 6871 RVA: 0x000568CD File Offset: 0x00054ACD
			// (set) Token: 0x06001AD8 RID: 6872 RVA: 0x000568D5 File Offset: 0x00054AD5
			public BytePattern.SegmentKind Kind { readonly get; set; }

			// Token: 0x06001AD9 RID: 6873 RVA: 0x000568DE File Offset: 0x00054ADE
			[NullableContext(2)]
			[return: Nullable(new byte[] { 0, 1 })]
			public global::System.ReadOnlySpan<T> SliceOf<T>([Nullable(new byte[] { 0, 1 })] global::System.ReadOnlySpan<T> span)
			{
				return span.Slice(this.Start, this.Length);
			}

			// Token: 0x06001ADA RID: 6874 RVA: 0x000568F3 File Offset: 0x00054AF3
			[NullableContext(2)]
			[return: Nullable(new byte[] { 0, 1 })]
			public global::System.ReadOnlyMemory<T> SliceOf<T>([Nullable(new byte[] { 0, 1 })] global::System.ReadOnlyMemory<T> mem)
			{
				return mem.Slice(this.Start, this.Length);
			}

			// Token: 0x06001ADB RID: 6875 RVA: 0x00056908 File Offset: 0x00054B08
			[CompilerGenerated]
			public override readonly string ToString()
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("PatternSegment");
				stringBuilder.Append(" { ");
				if (this.PrintMembers(stringBuilder))
				{
					stringBuilder.Append(' ');
				}
				stringBuilder.Append('}');
				return stringBuilder.ToString();
			}

			// Token: 0x06001ADC RID: 6876 RVA: 0x00056954 File Offset: 0x00054B54
			[CompilerGenerated]
			private readonly bool PrintMembers(StringBuilder builder)
			{
				builder.Append("Start = ");
				builder.Append(this.Start.ToString());
				builder.Append(", Length = ");
				builder.Append(this.Length.ToString());
				builder.Append(", Kind = ");
				builder.Append(this.Kind.ToString());
				return true;
			}

			// Token: 0x06001ADD RID: 6877 RVA: 0x000569D7 File Offset: 0x00054BD7
			[CompilerGenerated]
			public static bool operator !=(BytePattern.PatternSegment left, BytePattern.PatternSegment right)
			{
				return !(left == right);
			}

			// Token: 0x06001ADE RID: 6878 RVA: 0x000569E3 File Offset: 0x00054BE3
			[CompilerGenerated]
			public static bool operator ==(BytePattern.PatternSegment left, BytePattern.PatternSegment right)
			{
				return left.Equals(right);
			}

			// Token: 0x06001ADF RID: 6879 RVA: 0x000569ED File Offset: 0x00054BED
			[CompilerGenerated]
			public override readonly int GetHashCode()
			{
				return (EqualityComparer<int>.Default.GetHashCode(this.<Start>k__BackingField) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.<Length>k__BackingField)) * -1521134295 + EqualityComparer<BytePattern.SegmentKind>.Default.GetHashCode(this.<Kind>k__BackingField);
			}

			// Token: 0x06001AE0 RID: 6880 RVA: 0x00056A2D File Offset: 0x00054C2D
			[CompilerGenerated]
			public override readonly bool Equals(object obj)
			{
				return obj is BytePattern.PatternSegment && this.Equals((BytePattern.PatternSegment)obj);
			}

			// Token: 0x06001AE1 RID: 6881 RVA: 0x00056A48 File Offset: 0x00054C48
			[CompilerGenerated]
			public readonly bool Equals(BytePattern.PatternSegment other)
			{
				return EqualityComparer<int>.Default.Equals(this.<Start>k__BackingField, other.<Start>k__BackingField) && EqualityComparer<int>.Default.Equals(this.<Length>k__BackingField, other.<Length>k__BackingField) && EqualityComparer<BytePattern.SegmentKind>.Default.Equals(this.<Kind>k__BackingField, other.<Kind>k__BackingField);
			}

			// Token: 0x06001AE2 RID: 6882 RVA: 0x00056A9D File Offset: 0x00054C9D
			[CompilerGenerated]
			public readonly void Deconstruct(out int Start, out int Length, out BytePattern.SegmentKind Kind)
			{
				Start = this.Start;
				Length = this.Length;
				Kind = this.Kind;
			}
		}

		// Token: 0x020004CA RID: 1226
		[NullableContext(1)]
		[Nullable(0)]
		private readonly struct ComputeSegmentsResult : IEquatable<BytePattern.ComputeSegmentsResult>
		{
			// Token: 0x06001AE3 RID: 6883 RVA: 0x00056AB7 File Offset: 0x00054CB7
			public ComputeSegmentsResult(BytePattern.PatternSegment[] Segments, int MinLen, int AddrBytes)
			{
				this.Segments = Segments;
				this.MinLen = MinLen;
				this.AddrBytes = AddrBytes;
			}

			// Token: 0x170005DF RID: 1503
			// (get) Token: 0x06001AE4 RID: 6884 RVA: 0x00056ACE File Offset: 0x00054CCE
			// (set) Token: 0x06001AE5 RID: 6885 RVA: 0x00056AD6 File Offset: 0x00054CD6
			public BytePattern.PatternSegment[] Segments { get; set; }

			// Token: 0x170005E0 RID: 1504
			// (get) Token: 0x06001AE6 RID: 6886 RVA: 0x00056ADF File Offset: 0x00054CDF
			// (set) Token: 0x06001AE7 RID: 6887 RVA: 0x00056AE7 File Offset: 0x00054CE7
			public int MinLen { get; set; }

			// Token: 0x170005E1 RID: 1505
			// (get) Token: 0x06001AE8 RID: 6888 RVA: 0x00056AF0 File Offset: 0x00054CF0
			// (set) Token: 0x06001AE9 RID: 6889 RVA: 0x00056AF8 File Offset: 0x00054CF8
			public int AddrBytes { get; set; }

			// Token: 0x06001AEA RID: 6890 RVA: 0x00056B04 File Offset: 0x00054D04
			[NullableContext(0)]
			[CompilerGenerated]
			public override string ToString()
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("ComputeSegmentsResult");
				stringBuilder.Append(" { ");
				if (this.PrintMembers(stringBuilder))
				{
					stringBuilder.Append(' ');
				}
				stringBuilder.Append('}');
				return stringBuilder.ToString();
			}

			// Token: 0x06001AEB RID: 6891 RVA: 0x00056B50 File Offset: 0x00054D50
			[NullableContext(0)]
			[CompilerGenerated]
			private bool PrintMembers(StringBuilder builder)
			{
				builder.Append("Segments = ");
				builder.Append(this.Segments);
				builder.Append(", MinLen = ");
				builder.Append(this.MinLen.ToString());
				builder.Append(", AddrBytes = ");
				builder.Append(this.AddrBytes.ToString());
				return true;
			}

			// Token: 0x06001AEC RID: 6892 RVA: 0x00056BC5 File Offset: 0x00054DC5
			[CompilerGenerated]
			public static bool operator !=(BytePattern.ComputeSegmentsResult left, BytePattern.ComputeSegmentsResult right)
			{
				return !(left == right);
			}

			// Token: 0x06001AED RID: 6893 RVA: 0x00056BD1 File Offset: 0x00054DD1
			[CompilerGenerated]
			public static bool operator ==(BytePattern.ComputeSegmentsResult left, BytePattern.ComputeSegmentsResult right)
			{
				return left.Equals(right);
			}

			// Token: 0x06001AEE RID: 6894 RVA: 0x00056BDB File Offset: 0x00054DDB
			[CompilerGenerated]
			public override int GetHashCode()
			{
				return (EqualityComparer<BytePattern.PatternSegment[]>.Default.GetHashCode(this.<Segments>k__BackingField) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.<MinLen>k__BackingField)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.<AddrBytes>k__BackingField);
			}

			// Token: 0x06001AEF RID: 6895 RVA: 0x00056C1B File Offset: 0x00054E1B
			[NullableContext(0)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return obj is BytePattern.ComputeSegmentsResult && this.Equals((BytePattern.ComputeSegmentsResult)obj);
			}

			// Token: 0x06001AF0 RID: 6896 RVA: 0x00056C34 File Offset: 0x00054E34
			[CompilerGenerated]
			public bool Equals(BytePattern.ComputeSegmentsResult other)
			{
				return EqualityComparer<BytePattern.PatternSegment[]>.Default.Equals(this.<Segments>k__BackingField, other.<Segments>k__BackingField) && EqualityComparer<int>.Default.Equals(this.<MinLen>k__BackingField, other.<MinLen>k__BackingField) && EqualityComparer<int>.Default.Equals(this.<AddrBytes>k__BackingField, other.<AddrBytes>k__BackingField);
			}

			// Token: 0x06001AF1 RID: 6897 RVA: 0x00056C89 File Offset: 0x00054E89
			[CompilerGenerated]
			public void Deconstruct(out BytePattern.PatternSegment[] Segments, out int MinLen, out int AddrBytes)
			{
				Segments = this.Segments;
				MinLen = this.MinLen;
				AddrBytes = this.AddrBytes;
			}
		}
	}
}
