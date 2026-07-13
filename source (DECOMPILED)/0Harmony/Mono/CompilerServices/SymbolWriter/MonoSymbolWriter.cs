using System;
using System.Collections.Generic;
using System.IO;

namespace Mono.CompilerServices.SymbolWriter
{
	// Token: 0x0200032A RID: 810
	internal class MonoSymbolWriter
	{
		// Token: 0x06001459 RID: 5209 RVA: 0x000419B0 File Offset: 0x0003FBB0
		public MonoSymbolWriter(string filename)
		{
			this.methods = new List<SourceMethodBuilder>();
			this.sources = new List<SourceFileEntry>();
			this.comp_units = new List<CompileUnitEntry>();
			this.file = new MonoSymbolFile();
			this.filename = filename + ".mdb";
		}

		// Token: 0x1700054B RID: 1355
		// (get) Token: 0x0600145A RID: 5210 RVA: 0x00041A0B File Offset: 0x0003FC0B
		public MonoSymbolFile SymbolFile
		{
			get
			{
				return this.file;
			}
		}

		// Token: 0x0600145B RID: 5211 RVA: 0x000193CD File Offset: 0x000175CD
		public void CloseNamespace()
		{
		}

		// Token: 0x0600145C RID: 5212 RVA: 0x00041A13 File Offset: 0x0003FC13
		public void DefineLocalVariable(int index, string name)
		{
			if (this.current_method == null)
			{
				return;
			}
			this.current_method.AddLocal(index, name);
		}

		// Token: 0x0600145D RID: 5213 RVA: 0x00041A2B File Offset: 0x0003FC2B
		public void DefineCapturedLocal(int scope_id, string name, string captured_name)
		{
			this.file.DefineCapturedVariable(scope_id, name, captured_name, CapturedVariable.CapturedKind.Local);
		}

		// Token: 0x0600145E RID: 5214 RVA: 0x00041A3C File Offset: 0x0003FC3C
		public void DefineCapturedParameter(int scope_id, string name, string captured_name)
		{
			this.file.DefineCapturedVariable(scope_id, name, captured_name, CapturedVariable.CapturedKind.Parameter);
		}

		// Token: 0x0600145F RID: 5215 RVA: 0x00041A4D File Offset: 0x0003FC4D
		public void DefineCapturedThis(int scope_id, string captured_name)
		{
			this.file.DefineCapturedVariable(scope_id, "this", captured_name, CapturedVariable.CapturedKind.This);
		}

		// Token: 0x06001460 RID: 5216 RVA: 0x00041A62 File Offset: 0x0003FC62
		public void DefineCapturedScope(int scope_id, int id, string captured_name)
		{
			this.file.DefineCapturedScope(scope_id, id, captured_name);
		}

		// Token: 0x06001461 RID: 5217 RVA: 0x00041A72 File Offset: 0x0003FC72
		public void DefineScopeVariable(int scope, int index)
		{
			if (this.current_method == null)
			{
				return;
			}
			this.current_method.AddScopeVariable(scope, index);
		}

		// Token: 0x06001462 RID: 5218 RVA: 0x00041A8A File Offset: 0x0003FC8A
		public void MarkSequencePoint(int offset, SourceFileEntry file, int line, int column, bool is_hidden)
		{
			if (this.current_method == null)
			{
				return;
			}
			this.current_method.MarkSequencePoint(offset, file, line, column, is_hidden);
		}

		// Token: 0x06001463 RID: 5219 RVA: 0x00041AA8 File Offset: 0x0003FCA8
		public SourceMethodBuilder OpenMethod(ICompileUnit file, int ns_id, IMethodDef method)
		{
			SourceMethodBuilder sourceMethodBuilder = new SourceMethodBuilder(file, ns_id, method);
			this.current_method_stack.Push(this.current_method);
			this.current_method = sourceMethodBuilder;
			this.methods.Add(this.current_method);
			return sourceMethodBuilder;
		}

		// Token: 0x06001464 RID: 5220 RVA: 0x00041AE8 File Offset: 0x0003FCE8
		public void CloseMethod()
		{
			this.current_method = this.current_method_stack.Pop();
		}

		// Token: 0x06001465 RID: 5221 RVA: 0x00041AFC File Offset: 0x0003FCFC
		public SourceFileEntry DefineDocument(string url)
		{
			SourceFileEntry sourceFileEntry = new SourceFileEntry(this.file, url);
			this.sources.Add(sourceFileEntry);
			return sourceFileEntry;
		}

		// Token: 0x06001466 RID: 5222 RVA: 0x00041B24 File Offset: 0x0003FD24
		public SourceFileEntry DefineDocument(string url, byte[] guid, byte[] checksum)
		{
			SourceFileEntry sourceFileEntry = new SourceFileEntry(this.file, url, guid, checksum);
			this.sources.Add(sourceFileEntry);
			return sourceFileEntry;
		}

