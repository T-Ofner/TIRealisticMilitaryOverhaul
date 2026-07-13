using System;

namespace Mono.Cecil.Metadata
{
	// Token: 0x020002AC RID: 684
	internal sealed class TableHeapBuffer : HeapBuffer
	{
		// Token: 0x170004A6 RID: 1190
		// (get) Token: 0x0600117C RID: 4476 RVA: 0x0001908C File Offset: 0x0001728C
		public override bool IsEmpty
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600117D RID: 4477 RVA: 0x000378C0 File Offset: 0x00035AC0
		public TableHeapBuffer(ModuleDefinition module, MetadataBuilder metadata)
			: base(24)
		{
			this.module = module;
			this.metadata = metadata;
			this.counter = new Func<Table, int>(this.GetTableLength);
		}

		// Token: 0x0600117E RID: 4478 RVA: 0x0003791C File Offset: 0x00035B1C
		private int GetTableLength(Table table)
		{
			return (int)this.table_infos[(int)table].Length;
		}

		// Token: 0x0600117F RID: 4479 RVA: 0x00037930 File Offset: 0x00035B30
		public TTable GetTable<TTable>(Table table) where TTable : MetadataTable, new()
		{
			TTable ttable = (TTable)((object)this.tables[(int)table]);
			if (ttable != null)
			{
				return ttable;
			}
			ttable = new TTable();
			this.tables[(int)table] = ttable;
			return ttable;
		}

		// Token: 0x06001180 RID: 4480 RVA: 0x0003796A File Offset: 0x00035B6A
		public void WriteBySize(uint value, int size)
		{
			if (size == 4)
			{
				base.WriteUInt32(value);
				return;
			}
			base.WriteUInt16((ushort)value);
		}

		// Token: 0x06001181 RID: 4481 RVA: 0x00037980 File Offset: 0x00035B80
		public void WriteBySize(uint value, bool large)
		{
			if (large)
			{
				base.WriteUInt32(value);
				return;
			}
			base.WriteUInt16((ushort)value);
		}

		// Token: 0x06001182 RID: 4482 RVA: 0x00037995 File Offset: 0x00035B95
		public void WriteString(uint @string)
		{
			this.WriteBySize(this.string_offsets[(int)@string], this.large_string);
		}

		// Token: 0x06001183 RID: 4483 RVA: 0x000379AB File Offset: 0x00035BAB
		public void WriteBlob(uint blob)
		{
			this.WriteBySize(blob, this.large_blob);
		}

		// Token: 0x06001184 RID: 4484 RVA: 0x000379BA File Offset: 0x00035BBA
		public void WriteGuid(uint guid)
		{
			this.WriteBySize(guid, this.large_guid);
		}

		// Token: 0x06001185 RID: 4485 RVA: 0x000379C9 File Offset: 0x00035BC9
		public void WriteRID(uint rid, Table table)
		{
			this.WriteBySize(rid, this.table_infos[(int)table].IsLarge);
		}

		// Token: 0x06001186 RID: 4486 RVA: 0x000379E4 File Offset: 0x00035BE4
		private int GetCodedIndexSize(CodedIndex coded_index)
		{
			int num = this.coded_index_sizes[(int)coded_index];
			if (num != 0)
			{
				return num;
			}
			return this.coded_index_sizes[(int)coded_index] = coded_index.GetSize(this.counter);
		}

		// Token: 0x06001187 RID: 4487 RVA: 0x00037A18 File Offset: 0x00035C18
		public void WriteCodedRID(uint rid, CodedIndex coded_index)
		{
			this.WriteBySize(rid, this.GetCodedIndexSize(coded_index));
		}

		// Token: 0x06001188 RID: 4488 RVA: 0x00037A28 File Offset: 0x00035C28
		public void WriteTableHeap()
		{
			base.WriteUInt32(0U);
			base.WriteByte(this.GetTableHeapVersion());
			base.WriteByte(0);
			base.WriteByte(this.GetHeapSizes());
			base.WriteByte(10);
			base.WriteUInt64(this.GetValid());
			base.WriteUInt64(55193285546867200UL);
			this.WriteRowCount();
			this.WriteTables();
		}

		// Token: 0x06001189 RID: 4489 RVA: 0x00037A8C File Offset: 0x00035C8C
		private void WriteRowCount()
		{
			for (int i = 0; i < this.tables.Length; i++)
			{
				MetadataTable metadataTable = this.tables[i];
				if (metadataTable != null && metadataTable.Length != 0)
				{
					base.WriteUInt32((uint)metadataTable.Length);
				}
			}
		}

