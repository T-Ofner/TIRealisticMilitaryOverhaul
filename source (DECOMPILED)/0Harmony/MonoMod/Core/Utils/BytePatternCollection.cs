using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using MonoMod.Utils;

namespace MonoMod.Core.Utils
{
	// Token: 0x020004CB RID: 1227
	internal sealed class BytePatternCollection : IEnumerable<BytePattern>, IEnumerable
	{
		// Token: 0x170005E2 RID: 1506
		// (get) Token: 0x06001AF2 RID: 6898 RVA: 0x00056CA3 File Offset: 0x00054EA3
		public int MinLength { get; }

		// Token: 0x170005E3 RID: 1507
		// (get) Token: 0x06001AF3 RID: 6899 RVA: 0x00056CAB File Offset: 0x00054EAB
		public int MaxMinLength { get; }

		// Token: 0x170005E4 RID: 1508
		// (get) Token: 0x06001AF4 RID: 6900 RVA: 0x00056CB3 File Offset: 0x00054EB3
		public int MaxAddressLength { get; }

		// Token: 0x06001AF5 RID: 6901 RVA: 0x00056CBC File Offset: 0x00054EBC
		public BytePatternCollection([Nullable(new byte[] { 0, 2 })] global::System.ReadOnlyMemory<BytePattern> patterns)
		{
			int num;
			int num2;
			int num3;
			ValueTuple<BytePatternCollection.HomogenousPatternCollection[], BytePattern[]> valueTuple = BytePatternCollection.ComputeLut(patterns, out num, out num2, out num3);
			this.patternCollections = valueTuple.Item1;
			this.emptyPatterns = valueTuple.Item2;
			this.MinLength = num;
			this.MaxMinLength = num2;
			this.MaxAddressLength = num3;
			Helpers.Assert(this.MinLength > 0, null, "MinLength > 0");
		}

		// Token: 0x06001AF6 RID: 6902 RVA: 0x00056D1D File Offset: 0x00054F1D
		public BytePatternCollection([Nullable(new byte[] { 1, 2 })] params BytePattern[] patterns)
			: this(patterns.AsMemory<BytePattern>())
		{
		}

		// Token: 0x06001AF7 RID: 6903 RVA: 0x00056D30 File Offset: 0x00054F30
		[NullableContext(1)]
		public IEnumerator<BytePattern> GetEnumerator()
		{
			int num;
			for (int i = 0; i < this.patternCollections.Length; i = num + 1)
			{
				BytePattern[][] coll = this.patternCollections[i].Lut;
				for (int j = 0; j < coll.Length; j = num + 1)
				{
					if (coll[j] != null)
					{
						foreach (BytePattern bytePattern in coll[j])
						{
							yield return bytePattern;
						}
						BytePattern[] array = null;
					}
					num = j;
				}
				coll = null;
				num = i;
			}
			if (this.emptyPatterns != null)
			{
				foreach (BytePattern bytePattern2 in this.emptyPatterns)
				{
					yield return bytePattern2;
				}
				BytePattern[] array = null;
			}
			yield break;
		}

