using System;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.Serialization;
using System.Security.Policy;

namespace System.Runtime.InteropServices
{
	// Token: 0x02000939 RID: 2361
	[InterfaceType(ComInterfaceType.InterfaceIsDual)]
	[ComVisible(true)]
	[TypeLibImportClass(typeof(Assembly))]
	[CLSCompliant(false)]
	[Guid("17156360-2F1A-384A-BC52-FDE93C215C5B")]
	public interface _Assembly
	{
		// Token: 0x06005756 RID: 22358
		string ToString();

		// Token: 0x06005757 RID: 22359
		bool Equals(object other);

		// Token: 0x06005758 RID: 22360
		int GetHashCode();

		// Token: 0x06005759 RID: 22361
		Type GetType();

		// Token: 0x17000F0B RID: 3851
		// (get) Token: 0x0600575A RID: 22362
		string CodeBase { get; }

		// Token: 0x17000F0C RID: 3852
		// (get) Token: 0x0600575B RID: 22363
		string EscapedCodeBase { get; }

		// Token: 0x0600575C RID: 22364
		AssemblyName GetName();

		// Token: 0x0600575D RID: 22365
		AssemblyName GetName(bool copiedName);

		// Token: 0x17000F0D RID: 3853
		// (get) Token: 0x0600575E RID: 22366
		string FullName { get; }

		// Token: 0x17000F0E RID: 3854
		// (get) Token: 0x0600575F RID: 22367
		MethodInfo EntryPoint { get; }

		// Token: 0x06005760 RID: 22368
		Type GetType(string name);

		// Token: 0x06005761 RID: 22369
		Type GetType(string name, bool throwOnError);

		// Token: 0x06005762 RID: 22370
		Type[] GetExportedTypes();

		// Token: 0x06005763 RID: 22371
		Type[] GetTypes();

		// Token: 0x06005764 RID: 22372
		Stream GetManifestResourceStream(Type type, string name);

		// Token: 0x06005765 RID: 22373
		Stream GetManifestResourceStream(string name);

		// Token: 0x06005766 RID: 22374
		FileStream GetFile(string name);

		// Token: 0x06005767 RID: 22375
		FileStream[] GetFiles();

		// Token: 0x06005768 RID: 22376
		FileStream[] GetFiles(bool getResourceModules);

		// Token: 0x06005769 RID: 22377
		string[] GetManifestResourceNames();

		// Token: 0x0600576A RID: 22378
		ManifestResourceInfo GetManifestResourceInfo(string resourceName);

		// Token: 0x17000F0F RID: 3855
		// (get) Token: 0x0600576B RID: 22379
		string Location { get; }

		// Token: 0x17000F10 RID: 3856
		// (get) Token: 0x0600576C RID: 22380
		Evidence Evidence { get; }

		// Token: 0x0600576D RID: 22381
		object[] GetCustomAttributes(Type attributeType, bool inherit);

		// Token: 0x0600576E RID: 22382
		object[] GetCustomAttributes(bool inherit);

		// Token: 0x0600576F RID: 22383
		bool IsDefined(Type attributeType, bool inherit);

		// Token: 0x06005770 RID: 22384
		void GetObjectData(SerializationInfo info, StreamingContext context);

		// Token: 0x06005771 RID: 22385
		Type GetType(string name, bool throwOnError, bool ignoreCase);

		// Token: 0x06005772 RID: 22386
		Assembly GetSatelliteAssembly(CultureInfo culture);

		// Token: 0x06005773 RID: 22387
		Assembly GetSatelliteAssembly(CultureInfo culture, Version version);

		// Token: 0x06005774 RID: 22388
		Module LoadModule(string moduleName, byte[] rawModule);

		// Token: 0x06005775 RID: 22389
		Module LoadModule(string moduleName, byte[] rawModule, byte[] rawSymbolStore);

		// Token: 0x06005776 RID: 22390
		object CreateInstance(string typeName);

		// Token: 0x06005777 RID: 22391
		object CreateInstance(string typeName, bool ignoreCase);

		// Token: 0x06005778 RID: 22392
		object CreateInstance(string typeName, bool ignoreCase, BindingFlags bindingAttr, Binder binder, object[] args, CultureInfo culture, object[] activationAttributes);

		// Token: 0x06005779 RID: 22393
		Module[] GetLoadedModules();

		// Token: 0x0600577A RID: 22394
		Module[] GetLoadedModules(bool getResourceModules);

		// Token: 0x0600577B RID: 22395
		Module[] GetModules();

		// Token: 0x0600577C RID: 22396
		Module[] GetModules(bool getResourceModules);

		// Token: 0x0600577D RID: 22397
		Module GetModule(string name);

		// Token: 0x0600577E RID: 22398
		AssemblyName[] GetReferencedAssemblies();

		// Token: 0x17000F11 RID: 3857
		// (get) Token: 0x0600577F RID: 22399
		bool GlobalAssemblyCache { get; }

		// Token: 0x1400001B RID: 27
		// (add) Token: 0x06005780 RID: 22400
		// (remove) Token: 0x06005781 RID: 22401
		event ModuleResolveEventHandler ModuleResolve;
	}
}
