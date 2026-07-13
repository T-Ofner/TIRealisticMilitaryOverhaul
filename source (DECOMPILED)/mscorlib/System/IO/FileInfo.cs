using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security;
using System.Security.AccessControl;
using System.Text;

namespace System.IO
{
	// Token: 0x02000392 RID: 914
	[ComVisible(true)]
	[Serializable]
	public sealed class FileInfo : FileSystemInfo
	{
		// Token: 0x06002A89 RID: 10889 RVA: 0x0009837A File Offset: 0x0009657A
		[SecuritySafeCritical]
		public FileInfo(string fileName)
		{
			if (fileName == null)
			{
				throw new ArgumentNullException("fileName");
			}
			this.Init(fileName, true);
		}

		// Token: 0x06002A8A RID: 10890 RVA: 0x00098398 File Offset: 0x00096598
		[SecurityCritical]
		private void Init(string fileName, bool checkHost)
		{
			this.OriginalPath = fileName;
			string fullPathInternal = Path.GetFullPathInternal(fileName);
			this._name = Path.GetFileName(fileName);
			this.FullPath = fullPathInternal;
			base.DisplayPath = this.GetDisplayPath(fileName);
		}

		// Token: 0x06002A8B RID: 10891 RVA: 0x0000213D File Offset: 0x0000033D
		private string GetDisplayPath(string originalPath)
		{
			return originalPath;
		}

		// Token: 0x06002A8C RID: 10892 RVA: 0x000983D3 File Offset: 0x000965D3
		[SecurityCritical]
		private FileInfo(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			this._name = Path.GetFileName(this.OriginalPath);
			base.DisplayPath = this.GetDisplayPath(this.OriginalPath);
		}

		// Token: 0x06002A8D RID: 10893 RVA: 0x00098400 File Offset: 0x00096600
		internal FileInfo(string fullPath, bool ignoreThis)
		{
			this._name = Path.GetFileName(fullPath);
			this.OriginalPath = this._name;
			this.FullPath = fullPath;
			base.DisplayPath = this._name;
		}

		// Token: 0x170006B8 RID: 1720
		// (get) Token: 0x06002A8E RID: 10894 RVA: 0x00098433 File Offset: 0x00096633
		public override string Name
		{
			get
			{
				return this._name;
			}
		}

		// Token: 0x170006B9 RID: 1721
		// (get) Token: 0x06002A8F RID: 10895 RVA: 0x0009843C File Offset: 0x0009663C
		public long Length
		{
			[SecuritySafeCritical]
			get
			{
				if (this._dataInitialised == -1)
				{
					base.Refresh();
				}
				if (this._dataInitialised != 0)
				{
					__Error.WinIOError(this._dataInitialised, base.DisplayPath);
				}
				if ((this._data.fileAttributes & FileAttributes.Directory) != (FileAttributes)0)
				{
					__Error.WinIOError(2, base.DisplayPath);
				}
				return this._data.Length;
			}
		}

		// Token: 0x170006BA RID: 1722
		// (get) Token: 0x06002A90 RID: 10896 RVA: 0x00098498 File Offset: 0x00096698
		public string DirectoryName
		{
			[SecuritySafeCritical]
			get
			{
				return Path.GetDirectoryName(this.FullPath);
			}
		}

		// Token: 0x170006BB RID: 1723
		// (get) Token: 0x06002A91 RID: 10897 RVA: 0x000984A8 File Offset: 0x000966A8
		public DirectoryInfo Directory
		{
			get
			{
				string directoryName = this.DirectoryName;
				if (directoryName == null)
				{
					return null;
				}
				return new DirectoryInfo(directoryName);
			}
		}

		// Token: 0x170006BC RID: 1724
		// (get) Token: 0x06002A92 RID: 10898 RVA: 0x000984C7 File Offset: 0x000966C7
		// (set) Token: 0x06002A93 RID: 10899 RVA: 0x000984D4 File Offset: 0x000966D4
		public bool IsReadOnly
		{
			get
			{
				return (base.Attributes & FileAttributes.ReadOnly) > (FileAttributes)0;
			}
			set
			{
				if (value)
				{
					base.Attributes |= FileAttributes.ReadOnly;
					return;
				}
				base.Attributes &= ~FileAttributes.ReadOnly;
			}
		}

