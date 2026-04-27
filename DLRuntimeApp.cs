//*****************************************************************************
// Copyright (C) 2025 Cognex Corporation
//
// Subject to Cognex Corporation's terms and conditions and license
// agreement, you are authorized to use and modify this source code in
// any way you find useful, provided the Software and/or the modified
// Software is used solely in conjunction with a Cognex Machine Vision
// System.  Furthermore you acknowledge and agree that Cognex has no
// warranty, obligations or liability for your use of the Software.
//*****************************************************************************
// This sample program is designed to illustrate certain VisionPro
// features or techniques in the simplest way possible. It is not
// intended as the framework for a complete application. In particular,
// the sample program may not provide proper error handling, event
// handling, cleanup, repeatability, and other mechanisms that a
// commercial quality application requires.
//*****************************************************************************
// This program assumes that you have some knowledge of C# and VisionPro
// programming.
//*****************************************************************************
//
// This sample specifically demonstrates the programmatic use of the
// Cognex VisionPro CogDLRuntimeTool and supporting classes. Some key
// points:
// 
// 1. We assume that you have installed the *optional*
// Cognex.VisionPro.DLRuntime and Cognex.VisionPro.DLRuntime.Controls
// assemblies as part of your VisionPro installation.
// 
// 2. The CogDLRuntime classes build on top of various ViDi.NET
// assemblies. We assume that you have already installed the appropriate
// version of VPDL, as well as the appropriate VisionPro GPU Supplement.
// 
// 3. The CogDLRuntime operator requires certain security bits. We assume
// you have an appropriately configured dongle.
// 
// 4. At application run time, those ViDi.NET assemblies must be located
// and loaded. Since they are not GACed like most VisionPro assemblies,
// we must do a few things to help your application find them:
// 
// 4a) Note that this sample application has an App.config file. In that
// config file you will find a section that specifies two assembly
// probing private paths: "ViDiDependencies" and
// "ViDiPluginDependencies". Such probing paths *must* exist in the same
// directory as your executable. These paths are actually "symlinks" to
// a pair of directories in the VPDL installation. Note that when you
// build the application, a config file named <yourAppName>.exe.config is
// generated. This is the file that must be in the executable directory.
// 
// 4b) Take a look inside the project file DLRuntimeApp.csproj. You'll
// see a set of post-build steps that ultimately use the Windows "mklink
// /d" command to create the necessary symlinks. When you deploy your
// application, you'll want to do the equivalent in the deployed
// executable directory.
// 
// 5) To make your application less installation-specific, note that
// the CogDLRuntimeTool.RunParams.FileName property can incorporate
// environment variables. The Open() method will automatically expand
// any environment variables surrounded by "%" symbols, e.g:
// "%VPRO_ROOT%\\samples\\Programming\\DLRuntime\\RedStandardTool.vrws"
// 
//*****************************************************************************

using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.IO;

using Cognex.VisionPro;
using Cognex.VisionPro.DLRuntime;
using Cognex.VisionPro.ImageFile;

namespace Sample
{
  public partial class DLRuntimeApp : Form
  {
    private const string mVPDLVer = "41";
    private const string mVPDLNum = "4.1";

    public DLRuntimeApp()
    {
      InitializeComponent();

    } // DLRuntimeApp ctor


    private bool VerifyVPDLInstall()
    {
      LogMsg("INFO: Verifying VPDL " + mVPDLNum + " installation ...");

      List<string> sErrMsgs = new List<string>();

      string sVPDLRoot = null;
      string sVPDLBin = null;

      if ((sVPDLRoot = Environment.GetEnvironmentVariable("VPDL_ROOT_V" + mVPDLVer)) == null)
        sErrMsgs.Add("ERROR: environment variable VPDL_ROOT_V" + mVPDLVer + " not found.");

      else if (!Directory.Exists(sVPDLRoot))
        sErrMsgs.Add("ERROR: directory " + sVPDLRoot + " not found.");

      if ((sVPDLBin = Environment.GetEnvironmentVariable("VPDL_BIN_V" + mVPDLVer)) == null)
        sErrMsgs.Add("ERROR: environment variable VPDL_BIN_V" + mVPDLVer + " not found.");

      else if (!Directory.Exists(sVPDLBin))
        sErrMsgs.Add("ERROR: directory " + sVPDLBin + " not found.");

      if (sErrMsgs.Count > 0)
      {
        foreach(string sMsg in sErrMsgs)
          LogMsg(sMsg);
        return false;
      }

      return true;

    } // VerifyVPDLInstall()


    private bool VerifyGPUAvailability()
    {
      LogMsg("INFO: Verifying GPU availability ...");

      // LOOK! Here's how to get a list of valid GPUs.
      // If the list is empty, you won't be able to run CogDLRuntime(Tool).
      var aComputeDevices = CogDLRuntimeControl.GetComputeDevices();

      if (aComputeDevices.Count < 1)
      {
        LogMsg("ERROR: no GPUs found.");
        return false;
      }
      else
      {
        foreach(var aCD in aComputeDevices)
          LogMsg("INFO: device index: " + aCD.Index.ToString() + ", name: " + aCD.Name);
      }

      return true;

    } // VerifyGPUAvailability()


