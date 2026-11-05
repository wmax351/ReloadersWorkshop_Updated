using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Configuration;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace ReloadersWorkShop.Properties;

[CompilerGenerated]
[GeneratedCode("Microsoft.VisualStudio.Editors.SettingsDesigner.SettingsSingleFileGenerator", "16.4.0.0")]
internal sealed class Settings : ApplicationSettingsBase
{
	private static Settings defaultInstance = (Settings)SettingsBase.Synchronized(new Settings());

	public static Settings Default => defaultInstance;

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("https://saami.org/wp-content/uploads/")]
	public string strSAAMIDocLocation => (string)this["strSAAMIDocLocation"];

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("2019/02/ANSI-SAAMI-Z299.3-CFP-and-R-Approved-2015-12-14-Posting-Copy.pdf")]
	public string strSAAMIHandgunFile => (string)this["strSAAMIHandgunFile"];

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("2019/02/ANSI-SAAMI-Z299.4-CFR-Approved-2015-12-14-Posting-Copy.pdf")]
	public string strSAAMIRifleFile => (string)this["strSAAMIRifleFile"];

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("2019/06/ANSI-SAAMI-Z299.2-Shotshell-2015-R2019-Approved-2019-04-23.pdf")]
	public string strSAAMIShotshellFile => (string)this["strSAAMIShotshellFile"];

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("2019/06/ANSI-SAAMI-Z299.1-Rimfire-2015-R2018-Approved-2018-06-13.pdf")]
	public string strSAAMIRimfire => (string)this["strSAAMIRimfire"];

	private void SettingChangingEventHandler(object sender, SettingChangingEventArgs e)
	{
	}

	private void SettingsSavingEventHandler(object sender, CancelEventArgs e)
	{
	}
}
