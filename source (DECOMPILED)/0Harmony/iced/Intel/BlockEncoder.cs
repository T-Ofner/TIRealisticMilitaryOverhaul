using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using Iced.Intel.BlockEncoderInternal;

namespace Iced.Intel
{
	// Token: 0x020005FB RID: 1531
	[NullableContext(2)]
	[Nullable(0)]
	internal sealed class BlockEncoder
	{
		// Token: 0x17000725 RID: 1829
		// (get) Token: 0x06001F78 RID: 8056 RVA: 0x00063F67 File Offset: 0x00062167
		internal int Bitness
		{
			get
			{
				return this.bitness;
			}
		}

		// Token: 0x17000726 RID: 1830
		// (get) Token: 0x06001F79 RID: 8057 RVA: 0x00063F6F File Offset: 0x0006216F
		internal bool FixBranches
		{
			get
			{
				return (this.options & BlockEncoderOptions.DontFixBranches) == BlockEncoderOptions.None;
			}
		}

		// Token: 0x17000727 RID: 1831
		// (get) Token: 0x06001F7A RID: 8058 RVA: 0x00063F7C File Offset: 0x0006217C
		private bool ReturnRelocInfos
		{
			get
			{
				return (this.options & BlockEncoderOptions.ReturnRelocInfos) > BlockEncoderOptions.None;
			}
		}

		// Token: 0x17000728 RID: 1832
		// (get) Token: 0x06001F7B RID: 8059 RVA: 0x00063F89 File Offset: 0x00062189
		private bool ReturnNewInstructionOffsets
		{
			get
			{
				return (this.options & BlockEncoderOptions.ReturnNewInstructionOffsets) > BlockEncoderOptions.None;
			}
		}

		// Token: 0x17000729 RID: 1833
		// (get) Token: 0x06001F7C RID: 8060 RVA: 0x00063F96 File Offset: 0x00062196
		private bool ReturnConstantOffsets
		{
			get
			{
				return (this.options & BlockEncoderOptions.ReturnConstantOffsets) > BlockEncoderOptions.None;
			}
		}

		// Token: 0x06001F7D RID: 8061 RVA: 0x00063FA4 File Offset: 0x000621A4
		private BlockEncoder(int bitness, InstructionBlock[] instrBlocks, BlockEncoderOptions options)
		{
			if (bitness != 16 && bitness != 32 && bitness != 64)
			{
				throw new ArgumentOutOfRangeException("bitness");
			}
			if (instrBlocks == null)
			{
				throw new ArgumentNullException("instrBlocks");
			}
			this.bitness = bitness;
			this.nullEncoder = Encoder.Create(bitness, BlockEncoder.NullCodeWriter.Instance);
			this.options = options;
			this.blocks = new Block[instrBlocks.Length];
			int num = 0;
			for (int i = 0; i < instrBlocks.Length; i++)
			{
				IList<Instruction> instructions = instrBlocks[i].Instructions;
				if (instructions == null)
				{
					throw new ArgumentException();
				}
				Block block = new Block(this, instrBlocks[i].CodeWriter, instrBlocks[i].RIP, this.ReturnRelocInfos ? new List<RelocInfo>() : null);
				this.blocks[i] = block;
				Instr[] array = new Instr[instructions.Count];
				ulong num2 = instrBlocks[i].RIP;
				for (int j = 0; j < array.Length; j++)
				{
					Instruction instruction = instructions[j];
					Instr instr = Instr.Create(this, block, in instruction);
					instr.IP = num2;
					array[j] = instr;
					num++;
					num2 += (ulong)instr.Size;
				}
				block.SetInstructions(array);
			}
			Array.Sort<Block>(this.blocks, (Block a, Block b) => a.RIP.CompareTo(b.RIP));
			Dictionary<ulong, Instr> dictionary = new Dictionary<ulong, Instr>(num);
			this.toInstr = dictionary;
			bool flag = false;
			Block[] array2 = this.blocks;
			for (int k = 0; k < array2.Length; k++)
			{
				foreach (Instr instr2 in array2[k].Instructions)
				{
					ulong origIP = instr2.OrigIP;
					Instr instr3;
					if (dictionary.TryGetValue(origIP, out instr3))
					{
						if (origIP != 0UL)
						{
							DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(42, 1);
							defaultInterpolatedStringHandler.AppendLiteral("Multiple instructions with the same IP: 0x");
							defaultInterpolatedStringHandler.AppendFormatted<ulong>(origIP, "X");
							throw new ArgumentException(defaultInterpolatedStringHandler.ToStringAndClear());
						}
						flag = true;
					}
					else
					{
						dictionary[origIP] = instr2;
					}
				}
			}
			if (flag)
			{
				dictionary.Remove(0UL);
			}
			foreach (Block block2 in this.blocks)
			{
				ulong num3 = block2.RIP;
				foreach (Instr instr4 in block2.Instructions)
				{
					instr4.IP = num3;
					if (!instr4.Done)
					{
						instr4.Initialize(this);
					}
					num3 += (ulong)instr4.Size;
				}
			}
		}

		// Token: 0x06001F7E RID: 8062 RVA: 0x0006423C File Offset: 0x0006243C
		public static bool TryEncode(int bitness, InstructionBlock block, [<4fe1c23c-62e9-4d46-86e6-3981b46c9304>NotNullWhen(false)] out string errorMessage, out BlockEncoderResult result, BlockEncoderOptions options = BlockEncoderOptions.None)
		{
			BlockEncoderResult[] array;
			if (BlockEncoder.TryEncode(bitness, new InstructionBlock[] { block }, out errorMessage, out array, options))
			{
				result = array[0];
				return true;
			}
			result = default(BlockEncoderResult);
			return false;
		}