		// Token: 0x06001467 RID: 5223 RVA: 0x00041B50 File Offset: 0x0003FD50
		public CompileUnitEntry DefineCompilationUnit(SourceFileEntry source)
		{
			CompileUnitEntry compileUnitEntry = new CompileUnitEntry(this.file, source);
			this.comp_units.Add(compileUnitEntry);
			return compileUnitEntry;
		}

		// Token: 0x06001468 RID: 5224 RVA: 0x00041B77 File Offset: 0x0003FD77
		public int DefineNamespace(string name, CompileUnitEntry unit, string[] using_clauses, int parent)
		{
			if (unit == null || using_clauses == null)
			{
				throw new NullReferenceException();
			}
			return unit.DefineNamespace(name, using_clauses, parent);
		}

		// Token: 0x06001469 RID: 5225 RVA: 0x00041B8F File Offset: 0x0003FD8F
		public int OpenScope(int start_offset)
		{
			if (this.current_method == null)
			{
				return 0;
			}
			this.current_method.StartBlock(CodeBlockEntry.Type.Lexical, start_offset);
			return 0;
		}

		// Token: 0x0600146A RID: 5226 RVA: 0x00041BA9 File Offset: 0x0003FDA9
		public void CloseScope(int end_offset)
		{
			if (this.current_method == null)
			{
				return;
			}
			this.current_method.EndBlock(end_offset);
		}

		// Token: 0x0600146B RID: 5227 RVA: 0x00041BC0 File Offset: 0x0003FDC0
		public void OpenCompilerGeneratedBlock(int start_offset)
		{
			if (this.current_method == null)
			{
				return;
			}
			this.current_method.StartBlock(CodeBlockEntry.Type.CompilerGenerated, start_offset);
		}

		// Token: 0x0600146C RID: 5228 RVA: 0x00041BA9 File Offset: 0x0003FDA9
		public void CloseCompilerGeneratedBlock(int end_offset)
		{
			if (this.current_method == null)
			{
				return;
			}
			this.current_method.EndBlock(end_offset);
		}

		// Token: 0x0600146D RID: 5229 RVA: 0x00041BD8 File Offset: 0x0003FDD8
		public void StartIteratorBody(int start_offset)
		{
			this.current_method.StartBlock(CodeBlockEntry.Type.IteratorBody, start_offset);
		}

		// Token: 0x0600146E RID: 5230 RVA: 0x00041BE7 File Offset: 0x0003FDE7
		public void EndIteratorBody(int end_offset)
		{
			this.current_method.EndBlock(end_offset);
		}

		// Token: 0x0600146F RID: 5231 RVA: 0x00041BF5 File Offset: 0x0003FDF5
		public void StartIteratorDispatcher(int start_offset)
		{
			this.current_method.StartBlock(CodeBlockEntry.Type.IteratorDispatcher, start_offset);
		}

		// Token: 0x06001470 RID: 5232 RVA: 0x00041BE7 File Offset: 0x0003FDE7
		public void EndIteratorDispatcher(int end_offset)
		{
			this.current_method.EndBlock(end_offset);
		}

		// Token: 0x06001471 RID: 5233 RVA: 0x00041C04 File Offset: 0x0003FE04
		public void DefineAnonymousScope(int id)
		{
			this.file.DefineAnonymousScope(id);
		}

		// Token: 0x06001472 RID: 5234 RVA: 0x00041C14 File Offset: 0x0003FE14
		public void WriteSymbolFile(Guid guid)
		{
			foreach (SourceMethodBuilder sourceMethodBuilder in this.methods)
			{
				sourceMethodBuilder.DefineMethod(this.file);
			}
			try
			{
				File.Delete(this.filename);
			}
			catch
			{
			}
			using (FileStream fileStream = new FileStream(this.filename, FileMode.Create, FileAccess.Write))
			{
				this.file.CreateSymbolFile(guid, fileStream);
			}
		}

		// Token: 0x04000A70 RID: 2672
		private List<SourceMethodBuilder> methods;

		// Token: 0x04000A71 RID: 2673
		private List<SourceFileEntry> sources;

		// Token: 0x04000A72 RID: 2674
		private List<CompileUnitEntry> comp_units;

		// Token: 0x04000A73 RID: 2675
		protected readonly MonoSymbolFile file;

		// Token: 0x04000A74 RID: 2676
		private string filename;

		// Token: 0x04000A75 RID: 2677
		private SourceMethodBuilder current_method;

		// Token: 0x04000A76 RID: 2678
		private Stack<SourceMethodBuilder> current_method_stack = new Stack<SourceMethodBuilder>();
	}
}
