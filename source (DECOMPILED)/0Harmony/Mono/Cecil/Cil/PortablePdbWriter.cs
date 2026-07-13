using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using Mono.Cecil.Metadata;
using Mono.Cecil.PE;

namespace Mono.Cecil.Cil
{
	// Token: 0x020002E3 RID: 739
	internal sealed class PortablePdbWriter : ISymbolWriter, IDisposable
	{
		// Token: 0x170004E1 RID: 1249
		// (get) Token: 0x060012E8 RID: 4840 RVA: 0x0003CEEB File Offset: 0x0003B0EB
		private bool IsEmbedded
		{
			get
			{
				return this.writer == null;
			}
		}

		// Token: 0x060012E9 RID: 4841 RVA: 0x0003CEF8 File Offset: 0x0003B0F8
		internal PortablePdbWriter(MetadataBuilder pdb_metadata, ModuleDefinition module)
		{
			this.pdb_metadata = pdb_metadata;
			this.module = module;
			this.module_metadata = module.metadata_builder;
			if (this.module_metadata != pdb_metadata)
			{
				this.pdb_metadata.metadata_builder = this.module_metadata;
			}
			pdb_metadata.AddCustomDebugInformations(module);
		}

		// Token: 0x060012EA RID: 4842 RVA: 0x0003CF46 File Offset: 0x0003B146
		internal PortablePdbWriter(MetadataBuilder pdb_metadata, ModuleDefinition module, ImageWriter writer, Disposable<Stream> final_stream)
			: this(pdb_metadata, module)
		{
			this.writer = writer;
			this.final_stream = final_stream;
		}

		// Token: 0x060012EB RID: 4843 RVA: 0x0003CF5F File Offset: 0x0003B15F
		public ISymbolReaderProvider GetReaderProvider()
		{
			return new PortablePdbReaderProvider();
		}

		// Token: 0x060012EC RID: 4844 RVA: 0x0003CF66 File Offset: 0x0003B166
		public void Write(MethodDebugInformation info)
		{
			this.CheckMethodDebugInformationTable();
			this.pdb_metadata.AddMethodDebugInformation(info);
		}

		// Token: 0x060012ED RID: 4845 RVA: 0x0003CF7C File Offset: 0x0003B17C
		public void Write()
		{
			if (this.IsEmbedded)
			{
				return;
			}
			this.WritePdbFile();
			if (this.final_stream.value != null)
			{
				this.writer.BaseStream.Seek(0L, SeekOrigin.Begin);
				byte[] array = new byte[8192];
				CryptoService.CopyStreamChunk(this.writer.BaseStream, this.final_stream.value, array, (int)this.writer.BaseStream.Length);
			}
		}

		// Token: 0x060012EE RID: 4846 RVA: 0x0003CFF4 File Offset: 0x0003B1F4
		public ImageDebugHeader GetDebugHeader()
		{
			if (this.IsEmbedded)
			{
				return new ImageDebugHeader();
			}
			ImageDebugDirectory imageDebugDirectory = new ImageDebugDirectory
			{
				MajorVersion = 256,
				MinorVersion = 20557,
				Type = ImageDebugType.CodeView,
				TimeDateStamp = (int)this.pdb_id_stamp
			};
			ByteBuffer byteBuffer = new ByteBuffer();
			byteBuffer.WriteUInt32(1396986706U);
			byteBuffer.WriteBytes(this.pdb_id_guid.ToByteArray());
			byteBuffer.WriteUInt32(1U);
			string text = this.writer.BaseStream.GetFileName();
			if (string.IsNullOrEmpty(text))
			{
				text = this.module.Assembly.Name.Name + ".pdb";
			}
			byteBuffer.WriteBytes(Encoding.UTF8.GetBytes(text));
			byteBuffer.WriteByte(0);
			byte[] array = new byte[byteBuffer.length];
			Buffer.BlockCopy(byteBuffer.buffer, 0, array, 0, byteBuffer.length);
			imageDebugDirectory.SizeOfData = array.Length;
			ImageDebugHeaderEntry imageDebugHeaderEntry = new ImageDebugHeaderEntry(imageDebugDirectory, array);
			ImageDebugDirectory imageDebugDirectory2 = new ImageDebugDirectory
			{
				MajorVersion = 1,
				MinorVersion = 0,
				Type = ImageDebugType.PdbChecksum,
				TimeDateStamp = 0
			};
			ByteBuffer byteBuffer2 = new ByteBuffer();
			byteBuffer2.WriteBytes(Encoding.UTF8.GetBytes("SHA256"));
			byteBuffer2.WriteByte(0);
			byteBuffer2.WriteBytes(this.pdb_checksum);
			byte[] array2 = new byte[byteBuffer2.length];
			Buffer.BlockCopy(byteBuffer2.buffer, 0, array2, 0, byteBuffer2.length);
			imageDebugDirectory2.SizeOfData = array2.Length;
			ImageDebugHeaderEntry imageDebugHeaderEntry2 = new ImageDebugHeaderEntry(imageDebugDirectory2, array2);
			return new ImageDebugHeader(new ImageDebugHeaderEntry[] { imageDebugHeaderEntry, imageDebugHeaderEntry2 });
		}

