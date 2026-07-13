using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.AccessControl;
using System.Security.Permissions;
using System.Text;
using Microsoft.Win32.SafeHandles;
using Unity;

namespace Microsoft.Win32
{
	// Token: 0x020000AF RID: 175
	[ComVisible(true)]
	public sealed class RegistryKey : MarshalByRefObject, IDisposable
	{
		// Token: 0x06000587 RID: 1415 RVA: 0x0001F406 File Offset: 0x0001D606
		static RegistryKey()
		{
			if (Path.DirectorySeparatorChar == '\\')
			{
				RegistryKey.RegistryApi = new Win32RegistryApi();
				return;
			}
			RegistryKey.RegistryApi = new UnixRegistryApi();
		}

		// Token: 0x06000588 RID: 1416 RVA: 0x0001F426 File Offset: 0x0001D626
		internal RegistryKey(RegistryHive hiveId)
			: this(hiveId, new IntPtr((int)hiveId), false)
		{
		}

		// Token: 0x06000589 RID: 1417 RVA: 0x0001F436 File Offset: 0x0001D636
		internal RegistryKey(RegistryHive hiveId, IntPtr keyHandle, bool remoteRoot)
		{
			this.hive = hiveId;
			this.handle = keyHandle;
			this.qname = RegistryKey.GetHiveName(hiveId);
			this.isRemoteRoot = remoteRoot;
			this.isWritable = true;
		}

		// Token: 0x0600058A RID: 1418 RVA: 0x0001F470 File Offset: 0x0001D670
		internal RegistryKey(object data, string keyName, bool writable)
		{
			this.handle = data;
			this.qname = keyName;
			this.isWritable = writable;
		}

		// Token: 0x0600058B RID: 1419 RVA: 0x0001F490 File Offset: 0x0001D690
		internal static bool IsEquals(RegistryKey a, RegistryKey b)
		{
			return a.hive == b.hive && a.handle == b.handle && a.qname == b.qname && a.isRemoteRoot == b.isRemoteRoot && a.isWritable == b.isWritable;
		}

		// Token: 0x0600058C RID: 1420 RVA: 0x0001F4EA File Offset: 0x0001D6EA
		public void Dispose()
		{
			GC.SuppressFinalize(this);
			this.Close();
		}

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x0600058D RID: 1421 RVA: 0x0001F4F8 File Offset: 0x0001D6F8
		public string Name
		{
			get
			{
				return this.qname;
			}
		}

		// Token: 0x0600058E RID: 1422 RVA: 0x0001F500 File Offset: 0x0001D700
		public void Flush()
		{
			RegistryKey.RegistryApi.Flush(this);
		}

		// Token: 0x0600058F RID: 1423 RVA: 0x0001F50D File Offset: 0x0001D70D
		public void Close()
		{
			this.Flush();
			if (!this.isRemoteRoot && this.IsRoot)
			{
				return;
			}
			RegistryKey.RegistryApi.Close(this);
			this.handle = null;
			this.safe_handle = null;
		}

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x06000590 RID: 1424 RVA: 0x0001F53F File Offset: 0x0001D73F
		public int SubKeyCount
		{
			get
			{
				this.AssertKeyStillValid();
				return RegistryKey.RegistryApi.SubKeyCount(this);
			}
		}

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x06000591 RID: 1425 RVA: 0x0001F552 File Offset: 0x0001D752
		public int ValueCount
		{
			get
			{
				this.AssertKeyStillValid();
				return RegistryKey.RegistryApi.ValueCount(this);
			}
		}

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x06000592 RID: 1426 RVA: 0x0001F568 File Offset: 0x0001D768
		[MonoTODO("Not implemented in Unix")]
		[ComVisible(false)]
		public SafeRegistryHandle Handle
		{
			get
			{
				this.AssertKeyStillValid();
				if (this.safe_handle == null)
				{
					IntPtr intPtr = RegistryKey.RegistryApi.GetHandle(this);
					this.safe_handle = new SafeRegistryHandle(intPtr, true);
				}
				return this.safe_handle;
			}
		}

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x06000593 RID: 1427 RVA: 0x00015ED5 File Offset: 0x000140D5
		[MonoLimitation("View is ignored in Mono.")]
		[ComVisible(false)]
		public RegistryView View
		{
			get
			{
				return RegistryView.Default;
			}
		}