    // Note: if you want to experiment with lots of different images,
    // consider using QuickBuild as your experiment framework.

    private bool LoadSampleImage(string sVProRoot)
    {
      LogMsg("INFO: Loading sample image ...");

      string sImagePath = Path.Combine(sVProRoot, "samples\\Programming\\DLRuntime\\Defect45.png");
      if (!File.Exists(sImagePath))
      {
        LogMsg("ERROR: Image file " + sImagePath + " not found.");
        return false;
      }

      try
      {
        CogImageFile aImageFile = new CogImageFile();
        aImageFile.Open(sImagePath, CogImageFileModeConstants.Read);
        ctlCogDLRuntimeEditV2.Subject.InputImage = aImageFile[0] as ICogImage;
        aImageFile.Close();
      }
      catch(Exception ex)
      {
        LogMsg("ERROR: " + ex.Message);
        return false;
      }

      return true;

    } // LoadSampleImage()


    private bool ConfigureVPDLTool(string sVProRoot)
    {
      LogMsg("INFO: Configuring VPDL Tool ...");

      const string sPartialVRWSPath = "samples\\Programming\\DLRuntime\\RedStandardTool.vrws";
      string sVRWSPath = Path.Combine(sVProRoot, sPartialVRWSPath);
      if (!File.Exists(sVRWSPath))
      {
        LogMsg("ERROR: VRWS file " + sVRWSPath + " not found.");
        return false;
      }

      // LOOK! We can embed environment variables in the FileName property and
      // they will get expanded automatically when Open() is called.

      string sVRWSPathWithVar = "%VPRO_ROOT%\\" + sPartialVRWSPath;

      ctlCogDLRuntimeEditV2.Subject.RunParams.FileName = sVRWSPathWithVar;

      // might as well open the file ...
      try
      {
        ctlCogDLRuntimeEditV2.Subject.RunParams.Open(); // can throw
      }
      catch (Exception xptn)
      {
        LogMsg("ERROR: could not open VRWS file, " + xptn.Message);
        return false;
      }

      // Here's an example of tracking the tool runs ...
      ctlCogDLRuntimeEditV2.Subject.Running += OnDLRuntimeToolRunning;
      ctlCogDLRuntimeEditV2.Subject.Ran += OnDLRuntimeToolRan;
      ctlCogDLRuntimeEditV2.SubjectChanging += OnDLRuntimeEditSubjectChanging;
      ctlCogDLRuntimeEditV2.SubjectChanged += OnDLRuntimeEditSubjectChanged;

      return true;

    } // ConfigureVPDLTool()


    private void OnMainFormLoad(object sender, EventArgs e)
    {
      if (!VerifyVPDLInstall())
        return;

      if (!VerifyGPUAvailability())
        return;

      string sVProRoot = Environment.GetEnvironmentVariable("VPRO_ROOT");
      if (sVProRoot == null)
      {
        LogMsg("ERROR: VPRO_ROOT environment variable not defined.");
        return;
      }

      if (!LoadSampleImage(sVProRoot))
        return;

      ConfigureVPDLTool(sVProRoot);

    } // OnMainFormLoad(...)


    private void OnDLRuntimeToolRunning(object sender, EventArgs e)
    {
      LogMsg("INFO: CogDLRuntimeTool is running.");

    } // OnDLRuntimeToolRunning(...)


    private void OnDLRuntimeToolRan(object sender, EventArgs e)
    {
      LogMsg("INFO: CogDLRuntimeTool ran, status: " +
        ctlCogDLRuntimeEditV2.Subject.RunStatus.Result.ToString());

    } // OnDLRuntimeToolRan(...)


    private void OnDLRuntimeEditSubjectChanging(object sender, EventArgs e)
    {
      LogMsg("INFO: CogDLRuntimeTool is changing ...");
      // Unsubscribe from old tool's Running and Ran events
      ctlCogDLRuntimeEditV2.Subject.Running -= OnDLRuntimeToolRunning;
      ctlCogDLRuntimeEditV2.Subject.Ran -= OnDLRuntimeToolRan;

    } // OnDLRuntimeEditSubjectChanging(...)


    private void OnDLRuntimeEditSubjectChanged(object sender, EventArgs e)
    {
      if (ctlCogDLRuntimeEditV2.Subject == null)
      {
        LogMsg("INFO: CogDLRuntimeTool removed.");
      }
      else
      {
        LogMsg("INFO: CogDLRuntimeTool replaced.");
        ctlCogDLRuntimeEditV2.Subject.Running += OnDLRuntimeToolRunning;
        ctlCogDLRuntimeEditV2.Subject.Ran += OnDLRuntimeToolRan;
      }

    } // OnDLRuntimeEditSubjectChanged(...)


    private void LogMsg(string sTxt)
    {
      if (String.IsNullOrEmpty(sTxt))
        txtInfoBox.Clear();
      else
        txtInfoBox.AppendText(sTxt + Environment.NewLine);

      txtInfoBox.Refresh();

    } // LogMsg(...)


  } // public partial class DLRuntimeApp : Form


} // namespace Sample
