using System.Drawing;
using System.Windows.Forms;
using ReloadersWorkShop.Properties;

namespace ReloadersWorkShop;

public class cViewButton : Button
{
	public cViewButton()
	{
		Image = Resources.ViewButton;
		Text = "";
		Size = new Size(Image.Width, Image.Height);
		BackgroundImageLayout = ImageLayout.None;
		FlatStyle = FlatStyle.Flat;
		FlatAppearance.BorderSize = 0;
	}
}