		// Token: 0x06000594 RID: 1428 RVA: 0x0001F5A2 File Offset: 0x0001D7A2
		public void SetValue(string name, object value)
		{
			this.AssertKeyStillValid();
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (name != null)
			{
				this.AssertKeyNameLength(name);
			}
			if (!this.IsWritable)
			{
				throw new UnauthorizedAccessException("Cannot write to the registry key.");
			}
			RegistryKey.RegistryApi.SetValue(this, name, value);
		}

		// Token: 0x06000595 RID: 1429 RVA: 0x0001F5E4 File Offset: 0x0001D7E4
		[ComVisible(false)]
		public void SetValue(string name, object value, RegistryValueKind valueKind)
		{
			this.AssertKeyStillValid();
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (name != null)
			{
				this.AssertKeyNameLength(name);
			}
			if (!this.IsWritable)
			{
				throw new UnauthorizedAccessException("Cannot write to the registry key.");
			}
			RegistryKey.RegistryApi.SetValue(this, name, value, valueKind);
		}

		// Token: 0x06000596 RID: 1430 RVA: 0x0001F630 File Offset: 0x0001D830
		public RegistryKey OpenSubKey(string name)
		{
			return this.OpenSubKey(name, false);
		}

		// Token: 0x06000597 RID: 1431 RVA: 0x0001F63A File Offset: 0x0001D83A
		public RegistryKey OpenSubKey(string name, bool writable)
		{
			this.AssertKeyStillValid();
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			this.AssertKeyNameLength(name);
			return RegistryKey.RegistryApi.OpenSubKey(this, name, writable);
		}

		// Token: 0x06000598 RID: 1432 RVA: 0x0001F664 File Offset: 0x0001D864
		public object GetValue(string name)
		{
			return this.GetValue(name, null);
		}

		// Token: 0x06000599 RID: 1433 RVA: 0x0001F66E File Offset: 0x0001D86E
		public object GetValue(string name, object defaultValue)
		{
			this.AssertKeyStillValid();
			return RegistryKey.RegistryApi.GetValue(this, name, defaultValue, RegistryValueOptions.None);
		}

		// Token: 0x0600059A RID: 1434 RVA: 0x0001F684 File Offset: 0x0001D884
		[ComVisible(false)]
		public object GetValue(string name, object defaultValue, RegistryValueOptions options)
		{
			this.AssertKeyStillValid();
			return RegistryKey.RegistryApi.GetValue(this, name, defaultValue, options);
		}

		// Token: 0x0600059B RID: 1435 RVA: 0x0001F69A File Offset: 0x0001D89A
		[ComVisible(false)]
		public RegistryValueKind GetValueKind(string name)
		{
			return RegistryKey.RegistryApi.GetValueKind(this, name);
		}

		// Token: 0x0600059C RID: 1436 RVA: 0x0001F6A8 File Offset: 0x0001D8A8
		public RegistryKey CreateSubKey(string subkey)
		{
			this.AssertKeyStillValid();
			this.AssertKeyNameNotNull(subkey);
			this.AssertKeyNameLength(subkey);
			if (!this.IsWritable)
			{
				throw new UnauthorizedAccessException("Cannot write to the registry key.");
			}
			return RegistryKey.RegistryApi.CreateSubKey(this, subkey);
		}

		// Token: 0x0600059D RID: 1437 RVA: 0x0001F6DD File Offset: 0x0001D8DD
		[MonoLimitation("permissionCheck is ignored in Mono")]
		[ComVisible(false)]
		public RegistryKey CreateSubKey(string subkey, RegistryKeyPermissionCheck permissionCheck)
		{
			return this.CreateSubKey(subkey);
		}

