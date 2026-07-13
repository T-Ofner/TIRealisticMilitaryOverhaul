using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security;
using Microsoft.Win32;

namespace System.IO
{
	// Token: 0x0200039F RID: 927
	[ComVisible(true)]
	[Serializable]
	public abstract class FileSystemInfo : MarshalByRefObject, ISerializable
	{
		// Token: 0x06002AF5 RID: 10997 RVA: 0x00099756 File Offset: 0x00097956
		protected FileSystemInfo()
		{
		}

		// Token: 0x06002AF6 RID: 10998 RVA: 0x00099770 File Offset: 0x00097970
		protected FileSystemInfo(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			this.FullPath = Path.GetFullPathInternal(info.GetString("FullPath"));
			this.OriginalPath = info.GetString("OriginalPath");
			this._dataInitialised = -1;
		}

		// Token: 0x06002AF7 RID: 10999 RVA: 0x0002126B File Offset: 0x0001F46B
		[SecurityCritical]
		internal void InitializeFrom(Win32Native.WIN32_FIND_DATA findData)
		{
			throw new NotImplementedException();
		}

		// Token: 0x170006C9 RID: 1737
		// (get) Token: 0x06002AF8 RID: 11000 RVA: 0x000997D1 File Offset: 0x000979D1
		public virtual string FullName
		{
			[SecuritySafeCritical]
			get
			{
				return this.FullPath;
			}
		}

		// Token: 0x170006CA RID: 1738
		// (get) Token: 0x06002AF9 RID: 11001 RVA: 0x000997D1 File Offset: 0x000979D1
		internal virtual string UnsafeGetFullName
		{
			[SecurityCritical]
			get
			{
				return this.FullPath;
			}
		}

		// Token: 0x170006CB RID: 1739
		// (get) Token: 0x06002AFA RID: 11002 RVA: 0x000997DC File Offset: 0x000979DC
		public string Extension
		{
			get
			{
				int length = this.FullPath.Length;
				int num = length;
				while (--num >= 0)
				{
					char c = this.FullPath[num];
					if (c == '.')
					{
						return this.FullPath.Substring(num, length - num);
					}
					if (c == Path.DirectorySeparatorChar || c == Path.AltDirectorySeparatorChar || c == Path.VolumeSeparatorChar)
					{
						break;
					}
				}
				return string.Empty;
			}
		}

		// Token: 0x170006CC RID: 1740
		// (get) Token: 0x06002AFB RID: 11003
		public abstract string Name { get; }

		// Token: 0x170006CD RID: 1741
		// (get) Token: 0x06002AFC RID: 11004
		public abstract bool Exists { get; }

		// Token: 0x06002AFD RID: 11005
		public abstract void Delete();

		// Token: 0x170006CE RID: 1742
		// (get) Token: 0x06002AFE RID: 11006 RVA: 0x00099840 File Offset: 0x00097A40
		// (set) Token: 0x06002AFF RID: 11007 RVA: 0x0009985B File Offset: 0x00097A5B
		public DateTime CreationTime
		{
			get
			{
				return this.CreationTimeUtc.ToLocalTime();
			}
			set
			{
				this.CreationTimeUtc = value.ToUniversalTime();
			}
		}

		// Token: 0x170006CF RID: 1743
		// (get) Token: 0x06002B00 RID: 11008 RVA: 0x0009986A File Offset: 0x00097A6A
		// (set) Token: 0x06002B01 RID: 11009 RVA: 0x000998A4 File Offset: 0x00097AA4
		[ComVisible(false)]
		public DateTime CreationTimeUtc
		{
			[SecuritySafeCritical]
			get
			{
				if (this._dataInitialised == -1)
				{
					this.Refresh();
				}
				if (this._dataInitialised != 0)
				{
					__Error.WinIOError(this._dataInitialised, this.DisplayPath);
				}
				return DateTime.FromFileTimeUtc(this._data.CreationTime);
			}
			set
			{
				if (this is DirectoryInfo)
				{
					Directory.SetCreationTimeUtc(this.FullPath, value);
				}
				else
				{
					File.SetCreationTimeUtc(this.FullPath, value);
				}
				this._dataInitialised = -1;
			}
		}

		// Token: 0x170006D0 RID: 1744
		// (get) Token: 0x06002B02 RID: 11010 RVA: 0x000998D0 File Offset: 0x00097AD0
		// (set) Token: 0x06002B03 RID: 11011 RVA: 0x000998EB File Offset: 0x00097AEB
		public DateTime LastAccessTime
		{
			get
			{
				return this.LastAccessTimeUtc.ToLocalTime();
			}
			set
			{
				this.LastAccessTimeUtc = value.ToUniversalTime();
			}
		}

