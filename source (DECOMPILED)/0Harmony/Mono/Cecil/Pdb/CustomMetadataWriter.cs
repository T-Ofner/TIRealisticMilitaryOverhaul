using System;
using System.IO;
using System.Text;
using Mono.Cecil.Cil;
using Mono.Cecil.PE;
using Mono.Collections.Generic;

namespace Mono.Cecil.Pdb
{
	// Token: 0x02000342 RID: 834
	internal class CustomMetadataWriter : IDisposable
	{
		// Token: 0x060015F0 RID: 5616 RVA: 0x0004417C File Offset: 0x0004237C
		public CustomMetadataWriter(SymWriter sym_writer)
		{
			this.sym_writer = sym_writer;
			this.stream = new MemoryStream();
			this.writer = new BinaryStreamWriter(this.stream);
			this.writer.WriteByte(4);
			this.writer.WriteByte(0);
			this.writer.Align(4);
		}

		// Token: 0x060015F1 RID: 5617 RVA: 0x000441D8 File Offset: 0x000423D8
		public void WriteUsingInfo(ImportDebugInformation import_info)
		{
			this.Write(CustomMetadataType.UsingInfo, delegate
			{
				this.writer.WriteUInt16(1);
				this.writer.WriteUInt16((ushort)import_info.Targets.Count);
			});
		}

		// Token: 0x060015F2 RID: 5618 RVA: 0x0004420C File Offset: 0x0004240C
		public void WriteForwardInfo(MetadataToken import_parent)
		{
			this.Write(CustomMetadataType.ForwardInfo, delegate
			{
				this.writer.WriteUInt32(import_parent.ToUInt32());
			});
		}

		// Token: 0x060015F3 RID: 5619 RVA: 0x00044240 File Offset: 0x00042440
		public void WriteIteratorScopes(StateMachineScopeDebugInformation state_machine, MethodDebugInformation debug_info)
		{
			this.Write(CustomMetadataType.IteratorScopes, delegate
			{
				Collection<StateMachineScope> scopes = state_machine.Scopes;
				this.writer.WriteInt32(scopes.Count);
				foreach (StateMachineScope stateMachineScope in scopes)
				{
					int offset = stateMachineScope.Start.Offset;
					int num = (stateMachineScope.End.IsEndOfMethod ? debug_info.code_size : stateMachineScope.End.Offset);
					this.writer.WriteInt32(offset);
					this.writer.WriteInt32(num - 1);
				}
			});
		}

		// Token: 0x060015F4 RID: 5620 RVA: 0x0004427C File Offset: 0x0004247C
		public void WriteForwardIterator(TypeReference type)
		{
			this.Write(CustomMetadataType.ForwardIterator, delegate
			{
				this.writer.WriteBytes(Encoding.Unicode.GetBytes(type.Name));
			});
		}

		// Token: 0x060015F5 RID: 5621 RVA: 0x000442B0 File Offset: 0x000424B0
		private void Write(CustomMetadataType type, Action write)
		{
			this.count++;
			this.writer.WriteByte(4);
			this.writer.WriteByte((byte)type);
			this.writer.Align(4);
			int position = this.writer.Position;
			this.writer.WriteUInt32(0U);
			write();
			this.writer.Align(4);
			int position2 = this.writer.Position;
			int num = position2 - position + 4;
			this.writer.Position = position;
			this.writer.WriteInt32(num);
			this.writer.Position = position2;
		}

		// Token: 0x060015F6 RID: 5622 RVA: 0x00044350 File Offset: 0x00042550
		public void WriteCustomMetadata()
		{
			if (this.count == 0)
			{
				return;
			}
			this.writer.BaseStream.Position = 1L;
			this.writer.WriteByte((byte)this.count);
			this.writer.Flush();
			this.sym_writer.DefineCustomMetadata("MD2", this.stream.ToArray());
		}

		// Token: 0x060015F7 RID: 5623 RVA: 0x000443B0 File Offset: 0x000425B0
		public void Dispose()
		{
			this.stream.Dispose();
		}

		// Token: 0x04000AB2 RID: 2738
		private readonly SymWriter sym_writer;

		// Token: 0x04000AB3 RID: 2739
		private readonly MemoryStream stream;

		// Token: 0x04000AB4 RID: 2740
		private readonly BinaryStreamWriter writer;

		// Token: 0x04000AB5 RID: 2741
		private int count;

		// Token: 0x04000AB6 RID: 2742
		private const byte version = 4;
	}
}