		// Token: 0x06001AF8 RID: 6904 RVA: 0x00056D3F File Offset: 0x00054F3F
		[NullableContext(1)]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x06001AF9 RID: 6905 RVA: 0x00056D48 File Offset: 0x00054F48
		[return: Nullable(new byte[] { 0, 1, 2, 1 })]
		private unsafe static ValueTuple<BytePatternCollection.HomogenousPatternCollection[], BytePattern[]> ComputeLut([Nullable(new byte[] { 0, 2 })] global::System.ReadOnlyMemory<BytePattern> patterns, out int minLength, out int maxMinLength, out int maxAddrLength)
		{
			if (patterns.Length == 0)
			{
				minLength = 0;
				maxMinLength = 0;
				maxAddrLength = 0;
				return new ValueTuple<BytePatternCollection.HomogenousPatternCollection[], BytePattern[]>(ArrayEx.Empty<BytePatternCollection.HomogenousPatternCollection>(), null);
			}
			global::System.Span<int> span = new global::System.Span<int>(stackalloc byte[(UIntPtr)1024], 256);
			minLength = int.MaxValue;
			maxMinLength = int.MinValue;
			maxAddrLength = 0;
			int[][] array = null;
			int num = 0;
			int num2 = 0;
			for (int i = 0; i < patterns.Length; i++)
			{
				BytePattern bytePattern = *patterns.Span[i];
				if (bytePattern != null)
				{
					if (bytePattern.MinLength < minLength)
					{
						minLength = bytePattern.MinLength;
					}
					if (bytePattern.MinLength > maxMinLength)
					{
						maxMinLength = bytePattern.MinLength;
					}
					if (bytePattern.AddressBytes > maxAddrLength)
					{
						maxAddrLength = bytePattern.AddressBytes;
					}
					ValueTuple<global::System.ReadOnlyMemory<byte>, int> firstLiteralSegment = bytePattern.FirstLiteralSegment;
					global::System.ReadOnlyMemory<byte> item = firstLiteralSegment.Item1;
					int item2 = firstLiteralSegment.Item2;
					if (item.Length == 0)
					{
						num++;
					}
					else
					{
						num2 = 1;
						if (item2 == 0)
						{
							(*span[(int)(*item.Span[0])])++;
						}
						else
						{
							if (array == null || array.Length < item2)
							{
								Array.Resize<int[]>(ref array, item2);
							}
							ref int[] ptr = ref array[item2 - 1];
							if (ptr == null)
							{
								ptr = new int[256];
							}
							ptr[(int)(*item.Span[0])]++;
						}
					}
				}
			}
			if (array != null)
			{
				int[][] array2 = array;
				for (int j = 0; j < array2.Length; j++)
				{
					if (array2[j] != null)
					{
						num2++;
					}
				}
			}
			BytePattern[] array3 = ((num > 0) ? new BytePattern[num] : null);
			int num3 = 0;
			BytePatternCollection.HomogenousPatternCollection[] array4 = new BytePatternCollection.HomogenousPatternCollection[num2];
			int num4 = 1;
			array4[0] = new BytePatternCollection.HomogenousPatternCollection(0);
			for (int k = 0; k < patterns.Length; k++)
			{
				BytePattern bytePattern2 = *patterns.Span[k];
				if (bytePattern2 != null)
				{
					ValueTuple<global::System.ReadOnlyMemory<byte>, int> firstLiteralSegment2 = bytePattern2.FirstLiteralSegment;
					global::System.ReadOnlyMemory<byte> item3 = firstLiteralSegment2.Item1;
					int item4 = firstLiteralSegment2.Item2;
					if (item3.Length == 0)
					{
						array3[num3++] = bytePattern2;
					}
					else
					{
						int num5 = -1;
						for (int l = 0; l < array4.Length; l++)
						{
							if (array4[l].Offset == item4)
							{
								num5 = l;
								break;
							}
						}
						if (num5 == -1)
						{
							num5 = num4++;
							array4[num5] = new BytePatternCollection.HomogenousPatternCollection(item4);
						}
						global::System.ReadOnlySpan<int> readOnlySpan = ((item4 == 0) ? span : array[item4 - 1].AsSpan<int>());
						BytePatternCollection.<ComputeLut>g__AddToPatternCollection|15_0(ref array4[num5], readOnlySpan, bytePattern2);
						if (num5 > 0 && array4[num5 - 1].Offset > array4[num5].Offset)
						{
							Helpers.Swap<BytePatternCollection.HomogenousPatternCollection>(ref array4[num5 - 1], ref array4[num5]);
						}
					}
				}
			}
			return new ValueTuple<BytePatternCollection.HomogenousPatternCollection[], BytePattern[]>(array4, array3);
		}

		// Token: 0x06001AFA RID: 6906 RVA: 0x00057024 File Offset: 0x00055224
		public unsafe bool TryMatchAt(global::System.ReadOnlySpan<byte> data, out ulong address, [Nullable(1)] [<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MaybeNullWhen(false)] out BytePattern matchingPattern, out int length)
		{
			if (data.Length < this.MinLength)
			{
				length = 0;
				address = 0UL;
				matchingPattern = null;
				return false;
			}
			global::System.Span<byte> span = new global::System.Span<byte>(stackalloc byte[(UIntPtr)8], 8);
			bool flag = this.TryMatchAt(data, span, out matchingPattern, out length);
			address = Unsafe.ReadUnaligned<ulong>(span[0]);
			return flag;
		}

		// Token: 0x06001AFB RID: 6907 RVA: 0x00057074 File Offset: 0x00055274
		public unsafe bool TryMatchAt(global::System.ReadOnlySpan<byte> data, global::System.Span<byte> addrBuf, [Nullable(1)] [<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MaybeNullWhen(false)] out BytePattern matchingPattern, out int length)
		{
			if (data.Length < this.MinLength)
			{
				length = 0;
				matchingPattern = null;
				return false;
			}
			for (int i = 0; i < this.patternCollections.Length; i++)
			{
				ref BytePatternCollection.HomogenousPatternCollection ptr = ref this.patternCollections[i];
				if (data.Length >= ptr.Offset + ptr.MinLength)
				{
					byte b = *data[ptr.Offset];
					BytePattern[] array = ptr.Lut[(int)b];
					if (array != null)
					{
						foreach (BytePattern bytePattern in array)
						{
							if (bytePattern.TryMatchAt(data, addrBuf, out length))
							{
								matchingPattern = bytePattern;
								return true;
							}
						}
					}
				}
			}
			if (this.emptyPatterns != null)
			{
				foreach (BytePattern bytePattern2 in this.emptyPatterns)
				{
					if (bytePattern2.TryMatchAt(data, addrBuf, out length))
					{
						matchingPattern = bytePattern2;
						return true;
					}
				}
			}
			matchingPattern = null;
			length = 0;
			return false;
		}