		// Token: 0x170006D1 RID: 1745
		// (get) Token: 0x06002B04 RID: 11012 RVA: 0x000998FA File Offset: 0x00097AFA
		// (set) Token: 0x06002B05 RID: 11013 RVA: 0x00099934 File Offset: 0x00097B34
		[ComVisible(false)]
		public DateTime LastAccessTimeUtc
		{
			[SecuritySafeCritical]
			get
			{
				if (this._dataInitialised == -1)
				{
					this.Refresh();
				}
				if (this._dataInitialised != 0)
				{
					__Error.WinIOError(this._dataInitialised, this.DisplayPath);
				}
				return DateTime.FromFileTimeUtc(this._data.LastAccessTime);
			}
			set
			{
				if (this is DirectoryInfo)
				{
					Directory.SetLastAccessTimeUtc(this.FullPath, value);
				}
				else
				{
					File.SetLastAccessTimeUtc(this.FullPath, value);
				}
				this._dataInitialised = -1;
			}
		}

		// Token: 0x170006D2 RID: 1746
		// (get) Token: 0x06002B06 RID: 11014 RVA: 0x00099960 File Offset: 0x00097B60
		// (set) Token: 0x06002B07 RID: 11015 RVA: 0x0009997B File Offset: 0x00097B7B
		public DateTime LastWriteTime
		{
			get
			{
				return this.LastWriteTimeUtc.ToLocalTime();
			}
			set
			{
				this.LastWriteTimeUtc = value.ToUniversalTime();
			}
		}

		// Token: 0x170006D3 RID: 1747
		// (get) Token: 0x06002B08 RID: 11016 RVA: 0x0009998A File Offset: 0x00097B8A
		// (set) Token: 0x06002B09 RID: 11017 RVA: 0x000999C4 File Offset: 0x00097BC4
		[ComVisible(false)]
		public DateTime LastWriteTimeUtc
		{
			[SecuritySafeCritical]
			get
			{
				if (this._dataInitialised == -1)
				{
					this.Refresh();
				}
				if (this._dataInitialised != 0)
				{
					__Error.WinIOError(this._dataInitialised, this.DisplayPath);
				}
				return DateTime.FromFileTimeUtc(this._data.LastWriteTime);
			}
			set
			{
				if (this is DirectoryInfo)
				{
					Directory.SetLastWriteTimeUtc(this.FullPath, value);
				}
				else
				{
					File.SetLastWriteTimeUtc(this.FullPath, value);
				}
				this._dataInitialised = -1;
			}
		}

		// Token: 0x06002B0A RID: 11018 RVA: 0x000999EF File Offset: 0x00097BEF
		[SecuritySafeCritical]
		public void Refresh()
		{
			this._dataInitialised = File.FillAttributeInfo(this.FullPath, ref this._data, false, false);
		}

		// Token: 0x170006D4 RID: 1748
		// (get) Token: 0x06002B0B RID: 11019 RVA: 0x00099A0A File Offset: 0x00097C0A
		// (set) Token: 0x06002B0C RID: 11020 RVA: 0x00099A40 File Offset: 0x00097C40
		public FileAttributes Attributes
		{
			[SecuritySafeCritical]
			get
			{
				if (this._dataInitialised == -1)
				{
					this.Refresh();
				}
				if (this._dataInitialised != 0)
				{
					__Error.WinIOError(this._dataInitialised, this.DisplayPath);
				}
				return this._data.fileAttributes;
			}
			[SecuritySafeCritical]
			set
			{
				MonoIOError monoIOError;
				if (!MonoIO.SetFileAttributes(this.FullPath, value, out monoIOError))
				{
					MonoIOError monoIOError2 = monoIOError;
					if (monoIOError2 == MonoIOError.ERROR_INVALID_PARAMETER)
					{
						throw new ArgumentException(Environment.GetResourceString("Invalid File or Directory attributes value."));
					}
					if (monoIOError2 == MonoIOError.ERROR_ACCESS_DENIED)
					{
						throw new ArgumentException(Environment.GetResourceString("Access to the path is denied."));
					}
					__Error.WinIOError((int)monoIOError2, this.DisplayPath);
				}
				this._dataInitialised = -1;
			}
		}

		// Token: 0x06002B0D RID: 11021 RVA: 0x00099A99 File Offset: 0x00097C99
		[SecurityCritical]
		[ComVisible(false)]
		public virtual void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.AddValue("OriginalPath", this.OriginalPath, typeof(string));
			info.AddValue("FullPath", this.FullPath, typeof(string));
		}

		// Token: 0x170006D5 RID: 1749
		// (get) Token: 0x06002B0E RID: 11022 RVA: 0x00099AD1 File Offset: 0x00097CD1
		// (set) Token: 0x06002B0F RID: 11023 RVA: 0x00099AD9 File Offset: 0x00097CD9
		internal string DisplayPath
		{
			get
			{
				return this._displayPath;
			}
			set
			{
				this._displayPath = value;
			}
		}

		// Token: 0x040016A1 RID: 5793
		internal MonoIOStat _data;

		// Token: 0x040016A2 RID: 5794
		internal int _dataInitialised = -1;

		// Token: 0x040016A3 RID: 5795
		private const int ERROR_INVALID_PARAMETER = 87;

		// Token: 0x040016A4 RID: 5796
		internal const int ERROR_ACCESS_DENIED = 5;

		// Token: 0x040016A5 RID: 5797
		protected string FullPath;

		// Token: 0x040016A6 RID: 5798
		protected string OriginalPath;

		// Token: 0x040016A7 RID: 5799
		private string _displayPath = "";
	}
}
