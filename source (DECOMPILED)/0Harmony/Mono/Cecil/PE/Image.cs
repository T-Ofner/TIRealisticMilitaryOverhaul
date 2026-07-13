using System;
using System.IO;
using Mono.Cecil.Cil;
using Mono.Cecil.Metadata;

namespace Mono.Cecil.PE
{
	// Token: 0x020002A4 RID: 676
	internal sealed class Image : IDisposable
	{
		// Token: 0x06001111 RID: 4369 RVA: 0x00034E75 File Offset: 0x00033075
		public Image()
		{
			this.counter = new Func<Table, int>(this.GetTableLength);
		}

		// Token: 0x06001112 RID: 4370 RVA: 0x00034E9C File Offset: 0x0003309C
		public bool HasTable(Table table)
		{
			return this.GetTableLength(table) > 0;
		}

		// Token: 0x06001113 RID: 4371 RVA: 0x00034EA8 File Offset: 0x000330A8
		public int GetTableLength(Table table)
		{
			return (int)this.TableHeap[table].Length;
		}

		// Token: 0x06001114 RID: 4372 RVA: 0x00034EBB File Offset: 0x000330BB
		public int GetTableIndexSize(Table table)
		{
			if (this.GetTableLength(table) >= 65536)
			{
				return 4;
			}
			return 2;
		}

		// Token: 0x06001115 RID: 4373 RVA: 0x00034ED0 File Offset: 0x000330D0
		public int GetCodedIndexSize(CodedIndex coded_index)
		{
			int num = this.coded_index_sizes[(int)coded_index];
			if (num != 0)
			{
				return num;
			}
			return this.coded_index_sizes[(int)coded_index] = coded_index.GetSize(this.counter);
		}

		// Token: 0x06001116 RID: 4374 RVA: 0x00034F04 File Offset: 0x00033104
		public uint ResolveVirtualAddress(uint rva)
		{
			Section sectionAtVirtualAddress = this.GetSectionAtVirtualAddress(rva);
			if (sectionAtVirtualAddress == null)
			{
				throw new ArgumentOutOfRangeException();
			}
			return this.ResolveVirtualAddressInSection(rva, sectionAtVirtualAddress);
		}

		// Token: 0x06001117 RID: 4375 RVA: 0x00034F2A File Offset: 0x0003312A
		public uint ResolveVirtualAddressInSection(uint rva, Section section)
		{
			return rva + section.PointerToRawData - section.VirtualAddress;
		}

		// Token: 0x06001118 RID: 4376 RVA: 0x00034F3C File Offset: 0x0003313C
		public Section GetSection(string name)
		{
			foreach (Section section in this.Sections)
			{
				if (section.Name == name)
				{
					return section;
				}
			}
			return null;
		}

		// Token: 0x06001119 RID: 4377 RVA: 0x00034F74 File Offset: 0x00033174
		public Section GetSectionAtVirtualAddress(uint rva)
		{
			foreach (Section section in this.Sections)
			{
				if (rva >= section.VirtualAddress && rva < section.VirtualAddress + section.SizeOfRawData)
				{
					return section;
				}
			}
			return null;
		}

		// Token: 0x0600111A RID: 4378 RVA: 0x00034FB8 File Offset: 0x000331B8
		private BinaryStreamReader GetReaderAt(uint rva)
		{
			Section sectionAtVirtualAddress = this.GetSectionAtVirtualAddress(rva);
			if (sectionAtVirtualAddress == null)
			{
				return null;
			}
			BinaryStreamReader binaryStreamReader = new BinaryStreamReader(this.Stream.value);
			binaryStreamReader.MoveTo(this.ResolveVirtualAddressInSection(rva, sectionAtVirtualAddress));
			return binaryStreamReader;
		}

		// Token: 0x0600111B RID: 4379 RVA: 0x00034FF0 File Offset: 0x000331F0
		public TRet GetReaderAt<TItem, TRet>(uint rva, TItem item, Func<TItem, BinaryStreamReader, TRet> read) where TRet : class
		{
			long position = this.Stream.value.Position;
			TRet tret;
			try
			{
				BinaryStreamReader readerAt = this.GetReaderAt(rva);
				if (readerAt == null)
				{
					tret = default(TRet);
					tret = tret;
				}
				else
				{
					tret = read(item, readerAt);
				}
			}
			finally
			{
				this.Stream.value.Position = position;
			}
			return tret;
		}

		// Token: 0x0600111C RID: 4380 RVA: 0x00035054 File Offset: 0x00033254
		public bool HasDebugTables()
		{
			return this.HasTable(Table.Document) || this.HasTable(Table.MethodDebugInformation) || this.HasTable(Table.LocalScope) || this.HasTable(Table.LocalVariable) || this.HasTable(Table.LocalConstant) || this.HasTable(Table.StateMachineMethod) || this.HasTable(Table.CustomDebugInformation);
		}

		// Token: 0x0600111D RID: 4381 RVA: 0x000350A7 File Offset: 0x000332A7
		public void Dispose()
		{
			this.Stream.Dispose();
		}

		// Token: 0x04000610 RID: 1552
		public Disposable<Stream> Stream;

		// Token: 0x04000611 RID: 1553
		public string FileName;

		// Token: 0x04000612 RID: 1554
		public ModuleKind Kind;

		// Token: 0x04000613 RID: 1555
		public uint Characteristics;

		// Token: 0x04000614 RID: 1556
		public string RuntimeVersion;

		// Token: 0x04000615 RID: 1557
		public TargetArchitecture Architecture;

		// Token: 0x04000616 RID: 1558
		public ModuleCharacteristics DllCharacteristics;

		// Token: 0x04000617 RID: 1559
		public ushort LinkerVersion;

		// Token: 0x04000618 RID: 1560
		public ushort SubSystemMajor;

		// Token: 0x04000619 RID: 1561
		public ushort SubSystemMinor;

		// Token: 0x0400061A RID: 1562
		public ImageDebugHeader DebugHeader;

		// Token: 0x0400061B RID: 1563
		public Section[] Sections;

		// Token: 0x0400061C RID: 1564
		public Section MetadataSection;

		// Token: 0x0400061D RID: 1565
		public uint EntryPointToken;

		// Token: 0x0400061E RID: 1566
		public uint Timestamp;

		// Token: 0x0400061F RID: 1567
		public ModuleAttributes Attributes;

		// Token: 0x04000620 RID: 1568
		public DataDirectory Win32Resources;

		// Token: 0x04000621 RID: 1569
		public DataDirectory Debug;

		// Token: 0x04000622 RID: 1570
		public DataDirectory Resources;

		// Token: 0x04000623 RID: 1571
		public DataDirectory StrongName;

		// Token: 0x04000624 RID: 1572
		public StringHeap StringHeap;

		// Token: 0x04000625 RID: 1573
		public BlobHeap BlobHeap;

		// Token: 0x04000626 RID: 1574
		public UserStringHeap UserStringHeap;

		// Token: 0x04000627 RID: 1575
		public GuidHeap GuidHeap;

		// Token: 0x04000628 RID: 1576
		public TableHeap TableHeap;

		// Token: 0x04000629 RID: 1577
		public PdbHeap PdbHeap;

		// Token: 0x0400062A RID: 1578
		private readonly int[] coded_index_sizes = new int[14];

		// Token: 0x0400062B RID: 1579
		private readonly Func<Table, int> counter;
	}
}
