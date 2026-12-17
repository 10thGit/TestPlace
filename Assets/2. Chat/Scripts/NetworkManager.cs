using UnityEngine;
using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Collections.Concurrent;


public class NetworkManager : MonoBehaviour
{
    private Socket m_clientSocket;

    private Thread m_receiveThread;
    private Thread m_sendThread;

    private volatile bool m_isRunning;

    private ConcurrentQueue<string> m_sendQueue = new ConcurrentQueue<string>();
    private ConcurrentQueue<string> m_receiveQueue = new ConcurrentQueue<string>();

    private readonly object m_sendLock = new object();
    private AutoResetEvent m_sendEvent = new AutoResetEvent(false);

    [SerializeField] private string m_serverIP = "127.0.0.1";
    [SerializeField] private int m_serverPort = 9000;

    void Start()
    {
        ConnectToServer();
    }

    // 서버 연결
    public void ConnectToServer()
    {
        try
        {
            m_clientSocket = new Socket(
                AddressFamily.InterNetwork,
                SocketType.Stream,
                ProtocolType.Tcp
            );

            m_clientSocket.Connect(m_serverIP, m_serverPort);
            m_isRunning = true;

            // 수신 스레드
            m_receiveThread = new Thread(ReceiveLoop);
            m_receiveThread.IsBackground = true;
            m_receiveThread.Start();

            // 송신 스레드
            m_sendThread = new Thread(SendLoop);
            m_sendThread.IsBackground = true;
            m_sendThread.Start();

            Debug.Log("Server Connected");
        }
        catch (Exception e)
        {
            Debug.LogError($"Connect Error: {e.Message}");
            Disconnect();
        }
    }

    // 송신 요청
    public void SendMessageToServer(string pMessage)
    {
        if (!m_isRunning)
            return;

        pMessage = pMessage.Replace("\n", " ").Replace("\r", " ");
        m_sendQueue.Enqueue(pMessage);
        m_sendEvent.Set();
    }

    // 송신 스레드
    private void SendLoop()
    {
        while (m_isRunning)
        {
            // 송신 데이터가 들어올 때까지 대기
            m_sendEvent.WaitOne();

            while (m_isRunning && m_sendQueue.TryDequeue(out string message))
            {
                try
                {
                    byte[] data = Encoding.UTF8.GetBytes($"{message}\n");

                    lock (m_sendLock)
                    {
                        int offset = 0;

                        while (offset < data.Length)
                        {
                            int sent = m_clientSocket.Send(
                                data,
                                offset,
                                data.Length - offset,
                                SocketFlags.None
                            );

                            if (sent <= 0)
                                throw new SocketException();

                            offset += sent;
                        }
                    }
                }
                catch (Exception e)
                {
                    if (m_isRunning)
                        Debug.LogError($"Send Error: {e.Message}");

                    m_isRunning = false;
                    break;
                }
            }
        }
    }

    // 수신 스레드
    private void ReceiveLoop()
    {
        byte[] buffer = new byte[4096];
        StringBuilder cache = new StringBuilder();

        try
        {
            while (m_isRunning)
            {
                int received = m_clientSocket.Receive(buffer);

                if (received <= 0)
                    break;

                string data = Encoding.UTF8.GetString(buffer, 0, received);
                cache.Append(data);
                string current = cache.ToString();
                int index;

                while ((index = current.IndexOf('\n')) >= 0)
                {
                    string message = current.Substring(0, index).TrimEnd('\r');

                    if (!string.IsNullOrEmpty(message))
                    {
                        m_receiveQueue.Enqueue(message);
                    }

                    current = current.Substring(index + 1);
                }

                cache.Clear();
                cache.Append(current);
            }
        }
        catch (Exception e)
        {
            if (m_isRunning)
                Debug.LogError($"Receive Error: {e.Message}");
        }

        m_isRunning = false;
        m_sendEvent.Set();
    }

    // 메인 스레드
    public bool TryGetReceivedMessage(out string pMessage)
    {
        return m_receiveQueue.TryDequeue(out pMessage);
    }

    // 연결 종료
    public void Disconnect()
    {
        m_isRunning = false;
        m_sendEvent.Set();

        try
        {
            if (m_clientSocket != null)
            {
                m_clientSocket.Shutdown(SocketShutdown.Both);
                m_clientSocket.Close();
                m_clientSocket = null;
            }
        }
        catch { }
    }

    private void OnDestroy()
    {
        Disconnect();

        if (m_receiveThread != null &&
            m_receiveThread.IsAlive)
        {
            m_receiveThread.Join(1000);
        }

        if (m_sendThread != null &&
            m_sendThread.IsAlive)
        {
            m_sendThread.Join(1000);
        }

        m_sendEvent.Dispose();
    }
}