		// Token: 0x060012EF RID: 4847 RVA: 0x0003D1A8 File Offset: 0x0003B3A8
		private void CheckMethodDebugInformationTable()
		{
			MethodDebugInformationTable table = this.pdb_metadata.table_heap.GetTable<MethodDebugInformationTable>(Table.MethodDebugInformation);
			if (table.length > 0)
			{
				return;
			}
			table.rows = new Row<uint, uint>[this.module_metadata.method_rid - 1U];
			table.length = table.rows.Length;
		}

		// Token: 0x060012F0 RID: 4848 RVA: 0x0003D1F8 File Offset: 0x0003B3F8
		public void Dispose()
		{
			this.writer.stream.Dispose();
			this.final_stream.Dispose();
		}

		// Token: 0x060012F1 RID: 4849 RVA: 0x0003D228 File Offset: 0x0003B428
		private void WritePdbFile()
		{
			this.WritePdbHeap();
			this.WriteTableHeap();
			this.writer.BuildMetadataTextMap();
			this.writer.WriteMetadataHeader();
			this.writer.WriteMetadata();
			this.writer.Flush();
			this.ComputeChecksumAndPdbId();
			this.WritePdbId();
		}

		// Token: 0x060012F2 RID: 4850 RVA: 0x0003D27C File Offset: 0x0003B47C
		private void WritePdbHeap()
		{
			PdbHeapBuffer pdb_heap = this.pdb_metadata.pdb_heap;
			pdb_heap.WriteBytes(20);
			pdb_heap.WriteUInt32(this.module_metadata.entry_point.ToUInt32());
			MetadataTable[] tables = this.module_metadata.table_heap.tables;
			ulong num = 0UL;
			for (int i = 0; i < tables.Length; i++)
			{
				if (tables[i] != null && tables[i].Length != 0)
				{
					num |= 1UL << i;
				}
			}
			pdb_heap.WriteUInt64(num);
			for (int j = 0; j < tables.Length; j++)
			{
				if (tables[j] != null && tables[j].Length != 0)
				{
					pdb_heap.WriteUInt32((uint)tables[j].Length);
				}
			}
		}

		// Token: 0x060012F3 RID: 4851 RVA: 0x0003D328 File Offset: 0x0003B528
		private void WriteTableHeap()
		{
			this.pdb_metadata.table_heap.string_offsets = this.pdb_metadata.string_heap.WriteStrings();
			this.pdb_metadata.table_heap.ComputeTableInformations();
			this.pdb_metadata.table_heap.WriteTableHeap();
		}

		// Token: 0x060012F4 RID: 4852 RVA: 0x0003D378 File Offset: 0x0003B578
		private void ComputeChecksumAndPdbId()
		{
			byte[] array = new byte[8192];
			this.writer.BaseStream.Seek(0L, SeekOrigin.Begin);
			SHA256 sha = SHA256.Create();
			using (CryptoStream cryptoStream = new CryptoStream(Stream.Null, sha, CryptoStreamMode.Write))
			{
				CryptoService.CopyStreamChunk(this.writer.BaseStream, cryptoStream, array, (int)this.writer.BaseStream.Length);
			}
			this.pdb_checksum = sha.Hash;
			ByteBuffer byteBuffer = new ByteBuffer(this.pdb_checksum);
			this.pdb_id_guid = new Guid(byteBuffer.ReadBytes(16));
			this.pdb_id_stamp = byteBuffer.ReadUInt32();
		}

		// Token: 0x060012F5 RID: 4853 RVA: 0x0003D430 File Offset: 0x0003B630
		private void WritePdbId()
		{
			this.writer.MoveToRVA(TextSegment.PdbHeap);
			this.writer.WriteBytes(this.pdb_id_guid.ToByteArray());
			this.writer.WriteUInt32(this.pdb_id_stamp);
		}

		// Token: 0x0400095B RID: 2395
		private readonly MetadataBuilder pdb_metadata;

		// Token: 0x0400095C RID: 2396
		private readonly ModuleDefinition module;

		// Token: 0x0400095D RID: 2397
		private readonly ImageWriter writer;

		// Token: 0x0400095E RID: 2398
		private readonly Disposable<Stream> final_stream;

		// Token: 0x0400095F RID: 2399
		private MetadataBuilder module_metadata;

		// Token: 0x04000960 RID: 2400
		internal byte[] pdb_checksum;

		// Token: 0x04000961 RID: 2401
		internal Guid pdb_id_guid;

		// Token: 0x04000962 RID: 2402
		internal uint pdb_id_stamp;
	}
}