		// Token: 0x0600059E RID: 1438 RVA: 0x0001F6DD File Offset: 0x0001D8DD
		[ComVisible(false)]
		[MonoLimitation("permissionCheck and registrySecurity are ignored in Mono")]
		public RegistryKey CreateSubKey(string subkey, RegistryKeyPermissionCheck permissionCheck, RegistrySecurity registrySecurity)
		{
			return this.CreateSubKey(subkey);
		}

		// Token: 0x0600059F RID: 1439 RVA: 0x0001F6E6 File Offset: 0x0001D8E6
		[MonoLimitation("permissionCheck is ignored in Mono")]
		[ComVisible(false)]
		public RegistryKey CreateSubKey(string subkey, RegistryKeyPermissionCheck permissionCheck, RegistryOptions options)
		{
			this.AssertKeyStillValid();
			this.AssertKeyNameNotNull(subkey);
			this.AssertKeyNameLength(subkey);
			if (!this.IsWritable)
			{
				throw new UnauthorizedAccessException("Cannot write to the registry key.");
			}
			return RegistryKey.RegistryApi.CreateSubKey(this, subkey, options);
		}

		// Token: 0x060005A0 RID: 1440 RVA: 0x0001F71C File Offset: 0x0001D91C
		[MonoLimitation("permissionCheck and registrySecurity are ignored in Mono")]
		[ComVisible(false)]
		public RegistryKey CreateSubKey(string subkey, RegistryKeyPermissionCheck permissionCheck, RegistryOptions registryOptions, RegistrySecurity registrySecurity)
		{
			return this.CreateSubKey(subkey, permissionCheck, registryOptions);
		}

		// Token: 0x060005A1 RID: 1441 RVA: 0x0001F727 File Offset: 0x0001D927
		[ComVisible(false)]
		public RegistryKey CreateSubKey(string subkey, bool writable)
		{
			return this.CreateSubKey(subkey, writable ? RegistryKeyPermissionCheck.ReadWriteSubTree : RegistryKeyPermissionCheck.ReadSubTree);
		}

		// Token: 0x060005A2 RID: 1442 RVA: 0x0001F737 File Offset: 0x0001D937
		[ComVisible(false)]
		public RegistryKey CreateSubKey(string subkey, bool writable, RegistryOptions options)
		{
			return this.CreateSubKey(subkey, writable ? RegistryKeyPermissionCheck.ReadWriteSubTree : RegistryKeyPermissionCheck.ReadSubTree, options);
		}

		// Token: 0x060005A3 RID: 1443 RVA: 0x0001F748 File Offset: 0x0001D948
		public void DeleteSubKey(string subkey)
		{
			this.DeleteSubKey(subkey, true);
		}

		// Token: 0x060005A4 RID: 1444 RVA: 0x0001F754 File Offset: 0x0001D954
		public void DeleteSubKey(string subkey, bool throwOnMissingSubKey)
		{
			this.AssertKeyStillValid();
			this.AssertKeyNameNotNull(subkey);
			this.AssertKeyNameLength(subkey);
			if (!this.IsWritable)
			{
				throw new UnauthorizedAccessException("Cannot write to the registry key.");
			}
			RegistryKey registryKey = this.OpenSubKey(subkey);
			if (registryKey == null)
			{
				if (throwOnMissingSubKey)
				{
					throw new ArgumentException("Cannot delete a subkey tree because the subkey does not exist.");
				}
				return;
			}
			else
			{
				if (registryKey.SubKeyCount > 0)
				{
					throw new InvalidOperationException("Registry key has subkeys and recursive removes are not supported by this method.");
				}
				registryKey.Close();
				RegistryKey.RegistryApi.DeleteKey(this, subkey, throwOnMissingSubKey);
				return;
			}
		}