		// Token: 0x0600118A RID: 4490 RVA: 0x00037ACC File Offset: 0x00035CCC
		private void WriteTables()
		{
			for (int i = 0; i < this.tables.Length; i++)
			{
				MetadataTable metadataTable = this.tables[i];
				if (metadataTable != null && metadataTable.Length != 0)
				{
					metadataTable.Write(this);
				}
			}
		}

		// Token: 0x0600118B RID: 4491 RVA: 0x00037B08 File Offset: 0x00035D08
		private ulong GetValid()
		{
			ulong num = 0UL;
			for (int i = 0; i < this.tables.Length; i++)
			{
				MetadataTable metadataTable = this.tables[i];
				if (metadataTable != null && metadataTable.Length != 0)
				{
					metadataTable.Sort();
					num |= 1UL << i;
				}
			}
			return num;
		}

		// Token: 0x0600118C RID: 4492 RVA: 0x00037B50 File Offset: 0x00035D50
		public void ComputeTableInformations()
		{
			if (this.metadata.metadata_builder != null)
			{
				this.ComputeTableInformations(this.metadata.metadata_builder.table_heap);
			}
			this.ComputeTableInformations(this.metadata.table_heap);
		}

		// Token: 0x0600118D RID: 4493 RVA: 0x00037B88 File Offset: 0x00035D88
		private void ComputeTableInformations(TableHeapBuffer table_heap)
		{
			MetadataTable[] array = table_heap.tables;
			for (int i = 0; i < array.Length; i++)
			{
				MetadataTable metadataTable = array[i];
				if (metadataTable != null && metadataTable.Length > 0)
				{
					this.table_infos[i].Length = (uint)metadataTable.Length;
				}
			}
		}

		// Token: 0x0600118E RID: 4494 RVA: 0x00037BD4 File Offset: 0x00035DD4
		private byte GetHeapSizes()
		{
			byte b = 0;
			if (this.metadata.string_heap.IsLarge)
			{
				this.large_string = true;
				b |= 1;
			}
			if (this.metadata.guid_heap.IsLarge)
			{
				this.large_guid = true;
				b |= 2;
			}
			if (this.metadata.blob_heap.IsLarge)
			{
				this.large_blob = true;
				b |= 4;
			}
			return b;
		}

		// Token: 0x0600118F RID: 4495 RVA: 0x00037C40 File Offset: 0x00035E40
		private byte GetTableHeapVersion()
		{
			TargetRuntime runtime = this.module.Runtime;
			if (runtime <= TargetRuntime.Net_1_1)
			{
				return 1;
			}
			return 2;
		}

		// Token: 0x06001190 RID: 4496 RVA: 0x00037C60 File Offset: 0x00035E60
		public void FixupData(uint data_rva)
		{
			FieldRVATable table = this.GetTable<FieldRVATable>(Table.FieldRVA);
			if (table.length == 0)
			{
				return;
			}
			int num = (this.GetTable<FieldTable>(Table.Field).IsLarge ? 4 : 2);
			int position = this.position;
			this.position = table.position;
			for (int i = 0; i < table.length; i++)
			{
				uint num2 = base.ReadUInt32();
				this.position -= 4;
				base.WriteUInt32(num2 + data_rva);
				this.position += num;
			}
			this.position = position;
		}

		// Token: 0x0400065F RID: 1631
		private readonly ModuleDefinition module;

		// Token: 0x04000660 RID: 1632
		private readonly MetadataBuilder metadata;

		// Token: 0x04000661 RID: 1633
		internal readonly TableInformation[] table_infos = new TableInformation[58];

		// Token: 0x04000662 RID: 1634
		internal readonly MetadataTable[] tables = new MetadataTable[58];

		// Token: 0x04000663 RID: 1635
		private bool large_string;

		// Token: 0x04000664 RID: 1636
		private bool large_blob;

		// Token: 0x04000665 RID: 1637
		private bool large_guid;

		// Token: 0x04000666 RID: 1638
		private readonly int[] coded_index_sizes = new int[14];

		// Token: 0x04000667 RID: 1639
		private readonly Func<Table, int> counter;

		// Token: 0x04000668 RID: 1640
		internal uint[] string_offsets;
	}
}
