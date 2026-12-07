using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

[DefaultExecutionOrder(-3)]
public class PlayerData : MonoBehaviour {

    /// <summary>
    /// Instance of PlayerData
    /// </summary>
    public static PlayerData Data { get; private set; }

    public class PlayerStats {
        public float StartFocus = 0f;
        public float MaxFocus = 25f;
        public float MomentumCap = 2f;
        public float BaseMovementSpeed = 5f;
        public float JumpForce = 4.8f;
        public float FocusLossMult = 0.9f;
        public float AttackDamage = 10f;
        public List<int> CollectedItems = new();
    }

    /// <summary>
    /// All player Stats
    /// </summary>
    public PlayerStats Stats = new PlayerStats();

    private static string filePath;

    private void Awake() {
        Data = this;
        filePath = Path.Combine(Application.persistentDataPath, "playerData.json");
        Debug.Log($"Player data save location: {filePath}");
        RunFileCheck();
    }

    private void RunFileCheck() {
        // Check if the file exists
        if (File.Exists(filePath)) {
            // Read the file and check if it's valid
            string json = File.ReadAllText(filePath);
            PlayerStats s = JsonUtility.FromJson<PlayerStats>(json);
            if (s != null) {
                Debug.Log("PlayerData file is valid. Loading...");
                ReadStats();
                return;
            }
            // Couldn't get stats from file
            Debug.LogWarning("PlayerData file is corrupted/invalid.");
        } else Debug.Log("No PlayerData file found. Creating file...");

        WriteStats();
    }

    public bool IsCollected(int item) => Stats.CollectedItems.Contains(item);
    public void CollectItem(int item) {
        if (!IsCollected(item)) Stats.CollectedItems.Add(item);
    }

    public void WriteStats() {
        string json = JsonUtility.ToJson(Stats, true);
        File.WriteAllText(filePath, json);
    }

    private void ReadStats() {
        string json = File.ReadAllText(filePath);
        Stats = JsonUtility.FromJson<PlayerStats>(json);
    }

    public void EraseStats() {
        File.WriteAllText(filePath, "");
        Stats = new PlayerStats();
        WriteStats();
    }
}
