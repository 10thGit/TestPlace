using UnityEngine;
using UnityEngine.UI;


public class UIManager : MonoBehaviour
{
    [Header("Network")]
    [SerializeField] private NetworkManager m_networkManager;

    [Header("Input UI")]
    [SerializeField] private InputField m_messageInput;
    [SerializeField] private Button m_sendButton;

    [Header("Chat UI")]
    [SerializeField] private GameObject m_messagePrefab;
    [SerializeField] private Transform m_content;

    // 메시지 전송 버튼
    public void OnSendButtonClick()
    {
        string message = m_messageInput.text;

        if (string.IsNullOrWhiteSpace(message))
        {
            return;
        }

        m_networkManager.SendMessageToServer(message);
        m_messageInput.text = "";
        m_messageInput.ActivateInputField();
    }

    // 수신 메시지 UI 생성
    void Update()
    {
        while (m_networkManager.TryGetReceivedMessage(out string receivedMessage))
        {
            DisplayMessage(receivedMessage);
        }
    }

    // Prefab 생성
    private void DisplayMessage(string pData)
    {
        string[] splitData = pData.Split(new char[] { '\t' }, 2);

        if (splitData.Length < 2)
        {
            return;
        }

        string clientName = splitData[0];
        string clientMessage = splitData[1];

        GameObject obj = Instantiate(m_messagePrefab, m_content);
        MessageItem item = obj.GetComponent<MessageItem>();
        item.SetMessage(clientName, clientMessage);
    }
}