		// Token: 0x06002A94 RID: 10900 RVA: 0x000984F7 File Offset: 0x000966F7
		public FileSecurity GetAccessControl()
		{
			return File.GetAccessControl(this.FullPath, AccessControlSections.Access | AccessControlSections.Owner | AccessControlSections.Group);
		}

		// Token: 0x06002A95 RID: 10901 RVA: 0x00098506 File Offset: 0x00096706
		public FileSecurity GetAccessControl(AccessControlSections includeSections)
		{
			return File.GetAccessControl(this.FullPath, includeSections);
		}

		// Token: 0x06002A96 RID: 10902 RVA: 0x00098514 File Offset: 0x00096714
		public void SetAccessControl(FileSecurity fileSecurity)
		{
			File.SetAccessControl(this.FullPath, fileSecurity);
		}

		// Token: 0x06002A97 RID: 10903 RVA: 0x00098522 File Offset: 0x00096722
		[SecuritySafeCritical]
		public StreamReader OpenText()
		{
			return new StreamReader(this.FullPath, Encoding.UTF8, true, StreamReader.DefaultBufferSize, false);
		}

		// Token: 0x06002A98 RID: 10904 RVA: 0x0009853B File Offset: 0x0009673B
		public StreamWriter CreateText()
		{
			return new StreamWriter(this.FullPath, false);
		}

		// Token: 0x06002A99 RID: 10905 RVA: 0x00098549 File Offset: 0x00096749
		public StreamWriter AppendText()
		{
			return new StreamWriter(this.FullPath, true);
		}

		// Token: 0x06002A9A RID: 10906 RVA: 0x00098558 File Offset: 0x00096758
		public FileInfo CopyTo(string destFileName)
		{
			if (destFileName == null)
			{
				throw new ArgumentNullException("destFileName", Environment.GetResourceString("File name cannot be null."));
			}
			if (destFileName.Length == 0)
			{
				throw new ArgumentException(Environment.GetResourceString("Empty file name is not legal."), "destFileName");
			}
			destFileName = File.InternalCopy(this.FullPath, destFileName, false, true);
			return new FileInfo(destFileName, false);
		}

		// Token: 0x06002A9B RID: 10907 RVA: 0x000985B4 File Offset: 0x000967B4
		public FileInfo CopyTo(string destFileName, bool overwrite)
		{
			if (destFileName == null)
			{
				throw new ArgumentNullException("destFileName", Environment.GetResourceString("File name cannot be null."));
			}
			if (destFileName.Length == 0)
			{
				throw new ArgumentException(Environment.GetResourceString("Empty file name is not legal."), "destFileName");
			}
			destFileName = File.InternalCopy(this.FullPath, destFileName, overwrite, true);
			return new FileInfo(destFileName, false);
		}

		// Token: 0x06002A9C RID: 10908 RVA: 0x0009860D File Offset: 0x0009680D
		public FileStream Create()
		{
			return File.Create(this.FullPath);
		}

		// Token: 0x06002A9D RID: 10909 RVA: 0x0009861C File Offset: 0x0009681C
		[SecuritySafeCritical]
		public override void Delete()
		{
			MonoIOError monoIOError;
			if (MonoIO.ExistsDirectory(this.FullPath, out monoIOError))
			{
				__Error.WinIOError(5, base.DisplayPath);
			}
			if (!MonoIO.DeleteFile(this.FullPath, out monoIOError))
			{
				int num = (int)monoIOError;
				if (num == 2)
				{
					return;
				}
				__Error.WinIOError(num, base.DisplayPath);
			}
		}

		// Token: 0x06002A9E RID: 10910 RVA: 0x00098666 File Offset: 0x00096866
		[ComVisible(false)]
		public void Decrypt()
		{
			File.Decrypt(this.FullPath);
		}

