using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security;
using System.Text;

namespace System.Diagnostics
{
	// Token: 0x02000A6C RID: 2668
	[MonoTODO("Serialized objects are not compatible with MS.NET")]
	[ComVisible(true)]
	[Serializable]
	[StructLayout(LayoutKind.Sequential)]
	public class StackFrame
	{
		// Token: 0x0600619E RID: 24990
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern bool get_frame_info(int skip, bool needFileInfo, out MethodBase method, out int iloffset, out int native_offset, out string file, out int line, out int column);

		// Token: 0x0600619F RID: 24991 RVA: 0x00140574 File Offset: 0x0013E774
		public StackFrame()
		{
			bool flag = StackFrame.get_frame_info(2, false, out this.methodBase, out this.ilOffset, out this.nativeOffset, out this.fileName, out this.lineNumber, out this.columnNumber);
		}

		// Token: 0x060061A0 RID: 24992 RVA: 0x001405C4 File Offset: 0x0013E7C4
		[MethodImpl(MethodImplOptions.NoInlining)]
		public StackFrame(bool fNeedFileInfo)
		{
			bool flag = StackFrame.get_frame_info(2, fNeedFileInfo, out this.methodBase, out this.ilOffset, out this.nativeOffset, out this.fileName, out this.lineNumber, out this.columnNumber);
		}

		// Token: 0x060061A1 RID: 24993 RVA: 0x00140614 File Offset: 0x0013E814
		[MethodImpl(MethodImplOptions.NoInlining)]
		public StackFrame(int skipFrames)
		{
			bool flag = StackFrame.get_frame_info(skipFrames + 2, false, out this.methodBase, out this.ilOffset, out this.nativeOffset, out this.fileName, out this.lineNumber, out this.columnNumber);
		}

		// Token: 0x060061A2 RID: 24994 RVA: 0x00140664 File Offset: 0x0013E864
		[MethodImpl(MethodImplOptions.NoInlining)]
		public StackFrame(int skipFrames, bool fNeedFileInfo)
		{
			bool flag = StackFrame.get_frame_info(skipFrames + 2, fNeedFileInfo, out this.methodBase, out this.ilOffset, out this.nativeOffset, out this.fileName, out this.lineNumber, out this.columnNumber);
		}

		// Token: 0x060061A3 RID: 24995 RVA: 0x001406B4 File Offset: 0x0013E8B4
		[MethodImpl(MethodImplOptions.NoInlining)]
		public StackFrame(string fileName, int lineNumber)
		{
			bool flag = StackFrame.get_frame_info(2, false, out this.methodBase, out this.ilOffset, out this.nativeOffset, out fileName, out lineNumber, out this.columnNumber);
			this.fileName = fileName;
			this.lineNumber = lineNumber;
			this.columnNumber = 0;
		}

		// Token: 0x060061A4 RID: 24996 RVA: 0x00140710 File Offset: 0x0013E910
		[MethodImpl(MethodImplOptions.NoInlining)]
		public StackFrame(string fileName, int lineNumber, int colNumber)
		{
			bool flag = StackFrame.get_frame_info(2, false, out this.methodBase, out this.ilOffset, out this.nativeOffset, out fileName, out lineNumber, out this.columnNumber);
			this.fileName = fileName;
			this.lineNumber = lineNumber;
			this.columnNumber = colNumber;
		}

		// Token: 0x060061A5 RID: 24997 RVA: 0x0014076A File Offset: 0x0013E96A
		public virtual int GetFileLineNumber()
		{
			return this.lineNumber;
		}

		// Token: 0x060061A6 RID: 24998 RVA: 0x00140772 File Offset: 0x0013E972
		public virtual int GetFileColumnNumber()
		{
			return this.columnNumber;
		}

		// Token: 0x060061A7 RID: 24999 RVA: 0x0014077A File Offset: 0x0013E97A
		public virtual string GetFileName()
		{
			return this.fileName;
		}

		// Token: 0x060061A8 RID: 25000 RVA: 0x00140784 File Offset: 0x0013E984
		internal string GetSecureFileName()
		{
			string text = "<filename unknown>";
			if (this.fileName == null)
			{
				return text;
			}
			try
			{
				text = this.GetFileName();
			}
			catch (SecurityException)
			{
			}
			return text;
		}

		// Token: 0x060061A9 RID: 25001 RVA: 0x001407C0 File Offset: 0x0013E9C0
		public virtual int GetILOffset()
		{
			return this.ilOffset;
		}

		// Token: 0x060061AA RID: 25002 RVA: 0x001407C8 File Offset: 0x0013E9C8
		public virtual MethodBase GetMethod()
		{
			return this.methodBase;
		}

		// Token: 0x060061AB RID: 25003 RVA: 0x001407D0 File Offset: 0x0013E9D0
		public virtual int GetNativeOffset()
		{
			return this.nativeOffset;
		}

		// Token: 0x060061AC RID: 25004 RVA: 0x001407D8 File Offset: 0x0013E9D8
		internal long GetMethodAddress()
		{
			return this.methodAddress;
		}

		// Token: 0x060061AD RID: 25005 RVA: 0x001407E0 File Offset: 0x0013E9E0
		internal uint GetMethodIndex()
		{
			return this.methodIndex;
		}

		// Token: 0x060061AE RID: 25006 RVA: 0x001407E8 File Offset: 0x0013E9E8
		internal string GetInternalMethodName()
		{
			return this.internalMethodName;
		}

		// Token: 0x060061AF RID: 25007 RVA: 0x001407F0 File Offset: 0x0013E9F0
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (this.methodBase == null)
			{
				stringBuilder.Append(Locale.GetText("<unknown method>"));
			}
			else
			{
				stringBuilder.Append(this.methodBase.Name);
			}
			stringBuilder.Append(Locale.GetText(" at "));
			if (this.ilOffset == -1)
			{
				stringBuilder.Append(Locale.GetText("<unknown offset>"));
			}
			else
			{
				stringBuilder.Append(Locale.GetText("offset "));
				stringBuilder.Append(this.ilOffset);
			}
			stringBuilder.Append(Locale.GetText(" in file:line:column "));
			stringBuilder.Append(this.GetSecureFileName());
			stringBuilder.AppendFormat(":{0}:{1}", this.lineNumber, this.columnNumber);
			return stringBuilder.ToString();
		}

		// Token: 0x040030C0 RID: 12480
		public const int OFFSET_UNKNOWN = -1;

		// Token: 0x040030C1 RID: 12481
		private int ilOffset = -1;

		// Token: 0x040030C2 RID: 12482
		private int nativeOffset = -1;

		// Token: 0x040030C3 RID: 12483
		private long methodAddress;

		// Token: 0x040030C4 RID: 12484
		private uint methodIndex;

		// Token: 0x040030C5 RID: 12485
		private MethodBase methodBase;

		// Token: 0x040030C6 RID: 12486
		private string fileName;

		// Token: 0x040030C7 RID: 12487
		private int lineNumber;

		// Token: 0x040030C8 RID: 12488
		private int columnNumber;

		// Token: 0x040030C9 RID: 12489
		private string internalMethodName;
	}
}