		// Token: 0x060005A5 RID: 1445 RVA: 0x0001F7C9 File Offset: 0x0001D9C9
		public void DeleteSubKeyTree(string subkey)
		{
			this.DeleteSubKeyTree(subkey, true);
		}

		// Token: 0x060005A6 RID: 1446 RVA: 0x0001F7D4 File Offset: 0x0001D9D4
		public void DeleteSubKeyTree(string subkey, bool throwOnMissingSubKey)
		{
			this.AssertKeyStillValid();
			this.AssertKeyNameNotNull(subkey);
			this.AssertKeyNameLength(subkey);
			RegistryKey registryKey = this.OpenSubKey(subkey, true);
			if (registryKey != null)
			{
				registryKey.DeleteChildKeysAndValues();
				registryKey.Close();
				this.DeleteSubKey(subkey, false);
				return;
			}
			if (!throwOnMissingSubKey)
			{
				return;
			}
			throw new ArgumentException("Cannot delete a subkey tree because the subkey does not exist.");
		}

		// Token: 0x060005A7 RID: 1447 RVA: 0x0001F824 File Offset: 0x0001DA24
		public void DeleteValue(string name)
		{
			this.DeleteValue(name, true);
		}

		// Token: 0x060005A8 RID: 1448 RVA: 0x0001F82E File Offset: 0x0001DA2E
		public void DeleteValue(string name, bool throwOnMissingValue)
		{
			this.AssertKeyStillValid();
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (!this.IsWritable)
			{
				throw new UnauthorizedAccessException("Cannot write to the registry key.");
			}
			RegistryKey.RegistryApi.DeleteValue(this, name, throwOnMissingValue);
		}

		// Token: 0x060005A9 RID: 1449 RVA: 0x0001F864 File Offset: 0x0001DA64
		public RegistrySecurity GetAccessControl()
		{
			return this.GetAccessControl(AccessControlSections.Access | AccessControlSections.Owner | AccessControlSections.Group);
		}

		// Token: 0x060005AA RID: 1450 RVA: 0x0001F86E File Offset: 0x0001DA6E
		public RegistrySecurity GetAccessControl(AccessControlSections includeSections)
		{
			return new RegistrySecurity(this.Name, includeSections);
		}

		// Token: 0x060005AB RID: 1451 RVA: 0x0001F87C File Offset: 0x0001DA7C
		public string[] GetSubKeyNames()
		{
			this.AssertKeyStillValid();
			return RegistryKey.RegistryApi.GetSubKeyNames(this);
		}

		// Token: 0x060005AC RID: 1452 RVA: 0x0001F88F File Offset: 0x0001DA8F
		public string[] GetValueNames()
		{
			this.AssertKeyStillValid();
			return RegistryKey.RegistryApi.GetValueNames(this);
		}

