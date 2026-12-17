using UnityEngine;
using UnityEngine.UI;


public class MessageItem : MonoBehaviour
{
    [SerializeField] private Text m_clientName;
    [SerializeField] private Text m_clientMessage;

    public void SetMessage(string pName, string pMessage)
    {
        m_clientName.text = pName;
        m_clientMessage.text = pMessage;
    }
}