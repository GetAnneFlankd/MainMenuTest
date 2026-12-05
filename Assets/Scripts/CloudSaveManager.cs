using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using Unity.Services.Authentication;
using Unity.Services.CloudSave;
using Unity.Services.CloudSave.Models;
using Unity.Services.Core;
using UnityEngine;

public class CloudSaveManager : MonoBehaviour
{
    public static CloudSaveManager Instance { get; private set; }

    [Serializable]
    public class PlayerDataObject
    {
        public string Username;
        public string Password;
    }
    public static PlayerDataObject currentData;
    static string dataKey = "playerData";
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }
    public static async Task<bool> SaveData()
    {
        var playerData = new Dictionary<string, object>
        {
            { dataKey, currentData }
        };
        try
        {
            await CloudSaveService.Instance.Data.Player.SaveAsync(playerData);
            Debug.Log("Saved data successfully!");
            return true;
        }
        catch (CloudSaveException ex)
        {
            Debug.LogException(ex);
        }
        return false;
    }

    public static async Task<bool> LoadData()
    {
        try
        {
            var playerData = await CloudSaveService.Instance.Data.Player.LoadAsync(new HashSet<string> {
                dataKey
            });

            if (playerData.TryGetValue(dataKey, out var firstKey))
            {
                currentData = firstKey.Value.GetAs<PlayerDataObject>();
                Debug.Log("Loaded data successfully!");
            }
            return true;
        }
        catch (CloudSaveException ex)
        {
            Debug.LogException(ex);
        }
        return false;
    }
}
