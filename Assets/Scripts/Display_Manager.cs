using UnityEngine;

public class Display_Manager : MonoBehaviour
{
    private void Start()
    {
        for (int i = 0; i < Display.displays.Length; i++)
        {
            Display.displays[i].Activate();
        }
    }
}
