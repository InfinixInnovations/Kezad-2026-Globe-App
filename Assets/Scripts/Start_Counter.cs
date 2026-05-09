using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

public class People_Counter : MonoBehaviour
{
    [SerializeField] private Button startButton;
    [SerializeField] private Button middleEastButton;
    [SerializeField] private Button africaButton;
    [SerializeField] private Button europeButton;
    [SerializeField] private Button asiaButton;
    [SerializeField] private Button americaButton;
    [SerializeField] private Button uaeButton;
    [SerializeField] private Button jordanButton;
    [SerializeField] private Button syriaButton;
    [SerializeField] private Button egyptButton;
    [SerializeField] private Button tanzaniaButton;
    [SerializeField] private Button angolaButton;
    [SerializeField] private Button rogButton;
    [SerializeField] private Button spainButton;
    [SerializeField] private Button pakistanButton;
    [SerializeField] private Button kazakhstanButton;

    private string filePath;
    private Dictionary<string, int> counts = new Dictionary<string, int>();

    void Awake()
    {
        string streamingPath = Path.Combine(Application.streamingAssetsPath, "ppl_counter.6txt");
        filePath = Path.Combine(Application.dataPath, "..", "ppl_counter.txt");
        // can't write to streaming assets so reads from there first
        if (!File.Exists(filePath) && File.Exists(streamingPath))
            File.Copy(streamingPath, filePath);

        ReadFile();

        Register(startButton, "Start");
        Register(middleEastButton, "Middle East Region");
        Register(africaButton, "Africa Region");
        Register(europeButton, "Europe Region");
        Register(asiaButton, "Asia Region");
        Register(americaButton, "America Region");
        Register(uaeButton, "UAE");
        Register(jordanButton, "Jordan");
        Register(syriaButton, "Syria");
        Register(egyptButton, "Egypt");
        Register(tanzaniaButton, "Tanzania");
        Register(angolaButton, "Angola");
        Register(rogButton, "RoG");
        Register(spainButton, "Spain");
        Register(pakistanButton, "Pakistan");
        Register(kazakhstanButton, "Kazakhstan");
    }

    private void ReadFile()
    {
        if (!File.Exists(filePath))
            return;

        foreach (var line in File.ReadAllLines(filePath))
        {
            int separator = line.LastIndexOf(':');
            if (separator == -1) continue;

            string name = line.Substring(0, separator).Trim();
            string value = line.Substring(separator + 1).Trim();

            if (int.TryParse(value, out int count))
                counts[name] = count;
        }
    }

    private void WriteFile()
    {
        StringBuilder sb = new StringBuilder();
        foreach (var kvp in counts)
            sb.AppendLine($"{kvp.Key}: {kvp.Value}");

        File.WriteAllText(filePath, sb.ToString());
    }

    private void Register(Button button, string key)
    {
        if (button == null)
        {
            Debug.LogWarning($"Button for {key} is not assigned.");
            return;
        }

        if (!counts.ContainsKey(key))
            counts[key] = 0;

        button.onClick.AddListener(() => OnButtonClicked(key));
    }

    private void OnButtonClicked(string key)
    {
        counts[key]++;
        WriteFile();
    }

    void OnDestroy()
    {
        startButton?.onClick.RemoveAllListeners();
        middleEastButton?.onClick.RemoveAllListeners();
        africaButton?.onClick.RemoveAllListeners();
        europeButton?.onClick.RemoveAllListeners();
        asiaButton?.onClick.RemoveAllListeners();
        americaButton?.onClick.RemoveAllListeners();
        uaeButton?.onClick.RemoveAllListeners();
        jordanButton?.onClick.RemoveAllListeners();
        syriaButton?.onClick.RemoveAllListeners();
        egyptButton?.onClick.RemoveAllListeners();
        tanzaniaButton?.onClick.RemoveAllListeners();
        angolaButton?.onClick.RemoveAllListeners();
        rogButton?.onClick.RemoveAllListeners();
        spainButton?.onClick.RemoveAllListeners();
        pakistanButton?.onClick.RemoveAllListeners();
        kazakhstanButton?.onClick.RemoveAllListeners();
    }
}