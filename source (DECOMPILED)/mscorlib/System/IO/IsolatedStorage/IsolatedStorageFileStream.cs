using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.Win32.SafeHandles;

namespace System.IO.IsolatedStorage
{
	// Token: 0x020003EE RID: 1006
	[ComVisible(true)]
	public class IsolatedStorageFileStream : FileStream
	{
		// Token: 0x06002F63 RID: 12131 RVA: 0x000A9C48 File Offset: 0x000A7E48
		[ReflectionPermission(SecurityAction.Assert, TypeInformation = true)]
		private static string CreateIsolatedPath(IsolatedStorageFile isf, string path, FileMode mode)
		{
			if (path == null)
			{
				throw new ArgumentNullException("path");
			}
			if (!Enum.IsDefined(typeof(FileMode), mode))
			{
				throw new ArgumentException("mode");
			}
			if (isf == null)
			{
				isf = IsolatedStorageFile.GetStore(IsolatedStorageScope.User | IsolatedStorageScope.Domain | IsolatedStorageScope.Assembly, IsolatedStorageFile.GetDomainIdentityFromEvidence(AppDomain.CurrentDomain.Evidence), IsolatedStorageFile.GetAssemblyIdentityFromEvidence(new StackFrame(3).GetMethod().ReflectedType.Assembly.UnprotectedGetEvidence()));
			}
			if (isf.IsDisposed)
			{
				throw new ObjectDisposedException("IsolatedStorageFile");
			}
			if (isf.IsClosed)
			{
				throw new InvalidOperationException("Storage needs to be open for this operation.");
			}
			FileInfo fileInfo = new FileInfo(isf.Root);
			if (!fileInfo.Directory.Exists)
			{
				fileInfo.Directory.Create();
			}
			if (Path.IsPathRooted(path))
			{
				string pathRoot = Path.GetPathRoot(path);
				path = path.Remove(0, pathRoot.Length);
			}
			string text = Path.Combine(isf.Root, path);
			Path.GetFullPath(text);
			if (!Path.GetFullPath(text).StartsWith(isf.Root))
			{
				throw new IsolatedStorageException();
			}
			fileInfo = new FileInfo(text);
			if (!fileInfo.Directory.Exists)
			{
				throw new DirectoryNotFoundException(string.Format(Locale.GetText("Could not find a part of the path \"{0}\"."), path));
			}
			return text;
		}

		// Token: 0x06002F64 RID: 12132 RVA: 0x000A9D7C File Offset: 0x000A7F7C
		public IsolatedStorageFileStream(string path, FileMode mode)
			: this(path, mode, (mode == FileMode.Append) ? FileAccess.Write : FileAccess.ReadWrite, FileShare.Read, 4096, null)
		{
		}

		// Token: 0x06002F65 RID: 12133 RVA: 0x000A9D95 File Offset: 0x000A7F95
		public IsolatedStorageFileStream(string path, FileMode mode, FileAccess access)
			: this(path, mode, access, (access == FileAccess.Write) ? FileShare.None : FileShare.Read, 4096, null)
		{
		}

		// Token: 0x06002F66 RID: 12134 RVA: 0x000A9DAE File Offset: 0x000A7FAE
		public IsolatedStorageFileStream(string path, FileMode mode, FileAccess access, FileShare share)
			: this(path, mode, access, share, 4096, null)
		{
		}

		// Token: 0x06002F67 RID: 12135 RVA: 0x000A9DC1 File Offset: 0x000A7FC1
		public IsolatedStorageFileStream(string path, FileMode mode, FileAccess access, FileShare share, int bufferSize)
			: this(path, mode, access, share, bufferSize, null)
		{
		}

		// Token: 0x06002F68 RID: 12136 RVA: 0x000A9DD1 File Offset: 0x000A7FD1
		[FileIOPermission(SecurityAction.Assert, Unrestricted = true)]
		public IsolatedStorageFileStream(string path, FileMode mode, FileAccess access, FileShare share, int bufferSize, IsolatedStorageFile isf)
			: base(IsolatedStorageFileStream.CreateIsolatedPath(isf, path, mode), mode, access, share, bufferSize, false, true)
		{
		}

		// Token: 0x06002F69 RID: 12137 RVA: 0x000A9DEA File Offset: 0x000A7FEA
		public IsolatedStorageFileStream(string path, FileMode mode, FileAccess access, FileShare share, IsolatedStorageFile isf)
			: this(path, mode, access, share, 4096, isf)
		{
		}

		// Token: 0x06002F6A RID: 12138 RVA: 0x000A9DFE File Offset: 0x000A7FFE
		public IsolatedStorageFileStream(string path, FileMode mode, FileAccess access, IsolatedStorageFile isf)
			: this(path, mode, access, (access == FileAccess.Write) ? FileShare.None : FileShare.Read, 4096, isf)
		{
		}

		// Token: 0x06002F6B RID: 12139 RVA: 0x000A9E18 File Offset: 0x000A8018
		public IsolatedStorageFileStream(string path, FileMode mode, IsolatedStorageFile isf)
			: this(path, mode, (mode == FileMode.Append) ? FileAccess.Write : FileAccess.ReadWrite, FileShare.Read, 4096, isf)
		{
		}

		// Token: 0x1700076F RID: 1903
		// (get) Token: 0x06002F6C RID: 12140 RVA: 0x000A9E31 File Offset: 0x000A8031
		public override bool CanRead
		{
			get
			{
				return base.CanRead;
			}
		}

