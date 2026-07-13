using System;
using System.Collections;
using System.Diagnostics.SymbolStore;
using System.Reflection;
using System.Text;

namespace Mono.CompilerServices.SymbolWriter
{
	// Token: 0x0200032C RID: 812
	internal class SymbolWriterImpl : ISymbolWriter
	{
		// Token: 0x06001483 RID: 5251 RVA: 0x0004205C File Offset: 0x0004025C
		public SymbolWriterImpl(Guid guid)
		{
			this.guid = guid;
		}

		// Token: 0x06001484 RID: 5252 RVA: 0x00042081 File Offset: 0x00040281
		public void Close()
		{
			this.msw.WriteSymbolFile(this.guid);
		}

		// Token: 0x06001485 RID: 5253 RVA: 0x00042094 File Offset: 0x00040294
		public void CloseMethod()
		{
			if (this.methodOpened)
			{
				this.methodOpened = false;
				this.nextLocalIndex = 0;
				this.msw.CloseMethod();
			}
		}

		// Token: 0x06001486 RID: 5254 RVA: 0x000420B7 File Offset: 0x000402B7
		public void CloseNamespace()
		{
			this.namespaceStack.Pop();
			this.msw.CloseNamespace();
		}

		// Token: 0x06001487 RID: 5255 RVA: 0x000420D0 File Offset: 0x000402D0
		public void CloseScope(int endOffset)
		{
			this.msw.CloseScope(endOffset);
		}

		// Token: 0x06001488 RID: 5256 RVA: 0x000420E0 File Offset: 0x000402E0
		public ISymbolDocumentWriter DefineDocument(string url, Guid language, Guid languageVendor, Guid documentType)
		{
			SymbolDocumentWriterImpl symbolDocumentWriterImpl = (SymbolDocumentWriterImpl)this.documents[url];
			if (symbolDocumentWriterImpl == null)
			{
				SourceFileEntry sourceFileEntry = this.msw.DefineDocument(url);
				symbolDocumentWriterImpl = new SymbolDocumentWriterImpl(this.msw.DefineCompilationUnit(sourceFileEntry));
				this.documents[url] = symbolDocumentWriterImpl;
			}
			return symbolDocumentWriterImpl;
		}

		// Token: 0x06001489 RID: 5257 RVA: 0x000193CD File Offset: 0x000175CD
		public void DefineField(SymbolToken parent, string name, FieldAttributes attributes, byte[] signature, SymAddressKind addrKind, int addr1, int addr2, int addr3)
		{
		}

		// Token: 0x0600148A RID: 5258 RVA: 0x000193CD File Offset: 0x000175CD
		public void DefineGlobalVariable(string name, FieldAttributes attributes, byte[] signature, SymAddressKind addrKind, int addr1, int addr2, int addr3)
		{
		}

		// Token: 0x0600148B RID: 5259 RVA: 0x00042130 File Offset: 0x00040330
		public void DefineLocalVariable(string name, FieldAttributes attributes, byte[] signature, SymAddressKind addrKind, int addr1, int addr2, int addr3, int startOffset, int endOffset)
		{
			MonoSymbolWriter monoSymbolWriter = this.msw;
			int num = this.nextLocalIndex;
			this.nextLocalIndex = num + 1;
			monoSymbolWriter.DefineLocalVariable(num, name);
		}

		// Token: 0x0600148C RID: 5260 RVA: 0x000193CD File Offset: 0x000175CD
		public void DefineParameter(string name, ParameterAttributes attributes, int sequence, SymAddressKind addrKind, int addr1, int addr2, int addr3)
		{
		}

		// Token: 0x0600148D RID: 5261 RVA: 0x0004215C File Offset: 0x0004035C
		public void DefineSequencePoints(ISymbolDocumentWriter document, int[] offsets, int[] lines, int[] columns, int[] endLines, int[] endColumns)
		{
			SymbolDocumentWriterImpl symbolDocumentWriterImpl = (SymbolDocumentWriterImpl)document;
			SourceFileEntry sourceFileEntry = ((symbolDocumentWriterImpl != null) ? symbolDocumentWriterImpl.Entry.SourceFile : null);
			for (int i = 0; i < offsets.Length; i++)
			{
				if (i <= 0 || offsets[i] != offsets[i - 1] || lines[i] != lines[i - 1] || columns[i] != columns[i - 1])
				{
					this.msw.MarkSequencePoint(offsets[i], sourceFileEntry, lines[i], columns[i], false);
				}
			}
		}

		// Token: 0x0600148E RID: 5262 RVA: 0x000421CB File Offset: 0x000403CB
		public void Initialize(IntPtr emitter, string filename, bool fFullBuild)
		{
			this.msw = new MonoSymbolWriter(filename);
		}

