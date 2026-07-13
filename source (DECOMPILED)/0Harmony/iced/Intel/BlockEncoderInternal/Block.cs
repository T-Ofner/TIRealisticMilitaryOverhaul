using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Iced.Intel.BlockEncoderInternal
{
	// Token: 0x020007A9 RID: 1961
	[NullableContext(1)]
	[Nullable(0)]
	internal sealed class Block
	{
		// Token: 0x170007C5 RID: 1989
		// (get) Token: 0x06002541 RID: 9537 RVA: 0x00080D17 File Offset: 0x0007EF17
		public Instr[] Instructions
		{
			get
			{
				return this.instructions;
			}
		}

		// Token: 0x06002542 RID: 9538 RVA: 0x00080D20 File Offset: 0x0007EF20
		public Block(BlockEncoder blockEncoder, CodeWriter codeWriter, ulong rip, [Nullable(2)] List<RelocInfo> relocInfos)
		{
			this.CodeWriter = new CodeWriterImpl(codeWriter);
			this.RIP = rip;
			this.relocInfos = relocInfos;
			this.instructions = Array2.Empty<Instr>();
			this.dataList = new List<BlockData>();
			this.alignment = (ulong)(blockEncoder.Bitness / 8);
			this.validData = new List<BlockData>();
		}

		// Token: 0x06002543 RID: 9539 RVA: 0x00080D7E File Offset: 0x0007EF7E
		internal void SetInstructions(Instr[] instructions)
		{
			this.instructions = instructions;
		}

		// Token: 0x06002544 RID: 9540 RVA: 0x00080D88 File Offset: 0x0007EF88
		public BlockData AllocPointerLocation()
		{
			BlockData blockData = new BlockData
			{
				IsValid = true
			};
			this.dataList.Add(blockData);
			return blockData;
		}

		// Token: 0x06002545 RID: 9541 RVA: 0x00080DB0 File Offset: 0x0007EFB0
		public void InitializeData()
		{
			ulong num;
			if (this.Instructions.Length != 0)
			{
				Instr instr = this.Instructions[this.Instructions.Length - 1];
				num = instr.IP + (ulong)instr.Size;
			}
			else
			{
				num = this.RIP;
			}
			this.validDataAddress = num;
			ulong num2 = (num + this.alignment - 1UL) & ~(this.alignment - 1UL);
			this.validDataAddressAligned = num2;
			foreach (BlockData blockData in this.dataList)
			{
				if (blockData.IsValid)
				{
					blockData.__dont_use_address = num2;
					blockData.__dont_use_address_initd = true;
					this.validData.Add(blockData);
					num2 += this.alignment;
				}
			}
		}

		// Token: 0x06002546 RID: 9542 RVA: 0x00080E84 File Offset: 0x0007F084
		public void WriteData()
		{
			if (this.validData.Count == 0)
			{
				return;
			}
			CodeWriterImpl codeWriter = this.CodeWriter;
			int num = (int)(this.validDataAddressAligned - this.validDataAddress);
			for (int i = 0; i < num; i++)
			{
				codeWriter.WriteByte(204);
			}
			List<RelocInfo> list = this.relocInfos;
			if ((int)this.alignment == 8)
			{
				using (List<BlockData>.Enumerator enumerator = this.validData.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						BlockData blockData = enumerator.Current;
						if (list != null)
						{
							list.Add(new RelocInfo(RelocKind.Offset64, blockData.Address));
						}
						uint num2 = (uint)blockData.Data;
						codeWriter.WriteByte((byte)num2);
						codeWriter.WriteByte((byte)(num2 >> 8));
						codeWriter.WriteByte((byte)(num2 >> 16));
						codeWriter.WriteByte((byte)(num2 >> 24));
						num2 = (uint)(blockData.Data >> 32);
						codeWriter.WriteByte((byte)num2);
						codeWriter.WriteByte((byte)(num2 >> 8));
						codeWriter.WriteByte((byte)(num2 >> 16));
						codeWriter.WriteByte((byte)(num2 >> 24));
					}
					return;
				}
			}
			throw new InvalidOperationException();
		}

		// Token: 0x170007C6 RID: 1990
		// (get) Token: 0x06002547 RID: 9543 RVA: 0x00080FAC File Offset: 0x0007F1AC
		public bool CanAddRelocInfos
		{
			get
			{
				return this.relocInfos != null;
			}
		}

		// Token: 0x06002548 RID: 9544 RVA: 0x00080FBA File Offset: 0x0007F1BA
		public void AddRelocInfo(RelocInfo relocInfo)
		{
			List<RelocInfo> list = this.relocInfos;
			if (list == null)
			{
				return;
			}
			list.Add(relocInfo);
		}

		// Token: 0x04003881 RID: 14465
		public readonly CodeWriterImpl CodeWriter;

		// Token: 0x04003882 RID: 14466
		public readonly ulong RIP;

		// Token: 0x04003883 RID: 14467
		[Nullable(2)]
		public readonly List<RelocInfo> relocInfos;

		// Token: 0x04003884 RID: 14468
		private Instr[] instructions;

		// Token: 0x04003885 RID: 14469
		private readonly List<BlockData> dataList;

		// Token: 0x04003886 RID: 14470
		private readonly ulong alignment;

		// Token: 0x04003887 RID: 14471
		private readonly List<BlockData> validData;

		// Token: 0x04003888 RID: 14472
		private ulong validDataAddress;

		// Token: 0x04003889 RID: 14473
		private ulong validDataAddressAligned;
	}
}
