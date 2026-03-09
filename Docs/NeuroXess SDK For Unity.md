# NeuroXess SDK For Unity
## 一. Unity SDK Overview
Welcome to the NeuroXess Unity SDK documentation. This section describes the SDK components and will help you develop your apps with NeuroXess Unity SDK.
## 二. Device specifications(NeuroXpace BCI)
- EEG - 2 high quality electrodes,sampling rate 250Hz
- EOG - 2 high quality electrodes,sampling rate 250Hz
- PPG - sampling rate 50Hz
- Connectivity - USB-C Connected to a computer or any USB charger (5V DC)
- BT - support BLE
- Battery - 3.7V 300mAh
## 三. Software compatibility
- Unity - 2021LTS, 2020LTS, 2019LTS
- Platform - only compatible with PICO4 currently
## 四. Load SDK
***Before you use it,please contact us to obtain the SDK authorization code,otherwise the SDK will not work properly!***  
There are two ways to call the SDK, one uses a prefab to set the callback method, and the other uses the C# API.
### Load package from disk
1. Load NeuroXess SDK from window->Package Manager-> Add Package from disk
2. Choose package.json from NeuroXess SDK folder,load as below
   
   ![picture](./picture/load_sdk_from_disk.png "Load SDK")
3. Drag NeuroXessManager to your Scene,as below
   ![picture](./picture/drag_neuroxessmanager.png "Drag SDK")
4. Set BCI/Breathe/PPG/BT/Authorization callback function，for the callback method, SDK introduction description
   ![picture](./picture/set_callback.png "Set Callback")
5. Now, Run your app after set these callback functions.
## Unity integration Instructions
### NXBCIManager 
![picture](./picture/NXBCIManager.png "NXBCIManager")
1. Enable Simulate Data
Check the check box to enable BCI analog data, otherwise disable BCI analog data. The real BCI data does not take effect when this check box is selected.
2. OnRawDataEvent
It is a callback function to output BCI raw data of each channel. Please check SDK API.
3. OnBandPowerEvent
It is a callback function to output current data of each band power. Please check SDK API.
4. OnPracticeEvent
It is a callback function to output current data of relax/focus/mindfulness score,detected eyes status. Please check SDK API.
### NXBreathManager
![picture](./picture/NXBreathManager.png "NXBCIManager")
1. OnBreathEvent
It is a callback function to output current breathe data such as breathe level,direction and so on,please check SDK API.
2. OnRawDataEvent
It is a callback function to output current raw data of breathe.
### NXPPGManager
![picture](./picture/NXPPGManager.png "NXPPGManager")
1. Enable Simulate Data
Check the check box to enable heart rate analog data, otherwise disable heart rate analog data. The real heart rate data does not take effect when this check box is selected.
2. OnHREvent
It is a callback function to output the value of heart rate.
3. OnRawDataEvent
It is a callback function to output raw data of PPG.
### NXBTManager
![picture](./picture/NXBTManager.png "NXBTManager")
1. Enable BT Permission
Check the check box to permit BT permission and it will pop permission dialog until granted BT permission, otherwise you must require some permissions such as "android.permission.ACCESS_FINE_LOCATION" when develop your APP with NeuroXpace BCI device. You can use NXBTManager.startScan() to start search NeuroXpace BCI device and connect when granted these permissions, please reference the API NXBTManager.startScan() description.
1. OnConnectEvent
It is a callback function to report connect status,please check SDK API.
1. OnDeviceEvent
It is a callback function to report information of device,please check SDK API.
1. OnScanDeviceEvent
It is a callback function to report scanned devices,you can use NXBTManager.connectDevice function to connect NeuroXpace BCI device with device address,please check SDK API.
## 五. SDK Instroduction
1. Help.zip file is SDK API introduction. Unpress it and refer to these files as shown below.
   ![picture](./picture/SDK_API.png "SDK_API")
2. Use SDK API Only as below example.  
Example file path is Assets/NeuroXess/Scripts/NeuroXessExample.cs
```csharp
// Step 1,use namespace
using NeuroXess;

public class NeuroManagerService : MonoBehaviour
{
    // Step 2,declare these managers 
    private NXBTManager m_NXBTManager;
    private NXBCIManager m_NXBCIManager;
    private NXBreathManager m_NXBreathManager;
    private NXPPGManager m_NXPPGManager;
    private NXAuthManager m_NXAuthManager;
    private byte[] mBluetoothDeviceAddress;

    void Start()
    {
        // Step 3, set callback functions for managers
        m_NXBTManager = new NXBTManager();
        m_NXBCIManager = new NXBCIManager();
        m_NXBreathManager = new NXBreathManager();
        m_NXPPGManager = new NXPPGManager();
        m_NXAuthManager = new NXAuthManager();

        //BT Manager
        m_NXBTManager.addOnConnectEvent(BT_onConnectEvent);
        m_NXBTManager.addOnDeviceEvent(BT_onDeviceEvent);
        m_NXBTManager.addOnScanDeviceEvent(BT_onScanDevice);
        //enable bluetooth permission
        m_NXBTManager.enableBTPermission(true);
        //BCI Manager
        m_NXBCIManager.addOnBandPowerEvent(BCI_onBandPowerEvent);
        m_NXBCIManager.addOnRawDataEvent(BCI_onRawDataEvent);
        m_NXBCIManager.addOnMindFulNessEvent(BCI_onMindFulNessValue);
        //Breathe Manager
        m_NXBreathManager.addOnBreathEvent(BRT_onBreathEvent);
        m_NXBreathManager.addOnRawDataEvent(BRT_onRawDataEvent);
        //PPG Manager
        m_NXPPGManager.addOnHREvent(HRT_onHeartRate);
        m_NXPPGManager.addOnRawDataEvent(HRT_onRawDataEvent);
        m_NXPPGManager.addOnHRVRMSSDEvent(HRT_onHRVRMSSDEvent);

        //Must input authorization code before use SDK to develop your application!
        m_NXAuthManager.setAuthorizeCode("Please input your authorization code!");
        m_NXAuthManager.addOnAuthorizeEvent(AUTH_OnAuthorizeEvent);

        // Step 4, init
        SDKNXManager.GetInstance().initSDK(m_NXBTManager,m_NXBCIManager,m_NXBreathManager,m_NXPPGManager);
        // Step 5, must repeating call NXManager.GetInstance().updateBreathData() to start engine of breath,otherwise it will not work.
        // Set repeat rate as 0.033f is important！ 
        InvokeRepeating("updateBreathData", 0.1f, 0.033f);
    }

    void updateBreathData()
    {  
        NXManager.GetInstance().updateBreathData();
    }

    // Step last, release all resources
    void OnDestroy()
    {
        CancelInvoke("updateBreathData");
        NXManager.GetInstance().deInitSDK();
    }

    public void BT_onScanDevice(byte[] mac, byte[] name)
    {        
        mBluetoothDeviceAddress = mac;
    }

    public void AUTH_OnAuthorizeEvent(NXAuthManager.AuthorizeEvent events, byte[] msg)
    {
         // TODO
    }
    ...
}
 ```






   