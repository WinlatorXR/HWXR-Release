using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Threading;
using System.Windows.Forms;
using HaloCE_WXR_Setup.Properties;
using ICSharpCode.SharpZipLib.Zip;

namespace HaloCE_WXR_Setup;

public class Form1 : Form
{
	private bool bypassPresetup;

	private string parentTmpDir = Path.Combine("C:", "tmp");

	private bool parentTmpExisted;

	private string tmpDir = Path.Combine("C:", "tmp", "hwxr");

	private string haloDir = "";

	private string haloTrialDir = Path.Combine("C:", "Program Files (x86)", "Microsoft Games", "Halo Trial");

	private string sysDir = Path.Combine("C:", "Windows");

	private string myDocs = Environment.GetFolderPath(Environment.SpecialFolder.Personal);

	private string haloSaveDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Personal), "My Games", "Halo");

	private bool installingTrial;

	private int lastIndex = -1;

	private CultureInfo originalCulture;

	private FastZip fastZip = new FastZip();

	private string fileFilter;

	private bool notInWinlator;

	private IContainer components;

	private TabControl tbcSetupTabs;

	private TabPage tabBegin;

	private TabPage tabInstallType;

	private Button btnBegin;

	private Label label2;

	private Label label1;

	private Label label3;

	private Label label4;

	private FolderBrowserDialog folderBrowserDialog1;

	private Label label5;

	private Label label7;

	private Label label6;

	private Button btnInstallTrial;

	private Button btnInstallMod;

	private Label label8;

	private TabPage tabEULAs;

	private Button btnAgreeEULA;

	private Label label9;

	private TextBox txtEULAs;

	private TabPage tabTrialStep1;

	private PictureBox picLoadTrial1;

	private Button btnContinueTrialStep1;

	private Label label12;

	private Label label11;

	private Label label10;

	private TabPage tabTrialStep2;

	private TabPage tabPreReqs1;

	private Label label13;

	private TabPage tabPreReqs2;

	private Button btnContinueTrialStep2;

	private Label label14;

	private PictureBox picLoadTrial2;

	private Label label15;

	private Button btnContinuePreReq1;

	private Label label17;

	private PictureBox picLoadPreReq1;

	private Label label16;

	private Button btnContinuePreReq2;

	private Label label18;

	private PictureBox picLoadPreReq2;

	private Label label19;

	private TabPage tabTrialAdvice;

	private TabPage tabDoneThanks;

	private Label label22;

	private Label label20;

	private Label label24;

	private Label label23;

	private Button btnTrialAdviceContinue;

	private Button btnClose;

	private Label label25;

	private TextBox txtDoneThanks;

	private Label label26;

	private Label label27;

	private TabPage tabRetailAdvice;

	private Button btnRetailAdviceAgree;

	private Label label29;

	private Label label28;

	private TabPage tabControls;

	private Button btnControlsContinue;

	private Label label30;

	private Label label21;

	private Label label35;

	private Label label34;

	private Label label33;

	private Label label32;

	private Label label31;

	private Label label41;

	private Label label40;

	private Label label39;

	private Label label38;

	private Label label37;

	private Label label36;

	private Label label42;

	private OpenFileDialog openFileDialog1;

	private Label label43;

	private Label label44;

	private Label label45;

	private TabPage tabShortcutSetup;

	private Button btnContinueShortcut;

	private Label label46;

	private Button btnHWXRConfTool;

	private Label label47;

	public Form1()
	{
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Expected O, but got Unknown
		InitializeComponent();
	}

	private void Form1_Load(object sender, EventArgs e)
	{
		originalCulture = CultureInfo.InvariantCulture;
		tbcSetupTabs.Top = -28;
		tbcSetupTabs.KeyDown += TabControl1_KeyDown;
		tbcSetupTabs.KeyPress += TabControl1_KeyPress;
		tbcSetupTabs.KeyUp += TabControl1_KeyUp;
		txtEULAs.MouseMove += txtEULAs_MouseMove;
		txtDoneThanks.MouseMove += txtDoneThanks_MouseMove;
		txtEULAs.KeyDown += txtEULAs_KeyDown;
		txtDoneThanks.KeyDown += txtDoneThanks_KeyDown;
		txtEULAs.MouseWheel += txtEULAs_MouseWheel;
		txtDoneThanks.MouseWheel += txtDoneThanks_MouseWheel;
	}

	private void txtDoneThanks_MouseWheel(object sender, MouseEventArgs e)
	{
		((HandledMouseEventArgs)e).Handled = true;
	}

	private void txtEULAs_MouseWheel(object sender, MouseEventArgs e)
	{
		((HandledMouseEventArgs)e).Handled = true;
	}

	private void txtDoneThanks_KeyDown(object sender, KeyEventArgs e)
	{
		e.Handled = true;
	}

	private void txtEULAs_KeyDown(object sender, KeyEventArgs e)
	{
		e.Handled = true;
	}

	private void txtDoneThanks_MouseMove(object sender, MouseEventArgs e)
	{
		try
		{
			txtDoneThanks.Select(0, 0);
		}
		catch
		{
		}
	}

	private void txtEULAs_MouseMove(object sender, MouseEventArgs e)
	{
		try
		{
			txtEULAs.Select(0, 0);
		}
		catch
		{
		}
	}

	private void TabControl1_KeyUp(object sender, KeyEventArgs e)
	{
		e.Handled = true;
	}

	private void TabControl1_KeyPress(object sender, KeyPressEventArgs e)
	{
		e.Handled = true;
	}

	private void TabControl1_KeyDown(object sender, KeyEventArgs e)
	{
		e.Handled = true;
	}

	private void Presetup()
	{
		string environmentVariable = Environment.GetEnvironmentVariable("WINEUSERNAME");
		string environmentVariable2 = Environment.GetEnvironmentVariable("WINSYSDIR");
		string environmentVariable3 = Environment.GetEnvironmentVariable("INFIMPROBDRIVE");
		if (environmentVariable == null || environmentVariable2 == null || (environmentVariable3 != null && !(environmentVariable3 == "INFIMPROBDRIVE")) || !Directory.Exists("D:\\") || !Directory.Exists("Z:\\tmp"))
		{
			notInWinlator = true;
			MessageBox.Show(this, "Please Install This Inside A WinlatorXR Container Only!", "Unable To Install - Not Running In WinlatorXR!", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			Close();
		}
	}

	private void btnBegin_Click(object sender, EventArgs e)
	{
		if (!bypassPresetup)
		{
			Presetup();
		}
		if (!notInWinlator)
		{
			tbcSetupTabs.SelectedTab = tabInstallType;
			UpdateSetupStage();
		}
	}

	private void btnAgreeEULA_Click(object sender, EventArgs e)
	{
		if (installingTrial)
		{
			tbcSetupTabs.SelectedTab = tabTrialStep1;
		}
		else
		{
			tbcSetupTabs.SelectedTab = tabPreReqs1;
		}
		UpdateSetupStage();
	}

	private void btnInstallMod_Click(object sender, EventArgs e)
	{
		tbcSetupTabs.SelectedTab = tabEULAs;
		UpdateSetupStage();
	}

	private void btnInstallTrial_Click(object sender, EventArgs e)
	{
		installingTrial = true;
		tbcSetupTabs.SelectedTab = tabEULAs;
		UpdateSetupStage();
	}

	private void btnClose_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void btnTrialAdviceContinue_Click(object sender, EventArgs e)
	{
		tbcSetupTabs.SelectedTab = tabControls;
		UpdateSetupStage();
	}

	private void btnContinuePreReq2_Click(object sender, EventArgs e)
	{
		if (installingTrial)
		{
			tbcSetupTabs.SelectedTab = tabTrialAdvice;
		}
		else
		{
			tbcSetupTabs.SelectedTab = tabRetailAdvice;
		}
		UpdateSetupStage();
	}

	private void btnContinuePreReq1_Click(object sender, EventArgs e)
	{
		tbcSetupTabs.SelectedTab = tabPreReqs2;
		UpdateSetupStage();
	}

	private void btnContinueTrialStep2_Click(object sender, EventArgs e)
	{
		tbcSetupTabs.SelectedTab = tabPreReqs1;
		UpdateSetupStage();
	}

	private void btnContinueTrialStep1_Click(object sender, EventArgs e)
	{
		tbcSetupTabs.SelectedTab = tabTrialStep2;
		UpdateSetupStage();
	}

	private void btnRetailAdviceAgree_Click(object sender, EventArgs e)
	{
		tbcSetupTabs.SelectedTab = tabControls;
		UpdateSetupStage();
	}

	private void btnControlsContinue_Click(object sender, EventArgs e)
	{
		tbcSetupTabs.SelectedTab = tabShortcutSetup;
		UpdateSetupStage();
	}

	private void btnContinueShortcut_Click(object sender, EventArgs e)
	{
		tbcSetupTabs.SelectedTab = tabDoneThanks;
		UpdateSetupStage();
	}

	private void UpdateSetupStage()
	{
		bool flag = false;
		if (lastIndex != tbcSetupTabs.SelectedIndex)
		{
			flag = true;
			lastIndex = tbcSetupTabs.SelectedIndex;
		}
		if (!flag)
		{
			return;
		}
		switch (tbcSetupTabs.SelectedIndex)
		{
		case 2:
			btnAgreeEULA.Focus();
			break;
		case 3:
		{
			if (Directory.Exists(parentTmpDir))
			{
				parentTmpExisted = true;
			}
			if (Directory.Exists(tmpDir))
			{
				Directory.Delete(tmpDir, recursive: true);
			}
			bool flag2 = false;
			if (Directory.Exists(haloTrialDir) && MessageBox.Show(this, "It appears you already have Halo CE Trial Installed, skip this step?", "Halo CE Trial Installed", MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk) == DialogResult.Yes)
			{
				flag2 = true;
			}
			Refresh();
			if (!flag2)
			{
				Thread.Sleep(1500);
				Process.Start(Path.Combine(Application.StartupPath, "Installers", "lotrialsetup1.exe")).WaitForExit();
				Refresh();
			}
			if (!Directory.Exists(haloTrialDir))
			{
				openFileDialog1.Title = "Halo CE Trial Not Found, Locate Halo.exe";
				openFileDialog1.Filter = "Executable Files (*.exe)|*.exe";
				openFileDialog1.DefaultExt = "exe";
				openFileDialog1.FileName = "";
				if (openFileDialog1.ShowDialog(this) == DialogResult.Cancel || openFileDialog1.FileName == "")
				{
					MessageBox.Show(this, "No Halo CE Directory Selected! Closing Installer", "Unable To Install", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					Close();
				}
				else
				{
					haloDir = Directory.GetParent(openFileDialog1.FileName).FullName;
					if (!File.Exists(Path.Combine(haloDir, "halo.exe")))
					{
						MessageBox.Show(this, "Invalid Halo CE Directory Selected! Closing Installer", "Unable To Install", MessageBoxButtons.OK, MessageBoxIcon.Hand);
						Close();
					}
				}
			}
			else
			{
				haloDir = haloTrialDir;
			}
			if (haloDir != "" && !bypassPresetup && Directory.Exists(haloDir))
			{
				string[] files = Directory.GetFiles(Path.Combine(Application.StartupPath, "TrialOverwrites", "maps"));
				foreach (string text6 in files)
				{
					File.Copy(text6, Path.Combine(haloDir, "maps", Path.GetFileName(text6)), overwrite: true);
				}
			}
			picLoadTrial1.Visible = false;
			btnContinueTrialStep1.Enabled = true;
			break;
		}
		case 4:
			if (!bypassPresetup)
			{
				if (!Directory.Exists(tmpDir))
				{
					Directory.CreateDirectory(tmpDir);
				}
				string text4 = "hce.exe";
				string text5 = ExtractResource("hce", ".exe");
				if (text5 != "" && Directory.Exists(haloDir) && File.Exists(Path.Combine(haloDir, text4.Replace("ce", "alo"))))
				{
					File.Copy(Path.Combine(haloDir, text4.Replace("ce", "alo")), Path.Combine(Application.StartupPath, "h_e.bak"), overwrite: true);
					if (!ReplaceHaloExe(Path.Combine(haloDir, text4.Replace("ce", "alo")), text5))
					{
						CrashOut();
						return;
					}
				}
				else if (text5 == "")
				{
					CrashOut();
				}
				if (Directory.Exists(tmpDir))
				{
					Directory.Delete(tmpDir, recursive: true);
				}
				if (!parentTmpExisted && Directory.Exists(parentTmpDir))
				{
					Directory.Delete(parentTmpDir, recursive: true);
				}
			}
			Refresh();
			Thread.Sleep(1500);
			Process.Start(Path.Combine(Application.StartupPath, "Installers", "HWXR_TrialPatcher.exe")).WaitForExit();
			Refresh();
			picLoadTrial2.Visible = false;
			btnContinueTrialStep2.Enabled = true;
			break;
		case 5:
			if (haloDir == "")
			{
				openFileDialog1.Title = "Select Your Halo CE Retail Installation Halo.exe";
				openFileDialog1.Filter = "Executable Files (*.exe)|*.exe";
				openFileDialog1.DefaultExt = "exe";
				openFileDialog1.FileName = "";
				if (openFileDialog1.ShowDialog(this) == DialogResult.Cancel || openFileDialog1.FileName == "")
				{
					MessageBox.Show(this, "No Halo CE Directory Selected! Closing Installer", "Unable To Install", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					Close();
				}
				else
				{
					haloDir = Directory.GetParent(openFileDialog1.FileName).FullName;
					if (!File.Exists(Path.Combine(haloDir, "halo.exe")))
					{
						MessageBox.Show(this, "Invalid Halo CE Directory Selected! Closing Installer", "Unable To Install", MessageBoxButtons.OK, MessageBoxIcon.Hand);
						Close();
					}
				}
			}
			if (!(haloDir != ""))
			{
				break;
			}
			if (!bypassPresetup)
			{
				if (!Directory.Exists(tmpDir))
				{
					Directory.CreateDirectory(tmpDir);
				}
				// WinlatorRequired holds Windows x64/x86 copies of ws2_32, ws2help, webservices and the
				// VC++ runtimes for C:\Windows. ARM (arm64ec) containers such as Proton 11 must keep
				// Wine's own ARM builds there, and this installer has ws2_32.dll loaded, so the copy
				// stopped with a sharing violation before the VR mod was installed
				if (!IsArmContainer())
				{
					string text = ExtractResource("WinlatorRequired");
					if (text != "")
					{
						fastZip.ExtractZip(text, sysDir, fileFilter);
					}
					else if (text == "")
					{
						CrashOut();
					}
				}
				try
				{
					if (Directory.Exists(haloDir))
					{
						string text2 = "";
						text2 = ((!installingTrial) ? ExtractResource("VRModRetail") : ExtractResource("VRModTrial"));
						if (text2 != "")
						{
							fastZip.ExtractZip(text2, haloDir, fileFilter);
						}
						else if (text2 == "")
						{
							CrashOut();
						}
					}
				}
				catch
				{
				}
				if (Directory.Exists(tmpDir))
				{
					Directory.Delete(tmpDir, recursive: true);
				}
				if (!parentTmpExisted && Directory.Exists(parentTmpDir))
				{
					Directory.Delete(parentTmpDir, recursive: true);
				}
			}
			try
			{
				if (installingTrial)
				{
					string text3 = Path.Combine(haloDir, "VR");
					if (Directory.Exists(text3))
					{
						using StreamWriter streamWriter = new StreamWriter(Path.Combine(text3, "istr.txt"), append: false);
						string value = Path.Combine(haloSaveDir, "savegames");
						streamWriter.Write(value);
					}
				}
			}
			catch
			{
			}
			Refresh();
			Thread.Sleep(1500);
			Process.Start(Path.Combine(Application.StartupPath, "Redistributables", "oalinst.exe")).WaitForExit();
			Refresh();
			picLoadPreReq1.Visible = false;
			btnContinuePreReq1.Enabled = true;
			break;
		case 6:
			if (Directory.Exists(haloSaveDir))
			{
				if (MessageBox.Show(this, "It appears you already have a Halo save file, overwrite? This is recommended if it's your first time installing the VR mod!", "Overwrite Save Files?", MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk) == DialogResult.Yes)
				{
					try
					{
						if (installingTrial)
						{
							fastZip.ExtractZip(Path.Combine(Application.StartupPath, "SaveFiles", "TrialSaveFile.zip"), myDocs, fileFilter);
						}
						else
						{
							fastZip.ExtractZip(Path.Combine(Application.StartupPath, "SaveFiles", "RetailSaveFile.zip"), myDocs, fileFilter);
						}
					}
					catch
					{
					}
				}
			}
			else if (!bypassPresetup)
			{
				try
				{
					if (installingTrial)
					{
						fastZip.ExtractZip(Path.Combine(Application.StartupPath, "SaveFiles", "TrialSaveFile.zip"), myDocs, fileFilter);
					}
					else
					{
						fastZip.ExtractZip(Path.Combine(Application.StartupPath, "SaveFiles", "RetailSaveFile.zip"), myDocs, fileFilter);
					}
				}
				catch
				{
				}
			}
			Refresh();
			Thread.Sleep(1500);
			Process.Start(Path.Combine(Application.StartupPath, "Redistributables", "VisualCppRedist_AIO_x86_x64.exe")).WaitForExit();
			Refresh();
			picLoadPreReq2.Visible = false;
			btnContinuePreReq2.Enabled = true;
			break;
		case 7:
			Refresh();
			Thread.Sleep(1000);
			btnTrialAdviceContinue.Enabled = true;
			break;
		case 8:
			Refresh();
			Thread.Sleep(1000);
			btnRetailAdviceAgree.Enabled = true;
			break;
		case 9:
			Refresh();
			Thread.Sleep(1000);
			btnControlsContinue.Enabled = true;
			break;
		case 10:
			Refresh();
			btnContinueShortcut.Focus();
			Thread.Sleep(1000);
			btnContinueShortcut.Enabled = true;
			break;
		case 11:
			Refresh();
			btnClose.Focus();
			Thread.Sleep(1000);
			btnClose.Enabled = true;
			break;
		case 0:
		case 1:
			break;
		}
	}

	private void CrashOut()
	{
		if (Directory.Exists(tmpDir))
		{
			Directory.Delete(tmpDir, recursive: true);
		}
		if (!parentTmpExisted && Directory.Exists(parentTmpDir))
		{
			Directory.Delete(parentTmpDir, recursive: true);
		}
		MessageBox.Show(this, "Unknown Error During Install! Closing Installer", "Unable To Install", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		Close();
	}

	// arm64ec Wine builds its 64-bit system DLLs for ARM64 (PE machine 0xAA64); x86 containers use 0x8664
	private bool IsArmContainer()
	{
		try
		{
			using (FileStream stream = new FileStream(Path.Combine(sysDir, "System32", "ntdll.dll"), FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
			using (BinaryReader reader = new BinaryReader(stream))
			{
				stream.Seek(60L, SeekOrigin.Begin);
				stream.Seek(reader.ReadInt32() + 4, SeekOrigin.Begin);
				return reader.ReadUInt16() == 0xAA64;
			}
		}
		catch
		{
			return false;
		}
	}

	//Wine refuses the delete (access denied) while halo.exe runs or another program still has it open,
	//so keep trying, then ask, instead of crashing the installer
	private bool ReplaceHaloExe(string target, string source)
	{
		//The trial installer can start Halo when it finishes, with no window to close, and Wine keeps a running exe from being deleted
		foreach (Process process in Process.GetProcessesByName("halo"))
		{
			try
			{
				process.Kill();
				process.WaitForExit(5000);
			}
			catch (Exception)
			{
			}
		}
		while (true)
		{
			for (int i = 0; i < 30; i++)
			{
				try
				{
					if (File.Exists(target))
					{
						File.SetAttributes(target, FileAttributes.Normal);
						File.Delete(target);
					}
					File.Move(source, target);
					return true;
				}
				catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
				{
					Thread.Sleep(500);
				}
			}
			if (MessageBox.Show(this, "Halo.exe Could Not Be Replaced, It May Still Be In Use.\n\nClose Any Halo Or Patcher Windows And Press Retry.", "HWXR Setup", MessageBoxButtons.RetryCancel, MessageBoxIcon.Exclamation) != DialogResult.Retry)
			{
				return false;
			}
		}
	}

	private string ExtractResource(string resName, string fFormat = ".zip", string fPath = "")
	{
		if (fPath == "")
		{
			fPath = tmpDir;
		}
		string text = Path.Combine(fPath, resName + fFormat);
		try
		{
			byte[] array = (byte[])Resources.ResourceManager.GetObject(resName, originalCulture);
			using (FileStream fileStream = new FileStream(text, FileMode.CreateNew, FileAccess.Write))
			{
				byte[] array2 = array;
				fileStream.Write(array2, 0, array2.Length);
				fileStream.Close();
				fileStream.Dispose();
			}
			return text;
		}
		catch (Exception ex)
		{
			MessageBox.Show("Error Extracting Resource [" + resName + "]: " + ex.Message);
		}
		return "";
	}

	private void txtEULAs_TextChanged(object sender, EventArgs e)
	{
	}

	private void btnHWXRConfTool_Click(object sender, EventArgs e)
	{
		string text = Path.Combine(haloDir, "VR", "HWXR_ConfEdit.exe");
		if (Directory.Exists(haloDir) && File.Exists(text))
		{
			Process.Start(text).WaitForExit();
			Refresh();
		}
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && components != null)
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	private void InitializeComponent()
	{
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(HaloCE_WXR_Setup.Form1));
		this.tbcSetupTabs = new System.Windows.Forms.TabControl();
		this.tabBegin = new System.Windows.Forms.TabPage();
		this.label5 = new System.Windows.Forms.Label();
		this.btnBegin = new System.Windows.Forms.Button();
		this.label2 = new System.Windows.Forms.Label();
		this.label1 = new System.Windows.Forms.Label();
		this.tabInstallType = new System.Windows.Forms.TabPage();
		this.label27 = new System.Windows.Forms.Label();
		this.label8 = new System.Windows.Forms.Label();
		this.label7 = new System.Windows.Forms.Label();
		this.label6 = new System.Windows.Forms.Label();
		this.btnInstallTrial = new System.Windows.Forms.Button();
		this.btnInstallMod = new System.Windows.Forms.Button();
		this.label4 = new System.Windows.Forms.Label();
		this.label3 = new System.Windows.Forms.Label();
		this.tabEULAs = new System.Windows.Forms.TabPage();
		this.txtEULAs = new System.Windows.Forms.TextBox();
		this.btnAgreeEULA = new System.Windows.Forms.Button();
		this.label9 = new System.Windows.Forms.Label();
		this.tabTrialStep1 = new System.Windows.Forms.TabPage();
		this.label45 = new System.Windows.Forms.Label();
		this.label44 = new System.Windows.Forms.Label();
		this.btnContinueTrialStep1 = new System.Windows.Forms.Button();
		this.label12 = new System.Windows.Forms.Label();
		this.label11 = new System.Windows.Forms.Label();
		this.label10 = new System.Windows.Forms.Label();
		this.picLoadTrial1 = new System.Windows.Forms.PictureBox();
		this.tabTrialStep2 = new System.Windows.Forms.TabPage();
		this.label15 = new System.Windows.Forms.Label();
		this.btnContinueTrialStep2 = new System.Windows.Forms.Button();
		this.label14 = new System.Windows.Forms.Label();
		this.picLoadTrial2 = new System.Windows.Forms.PictureBox();
		this.label13 = new System.Windows.Forms.Label();
		this.tabPreReqs1 = new System.Windows.Forms.TabPage();
		this.btnContinuePreReq1 = new System.Windows.Forms.Button();
		this.label17 = new System.Windows.Forms.Label();
		this.picLoadPreReq1 = new System.Windows.Forms.PictureBox();
		this.label16 = new System.Windows.Forms.Label();
		this.tabPreReqs2 = new System.Windows.Forms.TabPage();
		this.btnContinuePreReq2 = new System.Windows.Forms.Button();
		this.label18 = new System.Windows.Forms.Label();
		this.picLoadPreReq2 = new System.Windows.Forms.PictureBox();
		this.label19 = new System.Windows.Forms.Label();
		this.tabTrialAdvice = new System.Windows.Forms.TabPage();
		this.label21 = new System.Windows.Forms.Label();
		this.btnTrialAdviceContinue = new System.Windows.Forms.Button();
		this.label24 = new System.Windows.Forms.Label();
		this.label23 = new System.Windows.Forms.Label();
		this.label22 = new System.Windows.Forms.Label();
		this.label20 = new System.Windows.Forms.Label();
		this.tabRetailAdvice = new System.Windows.Forms.TabPage();
		this.label30 = new System.Windows.Forms.Label();
		this.btnRetailAdviceAgree = new System.Windows.Forms.Button();
		this.label29 = new System.Windows.Forms.Label();
		this.label28 = new System.Windows.Forms.Label();
		this.tabControls = new System.Windows.Forms.TabPage();
		this.label47 = new System.Windows.Forms.Label();
		this.label43 = new System.Windows.Forms.Label();
		this.label42 = new System.Windows.Forms.Label();
		this.label41 = new System.Windows.Forms.Label();
		this.label40 = new System.Windows.Forms.Label();
		this.label39 = new System.Windows.Forms.Label();
		this.label38 = new System.Windows.Forms.Label();
		this.label37 = new System.Windows.Forms.Label();
		this.label36 = new System.Windows.Forms.Label();
		this.label35 = new System.Windows.Forms.Label();
		this.label34 = new System.Windows.Forms.Label();
		this.label33 = new System.Windows.Forms.Label();
		this.label32 = new System.Windows.Forms.Label();
		this.label31 = new System.Windows.Forms.Label();
		this.btnControlsContinue = new System.Windows.Forms.Button();
		this.tabShortcutSetup = new System.Windows.Forms.TabPage();
		this.label46 = new System.Windows.Forms.Label();
		this.btnContinueShortcut = new System.Windows.Forms.Button();
		this.tabDoneThanks = new System.Windows.Forms.TabPage();
		this.btnHWXRConfTool = new System.Windows.Forms.Button();
		this.txtDoneThanks = new System.Windows.Forms.TextBox();
		this.label26 = new System.Windows.Forms.Label();
		this.btnClose = new System.Windows.Forms.Button();
		this.label25 = new System.Windows.Forms.Label();
		this.folderBrowserDialog1 = new System.Windows.Forms.FolderBrowserDialog();
		this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
		this.tbcSetupTabs.SuspendLayout();
		this.tabBegin.SuspendLayout();
		this.tabInstallType.SuspendLayout();
		this.tabEULAs.SuspendLayout();
		this.tabTrialStep1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.picLoadTrial1).BeginInit();
		this.tabTrialStep2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.picLoadTrial2).BeginInit();
		this.tabPreReqs1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.picLoadPreReq1).BeginInit();
		this.tabPreReqs2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.picLoadPreReq2).BeginInit();
		this.tabTrialAdvice.SuspendLayout();
		this.tabRetailAdvice.SuspendLayout();
		this.tabControls.SuspendLayout();
		this.tabShortcutSetup.SuspendLayout();
		this.tabDoneThanks.SuspendLayout();
		base.SuspendLayout();
		this.tbcSetupTabs.Controls.Add(this.tabBegin);
		this.tbcSetupTabs.Controls.Add(this.tabInstallType);
		this.tbcSetupTabs.Controls.Add(this.tabEULAs);
		this.tbcSetupTabs.Controls.Add(this.tabTrialStep1);
		this.tbcSetupTabs.Controls.Add(this.tabTrialStep2);
		this.tbcSetupTabs.Controls.Add(this.tabPreReqs1);
		this.tbcSetupTabs.Controls.Add(this.tabPreReqs2);
		this.tbcSetupTabs.Controls.Add(this.tabTrialAdvice);
		this.tbcSetupTabs.Controls.Add(this.tabRetailAdvice);
		this.tbcSetupTabs.Controls.Add(this.tabControls);
		this.tbcSetupTabs.Controls.Add(this.tabShortcutSetup);
		this.tbcSetupTabs.Controls.Add(this.tabDoneThanks);
		this.tbcSetupTabs.Location = new System.Drawing.Point(0, 0);
		this.tbcSetupTabs.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
		this.tbcSetupTabs.Name = "tbcSetupTabs";
		this.tbcSetupTabs.SelectedIndex = 0;
		this.tbcSetupTabs.Size = new System.Drawing.Size(975, 600);
		this.tbcSetupTabs.TabIndex = 0;
		this.tbcSetupTabs.TabStop = false;
		this.tabBegin.BackgroundImage = HaloCE_WXR_Setup.Properties.Resources.panel_2;
		this.tabBegin.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this.tabBegin.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.tabBegin.Controls.Add(this.label5);
		this.tabBegin.Controls.Add(this.btnBegin);
		this.tabBegin.Controls.Add(this.label2);
		this.tabBegin.Controls.Add(this.label1);
		this.tabBegin.Location = new System.Drawing.Point(4, 22);
		this.tabBegin.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
		this.tabBegin.Name = "tabBegin";
		this.tabBegin.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
		this.tabBegin.Size = new System.Drawing.Size(967, 574);
		this.tabBegin.TabIndex = 0;
		this.tabBegin.Text = "Begin";
		this.tabBegin.UseVisualStyleBackColor = true;
		this.label5.BackColor = System.Drawing.Color.FromArgb(8, 19, 30);
		this.label5.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Bold);
		this.label5.ForeColor = System.Drawing.Color.White;
		this.label5.Location = new System.Drawing.Point(61, 393);
		this.label5.Name = "label5";
		this.label5.Size = new System.Drawing.Size(867, 66);
		this.label5.TabIndex = 3;
		this.label5.Text = "NOTE: This Is An Unofficial Mod, It Is Not Distributed Or Supported By Bungie And/Or Microsoft Game Studios.\r\nOwnership Of A Legal Copy Of The Original Halo CE Is Required To Use HWXR";
		this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.btnBegin.Font = new System.Drawing.Font("Segoe UI", 14f, System.Drawing.FontStyle.Bold);
		this.btnBegin.Location = new System.Drawing.Point(673, 305);
		this.btnBegin.Name = "btnBegin";
		this.btnBegin.Size = new System.Drawing.Size(131, 48);
		this.btnBegin.TabIndex = 2;
		this.btnBegin.Text = "Begin";
		this.btnBegin.UseVisualStyleBackColor = true;
		this.btnBegin.Click += new System.EventHandler(btnBegin_Click);
		this.label2.BackColor = System.Drawing.Color.FromArgb(8, 19, 30);
		this.label2.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Bold);
		this.label2.ForeColor = System.Drawing.Color.White;
		this.label2.Location = new System.Drawing.Point(151, 315);
		this.label2.Name = "label2";
		this.label2.Size = new System.Drawing.Size(516, 31);
		this.label2.TabIndex = 1;
		this.label2.Text = "Please Run This Inside Your Winlator Container And Click \"Begin\"";
		this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.label1.BackColor = System.Drawing.Color.FromArgb(8, 19, 30);
		this.label1.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Bold);
		this.label1.ForeColor = System.Drawing.Color.White;
		this.label1.Location = new System.Drawing.Point(232, 247);
		this.label1.Name = "label1";
		this.label1.Size = new System.Drawing.Size(498, 27);
		this.label1.TabIndex = 0;
		this.label1.Text = "Welcome to the Halo CE WinlatorXR PC VR Mod Installer";
		this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.tabInstallType.BackgroundImage = HaloCE_WXR_Setup.Properties.Resources.panel_1;
		this.tabInstallType.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this.tabInstallType.Controls.Add(this.label27);
		this.tabInstallType.Controls.Add(this.label8);
		this.tabInstallType.Controls.Add(this.label7);
		this.tabInstallType.Controls.Add(this.label6);
		this.tabInstallType.Controls.Add(this.btnInstallTrial);
		this.tabInstallType.Controls.Add(this.btnInstallMod);
		this.tabInstallType.Controls.Add(this.label4);
		this.tabInstallType.Controls.Add(this.label3);
		this.tabInstallType.Location = new System.Drawing.Point(4, 22);
		this.tabInstallType.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
		this.tabInstallType.Name = "tabInstallType";
		this.tabInstallType.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
		this.tabInstallType.Size = new System.Drawing.Size(967, 574);
		this.tabInstallType.TabIndex = 1;
		this.tabInstallType.Text = "InstallType";
		this.tabInstallType.UseVisualStyleBackColor = true;
		this.label27.BackColor = System.Drawing.Color.FromArgb(8, 19, 30);
		this.label27.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, 0);
		this.label27.ForeColor = System.Drawing.Color.White;
		this.label27.Location = new System.Drawing.Point(482, 499);
		this.label27.Name = "label27";
		this.label27.Size = new System.Drawing.Size(470, 31);
		this.label27.TabIndex = 18;
		this.label27.Text = "Multiplayer *should work*, thanks to the work of MasoElCaveman!";
		this.label27.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.label8.BackColor = System.Drawing.Color.FromArgb(8, 19, 30);
		this.label8.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Bold);
		this.label8.ForeColor = System.Drawing.Color.IndianRed;
		this.label8.Location = new System.Drawing.Point(454, 418);
		this.label8.Name = "label8";
		this.label8.Size = new System.Drawing.Size(498, 46);
		this.label8.TabIndex = 7;
		this.label8.Text = "NOTE: To Uninstall Halo CE WinlatorXR, Delete Your Container";
		this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.label7.BackColor = System.Drawing.Color.FromArgb(8, 19, 30);
		this.label7.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, 0);
		this.label7.ForeColor = System.Drawing.Color.White;
		this.label7.Location = new System.Drawing.Point(461, 186);
		this.label7.Name = "label7";
		this.label7.Size = new System.Drawing.Size(491, 57);
		this.label7.TabIndex = 6;
		this.label7.Text = "This Will Install/Overwrite Save Data With Checkpoints\r\n To Start From Any Level Of The Campaign";
		this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.label6.BackColor = System.Drawing.Color.FromArgb(8, 19, 30);
		this.label6.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, 0);
		this.label6.ForeColor = System.Drawing.Color.White;
		this.label6.Location = new System.Drawing.Point(458, 333);
		this.label6.Name = "label6";
		this.label6.Size = new System.Drawing.Size(494, 75);
		this.label6.TabIndex = 5;
		this.label6.Text = "The Trial Only Contains The \"Silent Cartographer\" Campaign Map\r\nAnd The \"Blood Gulch\" Multiplayer Map\r\nAttempting To Load Any Other Story Map Will Crash The Game";
		this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.btnInstallTrial.Font = new System.Drawing.Font("Segoe UI", 14f, System.Drawing.FontStyle.Bold);
		this.btnInstallTrial.Location = new System.Drawing.Point(287, 332);
		this.btnInstallTrial.Name = "btnInstallTrial";
		this.btnInstallTrial.Size = new System.Drawing.Size(146, 64);
		this.btnInstallTrial.TabIndex = 4;
		this.btnInstallTrial.Text = "Install Trial";
		this.btnInstallTrial.UseVisualStyleBackColor = true;
		this.btnInstallTrial.Click += new System.EventHandler(btnInstallTrial_Click);
		this.btnInstallMod.Font = new System.Drawing.Font("Segoe UI", 14f, System.Drawing.FontStyle.Bold);
		this.btnInstallMod.Location = new System.Drawing.Point(287, 186);
		this.btnInstallMod.Name = "btnInstallMod";
		this.btnInstallMod.Size = new System.Drawing.Size(146, 64);
		this.btnInstallMod.TabIndex = 3;
		this.btnInstallMod.Text = "Mod Retail";
		this.btnInstallMod.UseVisualStyleBackColor = true;
		this.btnInstallMod.Click += new System.EventHandler(btnInstallMod_Click);
		this.label4.BackColor = System.Drawing.Color.FromArgb(8, 19, 30);
		this.label4.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Bold);
		this.label4.ForeColor = System.Drawing.Color.White;
		this.label4.Location = new System.Drawing.Point(283, 135);
		this.label4.Name = "label4";
		this.label4.Size = new System.Drawing.Size(669, 32);
		this.label4.TabIndex = 2;
		this.label4.Text = "If You Already Have Halo Combat Evolved Retail Edition Installed, Click \"Mod Retail\"";
		this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.label3.BackColor = System.Drawing.Color.FromArgb(8, 19, 30);
		this.label3.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Bold);
		this.label3.ForeColor = System.Drawing.Color.White;
		this.label3.Location = new System.Drawing.Point(283, 263);
		this.label3.Name = "label3";
		this.label3.Size = new System.Drawing.Size(669, 59);
		this.label3.TabIndex = 1;
		this.label3.Text = "Otherwise, Click \"Install Trial\" To Install The Official Trial And VR Mod Together";
		this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.tabEULAs.BackgroundImage = HaloCE_WXR_Setup.Properties.Resources.panel_5;
		this.tabEULAs.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this.tabEULAs.Controls.Add(this.txtEULAs);
		this.tabEULAs.Controls.Add(this.btnAgreeEULA);
		this.tabEULAs.Controls.Add(this.label9);
		this.tabEULAs.Location = new System.Drawing.Point(4, 22);
		this.tabEULAs.Name = "tabEULAs";
		this.tabEULAs.Padding = new System.Windows.Forms.Padding(3);
		this.tabEULAs.Size = new System.Drawing.Size(967, 574);
		this.tabEULAs.TabIndex = 2;
		this.tabEULAs.Text = "EULAs";
		this.tabEULAs.UseVisualStyleBackColor = true;
		this.txtEULAs.BackColor = System.Drawing.Color.MidnightBlue;
		this.txtEULAs.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
		this.txtEULAs.ForeColor = System.Drawing.Color.White;
		this.txtEULAs.Location = new System.Drawing.Point(22, 150);
		this.txtEULAs.Multiline = true;
		this.txtEULAs.Name = "txtEULAs";
		this.txtEULAs.ReadOnly = true;
		this.txtEULAs.ScrollBars = System.Windows.Forms.ScrollBars.Both;
		this.txtEULAs.Size = new System.Drawing.Size(930, 307);
		this.txtEULAs.TabIndex = 6;
		this.txtEULAs.TabStop = false;
		this.txtEULAs.Text = resources.GetString("txtEULAs.Text");
		this.txtEULAs.TextChanged += new System.EventHandler(txtEULAs_TextChanged);
		this.btnAgreeEULA.Font = new System.Drawing.Font("Segoe UI", 14f, System.Drawing.FontStyle.Bold);
		this.btnAgreeEULA.Location = new System.Drawing.Point(740, 495);
		this.btnAgreeEULA.Name = "btnAgreeEULA";
		this.btnAgreeEULA.Size = new System.Drawing.Size(212, 32);
		this.btnAgreeEULA.TabIndex = 5;
		this.btnAgreeEULA.Text = "Agree And Continue";
		this.btnAgreeEULA.UseVisualStyleBackColor = true;
		this.btnAgreeEULA.Click += new System.EventHandler(btnAgreeEULA_Click);
		this.label9.BackColor = System.Drawing.Color.FromArgb(8, 19, 30);
		this.label9.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Bold);
		this.label9.ForeColor = System.Drawing.Color.White;
		this.label9.Location = new System.Drawing.Point(18, 106);
		this.label9.Name = "label9";
		this.label9.Size = new System.Drawing.Size(602, 29);
		this.label9.TabIndex = 3;
		this.label9.Text = "Please Read And Agree To All End User License Agreements To Continue...";
		this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.tabTrialStep1.BackgroundImage = HaloCE_WXR_Setup.Properties.Resources.panel_3b;
		this.tabTrialStep1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this.tabTrialStep1.Controls.Add(this.label45);
		this.tabTrialStep1.Controls.Add(this.label44);
		this.tabTrialStep1.Controls.Add(this.btnContinueTrialStep1);
		this.tabTrialStep1.Controls.Add(this.label12);
		this.tabTrialStep1.Controls.Add(this.label11);
		this.tabTrialStep1.Controls.Add(this.label10);
		this.tabTrialStep1.Controls.Add(this.picLoadTrial1);
		this.tabTrialStep1.Location = new System.Drawing.Point(4, 22);
		this.tabTrialStep1.Name = "tabTrialStep1";
		this.tabTrialStep1.Padding = new System.Windows.Forms.Padding(3);
		this.tabTrialStep1.Size = new System.Drawing.Size(967, 574);
		this.tabTrialStep1.TabIndex = 3;
		this.tabTrialStep1.Text = "TrialStep1";
		this.tabTrialStep1.UseVisualStyleBackColor = true;
		this.label45.BackColor = System.Drawing.Color.FromArgb(8, 19, 30);
		this.label45.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Bold);
		this.label45.ForeColor = System.Drawing.Color.White;
		this.label45.Location = new System.Drawing.Point(575, 365);
		this.label45.Name = "label45";
		this.label45.Size = new System.Drawing.Size(374, 42);
		this.label45.TabIndex = 10;
		this.label45.Text = "(Do Not Worry About Any Errors At This Point)";
		this.label44.BackColor = System.Drawing.Color.FromArgb(8, 19, 30);
		this.label44.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Bold);
		this.label44.ForeColor = System.Drawing.Color.White;
		this.label44.Location = new System.Drawing.Point(567, 429);
		this.label44.Name = "label44";
		this.label44.Size = new System.Drawing.Size(385, 39);
		this.label44.TabIndex = 9;
		this.label44.Text = "Click \"Continue\" When Installation Has Finished";
		this.label44.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.btnContinueTrialStep1.Enabled = false;
		this.btnContinueTrialStep1.Font = new System.Drawing.Font("Segoe UI", 14f, System.Drawing.FontStyle.Bold);
		this.btnContinueTrialStep1.Location = new System.Drawing.Point(806, 495);
		this.btnContinueTrialStep1.Name = "btnContinueTrialStep1";
		this.btnContinueTrialStep1.Size = new System.Drawing.Size(146, 32);
		this.btnContinueTrialStep1.TabIndex = 6;
		this.btnContinueTrialStep1.Text = "Continue";
		this.btnContinueTrialStep1.UseVisualStyleBackColor = true;
		this.btnContinueTrialStep1.Click += new System.EventHandler(btnContinueTrialStep1_Click);
		this.label12.BackColor = System.Drawing.Color.FromArgb(8, 19, 30);
		this.label12.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Bold);
		this.label12.ForeColor = System.Drawing.Color.White;
		this.label12.Location = new System.Drawing.Point(426, 263);
		this.label12.Name = "label12";
		this.label12.Size = new System.Drawing.Size(512, 62);
		this.label12.TabIndex = 5;
		this.label12.Text = "When Installation Has Finished, Run The Trial Version At Least Once To Accept Its EULA\r\n";
		this.label11.BackColor = System.Drawing.Color.FromArgb(8, 19, 30);
		this.label11.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Bold);
		this.label11.ForeColor = System.Drawing.Color.White;
		this.label11.Location = new System.Drawing.Point(426, 163);
		this.label11.Name = "label11";
		this.label11.Size = new System.Drawing.Size(451, 77);
		this.label11.TabIndex = 4;
		this.label11.Text = "-It Is Recommended To Install To Its Default Location\r\n\r\n-You Can Also Uncheck The \"GameSpy Arcade\" Box\r\n";
		this.label10.BackColor = System.Drawing.Color.FromArgb(8, 19, 30);
		this.label10.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Bold);
		this.label10.ForeColor = System.Drawing.Color.White;
		this.label10.Location = new System.Drawing.Point(426, 114);
		this.label10.Name = "label10";
		this.label10.Size = new System.Drawing.Size(377, 34);
		this.label10.TabIndex = 3;
		this.label10.Text = "The Halo CE Trial Installer Is About To Open...";
		this.picLoadTrial1.BackColor = System.Drawing.Color.FromArgb(8, 19, 30);
		this.picLoadTrial1.Image = HaloCE_WXR_Setup.Properties.Resources.progress_bar_dark;
		this.picLoadTrial1.Location = new System.Drawing.Point(344, 495);
		this.picLoadTrial1.Name = "picLoadTrial1";
		this.picLoadTrial1.Size = new System.Drawing.Size(272, 32);
		this.picLoadTrial1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
		this.picLoadTrial1.TabIndex = 0;
		this.picLoadTrial1.TabStop = false;
		this.tabTrialStep2.BackgroundImage = HaloCE_WXR_Setup.Properties.Resources.panel_4;
		this.tabTrialStep2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this.tabTrialStep2.Controls.Add(this.label15);
		this.tabTrialStep2.Controls.Add(this.btnContinueTrialStep2);
		this.tabTrialStep2.Controls.Add(this.label14);
		this.tabTrialStep2.Controls.Add(this.picLoadTrial2);
		this.tabTrialStep2.Controls.Add(this.label13);
		this.tabTrialStep2.Location = new System.Drawing.Point(4, 22);
		this.tabTrialStep2.Name = "tabTrialStep2";
		this.tabTrialStep2.Padding = new System.Windows.Forms.Padding(3);
		this.tabTrialStep2.Size = new System.Drawing.Size(967, 574);
		this.tabTrialStep2.TabIndex = 4;
		this.tabTrialStep2.Text = "TrialStep2";
		this.tabTrialStep2.UseVisualStyleBackColor = true;
		this.label15.BackColor = System.Drawing.Color.FromArgb(8, 19, 30);
		this.label15.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Bold);
		this.label15.ForeColor = System.Drawing.Color.White;
		this.label15.Location = new System.Drawing.Point(429, 162);
		this.label15.Name = "label15";
		this.label15.Size = new System.Drawing.Size(519, 65);
		this.label15.TabIndex = 10;
		this.label15.Text = "- If You Did Not Use The Default, Find The New Install Directory And Select The \"Maps\" Folder\r\n";
		this.label15.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.btnContinueTrialStep2.Enabled = false;
		this.btnContinueTrialStep2.Font = new System.Drawing.Font("Segoe UI", 14f, System.Drawing.FontStyle.Bold);
		this.btnContinueTrialStep2.Location = new System.Drawing.Point(806, 495);
		this.btnContinueTrialStep2.Name = "btnContinueTrialStep2";
		this.btnContinueTrialStep2.Size = new System.Drawing.Size(146, 32);
		this.btnContinueTrialStep2.TabIndex = 9;
		this.btnContinueTrialStep2.Text = "Continue";
		this.btnContinueTrialStep2.UseVisualStyleBackColor = true;
		this.btnContinueTrialStep2.Click += new System.EventHandler(btnContinueTrialStep2_Click);
		this.label14.BackColor = System.Drawing.Color.FromArgb(8, 19, 30);
		this.label14.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Bold);
		this.label14.ForeColor = System.Drawing.Color.White;
		this.label14.Location = new System.Drawing.Point(564, 429);
		this.label14.Name = "label14";
		this.label14.Size = new System.Drawing.Size(385, 39);
		this.label14.TabIndex = 8;
		this.label14.Text = "Click \"Continue\" When Installation Has Finished";
		this.label14.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.picLoadTrial2.BackColor = System.Drawing.Color.FromArgb(8, 19, 30);
		this.picLoadTrial2.Image = HaloCE_WXR_Setup.Properties.Resources.progress_bar_dark;
		this.picLoadTrial2.Location = new System.Drawing.Point(344, 495);
		this.picLoadTrial2.Name = "picLoadTrial2";
		this.picLoadTrial2.Size = new System.Drawing.Size(272, 32);
		this.picLoadTrial2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
		this.picLoadTrial2.TabIndex = 7;
		this.picLoadTrial2.TabStop = false;
		this.label13.BackColor = System.Drawing.Color.FromArgb(8, 19, 30);
		this.label13.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Bold);
		this.label13.ForeColor = System.Drawing.Color.White;
		this.label13.Location = new System.Drawing.Point(429, 117);
		this.label13.Name = "label13";
		this.label13.Size = new System.Drawing.Size(366, 35);
		this.label13.TabIndex = 4;
		this.label13.Text = "The Halo CE Trial Patcher Is About To Open...";
		this.label13.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.tabPreReqs1.BackgroundImage = HaloCE_WXR_Setup.Properties.Resources.panel_7;
		this.tabPreReqs1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this.tabPreReqs1.Controls.Add(this.btnContinuePreReq1);
		this.tabPreReqs1.Controls.Add(this.label17);
		this.tabPreReqs1.Controls.Add(this.picLoadPreReq1);
		this.tabPreReqs1.Controls.Add(this.label16);
		this.tabPreReqs1.Location = new System.Drawing.Point(4, 22);
		this.tabPreReqs1.Name = "tabPreReqs1";
		this.tabPreReqs1.Padding = new System.Windows.Forms.Padding(3);
		this.tabPreReqs1.Size = new System.Drawing.Size(967, 574);
		this.tabPreReqs1.TabIndex = 5;
		this.tabPreReqs1.Text = "PreReqs1";
		this.tabPreReqs1.UseVisualStyleBackColor = true;
		this.btnContinuePreReq1.Enabled = false;
		this.btnContinuePreReq1.Font = new System.Drawing.Font("Segoe UI", 14f, System.Drawing.FontStyle.Bold);
		this.btnContinuePreReq1.Location = new System.Drawing.Point(806, 495);
		this.btnContinuePreReq1.Name = "btnContinuePreReq1";
		this.btnContinuePreReq1.Size = new System.Drawing.Size(146, 32);
		this.btnContinuePreReq1.TabIndex = 12;
		this.btnContinuePreReq1.Text = "Continue";
		this.btnContinuePreReq1.UseVisualStyleBackColor = true;
		this.btnContinuePreReq1.Click += new System.EventHandler(btnContinuePreReq1_Click);
		this.label17.BackColor = System.Drawing.Color.FromArgb(8, 19, 30);
		this.label17.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Bold);
		this.label17.ForeColor = System.Drawing.Color.White;
		this.label17.Location = new System.Drawing.Point(564, 429);
		this.label17.Name = "label17";
		this.label17.Size = new System.Drawing.Size(385, 39);
		this.label17.TabIndex = 11;
		this.label17.Text = "Click \"Continue\" When Installation Has Finished";
		this.label17.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.picLoadPreReq1.BackColor = System.Drawing.Color.FromArgb(8, 19, 30);
		this.picLoadPreReq1.Image = HaloCE_WXR_Setup.Properties.Resources.progress_bar_dark;
		this.picLoadPreReq1.Location = new System.Drawing.Point(344, 495);
		this.picLoadPreReq1.Name = "picLoadPreReq1";
		this.picLoadPreReq1.Size = new System.Drawing.Size(272, 32);
		this.picLoadPreReq1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
		this.picLoadPreReq1.TabIndex = 10;
		this.picLoadPreReq1.TabStop = false;
		this.label16.BackColor = System.Drawing.Color.FromArgb(8, 19, 30);
		this.label16.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Bold);
		this.label16.ForeColor = System.Drawing.Color.White;
		this.label16.Location = new System.Drawing.Point(458, 145);
		this.label16.Name = "label16";
		this.label16.Size = new System.Drawing.Size(343, 44);
		this.label16.TabIndex = 4;
		this.label16.Text = "The OpenAL Installer Is About To Open...";
		this.label16.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.tabPreReqs2.BackgroundImage = HaloCE_WXR_Setup.Properties.Resources.panel_8;
		this.tabPreReqs2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this.tabPreReqs2.Controls.Add(this.btnContinuePreReq2);
		this.tabPreReqs2.Controls.Add(this.label18);
		this.tabPreReqs2.Controls.Add(this.picLoadPreReq2);
		this.tabPreReqs2.Controls.Add(this.label19);
		this.tabPreReqs2.Location = new System.Drawing.Point(4, 22);
		this.tabPreReqs2.Name = "tabPreReqs2";
		this.tabPreReqs2.Padding = new System.Windows.Forms.Padding(3);
		this.tabPreReqs2.Size = new System.Drawing.Size(967, 574);
		this.tabPreReqs2.TabIndex = 6;
		this.tabPreReqs2.Text = "PreReqs2";
		this.tabPreReqs2.UseVisualStyleBackColor = true;
		this.btnContinuePreReq2.Enabled = false;
		this.btnContinuePreReq2.Font = new System.Drawing.Font("Segoe UI", 14f, System.Drawing.FontStyle.Bold);
		this.btnContinuePreReq2.Location = new System.Drawing.Point(806, 495);
		this.btnContinuePreReq2.Name = "btnContinuePreReq2";
		this.btnContinuePreReq2.Size = new System.Drawing.Size(146, 32);
		this.btnContinuePreReq2.TabIndex = 16;
		this.btnContinuePreReq2.Text = "Continue";
		this.btnContinuePreReq2.UseVisualStyleBackColor = true;
		this.btnContinuePreReq2.Click += new System.EventHandler(btnContinuePreReq2_Click);
		this.label18.BackColor = System.Drawing.Color.FromArgb(8, 19, 30);
		this.label18.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Bold);
		this.label18.ForeColor = System.Drawing.Color.White;
		this.label18.Location = new System.Drawing.Point(564, 429);
		this.label18.Name = "label18";
		this.label18.Size = new System.Drawing.Size(385, 39);
		this.label18.TabIndex = 15;
		this.label18.Text = "Click \"Continue\" When Installation Has Finished";
		this.label18.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.picLoadPreReq2.BackColor = System.Drawing.Color.FromArgb(8, 19, 30);
		this.picLoadPreReq2.Image = HaloCE_WXR_Setup.Properties.Resources.progress_bar_dark;
		this.picLoadPreReq2.Location = new System.Drawing.Point(344, 495);
		this.picLoadPreReq2.Name = "picLoadPreReq2";
		this.picLoadPreReq2.Size = new System.Drawing.Size(272, 32);
		this.picLoadPreReq2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
		this.picLoadPreReq2.TabIndex = 14;
		this.picLoadPreReq2.TabStop = false;
		this.label19.BackColor = System.Drawing.Color.FromArgb(8, 19, 30);
		this.label19.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Bold);
		this.label19.ForeColor = System.Drawing.Color.White;
		this.label19.Location = new System.Drawing.Point(409, 125);
		this.label19.Name = "label19";
		this.label19.Size = new System.Drawing.Size(484, 42);
		this.label19.TabIndex = 13;
		this.label19.Text = "The Visual C++ Redistributable Installer Is About To Open...";
		this.label19.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.tabTrialAdvice.BackgroundImage = HaloCE_WXR_Setup.Properties.Resources.panel_6;
		this.tabTrialAdvice.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this.tabTrialAdvice.Controls.Add(this.label21);
		this.tabTrialAdvice.Controls.Add(this.btnTrialAdviceContinue);
		this.tabTrialAdvice.Controls.Add(this.label24);
		this.tabTrialAdvice.Controls.Add(this.label23);
		this.tabTrialAdvice.Controls.Add(this.label22);
		this.tabTrialAdvice.Controls.Add(this.label20);
		this.tabTrialAdvice.Location = new System.Drawing.Point(4, 22);
		this.tabTrialAdvice.Name = "tabTrialAdvice";
		this.tabTrialAdvice.Padding = new System.Windows.Forms.Padding(3);
		this.tabTrialAdvice.Size = new System.Drawing.Size(967, 574);
		this.tabTrialAdvice.TabIndex = 8;
		this.tabTrialAdvice.Text = "TrialAdvice";
		this.tabTrialAdvice.UseVisualStyleBackColor = true;
		this.label21.BackColor = System.Drawing.Color.FromArgb(8, 19, 30);
		this.label21.Font = new System.Drawing.Font("Segoe UI", 10f, System.Drawing.FontStyle.Bold);
		this.label21.ForeColor = System.Drawing.Color.White;
		this.label21.Location = new System.Drawing.Point(431, 282);
		this.label21.Name = "label21";
		this.label21.Size = new System.Drawing.Size(507, 37);
		this.label21.TabIndex = 23;
		this.label21.Text = "Game performance may improve with Master Volume set to 0";
		this.btnTrialAdviceContinue.Enabled = false;
		this.btnTrialAdviceContinue.Font = new System.Drawing.Font("Segoe UI", 14f, System.Drawing.FontStyle.Bold);
		this.btnTrialAdviceContinue.Location = new System.Drawing.Point(709, 495);
		this.btnTrialAdviceContinue.Name = "btnTrialAdviceContinue";
		this.btnTrialAdviceContinue.Size = new System.Drawing.Size(243, 32);
		this.btnTrialAdviceContinue.TabIndex = 19;
		this.btnTrialAdviceContinue.Text = "Accept And Continue";
		this.btnTrialAdviceContinue.UseVisualStyleBackColor = true;
		this.btnTrialAdviceContinue.Click += new System.EventHandler(btnTrialAdviceContinue_Click);
		this.label24.BackColor = System.Drawing.Color.FromArgb(8, 19, 30);
		this.label24.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Bold);
		this.label24.ForeColor = System.Drawing.Color.White;
		this.label24.Location = new System.Drawing.Point(430, 128);
		this.label24.Name = "label24";
		this.label24.Size = new System.Drawing.Size(346, 36);
		this.label24.TabIndex = 18;
		this.label24.Text = "HALO CE TRIAL INSTALLED AND MODDED";
		this.label23.BackColor = System.Drawing.Color.FromArgb(8, 19, 30);
		this.label23.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, 0);
		this.label23.ForeColor = System.Drawing.Color.White;
		this.label23.Location = new System.Drawing.Point(431, 346);
		this.label23.Name = "label23";
		this.label23.Size = new System.Drawing.Size(506, 40);
		this.label23.TabIndex = 17;
		this.label23.Text = "Multiplayer *should work*, thanks to the work of MasoElCaveman!";
		this.label22.BackColor = System.Drawing.Color.FromArgb(8, 19, 30);
		this.label22.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.label22.ForeColor = System.Drawing.Color.IndianRed;
		this.label22.Location = new System.Drawing.Point(430, 400);
		this.label22.Name = "label22";
		this.label22.Size = new System.Drawing.Size(507, 62);
		this.label22.TabIndex = 16;
		this.label22.Text = "Attempting To Load Any Other Story Map Will Crash The Game!\r\n***It Will Crash At The End Of The Official Demo Level***\r\n";
		this.label22.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.label20.BackColor = System.Drawing.Color.FromArgb(8, 19, 30);
		this.label20.Font = new System.Drawing.Font("Segoe UI", 10f, System.Drawing.FontStyle.Bold);
		this.label20.ForeColor = System.Drawing.Color.White;
		this.label20.Location = new System.Drawing.Point(431, 174);
		this.label20.Name = "label20";
		this.label20.Size = new System.Drawing.Size(506, 88);
		this.label20.TabIndex = 14;
		this.label20.Text = "NOTE: Remember To Start The Game Via \"Load Game\"\r\n            And Selecting The Silent Cartographer Checkpoint\r\n\r\nTo Replay After Beating The Trial, Re-Open The Game Shortcut";
		this.tabRetailAdvice.BackgroundImage = HaloCE_WXR_Setup.Properties.Resources.panel_6;
		this.tabRetailAdvice.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this.tabRetailAdvice.Controls.Add(this.label30);
		this.tabRetailAdvice.Controls.Add(this.btnRetailAdviceAgree);
		this.tabRetailAdvice.Controls.Add(this.label29);
		this.tabRetailAdvice.Controls.Add(this.label28);
		this.tabRetailAdvice.Location = new System.Drawing.Point(4, 22);
		this.tabRetailAdvice.Name = "tabRetailAdvice";
		this.tabRetailAdvice.Padding = new System.Windows.Forms.Padding(3);
		this.tabRetailAdvice.Size = new System.Drawing.Size(967, 574);
		this.tabRetailAdvice.TabIndex = 10;
		this.tabRetailAdvice.Text = "RetailAdvice";
		this.tabRetailAdvice.UseVisualStyleBackColor = true;
		this.label30.BackColor = System.Drawing.Color.FromArgb(8, 19, 30);
		this.label30.Font = new System.Drawing.Font("Segoe UI", 10f, System.Drawing.FontStyle.Bold);
		this.label30.ForeColor = System.Drawing.Color.White;
		this.label30.Location = new System.Drawing.Point(435, 197);
		this.label30.Name = "label30";
		this.label30.Size = new System.Drawing.Size(507, 37);
		this.label30.TabIndex = 22;
		this.label30.Text = "You can use \"Load Game\" to load from checkpoints";
		this.btnRetailAdviceAgree.Enabled = false;
		this.btnRetailAdviceAgree.Font = new System.Drawing.Font("Segoe UI", 14f, System.Drawing.FontStyle.Bold);
		this.btnRetailAdviceAgree.Location = new System.Drawing.Point(739, 495);
		this.btnRetailAdviceAgree.Name = "btnRetailAdviceAgree";
		this.btnRetailAdviceAgree.Size = new System.Drawing.Size(213, 32);
		this.btnRetailAdviceAgree.TabIndex = 21;
		this.btnRetailAdviceAgree.Text = "Accept And Continue";
		this.btnRetailAdviceAgree.UseVisualStyleBackColor = true;
		this.btnRetailAdviceAgree.Click += new System.EventHandler(btnRetailAdviceAgree_Click);
		this.label29.BackColor = System.Drawing.Color.FromArgb(8, 19, 30);
		this.label29.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, 0);
		this.label29.ForeColor = System.Drawing.Color.White;
		this.label29.Location = new System.Drawing.Point(436, 276);
		this.label29.Name = "label29";
		this.label29.Size = new System.Drawing.Size(470, 31);
		this.label29.TabIndex = 20;
		this.label29.Text = "Multiplayer *should work*, thanks to the work of MasoElCaveman!";
		this.label29.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.label28.BackColor = System.Drawing.Color.FromArgb(8, 19, 30);
		this.label28.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Bold);
		this.label28.ForeColor = System.Drawing.Color.White;
		this.label28.Location = new System.Drawing.Point(435, 131);
		this.label28.Name = "label28";
		this.label28.Size = new System.Drawing.Size(346, 36);
		this.label28.TabIndex = 19;
		this.label28.Text = "HALO CE RETAIL MODDED";
		this.tabControls.BackgroundImage = HaloCE_WXR_Setup.Properties.Resources.panel_9;
		this.tabControls.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this.tabControls.Controls.Add(this.label47);
		this.tabControls.Controls.Add(this.label43);
		this.tabControls.Controls.Add(this.label42);
		this.tabControls.Controls.Add(this.label41);
		this.tabControls.Controls.Add(this.label40);
		this.tabControls.Controls.Add(this.label39);
		this.tabControls.Controls.Add(this.label38);
		this.tabControls.Controls.Add(this.label37);
		this.tabControls.Controls.Add(this.label36);
		this.tabControls.Controls.Add(this.label35);
		this.tabControls.Controls.Add(this.label34);
		this.tabControls.Controls.Add(this.label33);
		this.tabControls.Controls.Add(this.label32);
		this.tabControls.Controls.Add(this.label31);
		this.tabControls.Controls.Add(this.btnControlsContinue);
		this.tabControls.Location = new System.Drawing.Point(4, 22);
		this.tabControls.Name = "tabControls";
		this.tabControls.Padding = new System.Windows.Forms.Padding(3);
		this.tabControls.Size = new System.Drawing.Size(967, 574);
		this.tabControls.TabIndex = 11;
		this.tabControls.Text = "Controls";
		this.tabControls.UseVisualStyleBackColor = true;
		this.label47.BackColor = System.Drawing.Color.FromArgb(8, 19, 30);
		this.label47.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.label47.ForeColor = System.Drawing.Color.White;
		this.label47.Location = new System.Drawing.Point(397, 498);
		this.label47.Name = "label47";
		this.label47.Size = new System.Drawing.Size(418, 29);
		this.label47.TabIndex = 36;
		this.label47.Text = "Pause Menu: A - toggle Monoscopic/AER 3D, B - toggle two-handed aim";
		this.label47.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.label43.BackColor = System.Drawing.Color.FromArgb(8, 19, 30);
		this.label43.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.label43.ForeColor = System.Drawing.Color.White;
		this.label43.Location = new System.Drawing.Point(190, 498);
		this.label43.Name = "label43";
		this.label43.Size = new System.Drawing.Size(198, 29);
		this.label43.TabIndex = 35;
		this.label43.Text = "**Or Touch Head With Offhand";
		this.label43.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.label42.BackColor = System.Drawing.Color.FromArgb(8, 19, 30);
		this.label42.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.label42.ForeColor = System.Drawing.Color.White;
		this.label42.Location = new System.Drawing.Point(806, 106);
		this.label42.Name = "label42";
		this.label42.Size = new System.Drawing.Size(155, 77);
		this.label42.TabIndex = 34;
		this.label42.Text = "Left / Right -> Turn\r\nUp -> Switch Weapon\r\nDown -> Melee";
		this.label42.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.label41.BackColor = System.Drawing.Color.FromArgb(8, 19, 30);
		this.label41.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.label41.ForeColor = System.Drawing.Color.White;
		this.label41.Location = new System.Drawing.Point(562, 105);
		this.label41.Name = "label41";
		this.label41.Size = new System.Drawing.Size(89, 36);
		this.label41.TabIndex = 33;
		this.label41.Text = "Reload";
		this.label41.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.label40.BackColor = System.Drawing.Color.FromArgb(8, 19, 30);
		this.label40.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.label40.ForeColor = System.Drawing.Color.White;
		this.label40.Location = new System.Drawing.Point(826, 234);
		this.label40.Name = "label40";
		this.label40.Size = new System.Drawing.Size(117, 47);
		this.label40.TabIndex = 32;
		this.label40.Text = "Action\r\nAccept (UI)";
		this.label40.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.label39.BackColor = System.Drawing.Color.FromArgb(8, 19, 30);
		this.label39.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.label39.ForeColor = System.Drawing.Color.White;
		this.label39.Location = new System.Drawing.Point(565, 419);
		this.label39.Name = "label39";
		this.label39.Size = new System.Drawing.Size(117, 37);
		this.label39.TabIndex = 31;
		this.label39.Text = "Throw Grenade";
		this.label39.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.label38.BackColor = System.Drawing.Color.FromArgb(8, 19, 30);
		this.label38.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.label38.ForeColor = System.Drawing.Color.White;
		this.label38.Location = new System.Drawing.Point(27, 334);
		this.label38.Name = "label38";
		this.label38.Size = new System.Drawing.Size(117, 37);
		this.label38.TabIndex = 30;
		this.label38.Text = "Switch Grenades";
		this.label38.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.label37.BackColor = System.Drawing.Color.FromArgb(8, 19, 30);
		this.label37.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.label37.ForeColor = System.Drawing.Color.White;
		this.label37.Location = new System.Drawing.Point(366, 393);
		this.label37.Name = "label37";
		this.label37.Size = new System.Drawing.Size(58, 45);
		this.label37.TabIndex = 29;
		this.label37.Text = "Jump";
		this.label37.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.label36.BackColor = System.Drawing.Color.FromArgb(8, 19, 30);
		this.label36.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.label36.ForeColor = System.Drawing.Color.White;
		this.label36.Location = new System.Drawing.Point(93, 235);
		this.label36.Name = "label36";
		this.label36.Size = new System.Drawing.Size(78, 45);
		this.label36.TabIndex = 28;
		this.label36.Text = "Menu\r\nBack (UI)";
		this.label36.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.label35.BackColor = System.Drawing.Color.FromArgb(8, 19, 30);
		this.label35.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.label35.ForeColor = System.Drawing.Color.White;
		this.label35.Location = new System.Drawing.Point(8, 495);
		this.label35.Name = "label35";
		this.label35.Size = new System.Drawing.Size(164, 34);
		this.label35.TabIndex = 27;
		this.label35.Text = "*Does Not Move Camera";
		this.label35.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.label34.BackColor = System.Drawing.Color.FromArgb(8, 19, 30);
		this.label34.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.label34.ForeColor = System.Drawing.Color.White;
		this.label34.Location = new System.Drawing.Point(83, 105);
		this.label34.Name = "label34";
		this.label34.Size = new System.Drawing.Size(131, 56);
		this.label34.TabIndex = 26;
		this.label34.Text = "Move\r\nArrow Keys (UI)\r\nClick: Crouch*";
		this.label34.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.label33.BackColor = System.Drawing.Color.FromArgb(8, 19, 30);
		this.label33.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.label33.ForeColor = System.Drawing.Color.White;
		this.label33.Location = new System.Drawing.Point(415, 128);
		this.label33.Name = "label33";
		this.label33.Size = new System.Drawing.Size(127, 33);
		this.label33.TabIndex = 25;
		this.label33.Text = "Flashlight Toggle**";
		this.label33.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.label32.BackColor = System.Drawing.Color.FromArgb(8, 19, 30);
		this.label32.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.label32.ForeColor = System.Drawing.Color.White;
		this.label32.Location = new System.Drawing.Point(449, 301);
		this.label32.Name = "label32";
		this.label32.Size = new System.Drawing.Size(96, 50);
		this.label32.TabIndex = 24;
		this.label32.Text = "Zoom\r\nEnter (UI)";
		this.label32.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.label31.BackColor = System.Drawing.Color.FromArgb(8, 19, 30);
		this.label31.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.label31.ForeColor = System.Drawing.Color.White;
		this.label31.Location = new System.Drawing.Point(484, 180);
		this.label31.Name = "label31";
		this.label31.Size = new System.Drawing.Size(61, 45);
		this.label31.TabIndex = 23;
		this.label31.Text = "Fire";
		this.label31.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.btnControlsContinue.Enabled = false;
		this.btnControlsContinue.Font = new System.Drawing.Font("Segoe UI", 14f, System.Drawing.FontStyle.Bold);
		this.btnControlsContinue.Location = new System.Drawing.Point(839, 495);
		this.btnControlsContinue.Name = "btnControlsContinue";
		this.btnControlsContinue.Size = new System.Drawing.Size(113, 32);
		this.btnControlsContinue.TabIndex = 22;
		this.btnControlsContinue.Text = "Continue";
		this.btnControlsContinue.UseVisualStyleBackColor = true;
		this.btnControlsContinue.Click += new System.EventHandler(btnControlsContinue_Click);
		this.tabShortcutSetup.BackgroundImage = HaloCE_WXR_Setup.Properties.Resources.panel_10b;
		this.tabShortcutSetup.Controls.Add(this.label46);
		this.tabShortcutSetup.Controls.Add(this.btnContinueShortcut);
		this.tabShortcutSetup.Location = new System.Drawing.Point(4, 22);
		this.tabShortcutSetup.Name = "tabShortcutSetup";
		this.tabShortcutSetup.Padding = new System.Windows.Forms.Padding(3);
		this.tabShortcutSetup.Size = new System.Drawing.Size(967, 574);
		this.tabShortcutSetup.TabIndex = 12;
		this.tabShortcutSetup.Text = "Shortcut Setup";
		this.tabShortcutSetup.UseVisualStyleBackColor = true;
		this.label46.BackColor = System.Drawing.Color.FromArgb(8, 19, 30);
		this.label46.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic);
		this.label46.ForeColor = System.Drawing.Color.White;
		this.label46.Location = new System.Drawing.Point(673, 123);
		this.label46.Name = "label46";
		this.label46.Size = new System.Drawing.Size(279, 300);
		this.label46.TabIndex = 24;
		this.label46.Text = "See The Included Image \"WinlatorXRShortcutSetup.png\" For The Halo Shortcut Settings In WinlatorXR\r\n\r\nIf The Shortcut Doesnt Exist, Right-Click Halo.exe And Click \"Create Shortcut\"\r\n\r\n1400x1400 For Mono And AER, 2800x1400 For SBS 3D\r\n\r\nTick \"VR game (XrAPI title)\" Or The Headset Can Stay Black";
		this.btnContinueShortcut.Enabled = false;
		this.btnContinueShortcut.Font = new System.Drawing.Font("Segoe UI", 14f, System.Drawing.FontStyle.Bold);
		this.btnContinueShortcut.Location = new System.Drawing.Point(839, 457);
		this.btnContinueShortcut.Name = "btnContinueShortcut";
		this.btnContinueShortcut.Size = new System.Drawing.Size(113, 32);
		this.btnContinueShortcut.TabIndex = 23;
		this.btnContinueShortcut.Text = "Continue";
		this.btnContinueShortcut.UseVisualStyleBackColor = true;
		this.btnContinueShortcut.Click += new System.EventHandler(btnContinueShortcut_Click);
		this.tabDoneThanks.BackgroundImage = HaloCE_WXR_Setup.Properties.Resources.panel_2;
		this.tabDoneThanks.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this.tabDoneThanks.Controls.Add(this.btnHWXRConfTool);
		this.tabDoneThanks.Controls.Add(this.txtDoneThanks);
		this.tabDoneThanks.Controls.Add(this.label26);
		this.tabDoneThanks.Controls.Add(this.btnClose);
		this.tabDoneThanks.Controls.Add(this.label25);
		this.tabDoneThanks.Location = new System.Drawing.Point(4, 22);
		this.tabDoneThanks.Name = "tabDoneThanks";
		this.tabDoneThanks.Padding = new System.Windows.Forms.Padding(3);
		this.tabDoneThanks.Size = new System.Drawing.Size(967, 574);
		this.tabDoneThanks.TabIndex = 9;
		this.tabDoneThanks.Text = "DoneThanks";
		this.tabDoneThanks.UseVisualStyleBackColor = true;
		this.btnHWXRConfTool.Font = new System.Drawing.Font("Segoe UI", 14f, System.Drawing.FontStyle.Bold);
		this.btnHWXRConfTool.Location = new System.Drawing.Point(21, 492);
		this.btnHWXRConfTool.Name = "btnHWXRConfTool";
		this.btnHWXRConfTool.Size = new System.Drawing.Size(206, 32);
		this.btnHWXRConfTool.TabIndex = 23;
		this.btnHWXRConfTool.Text = "HWXR Conf Editor";
		this.btnHWXRConfTool.UseVisualStyleBackColor = true;
		this.btnHWXRConfTool.Click += new System.EventHandler(btnHWXRConfTool_Click);
		this.txtDoneThanks.BackColor = System.Drawing.Color.MidnightBlue;
		this.txtDoneThanks.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
		this.txtDoneThanks.ForeColor = System.Drawing.Color.White;
		this.txtDoneThanks.Location = new System.Drawing.Point(21, 264);
		this.txtDoneThanks.Multiline = true;
		this.txtDoneThanks.Name = "txtDoneThanks";
		this.txtDoneThanks.ReadOnly = true;
		this.txtDoneThanks.ScrollBars = System.Windows.Forms.ScrollBars.Both;
		this.txtDoneThanks.Size = new System.Drawing.Size(931, 200);
		this.txtDoneThanks.TabIndex = 22;
		this.txtDoneThanks.TabStop = false;
		this.txtDoneThanks.Text = resources.GetString("txtDoneThanks.Text");
		this.label26.BackColor = System.Drawing.Color.FromArgb(8, 19, 30);
		this.label26.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Bold);
		this.label26.ForeColor = System.Drawing.Color.White;
		this.label26.Location = new System.Drawing.Point(376, 495);
		this.label26.Name = "label26";
		this.label26.Size = new System.Drawing.Size(445, 32);
		this.label26.TabIndex = 21;
		this.label26.Text = "(It Is Recommended You Close The Container And Start Halo Via Shortcut Instead)";
		this.label26.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.btnClose.Enabled = false;
		this.btnClose.Font = new System.Drawing.Font("Segoe UI", 14f, System.Drawing.FontStyle.Bold);
		this.btnClose.Location = new System.Drawing.Point(827, 495);
		this.btnClose.Name = "btnClose";
		this.btnClose.Size = new System.Drawing.Size(125, 32);
		this.btnClose.TabIndex = 20;
		this.btnClose.Text = "Close";
		this.btnClose.UseVisualStyleBackColor = true;
		this.btnClose.Click += new System.EventHandler(btnClose_Click);
		this.label25.BackColor = System.Drawing.Color.FromArgb(8, 19, 30);
		this.label25.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Bold);
		this.label25.ForeColor = System.Drawing.Color.White;
		this.label25.Location = new System.Drawing.Point(60, 231);
		this.label25.Name = "label25";
		this.label25.Size = new System.Drawing.Size(857, 30);
		this.label25.TabIndex = 4;
		this.label25.Text = "Thank You For Installing The Halo Combat Evolved WinlatorXR Mod! Good Luck Against The Covenant, Chief!";
		this.label25.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.openFileDialog1.FileName = "openFileDialog1";
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.ClientSize = new System.Drawing.Size(968, 561);
		base.Controls.Add(this.tbcSetupTabs);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "Form1";
		this.Text = "HWXR Setup - V1.6";
		base.Load += new System.EventHandler(Form1_Load);
		this.tbcSetupTabs.ResumeLayout(false);
		this.tabBegin.ResumeLayout(false);
		this.tabInstallType.ResumeLayout(false);
		this.tabEULAs.ResumeLayout(false);
		this.tabEULAs.PerformLayout();
		this.tabTrialStep1.ResumeLayout(false);
		this.tabTrialStep1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.picLoadTrial1).EndInit();
		this.tabTrialStep2.ResumeLayout(false);
		this.tabTrialStep2.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.picLoadTrial2).EndInit();
		this.tabPreReqs1.ResumeLayout(false);
		this.tabPreReqs1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.picLoadPreReq1).EndInit();
		this.tabPreReqs2.ResumeLayout(false);
		this.tabPreReqs2.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.picLoadPreReq2).EndInit();
		this.tabTrialAdvice.ResumeLayout(false);
		this.tabRetailAdvice.ResumeLayout(false);
		this.tabControls.ResumeLayout(false);
		this.tabShortcutSetup.ResumeLayout(false);
		this.tabDoneThanks.ResumeLayout(false);
		this.tabDoneThanks.PerformLayout();
		base.ResumeLayout(false);
	}
}
