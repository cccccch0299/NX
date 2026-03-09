using UnityEngine;
using UnityEngine.Android;
using System;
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
    private List<byte[]> mBluetoothDeviceAddress = new List<byte[]>();

    void Start()
    {
        // Step 3, set callback functions for managers
        m_NXBTManager = new NXBTManager();
        m_NXBCIManager = new NXBCIManager();
        m_NXBreathManager = new NXBreathManager();
        m_NXPPGManager = new NXPPGManager();
        m_NXAuthManager = new NXAuthManager();
        
        m_NXBTManager.addOnConnectEvent(BT_onConnectEvent);
        m_NXBTManager.addOnDeviceEvent(BT_onDeviceEvent);
        m_NXBTManager.addOnScanDeviceEvent(BT_onScanDevice);
        //enable bluetooth permission
        m_NXBTManager.enableBTPermission(true);
        
        m_NXBCIManager.addOnBandPowerEvent(BCI_onBandPowerEvent);
        m_NXBCIManager.addOnRawDataEvent(BCI_onRawDataEvent);
        m_NXBCIManager.addOnPracticeEvent(BCI_onPracticeEvent);

        m_NXBreathManager.addOnBreathEvent(BRT_onBreathEvent);
        m_NXBreathManager.addOnRawDataEvent(BRT_onRawDataEvent);

        m_NXPPGManager.addOnHREvent(HRT_onHeartRate);
        m_NXPPGManager.addOnRawDataEvent(HRT_onRawDataEvent);
        m_NXPPGManager.addOnHRVRMSSDEvent(HRT_onHRVRMSSDEvent);

        //Must input authorization code before use SDK to develop your application!
        m_NXAuthManager.setAuthorizeCode("Please input your authorization code!");
        m_NXAuthManager.addOnAuthorizeEvent(AUTH_OnAuthorizeEvent);

        // Step 4, init SDK
        NXManager.GetInstance().initSDK(m_NXBTManager,m_NXBCIManager,m_NXBreathManager,m_NXPPGManager, m_NXAuthManager);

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

    public void BT_onConnectEvent(NXBTManager.BTConnectEvent status, byte[] message)
    {
        // TODO
        if (NXBTManager.BTConnectEvent.EVENT_BT_SCAN_STOP == status && mBluetoothDeviceAddress.Count > 0)
        {   
            //you can choose BT address
            NXBTManager.connectDevice(mBluetoothDeviceAddress.First());
        }
    }

    public void BT_onDeviceEvent(NXBTManager.BTDeviceEvent status, byte[] value)
    {
        // TODO
    }

    public void BT_onScanDevice(byte[] mac, byte[] name)
    {
        // TODO
        // get device address,you call save address as list then choose the device that you want to connect.
        if (!mBluetoothDeviceAddress.Contains(mac))
        {
            mBluetoothDeviceAddress.Add(mac);
        }
    }

    public void BCI_onBandPowerEvent(double[] data)
    {
        // TODO        
    }

    public void BCI_onRawDataEvent(double[] data, int channel)
    {
        // TODO
    }

    public void BCI_onPracticeEvent(NXBCIManager.BCIPracticeEvent status, double[] value)
    {
        switch(status)
        {
            case NXBCIManager.BCIPracticeEvent.EVENT_PRACTICE_CLOSED_EYES:
                //TODO  eyes closed
                break;            
            case NXBCIManager.BCIPracticeEvent.EVENT_PRACTICE_CURRENT_SCORE:
                //TODO value[0]:relax score, value[1]:focus score, value[2]:mindfulness score,value[3]:energy score
                break;            
        }
    }

    public void BRT_onBreathEvent(double a, int b, int c, int d)
    {
        // TODO
    }

    public void BRT_onRawDataEvent(double[] data, int channel)
    {
        // TODO
    }

    public void HRT_onHeartRate(int t)
    {
        // TODO
    }

    public void HRT_onRawDataEvent(double[] data, int channel)
    {
        // TODO
    }

    public void HRT_onHRVRMSSDEvent(double rmssd)
    {
        // TODO
    }

    public void AUTH_OnAuthorizeEvent(NXAuthManager.AuthorizeEvent events, byte[] msg)
    {
         // TODO
    }

}
