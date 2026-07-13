using System;
using System.Runtime.InteropServices;
using Mono.Cecil.Cil;
using Mono.Collections.Generic;

namespace Mono.Cecil.Pdb
{
	// Token: 0x0200034C RID: 844
	internal class SymWriter
	{
		// Token: 0x06001612 RID: 5650
		[DllImport("ole32.dll")]
		private static extern int CoCreateInstance([In] ref Guid rclsid, [MarshalAs(UnmanagedType.IUnknown)] [In] object pUnkOuter, [In] uint dwClsContext, [In] ref Guid riid, [MarshalAs(UnmanagedType.Interface)] out object ppv);

		// Token: 0x06001613 RID: 5651 RVA: 0x000446D8 File Offset: 0x000428D8
		public SymWriter()
		{
			object obj;
			SymWriter.CoCreateInstance(ref SymWriter.s_CorSymWriter_SxS_ClassID, null, 1U, ref SymWriter.s_symUnmangedWriterIID, out obj);
			this.writer = (ISymUnmanagedWriter2)obj;
			this.documents = new Collection<ISymUnmanagedDocumentWriter>();
		}

		// Token: 0x06001614 RID: 5652 RVA: 0x00044718 File Offset: 0x00042918
		public byte[] GetDebugInfo(out ImageDebugDirectory idd)
		{
			int num;
			this.writer.GetDebugInfo(out idd, 0, out num, null);
			byte[] array = new byte[num];
			this.writer.GetDebugInfo(out idd, num, out num, array);
			return array;
		}

		// Token: 0x06001615 RID: 5653 RVA: 0x00044750 File Offset: 0x00042950
		public void DefineLocalVariable2(string name, VariableAttributes attributes, int sigToken, int addr1, int addr2, int addr3, int startOffset, int endOffset)
		{
			this.writer.DefineLocalVariable2(name, (int)attributes, sigToken, 1, addr1, addr2, addr3, startOffset, endOffset);
		}

		// Token: 0x06001616 RID: 5654 RVA: 0x00044776 File Offset: 0x00042976
		public void DefineConstant2(string name, object value, int sigToken)
		{
			if (value == null)
			{
				this.writer.DefineConstant2(name, 0, sigToken);
				return;
			}
			this.writer.DefineConstant2(name, value, sigToken);
		}

		// Token: 0x06001617 RID: 5655 RVA: 0x000447A0 File Offset: 0x000429A0
		public void Close()
		{
			this.writer.Close();
			Marshal.ReleaseComObject(this.writer);
			foreach (ISymUnmanagedDocumentWriter symUnmanagedDocumentWriter in this.documents)
			{
				Marshal.ReleaseComObject(symUnmanagedDocumentWriter);
			}
		}

		// Token: 0x06001618 RID: 5656 RVA: 0x00044808 File Offset: 0x00042A08
		public void CloseMethod()
		{
			this.writer.CloseMethod();
		}

		// Token: 0x06001619 RID: 5657 RVA: 0x00044815 File Offset: 0x00042A15
		public void CloseNamespace()
		{
			this.writer.CloseNamespace();
		}

		// Token: 0x0600161A RID: 5658 RVA: 0x00044822 File Offset: 0x00042A22
		public void CloseScope(int endOffset)
		{
			this.writer.CloseScope(endOffset);
		}

		// Token: 0x0600161B RID: 5659 RVA: 0x00044830 File Offset: 0x00042A30
		public SymDocumentWriter DefineDocument(string url, Guid language, Guid languageVendor, Guid documentType)
		{
			ISymUnmanagedDocumentWriter symUnmanagedDocumentWriter;
			this.writer.DefineDocument(url, ref language, ref languageVendor, ref documentType, out symUnmanagedDocumentWriter);
			this.documents.Add(symUnmanagedDocumentWriter);
			return new SymDocumentWriter(symUnmanagedDocumentWriter);
		}

		// Token: 0x0600161C RID: 5660 RVA: 0x00044863 File Offset: 0x00042A63
		public void DefineSequencePoints(SymDocumentWriter document, int[] offsets, int[] lines, int[] columns, int[] endLines, int[] endColumns)
		{
			this.writer.DefineSequencePoints(document.Writer, offsets.Length, offsets, lines, columns, endLines, endColumns);
		}

		// Token: 0x0600161D RID: 5661 RVA: 0x00044881 File Offset: 0x00042A81
		public void Initialize(object emitter, string filename, bool fFullBuild)
		{
			this.writer.Initialize(emitter, filename, null, fFullBuild);
		}

		// Token: 0x0600161E RID: 5662 RVA: 0x00044892 File Offset: 0x00042A92
		public void SetUserEntryPoint(int methodToken)
		{
			this.writer.SetUserEntryPoint(methodToken);
		}

		// Token: 0x0600161F RID: 5663 RVA: 0x000448A0 File Offset: 0x00042AA0
		public void OpenMethod(int methodToken)
		{
			this.writer.OpenMethod(methodToken);
		}

		// Token: 0x06001620 RID: 5664 RVA: 0x000448AE File Offset: 0x00042AAE
		public void OpenNamespace(string name)
		{
			this.writer.OpenNamespace(name);
		}

		// Token: 0x06001621 RID: 5665 RVA: 0x000448BC File Offset: 0x00042ABC
		public int OpenScope(int startOffset)
		{
			int num;
			this.writer.OpenScope(startOffset, out num);
			return num;
		}

		// Token: 0x06001622 RID: 5666 RVA: 0x000448D8 File Offset: 0x00042AD8
		public void UsingNamespace(string fullName)
		{
			this.writer.UsingNamespace(fullName);
		}

		// Token: 0x06001623 RID: 5667 RVA: 0x000448E8 File Offset: 0x00042AE8
		public void DefineCustomMetadata(string name, byte[] metadata)
		{
			GCHandle gchandle = GCHandle.Alloc(metadata, GCHandleType.Pinned);
			this.writer.SetSymAttribute(0U, name, (uint)metadata.Length, gchandle.AddrOfPinnedObject());
			gchandle.Free();
		}

		// Token: 0x04000AC1 RID: 2753
		private static Guid s_symUnmangedWriterIID = new Guid("0b97726e-9e6d-4f05-9a26-424022093caa");

		// Token: 0x04000AC2 RID: 2754
		private static Guid s_CorSymWriter_SxS_ClassID = new Guid("108296c1-281e-11d3-bd22-0000f80849bd");

		// Token: 0x04000AC3 RID: 2755
		private readonly ISymUnmanagedWriter2 writer;

		// Token: 0x04000AC4 RID: 2756
		private readonly Collection<ISymUnmanagedDocumentWriter> documents;
	}
}
