using System;
using System.Collections.Generic;
using Mono.Cecil.Cil;
using Mono.Collections.Generic;
using Mono.CompilerServices.SymbolWriter;

namespace Mono.Cecil.Mdb
{
	// Token: 0x02000335 RID: 821
	internal sealed class MdbWriter : ISymbolWriter, IDisposable
	{
		// Token: 0x060014BA RID: 5306 RVA: 0x0004289D File Offset: 0x00040A9D
		public MdbWriter(ModuleDefinition module, string assembly)
		{
			this.module = module;
			this.writer = new MonoSymbolWriter(assembly);
			this.source_files = new Dictionary<string, MdbWriter.SourceFile>();
		}

		// Token: 0x060014BB RID: 5307 RVA: 0x000428C3 File Offset: 0x00040AC3
		public ISymbolReaderProvider GetReaderProvider()
		{
			return new MdbReaderProvider();
		}

		// Token: 0x060014BC RID: 5308 RVA: 0x000428CC File Offset: 0x00040ACC
		private MdbWriter.SourceFile GetSourceFile(Document document)
		{
			string url = document.Url;
			MdbWriter.SourceFile sourceFile;
			if (this.source_files.TryGetValue(url, out sourceFile))
			{
				return sourceFile;
			}
			SourceFileEntry sourceFileEntry = this.writer.DefineDocument(url, null, (document.Hash != null && document.Hash.Length == 16) ? document.Hash : null);
			sourceFile = new MdbWriter.SourceFile(this.writer.DefineCompilationUnit(sourceFileEntry), sourceFileEntry);
			this.source_files.Add(url, sourceFile);
			return sourceFile;
		}

		// Token: 0x060014BD RID: 5309 RVA: 0x00042940 File Offset: 0x00040B40
		private void Populate(Collection<SequencePoint> sequencePoints, int[] offsets, int[] startRows, int[] endRows, int[] startCols, int[] endCols, out MdbWriter.SourceFile file)
		{
			MdbWriter.SourceFile sourceFile = null;
			for (int i = 0; i < sequencePoints.Count; i++)
			{
				SequencePoint sequencePoint = sequencePoints[i];
				offsets[i] = sequencePoint.Offset;
				if (sourceFile == null)
				{
					sourceFile = this.GetSourceFile(sequencePoint.Document);
				}
				startRows[i] = sequencePoint.StartLine;
				endRows[i] = sequencePoint.EndLine;
				startCols[i] = sequencePoint.StartColumn;
				endCols[i] = sequencePoint.EndColumn;
			}
			file = sourceFile;
		}

		// Token: 0x060014BE RID: 5310 RVA: 0x000429AC File Offset: 0x00040BAC
		public void Write(MethodDebugInformation info)
		{
			MdbWriter.SourceMethod sourceMethod = new MdbWriter.SourceMethod(info.method);
			Collection<SequencePoint> sequencePoints = info.SequencePoints;
			int count = sequencePoints.Count;
			if (count == 0)
			{
				return;
			}
			int[] array = new int[count];
			int[] array2 = new int[count];
			int[] array3 = new int[count];
			int[] array4 = new int[count];
			int[] array5 = new int[count];
			MdbWriter.SourceFile sourceFile;
			this.Populate(sequencePoints, array, array2, array3, array4, array5, out sourceFile);
			SourceMethodBuilder sourceMethodBuilder = this.writer.OpenMethod(sourceFile.CompilationUnit, 0, sourceMethod);
			for (int i = 0; i < count; i++)
			{
				sourceMethodBuilder.MarkSequencePoint(array[i], sourceFile.CompilationUnit.SourceFile, array2[i], array4[i], array3[i], array5[i], false);
			}
			if (info.scope != null)
			{
				this.WriteRootScope(info.scope, info);
			}
			this.writer.CloseMethod();
		}

		// Token: 0x060014BF RID: 5311 RVA: 0x00042A82 File Offset: 0x00040C82
		private void WriteRootScope(ScopeDebugInformation scope, MethodDebugInformation info)
		{
			this.WriteScopeVariables(scope);
			if (scope.HasScopes)
			{
				this.WriteScopes(scope.Scopes, info);
			}
		}

