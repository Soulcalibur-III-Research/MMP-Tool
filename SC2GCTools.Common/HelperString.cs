using System.Windows.Forms;

namespace SC2GCTools.Common;

internal class HelperString
{
	public static void WriteToLog(RichTextBox rtb, string s)
	{
		rtb.Text = rtb.Text + s + "\n";
		rtb.SelectionStart = rtb.Text.Length;
		rtb.ScrollToCaret();
	}
}