		// Token: 0x06001AFC RID: 6908 RVA: 0x00057160 File Offset: 0x00055360
		public unsafe bool TryFindMatch(global::System.ReadOnlySpan<byte> data, out ulong address, [Nullable(1)] [<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MaybeNullWhen(false)] out BytePattern matchingPattern, out int offset, out int length)
		{
			if (data.Length < this.MinLength)
			{
				length = (offset = 0);
				address = 0UL;
				matchingPattern = null;
				return false;
			}
			global::System.Span<byte> span = new global::System.Span<byte>(stackalloc byte[(UIntPtr)8], 8);
			bool flag = this.TryFindMatch(data, span, out matchingPattern, out offset, out length);
			address = Unsafe.ReadUnaligned<ulong>(span[0]);
			return flag;
		}

		// Token: 0x06001AFD RID: 6909 RVA: 0x000571B8 File Offset: 0x000553B8
		public unsafe bool TryFindMatch(global::System.ReadOnlySpan<byte> data, global::System.Span<byte> addrBuf, [Nullable(1)] [<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MaybeNullWhen(false)] out BytePattern matchingPattern, out int offset, out int length)
		{
			if (data.Length < this.MinLength)
			{
				length = (offset = 0);
				matchingPattern = null;
				return false;
			}
			global::System.ReadOnlySpan<byte> span = this.PossibleFirstBytes.Span;
			int num = 0;
			ref BytePatternCollection.HomogenousPatternCollection ptr;
			for (;;)
			{
				int num2 = data.Slice(num).IndexOfAny<byte>(span);
				if (num2 < 0)
				{
					goto IL_011B;
				}
				offset = num + num2;
				byte b = *data[offset];
				for (int i = 0; i < this.patternCollections.Length; i++)
				{
					ptr = ref this.patternCollections[i];
					if (offset >= ptr.Offset && data.Length >= offset + ptr.MinLength)
					{
						BytePattern[] array = ptr.Lut[(int)b];
						if (array != null)
						{
							foreach (BytePattern bytePattern in array)
							{
								if ((offset == 0 || !bytePattern.MustMatchAtStart) && bytePattern.TryMatchAt(data.Slice(offset - ptr.Offset), addrBuf, out length))
								{
									goto Block_7;
								}
							}
						}
					}
				}
				num = offset + 1;
			}
			Block_7:
			offset -= ptr.Offset;
			BytePattern bytePattern;
			matchingPattern = bytePattern;
			return true;
			IL_011B:
			if (this.emptyPatterns != null)
			{
				foreach (BytePattern bytePattern2 in this.emptyPatterns)
				{
					if (bytePattern2.TryFindMatch(data, addrBuf, out offset, out length))
					{
						matchingPattern = bytePattern2;
						return true;
					}
				}
			}
			matchingPattern = null;
			offset = 0;
			length = 0;
			return false;
		}

		// Token: 0x170005E5 RID: 1509
		// (get) Token: 0x06001AFE RID: 6910 RVA: 0x00057328 File Offset: 0x00055528
		private global::System.ReadOnlyMemory<byte> PossibleFirstBytes
		{
			get
			{
				global::System.ReadOnlyMemory<byte> readOnlyMemory = this.lazyPossibleFirstBytes.GetValueOrDefault();
				if (this.lazyPossibleFirstBytes == null)
				{
					readOnlyMemory = this.GetPossibleFirstBytes();
					this.lazyPossibleFirstBytes = new global::System.ReadOnlyMemory<byte>?(readOnlyMemory);
					return readOnlyMemory;
				}
				return readOnlyMemory;
			}
		}

		// Token: 0x06001AFF RID: 6911 RVA: 0x00057364 File Offset: 0x00055564
		private global::System.ReadOnlyMemory<byte> GetPossibleFirstBytes()
		{
			global::System.Memory<byte> memory = new byte[512].AsMemory<byte>();
			BytePatternCollection.FirstByteCollection firstByteCollection = new BytePatternCollection.FirstByteCollection(memory.Span);
			for (int i = 0; i < this.patternCollections.Length; i++)
			{
				this.patternCollections[i].AddFirstBytes(ref firstByteCollection);
			}
			return memory.Slice(0, firstByteCollection.FirstBytes.Length);
		}

