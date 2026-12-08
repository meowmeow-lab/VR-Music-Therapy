using UnityEngine;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Text;

public class HeartRateReceiver : MonoBehaviour
{
    private UdpClient udpReceiver;
    private Thread receiveThread;
    private int heartRate = 60; // 默认心率
    public GameObject targetCube; // 拖拽Cube到Inspector面板

    void Start()
    {
        InitializeUdpServer();
    }

    private void InitializeUdpServer()
    {
        int port = 12345; // 与UWP发送端口一致
        udpReceiver = new UdpClient(port);
        receiveThread = new Thread(new ThreadStart(ReceiveData));
        receiveThread.IsBackground = true;
        receiveThread.Start();
    }

    private void ReceiveData()
    {
        IPEndPoint remoteEndPoint = new IPEndPoint(IPAddress.Any, 0);
        while (true)
        {
            try
            {
                byte[] data = udpReceiver.Receive(ref remoteEndPoint);
                heartRate = int.Parse(Encoding.UTF8.GetString(data));
         
            }
            catch (System.Exception e)
            {
                Debug.LogError($"接收数据失败: {e.Message}");
            }
        }
    }

    void Update()
    {
        // 根据心率值设置颜色（示例：60-160 BPM映射绿到红）
        float t = Mathf.Clamp01((heartRate - 60f) );
        targetCube.GetComponent<Renderer>().material.color = Color.Lerp(Color.green, Color.red, t);
        Debug.Log($"当前心率：{heartRate}，颜色插值：{t}");
    }

    void OnApplicationQuit()
    {
        udpReceiver.Close();
        receiveThread.Abort();
    }
}