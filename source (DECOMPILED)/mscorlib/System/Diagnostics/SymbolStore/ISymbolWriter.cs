using System;
using System.Reflection;
using System.Runtime.InteropServices;

namespace System.Diagnostics.SymbolStore
{
	// Token: 0x02000A78 RID: 2680
	[ComVisible(true)]
	public interface ISymbolWriter
	{
		// Token: 0x060061FA RID: 25082
		void Close();

		// Token: 0x060061FB RID: 25083
		void CloseMethod();

		// Token: 0x060061FC RID: 25084
		void CloseNamespace();

		// Token: 0x060061FD RID: 25085
		void CloseScope(int endOffset);

		// Token: 0x060061FE RID: 25086
		ISymbolDocumentWriter DefineDocument(string url, Guid language, Guid languageVendor, Guid documentType);

		// Token: 0x060061FF RID: 25087
		void DefineField(SymbolToken parent, string name, FieldAttributes attributes, byte[] signature, SymAddressKind addrKind, int addr1, int addr2, int addr3);

		// Token: 0x06006200 RID: 25088
		void DefineGlobalVariable(string name, FieldAttributes attributes, byte[] signature, SymAddressKind addrKind, int addr1, int addr2, int addr3);

		// Token: 0x06006201 RID: 25089
		void DefineLocalVariable(string name, FieldAttributes attributes, byte[] signature, SymAddressKind addrKind, int addr1, int addr2, int addr3, int startOffset, int endOffset);

		// Token: 0x06006202 RID: 25090
		void DefineParameter(string name, ParameterAttributes attributes, int sequence, SymAddressKind addrKind, int addr1, int addr2, int addr3);

		// Token: 0x06006203 RID: 25091
		void DefineSequencePoints(ISymbolDocumentWriter document, int[] offsets, int[] lines, int[] columns, int[] endLines, int[] endColumns);

		// Token: 0x06006204 RID: 25092
		void Initialize(IntPtr emitter, string filename, bool fFullBuild);

		// Token: 0x06006205 RID: 25093
		void OpenMethod(SymbolToken method);

		// Token: 0x06006206 RID: 25094
		void OpenNamespace(string name);

		// Token: 0x06006207 RID: 25095
		int OpenScope(int startOffset);

		// Token: 0x06006208 RID: 25096
		void SetMethodSourceRange(ISymbolDocumentWriter startDoc, int startLine, int startColumn, ISymbolDocumentWriter endDoc, int endLine, int endColumn);

		// Token: 0x06006209 RID: 25097
		void SetScopeRange(int scopeID, int startOffset, int endOffset);

		// Token: 0x0600620A RID: 25098
		void SetSymAttribute(SymbolToken parent, string name, byte[] data);

		// Token: 0x0600620B RID: 25099
		void SetUnderlyingWriter(IntPtr underlyingWriter);

		// Token: 0x0600620C RID: 25100
		void SetUserEntryPoint(SymbolToken entryMethod);

		// Token: 0x0600620D RID: 25101
		void UsingNamespace(string fullName);
	}
}