		// Token: 0x06002A9F RID: 10911 RVA: 0x00098673 File Offset: 0x00096873
		[ComVisible(false)]
		public void Encrypt()
		{
			File.Encrypt(this.FullPath);
		}

		// Token: 0x170006BD RID: 1725
		// (get) Token: 0x06002AA0 RID: 10912 RVA: 0x00098680 File Offset: 0x00096880
		public override bool Exists
		{
			[SecuritySafeCritical]
			get
			{
				bool flag;
				try
				{
					if (this._dataInitialised == -1)
					{
						base.Refresh();
					}
					if (this._dataInitialised != 0)
					{
						flag = false;
					}
					else
					{
						flag = (this._data.fileAttributes & FileAttributes.Directory) == (FileAttributes)0;
					}
				}
				catch
				{
					flag = false;
				}
				return flag;
			}
		}

		// Token: 0x06002AA1 RID: 10913 RVA: 0x000986D4 File Offset: 0x000968D4
		public FileStream Open(FileMode mode)
		{
			return this.Open(mode, FileAccess.ReadWrite, FileShare.None);
		}

		// Token: 0x06002AA2 RID: 10914 RVA: 0x000986DF File Offset: 0x000968DF
		public FileStream Open(FileMode mode, FileAccess access)
		{
			return this.Open(mode, access, FileShare.None);
		}

		// Token: 0x06002AA3 RID: 10915 RVA: 0x000986EA File Offset: 0x000968EA
		public FileStream Open(FileMode mode, FileAccess access, FileShare share)
		{
			return new FileStream(this.FullPath, mode, access, share);
		}

		// Token: 0x06002AA4 RID: 10916 RVA: 0x000986FA File Offset: 0x000968FA
		public FileStream OpenRead()
		{
			return new FileStream(this.FullPath, FileMode.Open, FileAccess.Read, FileShare.Read, 4096, false);
		}

		// Token: 0x06002AA5 RID: 10917 RVA: 0x00098710 File Offset: 0x00096910
		public FileStream OpenWrite()
		{
			return new FileStream(this.FullPath, FileMode.OpenOrCreate, FileAccess.Write, FileShare.None);
		}

		// Token: 0x06002AA6 RID: 10918 RVA: 0x00098720 File Offset: 0x00096920
		[SecuritySafeCritical]
		public void MoveTo(string destFileName)
		{
			if (destFileName == null)
			{
				throw new ArgumentNullException("destFileName");
			}
			if (destFileName.Length == 0)
			{
				throw new ArgumentException(Environment.GetResourceString("Empty file name is not legal."), "destFileName");
			}
			string fullPathInternal = Path.GetFullPathInternal(destFileName);
			MonoIOError monoIOError;
			if (!MonoIO.MoveFile(this.FullPath, fullPathInternal, out monoIOError))
			{
				__Error.WinIOError((int)monoIOError, string.Empty);
			}
			this.FullPath = fullPathInternal;
			this.OriginalPath = destFileName;
			this._name = Path.GetFileName(fullPathInternal);
			base.DisplayPath = this.GetDisplayPath(destFileName);
			this._dataInitialised = -1;
		}

		// Token: 0x06002AA7 RID: 10919 RVA: 0x000987A8 File Offset: 0x000969A8
		[ComVisible(false)]
		public FileInfo Replace(string destinationFileName, string destinationBackupFileName)
		{
			return this.Replace(destinationFileName, destinationBackupFileName, false);
		}

		// Token: 0x06002AA8 RID: 10920 RVA: 0x000987B3 File Offset: 0x000969B3
		[ComVisible(false)]
		public FileInfo Replace(string destinationFileName, string destinationBackupFileName, bool ignoreMetadataErrors)
		{
			File.Replace(this.FullPath, destinationFileName, destinationBackupFileName, ignoreMetadataErrors);
			return new FileInfo(destinationFileName);
		}

		// Token: 0x06002AA9 RID: 10921 RVA: 0x000987C9 File Offset: 0x000969C9
		public override string ToString()
		{
			return base.DisplayPath;
		}

		// Token: 0x04001684 RID: 5764
		private string _name;
	}
}
