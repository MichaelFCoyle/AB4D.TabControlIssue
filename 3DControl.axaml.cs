using Ab4d.SharpEngine;
using Ab4d.SharpEngine.AvaloniaUI;
using Ab4d.SharpEngine.Cameras;
using Ab4d.SharpEngine.Common;
using Ab4d.SharpEngine.Materials;
using Ab4d.SharpEngine.SceneNodes;
using Ab4d.SharpEngine.Transformations;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using System;
using System.Numerics;

namespace AB4D.TabControlIssue
{

    public partial class _3DControl : UserControl
    {

        private GroupNode? m_groupNode;

        private PointerCameraController? m_pointerCameraController;

        private TargetPositionCamera? _targetPositionCamera;

        public _3DControl()
        {
            // Ab4d.SharpEngine Trial License can be used for testing the Ab4d.SharpEngine and is valid until March 27, 2026.
            if (!Design.IsDesignMode)
                Licensing.SetLicense(licenseOwner: "Michael Coyle", licenseType: "TrialLicense", license: "ACAE-503E-1297-D739-CD6C-0773-52FA-4C7A-857A-104A-30D3-EC34-2533-AB8A-02E8-BA58-30D3");

            // Set the Ab4d.SharpEngine license before the engine is initialized.
            // In this samples project, the SetLicense method is already called from the SamplesWindow.xaml.cs so this call is commented.
            // To use the Ab4d.SharpEngine in your project, get a license from ab4d.com/trial or ab4d.com/purchase 
            //Ab4d.SharpEngine.Licensing.SetLicense(licenseOwner: "AB4D",
            //                                      licenseType: "SamplesLicense",
            //                                      license: "5B53-8A17-DAEB-5B03-3B90-DD5B-958B-CA4D-0B88-CE79-FBB4-6002-D9C9-19C2-AFF8-1662-B2B2");

            InitializeComponent();

            // This sample shows how to create SharpEngineSceneView in XAML.
            // To see how do create SharpEngineSceneView in code, see the SharpEngineSceneViewInCode sample.
            //
            // When SharpEngineSceneView is defined in XAML, then the Initialize method that creates the Scene and SceneView
            // is called when the SharpEngineSceneView is loaded (this way it is possible to set CreateOptions and other properties).
            // To get the Scene and SceneView event when they are created, we can use the SceneViewCreated event.
            //


            // When custom MultiSampleCount or SuperSamplingCount is set, use that values.
            // Otherwise, the default values will be used:
            // MSAA: 4x for fast desktop device; 1x otherwise
            // SSAA: 4x for dedicated desktop devices; 2x for integrated devices; 1x otherwise
            MainSceneView.MultisampleCount = 4;
            MainSceneView.SupersamplingCount = 4;


            // To enable Vulkan's standard validation, set EnableStandardValidation and install Vulkan SDK (this may slightly reduce performance)
            MainSceneView.CreateOptions.EnableStandardValidation = false;

            // Apply and advanced settings from the SettingsWindow
            //SamplesWindow.ConfigureSharpEngineSceneViewAction?.Invoke(MainSceneView);

            // Logging was already enabled in SamplesWindow constructor
            //Utilities.Log.LogLevel = LogLevels.Warn;
            //Utilities.Log.IsLoggingToDebugOutput = true;

            // In case when VulkanDevice cannot be created, show an error message
            // If this is not handled by the user, then SharpEngineSceneView will show its own error message
            MainSceneView.GpuDeviceCreationFailed += delegate (object sender, DeviceCreateFailedEventArgs args)
            {
                ShowDeviceCreateFailedError(args.Exception); // Show error message
                args.IsHandled = true;                       // Prevent showing error by SharpEngineSceneView
            };

            // We can also manually initialize the SharpEngineSceneView ba calling Initialize method - see commented code below.
            // This would immediately create the VulkanDevice.
            // If this is not done, then Initialize is automatically called when the SharpEngineSceneView is loaded.

            //// Call Initialize method that creates the Vulkan device, Scene and SceneView
            //try
            //{
            //    var gpuDevice = _sharpEngineSceneView.Initialize();
            //}
            //catch (SharpEngineException ex)
            //{
            //    ShowDeviceCreateFailedError(ex);
            //    return;
            //}


            CreateTestScene();
            SetupPointerCameraController();

            this.Unloaded += (sender, args) => MainSceneView.Dispose();
        }

        private void SetupPointerCameraController()
        {
            _targetPositionCamera = new TargetPositionCamera()
            {
                Heading = -40,
                Attitude = -30,
                Distance = 600,
                TargetPosition = new Vector3(0, 0, 0),
                ShowCameraLight = ShowCameraLightType.Always
            };

            MainSceneView.SceneView.Camera = _targetPositionCamera;


            m_pointerCameraController = new PointerCameraController(MainSceneView)
            {
                RotateCameraConditions = PointerAndKeyboardConditions.LeftPointerButtonPressed,                                                       // this is already the default value but is still set up here for clarity
                MoveCameraConditions = PointerAndKeyboardConditions.LeftPointerButtonPressed | PointerAndKeyboardConditions.ControlKey,               // this is already the default value but is still set up here for clarity
                QuickZoomConditions = PointerAndKeyboardConditions.LeftPointerButtonPressed | PointerAndKeyboardConditions.RightPointerButtonPressed, // quick zoom is disabled by default
                ZoomMode = CameraZoomMode.PointerPosition,
                RotateAroundPointerPosition = true
            };
        }

        private void CreateTestScene()
        {
            var planeModelNode = new PlaneModelNode(centerPosition: new Vector3(0, 0, 0),
                                                    size: new Vector2(400, 300),
                                                    normal: new Vector3(0, 1, 0),
                                                    heightDirection: new Vector3(0, 0, -1),
                                                    name: "BasePlane")
            {
                Material = StandardMaterials.Gray,
                BackMaterial = StandardMaterials.Black
            };

            MainSceneView.Scene.RootNode.Add(planeModelNode);

            // Create a GroupNode that will group all created objects
            m_groupNode = new GroupNode("GroupNode")
            {
                Transform = new StandardTransform(translateX: 50, translateZ: 30)
            };
            MainSceneView.Scene.RootNode.Add(m_groupNode);

            for (int i = 1; i <= 8; i++)
            {
                var boxModelNode = new BoxModelNode($"BoxModelNode_{i}")
                {
                    Position = new Vector3(-240 + i * 40, 5, 50),
                    PositionType = PositionTypes.Bottom,
                    Size = new Vector3(30, 20, 50),
                    Material = new StandardMaterial(new Color3(1f, i * 0.0625f + 0.5f, i * 0.125f)), // orange to white
                    UseSharedBoxMesh = false
                };

                m_groupNode.Add(boxModelNode);


                var sphereModelNode = new SphereModelNode($"SphereModelNode_{i}")
                {
                    CenterPosition = new Vector3(-240 + i * 40, 20, -10),
                    Radius = 15,
                    Material = new StandardMaterial(new Color3(1f, i * 0.0625f + 0.5f, i * 0.125f)), // orange to white
                };

                m_groupNode.Add(sphereModelNode);
            }
        }

        private void ShowDeviceCreateFailedError(Exception ex)
        {
            var errorTextBlock = new TextBlock()
            {
                Text = "Error creating VulkanDevice:\r\n" + ex.Message,
                Foreground = Brushes.Red,
                VerticalAlignment = VerticalAlignment.Center,
                HorizontalAlignment = HorizontalAlignment.Center,
                TextWrapping = TextWrapping.Wrap
            };

            RootGrid.Children.Add(errorTextBlock);
        }

    }
}