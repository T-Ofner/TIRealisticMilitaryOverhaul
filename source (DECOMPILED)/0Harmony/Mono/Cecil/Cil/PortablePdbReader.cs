using System;
using Mono.Cecil.Metadata;
using Mono.Cecil.PE;

namespace Mono.Cecil.Cil
{
	// Token: 0x020002DF RID: 735
	internal sealed class PortablePdbReader : ISymbolReader, IDisposable
	{
		// Token: 0x170004E0 RID: 1248
		// (get) Token: 0x060012CE RID: 4814 RVA: 0x0003CB68 File Offset: 0x0003AD68
		private bool IsEmbedded
		{
			get
			{
				return this.reader.image == this.debug_reader.image;
			}
		}

		// Token: 0x060012CF RID: 4815 RVA: 0x0003CB82 File Offset: 0x0003AD82
		internal PortablePdbReader(Image image, ModuleDefinition module)
		{
			this.image = image;
			this.module = module;
			this.reader = module.reader;
			this.debug_reader = new MetadataReader(image, module, this.reader);
		}

		// Token: 0x060012D0 RID: 4816 RVA: 0x0003CBB7 File Offset: 0x0003ADB7
		public ISymbolWriterProvider GetWriterProvider()
		{
			return new PortablePdbWriterProvider();
		}

		// Token: 0x060012D1 RID: 4817 RVA: 0x0003CBC0 File Offset: 0x0003ADC0
		public bool ProcessDebugHeader(ImageDebugHeader header)
		{
			if (this.image == this.module.Image)
			{
				return true;
			}
			foreach (ImageDebugHeaderEntry imageDebugHeaderEntry in header.Entries)
			{
				if (PortablePdbReader.IsMatchingEntry(this.image.PdbHeap, imageDebugHeaderEntry))
				{
					this.ReadModule();
					return true;
				}
			}
			return false;
		}

		// Token: 0x060012D2 RID: 4818 RVA: 0x0003CC18 File Offset: 0x0003AE18
		private static bool IsMatchingEntry(PdbHeap heap, ImageDebugHeaderEntry entry)
		{
			if (entry.Directory.Type != ImageDebugType.CodeView)
			{
				return false;
			}
			byte[] data = entry.Data;
			if (data.Length < 24)
			{
				return false;
			}
			if (PortablePdbReader.ReadInt32(data, 0) != 1396986706)
			{
				return false;
			}
			byte[] array = new byte[16];
			Buffer.BlockCopy(data, 4, array, 0, 16);
			Guid guid = new Guid(array);
			Buffer.BlockCopy(heap.Id, 0, array, 0, 16);
			Guid guid2 = new Guid(array);
			return guid == guid2;
		}

		// Token: 0x060012D3 RID: 4819 RVA: 0x0003CC8C File Offset: 0x0003AE8C
		private static int ReadInt32(byte[] bytes, int start)
		{
			return (int)bytes[start] | ((int)bytes[start + 1] << 8) | ((int)bytes[start + 2] << 16) | ((int)bytes[start + 3] << 24);
		}

		// Token: 0x060012D4 RID: 4820 RVA: 0x0003CCAB File Offset: 0x0003AEAB
		private void ReadModule()
		{
			this.module.custom_infos = this.debug_reader.GetCustomDebugInformation(this.module);
		}

		// Token: 0x060012D5 RID: 4821 RVA: 0x0003CCCC File Offset: 0x0003AECC
		public MethodDebugInformation Read(MethodDefinition method)
		{
			MethodDebugInformation methodDebugInformation = new MethodDebugInformation(method);
			this.ReadSequencePoints(methodDebugInformation);
			this.ReadScope(methodDebugInformation);
			this.ReadStateMachineKickOffMethod(methodDebugInformation);
			this.ReadCustomDebugInformations(methodDebugInformation);
			return methodDebugInformation;
		}

		// Token: 0x060012D6 RID: 4822 RVA: 0x0003CCFD File Offset: 0x0003AEFD
		private void ReadSequencePoints(MethodDebugInformation method_info)
		{
			method_info.sequence_points = this.debug_reader.ReadSequencePoints(method_info.method);
		}

		// Token: 0x060012D7 RID: 4823 RVA: 0x0003CD16 File Offset: 0x0003AF16
		private void ReadScope(MethodDebugInformation method_info)
		{
			method_info.scope = this.debug_reader.ReadScope(method_info.method);
		}

		// Token: 0x060012D8 RID: 4824 RVA: 0x0003CD2F File Offset: 0x0003AF2F
		private void ReadStateMachineKickOffMethod(MethodDebugInformation method_info)
		{
			method_info.kickoff_method = this.debug_reader.ReadStateMachineKickoffMethod(method_info.method);
		}

		// Token: 0x060012D9 RID: 4825 RVA: 0x0003CD48 File Offset: 0x0003AF48
		private void ReadCustomDebugInformations(MethodDebugInformation info)
		{
			info.method.custom_infos = this.debug_reader.GetCustomDebugInformation(info.method);
		}

		// Token: 0x060012DA RID: 4826 RVA: 0x0003CD66 File Offset: 0x0003AF66
		public void Dispose()
		{
			if (this.IsEmbedded)
			{
				return;
			}
			this.image.Dispose();
		}

		// Token: 0x04000956 RID: 2390
		private readonly Image image;

		// Token: 0x04000957 RID: 2391
		private readonly ModuleDefinition module;

		// Token: 0x04000958 RID: 2392
		private readonly MetadataReader reader;

		// Token: 0x04000959 RID: 2393
		private readonly MetadataReader debug_reader;
	}
}
