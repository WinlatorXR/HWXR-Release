using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace HaloCE_WXR_Setup.Properties;

[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "17.0.0.0")]
[DebuggerNonUserCode]
[CompilerGenerated]
internal class Resources
{
	private static ResourceManager resourceMan;

	private static CultureInfo resourceCulture;

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	internal static ResourceManager ResourceManager
	{
		get
		{
			if (resourceMan == null)
			{
				resourceMan = new ResourceManager("HaloCE_WXR_Setup.Properties.Resources", typeof(Resources).Assembly);
			}
			return resourceMan;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	internal static CultureInfo Culture
	{
		get
		{
			return resourceCulture;
		}
		set
		{
			resourceCulture = value;
		}
	}

	internal static byte[] hce => (byte[])ResourceManager.GetObject("hce", resourceCulture);

	internal static Bitmap panel_1 => (Bitmap)ResourceManager.GetObject("panel_1", resourceCulture);

	internal static Bitmap panel_10b => (Bitmap)ResourceManager.GetObject("panel_10b", resourceCulture);

	internal static Bitmap panel_2 => (Bitmap)ResourceManager.GetObject("panel_2", resourceCulture);

	internal static Bitmap panel_3 => (Bitmap)ResourceManager.GetObject("panel_3", resourceCulture);

	internal static Bitmap panel_3b => (Bitmap)ResourceManager.GetObject("panel_3b", resourceCulture);

	internal static Bitmap panel_4 => (Bitmap)ResourceManager.GetObject("panel_4", resourceCulture);

	internal static Bitmap panel_5 => (Bitmap)ResourceManager.GetObject("panel_5", resourceCulture);

	internal static Bitmap panel_6 => (Bitmap)ResourceManager.GetObject("panel_6", resourceCulture);

	internal static Bitmap panel_7 => (Bitmap)ResourceManager.GetObject("panel_7", resourceCulture);

	internal static Bitmap panel_8 => (Bitmap)ResourceManager.GetObject("panel_8", resourceCulture);

	internal static Bitmap panel_9 => (Bitmap)ResourceManager.GetObject("panel_9", resourceCulture);

	internal static Bitmap progress_bar_dark => (Bitmap)ResourceManager.GetObject("progress_bar_dark", resourceCulture);

	internal static byte[] VRModRetail => (byte[])ResourceManager.GetObject("VRModRetail", resourceCulture);

	internal static byte[] VRModTrial => (byte[])ResourceManager.GetObject("VRModTrial", resourceCulture);

	internal static byte[] WinlatorRequired => (byte[])ResourceManager.GetObject("WinlatorRequired", resourceCulture);

	internal Resources()
	{
	}
}