		// Token: 0x06001F7F RID: 8063 RVA: 0x0006427B File Offset: 0x0006247B
		public static bool TryEncode(int bitness, [Nullable(1)] InstructionBlock[] blocks, [<4fe1c23c-62e9-4d46-86e6-3981b46c9304>NotNullWhen(false)] out string errorMessage, [<4fe1c23c-62e9-4d46-86e6-3981b46c9304>NotNullWhen(true)] out BlockEncoderResult[] result, BlockEncoderOptions options = BlockEncoderOptions.None)
		{
			return new BlockEncoder(bitness, blocks, options).Encode(out errorMessage, out result);
		}

		// Token: 0x06001F80 RID: 8064 RVA: 0x00064290 File Offset: 0x00062490
		private bool Encode([<4fe1c23c-62e9-4d46-86e6-3981b46c9304>NotNullWhen(false)] out string errorMessage, [<4fe1c23c-62e9-4d46-86e6-3981b46c9304>NotNullWhen(true)] out BlockEncoderResult[] result)
		{
			for (int i = 0; i < 5; i++)
			{
				bool flag = false;
				foreach (Block block in this.blocks)
				{
					ulong num = block.RIP;
					ulong num2 = 0UL;
					foreach (Instr instr in block.Instructions)
					{
						instr.IP = num;
						if (!instr.Done)
						{
							uint size = instr.Size;
							if (instr.Optimize(num2))
							{
								if (instr.Size > size)
								{
									errorMessage = "Internal error: new size > old size";
									result = null;
									return false;
								}
								if (instr.Size < size)
								{
									num2 += (ulong)(size - instr.Size);
									flag = true;
								}
							}
							else if (instr.Size != size)
							{
								errorMessage = "Internal error: new size != old size";
								result = null;
								return false;
							}
						}
						num += (ulong)instr.Size;
					}
				}
				if (!flag)
				{
					break;
				}
			}
			Block[] array = this.blocks;
			for (int j = 0; j < array.Length; j++)
			{
				array[j].InitializeData();
			}
			BlockEncoderResult[] array2 = new BlockEncoderResult[this.blocks.Length];
			for (int l = 0; l < this.blocks.Length; l++)
			{
				Block block2 = this.blocks[l];
				Encoder encoder = Encoder.Create(this.bitness, block2.CodeWriter);
				ulong num3 = block2.RIP;
				uint[] array3 = (this.ReturnNewInstructionOffsets ? new uint[block2.Instructions.Length] : null);
				ConstantOffsets[] array4 = (this.ReturnConstantOffsets ? new ConstantOffsets[block2.Instructions.Length] : null);
				Instr[] instructions2 = block2.Instructions;
				for (int m = 0; m < instructions2.Length; m++)
				{
					Instr instr2 = instructions2[m];
					uint bytesWritten = block2.CodeWriter.BytesWritten;
					bool flag2;
					if (array4 != null)
					{
						errorMessage = instr2.TryEncode(encoder, out array4[m], out flag2);
					}
					else
					{
						ConstantOffsets constantOffsets;
						errorMessage = instr2.TryEncode(encoder, out constantOffsets, out flag2);
					}
					if (errorMessage != null)
					{
						result = null;
						return false;
					}
					uint num4 = block2.CodeWriter.BytesWritten - bytesWritten;
					if (num4 != instr2.Size)
					{
						errorMessage = "Internal error: didn't write all bytes";
						result = null;
						return false;
					}
					if (array3 != null)
					{
						if (flag2)
						{
							array3[m] = (uint)(num3 - block2.RIP);
						}
						else
						{
							array3[m] = uint.MaxValue;
						}
					}
					num3 += (ulong)num4;
				}
				array2[l] = new BlockEncoderResult(block2.RIP, block2.relocInfos, array3, array4);
				block2.WriteData();
			}
			errorMessage = null;
			result = array2;
			return true;
		}

		// Token: 0x06001F81 RID: 8065 RVA: 0x00064520 File Offset: 0x00062720
		internal TargetInstr GetTarget(ulong address)
		{
			Instr instr;
			if (this.toInstr.TryGetValue(address, out instr))
			{
				return new TargetInstr(instr);
			}
			return new TargetInstr(address);
		}

		// Token: 0x06001F82 RID: 8066 RVA: 0x0006454C File Offset: 0x0006274C
		internal uint GetInstructionSize(in Instruction instruction, ulong ip)
		{
			uint num;
			string text;
			if (!this.nullEncoder.TryEncode(in instruction, ip, out num, out text))
			{
				num = 15U;
			}
			return num;
		}

		// Token: 0x040015BA RID: 5562
		private readonly int bitness;

		// Token: 0x040015BB RID: 5563
		private readonly BlockEncoderOptions options;

		// Token: 0x040015BC RID: 5564
		private readonly Block[] blocks;

		// Token: 0x040015BD RID: 5565
		private readonly Encoder nullEncoder;

		// Token: 0x040015BE RID: 5566
		private readonly Dictionary<ulong, Instr> toInstr;

		// Token: 0x020005FC RID: 1532
		private sealed class NullCodeWriter : CodeWriter
		{
			// Token: 0x06001F83 RID: 8067 RVA: 0x0006179B File Offset: 0x0005F99B
			private NullCodeWriter()
			{
			}

			// Token: 0x06001F84 RID: 8068 RVA: 0x000193CD File Offset: 0x000175CD
			public override void WriteByte(byte value)
			{
			}

			// Token: 0x040015BF RID: 5567
			public static readonly BlockEncoder.NullCodeWriter Instance = new BlockEncoder.NullCodeWriter();
		}
	}
}