		// Token: 0x060014C0 RID: 5312 RVA: 0x00042AA0 File Offset: 0x00040CA0
		private void WriteScope(ScopeDebugInformation scope, MethodDebugInformation info)
		{
			this.writer.OpenScope(scope.Start.Offset);
			this.WriteScopeVariables(scope);
			if (scope.HasScopes)
			{
				this.WriteScopes(scope.Scopes, info);
			}
			this.writer.CloseScope(scope.End.IsEndOfMethod ? info.code_size : scope.End.Offset);
		}

		// Token: 0x060014C1 RID: 5313 RVA: 0x00042B14 File Offset: 0x00040D14
		private void WriteScopes(Collection<ScopeDebugInformation> scopes, MethodDebugInformation info)
		{
			for (int i = 0; i < scopes.Count; i++)
			{
				this.WriteScope(scopes[i], info);
			}
		}

		// Token: 0x060014C2 RID: 5314 RVA: 0x00042B40 File Offset: 0x00040D40
		private void WriteScopeVariables(ScopeDebugInformation scope)
		{
			if (!scope.HasVariables)
			{
				return;
			}
			foreach (VariableDebugInformation variableDebugInformation in scope.variables)
			{
				if (!string.IsNullOrEmpty(variableDebugInformation.Name))
				{
					this.writer.DefineLocalVariable(variableDebugInformation.Index, variableDebugInformation.Name);
				}
			}
		}

		// Token: 0x060014C3 RID: 5315 RVA: 0x00042BBC File Offset: 0x00040DBC
		public ImageDebugHeader GetDebugHeader()
		{
			return new ImageDebugHeader();
		}

		// Token: 0x060014C4 RID: 5316 RVA: 0x000193CD File Offset: 0x000175CD
		public void Write()
		{
		}

		// Token: 0x060014C5 RID: 5317 RVA: 0x00042BC3 File Offset: 0x00040DC3
		public void Dispose()
		{
			this.writer.WriteSymbolFile(this.module.Mvid);
		}

		// Token: 0x04000A93 RID: 2707
		private readonly ModuleDefinition module;

		// Token: 0x04000A94 RID: 2708
		private readonly MonoSymbolWriter writer;

		// Token: 0x04000A95 RID: 2709
		private readonly Dictionary<string, MdbWriter.SourceFile> source_files;

		// Token: 0x02000336 RID: 822
		private class SourceFile : ISourceFile
		{
			// Token: 0x17000556 RID: 1366
			// (get) Token: 0x060014C6 RID: 5318 RVA: 0x00042BDB File Offset: 0x00040DDB
			public SourceFileEntry Entry
			{
				get
				{
					return this.entry;
				}
			}

			// Token: 0x17000557 RID: 1367
			// (get) Token: 0x060014C7 RID: 5319 RVA: 0x00042BE3 File Offset: 0x00040DE3
			public CompileUnitEntry CompilationUnit
			{
				get
				{
					return this.compilation_unit;
				}
			}

			// Token: 0x060014C8 RID: 5320 RVA: 0x00042BEB File Offset: 0x00040DEB
			public SourceFile(CompileUnitEntry comp_unit, SourceFileEntry entry)
			{
				this.compilation_unit = comp_unit;
				this.entry = entry;
			}

			// Token: 0x04000A96 RID: 2710
			private readonly CompileUnitEntry compilation_unit;

			// Token: 0x04000A97 RID: 2711
			private readonly SourceFileEntry entry;
		}

		// Token: 0x02000337 RID: 823
		private class SourceMethod : IMethodDef
		{
			// Token: 0x17000558 RID: 1368
			// (get) Token: 0x060014C9 RID: 5321 RVA: 0x00042C01 File Offset: 0x00040E01
			public string Name
			{
				get
				{
					return this.method.Name;
				}
			}

			// Token: 0x17000559 RID: 1369
			// (get) Token: 0x060014CA RID: 5322 RVA: 0x00042C10 File Offset: 0x00040E10
			public int Token
			{
				get
				{
					return this.method.MetadataToken.ToInt32();
				}
			}

			// Token: 0x060014CB RID: 5323 RVA: 0x00042C30 File Offset: 0x00040E30
			public SourceMethod(MethodDefinition method)
			{
				this.method = method;
			}

			// Token: 0x04000A98 RID: 2712
			private readonly MethodDefinition method;
		}
	}
}