		// Token: 0x17000770 RID: 1904
		// (get) Token: 0x06002F6D RID: 12141 RVA: 0x000A9E39 File Offset: 0x000A8039
		public override bool CanSeek
		{
			get
			{
				return base.CanSeek;
			}
		}

		// Token: 0x17000771 RID: 1905
		// (get) Token: 0x06002F6E RID: 12142 RVA: 0x000A9E41 File Offset: 0x000A8041
		public override bool CanWrite
		{
			get
			{
				return base.CanWrite;
			}
		}

		// Token: 0x17000772 RID: 1906
		// (get) Token: 0x06002F6F RID: 12143 RVA: 0x000A9E49 File Offset: 0x000A8049
		public override SafeFileHandle SafeFileHandle
		{
			[SecurityPermission(SecurityAction.LinkDemand, UnmanagedCode = true)]
			get
			{
				throw new IsolatedStorageException(Locale.GetText("Information is restricted"));
			}
		}

		// Token: 0x17000773 RID: 1907
		// (get) Token: 0x06002F70 RID: 12144 RVA: 0x000A9E49 File Offset: 0x000A8049
		[Obsolete("Use SafeFileHandle - once available")]
		public override IntPtr Handle
		{
			[SecurityPermission(SecurityAction.LinkDemand, UnmanagedCode = true)]
			get
			{
				throw new IsolatedStorageException(Locale.GetText("Information is restricted"));
			}
		}

		// Token: 0x17000774 RID: 1908
		// (get) Token: 0x06002F71 RID: 12145 RVA: 0x000A9E5A File Offset: 0x000A805A
		public override bool IsAsync
		{
			get
			{
				return base.IsAsync;
			}
		}

		// Token: 0x17000775 RID: 1909
		// (get) Token: 0x06002F72 RID: 12146 RVA: 0x000A9E62 File Offset: 0x000A8062
		public override long Length
		{
			get
			{
				return base.Length;
			}
		}

		// Token: 0x17000776 RID: 1910
		// (get) Token: 0x06002F73 RID: 12147 RVA: 0x000A9E6A File Offset: 0x000A806A
		// (set) Token: 0x06002F74 RID: 12148 RVA: 0x000A9E72 File Offset: 0x000A8072
		public override long Position
		{
			get
			{
				return base.Position;
			}
			set
			{
				base.Position = value;
			}
		}

		// Token: 0x06002F75 RID: 12149 RVA: 0x000A9E7B File Offset: 0x000A807B
		public override IAsyncResult BeginRead(byte[] buffer, int offset, int numBytes, AsyncCallback userCallback, object stateObject)
		{
			return base.BeginRead(buffer, offset, numBytes, userCallback, stateObject);
		}

		// Token: 0x06002F76 RID: 12150 RVA: 0x000A9E8A File Offset: 0x000A808A
		public override IAsyncResult BeginWrite(byte[] buffer, int offset, int numBytes, AsyncCallback userCallback, object stateObject)
		{
			return base.BeginWrite(buffer, offset, numBytes, userCallback, stateObject);
		}

		// Token: 0x06002F77 RID: 12151 RVA: 0x000A9E99 File Offset: 0x000A8099
		public override int EndRead(IAsyncResult asyncResult)
		{
			return base.EndRead(asyncResult);
		}

		// Token: 0x06002F78 RID: 12152 RVA: 0x000A9EA2 File Offset: 0x000A80A2
		public override void EndWrite(IAsyncResult asyncResult)
		{
			base.EndWrite(asyncResult);
		}

		// Token: 0x06002F79 RID: 12153 RVA: 0x000A9EAB File Offset: 0x000A80AB
		public override void Flush()
		{
			base.Flush();
		}

		// Token: 0x06002F7A RID: 12154 RVA: 0x000A9EB3 File Offset: 0x000A80B3
		public override void Flush(bool flushToDisk)
		{
			base.Flush(flushToDisk);
		}

		// Token: 0x06002F7B RID: 12155 RVA: 0x000A9EBC File Offset: 0x000A80BC
		public override int Read(byte[] buffer, int offset, int count)
		{
			return base.Read(buffer, offset, count);
		}

		// Token: 0x06002F7C RID: 12156 RVA: 0x000A9EC7 File Offset: 0x000A80C7
		public override int ReadByte()
		{
			return base.ReadByte();
		}

		// Token: 0x06002F7D RID: 12157 RVA: 0x000A9ECF File Offset: 0x000A80CF
		public override long Seek(long offset, SeekOrigin origin)
		{
			return base.Seek(offset, origin);
		}

		// Token: 0x06002F7E RID: 12158 RVA: 0x000A9ED9 File Offset: 0x000A80D9
		public override void SetLength(long value)
		{
			base.SetLength(value);
		}

		// Token: 0x06002F7F RID: 12159 RVA: 0x000A9EE2 File Offset: 0x000A80E2
		public override void Write(byte[] buffer, int offset, int count)
		{
			base.Write(buffer, offset, count);
		}

		// Token: 0x06002F80 RID: 12160 RVA: 0x000A9EED File Offset: 0x000A80ED
		public override void WriteByte(byte value)
		{
			base.WriteByte(value);
		}

		// Token: 0x06002F81 RID: 12161 RVA: 0x000A9EF6 File Offset: 0x000A80F6
		protected override void Dispose(bool disposing)
		{
			base.Dispose(disposing);
		}
	}
}
