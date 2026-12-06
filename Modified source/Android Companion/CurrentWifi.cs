using Android.Content;
using Android.Net;
using Android.Net.Wifi;
using Microsoft.Maui.ApplicationModel;

namespace ReloadersWorkShop.Companion;

internal static class CurrentWifi
{
	public static async Task<string?> GetNameAsync()
	{
		if (await Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>() != PermissionStatus.Granted)
			return null;
		Context context = Android.App.Application.Context;
		if (context.GetSystemService(Context.ConnectivityService) is not ConnectivityManager connectivity)
			return null;
		if (OperatingSystem.IsAndroidVersionAtLeast(23))
		{
			if (connectivity.ActiveNetwork is not Network network ||
				connectivity.GetNetworkCapabilities(network)?.HasTransport(TransportType.Wifi) != true)
				return null;
		}
		else
		{
#pragma warning disable CA1422
			if (connectivity.ActiveNetworkInfo?.Type != ConnectivityType.Wifi)
				return null;
#pragma warning restore CA1422
		}
		if (context.GetSystemService(Context.WifiService) is not WifiManager wifi)
			return null;
#pragma warning disable CA1422
		string? name = wifi.ConnectionInfo?.SSID;
#pragma warning restore CA1422
		if (string.IsNullOrEmpty(name) || name == "<unknown ssid>")
			return null;
		return name.Length >= 2 && name[0] == '"' && name[^1] == '"' ? name[1..^1] : name;
	}
}