		// Token: 0x060005AD RID: 1453 RVA: 0x0001F8A2 File Offset: 0x0001DAA2
		[ComVisible(false)]
		[MonoTODO("Not implemented on unix")]
		[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		public static RegistryKey FromHandle(SafeRegistryHandle handle)
		{
			if (handle == null)
			{
				throw new ArgumentNullException("handle");
			}
			return RegistryKey.RegistryApi.FromHandle(handle);
		}

		// Token: 0x060005AE RID: 1454 RVA: 0x0001F8BD File Offset: 0x0001DABD
		[ComVisible(false)]
		[MonoTODO("Not implemented on unix")]
		[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		public static RegistryKey FromHandle(SafeRegistryHandle handle, RegistryView view)
		{
			return RegistryKey.FromHandle(handle);
		}

		// Token: 0x060005AF RID: 1455 RVA: 0x0001F8C5 File Offset: 0x0001DAC5
		[MonoTODO("Not implemented on unix")]
		public static RegistryKey OpenRemoteBaseKey(RegistryHive hKey, string machineName)
		{
			if (machineName == null)
			{
				throw new ArgumentNullException("machineName");
			}
			return RegistryKey.RegistryApi.OpenRemoteBaseKey(hKey, machineName);
		}

		// Token: 0x060005B0 RID: 1456 RVA: 0x0001F8C5 File Offset: 0x0001DAC5
		[ComVisible(false)]
		[MonoTODO("Not implemented on unix")]
		public static RegistryKey OpenRemoteBaseKey(RegistryHive hKey, string machineName, RegistryView view)
		{
			if (machineName == null)
			{
				throw new ArgumentNullException("machineName");
			}
			return RegistryKey.RegistryApi.OpenRemoteBaseKey(hKey, machineName);
		}

		// Token: 0x060005B1 RID: 1457 RVA: 0x0001F8E4 File Offset: 0x0001DAE4
		[MonoLimitation("View is ignored in Mono")]
		[ComVisible(false)]
		public static RegistryKey OpenBaseKey(RegistryHive hKey, RegistryView view)
		{
			switch (hKey)
			{
			case RegistryHive.ClassesRoot:
				return Registry.ClassesRoot;
			case RegistryHive.CurrentUser:
				return Registry.CurrentUser;
			case RegistryHive.LocalMachine:
				return Registry.LocalMachine;
			case RegistryHive.Users:
				return Registry.Users;
			case RegistryHive.PerformanceData:
				return Registry.PerformanceData;
			case RegistryHive.CurrentConfig:
				return Registry.CurrentConfig;
			case RegistryHive.DynData:
				return Registry.DynData;
			default:
				throw new ArgumentException("hKey");
			}
		}

		// Token: 0x060005B2 RID: 1458 RVA: 0x0001F94F File Offset: 0x0001DB4F
		[ComVisible(false)]
		public RegistryKey OpenSubKey(string name, RegistryKeyPermissionCheck permissionCheck)
		{
			return this.OpenSubKey(name, permissionCheck == RegistryKeyPermissionCheck.ReadWriteSubTree);
		}

		// Token: 0x060005B3 RID: 1459 RVA: 0x0001F95C File Offset: 0x0001DB5C
		[MonoLimitation("rights are ignored in Mono")]
		[ComVisible(false)]
		public RegistryKey OpenSubKey(string name, RegistryRights rights)
		{
			return this.OpenSubKey(name);
		}

		// Token: 0x060005B4 RID: 1460 RVA: 0x0001F94F File Offset: 0x0001DB4F
		[ComVisible(false)]
		[MonoLimitation("rights are ignored in Mono")]
		public RegistryKey OpenSubKey(string name, RegistryKeyPermissionCheck permissionCheck, RegistryRights rights)
		{
			return this.OpenSubKey(name, permissionCheck == RegistryKeyPermissionCheck.ReadWriteSubTree);
		}

		// Token: 0x060005B5 RID: 1461 RVA: 0x0001F965 File Offset: 0x0001DB65
		public void SetAccessControl(RegistrySecurity registrySecurity)
		{
			if (registrySecurity == null)
			{
				throw new ArgumentNullException("registrySecurity");
			}
			registrySecurity.PersistModifications(this.Name);
		}

		// Token: 0x060005B6 RID: 1462 RVA: 0x0001F981 File Offset: 0x0001DB81
		public override string ToString()
		{
			this.AssertKeyStillValid();
			return RegistryKey.RegistryApi.ToString(this);
		}

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x060005B7 RID: 1463 RVA: 0x0001F994 File Offset: 0x0001DB94
		internal bool IsRoot
		{
			get
			{
				return this.hive != null;
			}
		}

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x060005B8 RID: 1464 RVA: 0x0001F99F File Offset: 0x0001DB9F
		private bool IsWritable
		{
			get
			{
				return this.isWritable;
			}
		}

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x060005B9 RID: 1465 RVA: 0x0001F9A7 File Offset: 0x0001DBA7
		internal RegistryHive Hive
		{
			get
			{
				if (!this.IsRoot)
				{
					throw new NotSupportedException();
				}
				return (RegistryHive)this.hive;
			}
		}

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x060005BA RID: 1466 RVA: 0x0001F9C2 File Offset: 0x0001DBC2
		internal object InternalHandle
		{
			get
			{
				return this.handle;
			}
		}

		// Token: 0x060005BB RID: 1467 RVA: 0x0001F9CA File Offset: 0x0001DBCA
		private void AssertKeyStillValid()
		{
			if (this.handle == null)
			{
				throw new ObjectDisposedException("Microsoft.Win32.RegistryKey");
			}
		}

		// Token: 0x060005BC RID: 1468 RVA: 0x0001F9DF File Offset: 0x0001DBDF
		private void AssertKeyNameNotNull(string subKeyName)
		{
			if (subKeyName == null)
			{
				throw new ArgumentNullException("name");
			}
		}

		// Token: 0x060005BD RID: 1469 RVA: 0x0001F9EF File Offset: 0x0001DBEF
		private void AssertKeyNameLength(string name)
		{
			if (name.Length > 255)
			{
				throw new ArgumentException("Name of registry key cannot be greater than 255 characters");
			}
		}

		// Token: 0x060005BE RID: 1470 RVA: 0x0001FA0C File Offset: 0x0001DC0C
		private void DeleteChildKeysAndValues()
		{
			if (this.IsRoot)
			{
				return;
			}
			foreach (string text in this.GetSubKeyNames())
			{
				RegistryKey registryKey = this.OpenSubKey(text, true);
				registryKey.DeleteChildKeysAndValues();
				registryKey.Close();
				this.DeleteSubKey(text, false);
			}
			foreach (string text2 in this.GetValueNames())
			{
				this.DeleteValue(text2, false);
			}
		}

		// Token: 0x060005BF RID: 1471 RVA: 0x0001FA78 File Offset: 0x0001DC78
		internal static string DecodeString(byte[] data)
		{
			string text = Encoding.Unicode.GetString(data);
			if (text.IndexOf('\0') != -1)
			{
				text = text.TrimEnd(new char[1]);
			}
			return text;
		}

		// Token: 0x060005C0 RID: 1472 RVA: 0x0001FAA9 File Offset: 0x0001DCA9
		internal static IOException CreateMarkedForDeletionException()
		{
			throw new IOException("Illegal operation attempted on a registry key that has been marked for deletion.");
		}

		// Token: 0x060005C1 RID: 1473 RVA: 0x0001FAB8 File Offset: 0x0001DCB8
		private static string GetHiveName(RegistryHive hive)
		{
			switch (hive)
			{
			case RegistryHive.ClassesRoot:
				return "HKEY_CLASSES_ROOT";
			case RegistryHive.CurrentUser:
				return "HKEY_CURRENT_USER";
			case RegistryHive.LocalMachine:
				return "HKEY_LOCAL_MACHINE";
			case RegistryHive.Users:
				return "HKEY_USERS";
			case RegistryHive.PerformanceData:
				return "HKEY_PERFORMANCE_DATA";
			case RegistryHive.CurrentConfig:
				return "HKEY_CURRENT_CONFIG";
			case RegistryHive.DynData:
				return "HKEY_DYN_DATA";
			default:
				throw new NotImplementedException(string.Format("Registry hive '{0}' is not implemented.", hive.ToString()));
			}
		}

		// Token: 0x060005C2 RID: 1474 RVA: 0x0001FB35 File Offset: 0x0001DD35
		internal RegistryKey()
		{
			ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x0400061D RID: 1565
		private object handle;

		// Token: 0x0400061E RID: 1566
		private SafeRegistryHandle safe_handle;

		// Token: 0x0400061F RID: 1567
		private object hive;

		// Token: 0x04000620 RID: 1568
		private readonly string qname;

		// Token: 0x04000621 RID: 1569
		private readonly bool isRemoteRoot;

		// Token: 0x04000622 RID: 1570
		private readonly bool isWritable;

		// Token: 0x04000623 RID: 1571
		private static readonly IRegistryApi RegistryApi;
	}
}