		// Token: 0x0600148F RID: 5263 RVA: 0x000421D9 File Offset: 0x000403D9
		public void OpenMethod(SymbolToken method)
		{
			this.currentToken = method.GetToken();
		}

		// Token: 0x06001490 RID: 5264 RVA: 0x000421E8 File Offset: 0x000403E8
		public void OpenNamespace(string name)
		{
			NamespaceInfo namespaceInfo = new NamespaceInfo();
			namespaceInfo.NamespaceID = -1;
			namespaceInfo.Name = name;
			this.namespaceStack.Push(namespaceInfo);
		}

		// Token: 0x06001491 RID: 5265 RVA: 0x00042215 File Offset: 0x00040415
		public int OpenScope(int startOffset)
		{
			return this.msw.OpenScope(startOffset);
		}

		// Token: 0x06001492 RID: 5266 RVA: 0x00042224 File Offset: 0x00040424
		public void SetMethodSourceRange(ISymbolDocumentWriter startDoc, int startLine, int startColumn, ISymbolDocumentWriter endDoc, int endLine, int endColumn)
		{
			int currentNamespace = this.GetCurrentNamespace(startDoc);
			SourceMethodImpl sourceMethodImpl = new SourceMethodImpl(this.methodName, this.currentToken, currentNamespace);
			this.msw.OpenMethod(((ICompileUnit)startDoc).Entry, currentNamespace, sourceMethodImpl);
			this.methodOpened = true;
		}

		// Token: 0x06001493 RID: 5267 RVA: 0x000193CD File Offset: 0x000175CD
		public void SetScopeRange(int scopeID, int startOffset, int endOffset)
		{
		}

		// Token: 0x06001494 RID: 5268 RVA: 0x0004226C File Offset: 0x0004046C
		public void SetSymAttribute(SymbolToken parent, string name, byte[] data)
		{
			if (name == "__name")
			{
				this.methodName = Encoding.UTF8.GetString(data);
			}
		}

		// Token: 0x06001495 RID: 5269 RVA: 0x000193CD File Offset: 0x000175CD
		public void SetUnderlyingWriter(IntPtr underlyingWriter)
		{
		}

		// Token: 0x06001496 RID: 5270 RVA: 0x000193CD File Offset: 0x000175CD
		public void SetUserEntryPoint(SymbolToken entryMethod)
		{
		}

		// Token: 0x06001497 RID: 5271 RVA: 0x0004228C File Offset: 0x0004048C
		public void UsingNamespace(string fullName)
		{
			if (this.namespaceStack.Count == 0)
			{
				this.OpenNamespace("");
			}
			NamespaceInfo namespaceInfo = (NamespaceInfo)this.namespaceStack.Peek();
			if (namespaceInfo.NamespaceID != -1)
			{
				NamespaceInfo namespaceInfo2 = namespaceInfo;
				this.CloseNamespace();
				this.OpenNamespace(namespaceInfo2.Name);
				namespaceInfo = (NamespaceInfo)this.namespaceStack.Peek();
				namespaceInfo.UsingClauses = namespaceInfo2.UsingClauses;
			}
			namespaceInfo.UsingClauses.Add(fullName);
		}

		// Token: 0x06001498 RID: 5272 RVA: 0x0004230C File Offset: 0x0004050C
		private int GetCurrentNamespace(ISymbolDocumentWriter doc)
		{
			if (this.namespaceStack.Count == 0)
			{
				this.OpenNamespace("");
			}
			NamespaceInfo namespaceInfo = (NamespaceInfo)this.namespaceStack.Peek();
			if (namespaceInfo.NamespaceID == -1)
			{
				string[] array = (string[])namespaceInfo.UsingClauses.ToArray(typeof(string));
				int num = 0;
				if (this.namespaceStack.Count > 1)
				{
					this.namespaceStack.Pop();
					num = ((NamespaceInfo)this.namespaceStack.Peek()).NamespaceID;
					this.namespaceStack.Push(namespaceInfo);
				}
				namespaceInfo.NamespaceID = this.msw.DefineNamespace(namespaceInfo.Name, ((ICompileUnit)doc).Entry, array, num);
			}
			return namespaceInfo.NamespaceID;
		}

		// Token: 0x04000A7F RID: 2687
		private MonoSymbolWriter msw;

		// Token: 0x04000A80 RID: 2688
		private int nextLocalIndex;

		// Token: 0x04000A81 RID: 2689
		private int currentToken;

		// Token: 0x04000A82 RID: 2690
		private string methodName;

		// Token: 0x04000A83 RID: 2691
		private Stack namespaceStack = new Stack();

		// Token: 0x04000A84 RID: 2692
		private bool methodOpened;

		// Token: 0x04000A85 RID: 2693
		private Hashtable documents = new Hashtable();

		// Token: 0x04000A86 RID: 2694
		private Guid guid;
	}
}