		// Token: 0x06001B00 RID: 6912 RVA: 0x000573D4 File Offset: 0x000555D4
		[CompilerGenerated]
		internal unsafe static void <ComputeLut>g__AddToPatternCollection|15_0(ref BytePatternCollection.HomogenousPatternCollection collection, global::System.ReadOnlySpan<int> arrayCounts, [Nullable(1)] BytePattern pattern)
		{
			global::System.ReadOnlyMemory<byte> item = pattern.FirstLiteralSegment.Item1;
			if (collection.Lut == null)
			{
				BytePattern[][] array = new BytePattern[256][];
				for (int i = 0; i < arrayCounts.Length; i++)
				{
					if (*arrayCounts[i] > 0)
					{
						array[i] = new BytePattern[*arrayCounts[i]];
					}
				}
				collection.Lut = array;
			}
			BytePattern[] array2 = collection.Lut[(int)(*item.Span[0])];
			int num = Array.IndexOf<BytePattern>(array2, null);
			array2[num] = pattern;
			if (pattern.MinLength < collection.MinLength)
			{
				collection.MinLength = pattern.MinLength;
			}
		}

		// Token: 0x040010F4 RID: 4340
		[Nullable(1)]
		private readonly BytePatternCollection.HomogenousPatternCollection[] patternCollections;

		// Token: 0x040010F5 RID: 4341
		[Nullable(new byte[] { 2, 1 })]
		private readonly BytePattern[] emptyPatterns;

		// Token: 0x040010F9 RID: 4345
		private global::System.ReadOnlyMemory<byte>? lazyPossibleFirstBytes;

		// Token: 0x020004CC RID: 1228
		private struct HomogenousPatternCollection
		{
			// Token: 0x06001B01 RID: 6913 RVA: 0x00057478 File Offset: 0x00055678
			public HomogenousPatternCollection(int offs)
			{
				this.Offset = offs;
				this.Lut = null;
				this.MinLength = int.MaxValue;
			}

			// Token: 0x06001B02 RID: 6914 RVA: 0x000574A0 File Offset: 0x000556A0
			public void AddFirstBytes(ref BytePatternCollection.FirstByteCollection bytes)
			{
				for (int i = 0; i < this.Lut.Length; i++)
				{
					if (this.Lut[i] != null)
					{
						bytes.Add((byte)i);
					}
				}
			}

			// Token: 0x040010FA RID: 4346
			[Nullable(new byte[] { 1, 2, 1 })]
			public BytePattern[][] Lut;

			// Token: 0x040010FB RID: 4347
			public readonly int Offset;

			// Token: 0x040010FC RID: 4348
			public int MinLength;
		}

		// Token: 0x020004CD RID: 1229
		private ref struct FirstByteCollection
		{
			// Token: 0x170005E6 RID: 1510
			// (get) Token: 0x06001B03 RID: 6915 RVA: 0x000574D2 File Offset: 0x000556D2
			public global::System.ReadOnlySpan<byte> FirstBytes
			{
				get
				{
					return this.firstByteStore.Slice(0, this.firstBytesRecorded);
				}
			}

			// Token: 0x06001B04 RID: 6916 RVA: 0x000574EB File Offset: 0x000556EB
			public FirstByteCollection(global::System.Span<byte> store)
			{
				this = new BytePatternCollection.FirstByteCollection(store.Slice(0, 256), store.Slice(256, 256));
			}

			// Token: 0x06001B05 RID: 6917 RVA: 0x00057511 File Offset: 0x00055711
			public FirstByteCollection(global::System.Span<byte> store, global::System.Span<byte> indicies)
			{
				this.firstByteStore = store;
				this.byteIndicies = indicies;
				this.firstBytesRecorded = 0;
				this.byteIndicies.Fill(byte.MaxValue);
			}

			// Token: 0x06001B06 RID: 6918 RVA: 0x00057538 File Offset: 0x00055738
			public unsafe void Add(byte value)
			{
				ref byte ptr = ref this.byteIndicies[(int)value];
				if (ptr == 255)
				{
					ptr = (byte)this.firstBytesRecorded;
					*this.firstByteStore[(int)ptr] = value;
					this.firstBytesRecorded = Math.Min(this.firstBytesRecorded + 1, 256);
				}
			}

			// Token: 0x040010FD RID: 4349
			private global::System.Span<byte> firstByteStore;

			// Token: 0x040010FE RID: 4350
			private global::System.Span<byte> byteIndicies;

			// Token: 0x040010FF RID: 4351
			private int firstBytesRecorded;

			// Token: 0x04001100 RID: 4352
			public const int SingleAllocationSize = 512;
		}
	}
}
