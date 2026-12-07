using UnityEngine;
public class UiLog : MonoBehaviour
{
    public void Log(string msg) { Debug.Log("UI: " + msg); }
}