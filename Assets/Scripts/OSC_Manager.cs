using OscJack;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.UI;

public class OSC_Manager : MonoBehaviour
{
    int port = 7001;
    string address = "255.255.255.255";
    OscClient client;
    [SerializeField] string configFileName = "config.txt";

    void Start()
    {
        LoadConfig();
        client = new OscClient(address, port);
    }

    public void SendToColumn(string col)
    {
        string address = $"/composition/columns/{col}/connect";
        client.Send(address);
    }

    private void LoadConfig()
    {
        string path = Path.Combine(Application.streamingAssetsPath, configFileName);

        if (!File.Exists(path))
            Debug.LogWarning($"Config file not found at {path}, using defaults.");

        foreach (string line in File.ReadAllLines(path))
        {
            if (line.StartsWith("ipaddress="))
                address = line.Split('=')[1].Trim().Trim('"');
            else if (line.StartsWith("port="))
            {
                int.TryParse(line.Split('=')[1].Trim(), out port);
                Debug.Log($"{address}: {port}");
            }
            Debug.Log($"Config loaded — IP: {address}, Port: {port}");
        }
    }
}