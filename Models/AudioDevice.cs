namespace ResonanceVault.Models;

public class AudioDevice
{
    public int DeviceNumber { get; set; }
    public string DeviceName { get; set; }

    public AudioDevice(int deviceNumber, string deviceName)
    {
        DeviceNumber = deviceNumber;
        DeviceName = deviceName;
    }

    public override string ToString()
    {
        return DeviceName;
    }
}