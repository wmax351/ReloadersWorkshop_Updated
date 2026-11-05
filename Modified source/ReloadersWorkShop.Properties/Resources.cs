using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace ReloadersWorkShop.Properties;

[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "16.0.0.0")]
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
				resourceMan = new ResourceManager("ReloadersWorkShop.Properties.Resources", typeof(Resources).Assembly);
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

	internal static Bitmap BuyNowButton => (Bitmap)ResourceManager.GetObject("BuyNowButton", resourceCulture);

	internal static Bitmap BuyNowButton1 => (Bitmap)ResourceManager.GetObject("BuyNowButton1", resourceCulture);

	internal static Bitmap CartridgeDimensions => (Bitmap)ResourceManager.GetObject("CartridgeDimensions", resourceCulture);

	internal static Bitmap CaseDimensions => (Bitmap)ResourceManager.GetObject("CaseDimensions", resourceCulture);

	internal static Bitmap CheckMark => (Bitmap)ResourceManager.GetObject("CheckMark", resourceCulture);

	internal static Bitmap CheckMarkSelected => (Bitmap)ResourceManager.GetObject("CheckMarkSelected", resourceCulture);

	internal static Bitmap DriftChartShooter => (Bitmap)ResourceManager.GetObject("DriftChartShooter", resourceCulture);

	internal static Bitmap DropChartStandingShooter => (Bitmap)ResourceManager.GetObject("DropChartStandingShooter", resourceCulture);

	internal static Bitmap DropChartTarget => (Bitmap)ResourceManager.GetObject("DropChartTarget", resourceCulture);

	internal static Bitmap Favorite => (Bitmap)ResourceManager.GetObject("Favorite", resourceCulture);

	internal static Bitmap GroundStrike => (Bitmap)ResourceManager.GetObject("GroundStrike", resourceCulture);

	internal static Bitmap No_Photo_Available => (Bitmap)ResourceManager.GetObject("No_Photo_Available", resourceCulture);

	internal static Bitmap OpenTarget => (Bitmap)ResourceManager.GetObject("OpenTarget", resourceCulture);

	internal static Bitmap Reject => (Bitmap)ResourceManager.GetObject("Reject", resourceCulture);

	internal static Bitmap Reject1 => (Bitmap)ResourceManager.GetObject("Reject1", resourceCulture);

	internal static Icon ReloadersWorkShop => (Icon)ResourceManager.GetObject("ReloadersWorkShop", resourceCulture);

	internal static Bitmap SortAscending => (Bitmap)ResourceManager.GetObject("SortAscending", resourceCulture);

	internal static Bitmap SortDescending => (Bitmap)ResourceManager.GetObject("SortDescending", resourceCulture);

	internal static Bitmap StabilityArrow => (Bitmap)ResourceManager.GetObject("StabilityArrow", resourceCulture);

	internal static Bitmap StabilityArrowRight => (Bitmap)ResourceManager.GetObject("StabilityArrowRight", resourceCulture);

	internal static Bitmap StabilityChart => (Bitmap)ResourceManager.GetObject("StabilityChart", resourceCulture);

	internal static Bitmap ViewButton => (Bitmap)ResourceManager.GetObject("ViewButton", resourceCulture);

	internal Resources()
	{
	}
}
