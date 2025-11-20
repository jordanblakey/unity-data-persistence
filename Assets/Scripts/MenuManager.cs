using TMPro;
using UnityEngine;
using System;
using System.IO;

#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
  public static MenuManager Instance { get; private set; }

  [HideInInspector]
  public string playerName = "No Name";
  public string bestScorePlayerName = "No Name";
  public int bestScore;
  public TMP_InputField NameInput;

  private void Awake()
  {
    // Singleton pattern: ensure only one instance of MenuManager exists.
    if (Instance != null)
    {
      Destroy(gameObject);
      return;
    }

    Instance = this;
    DontDestroyOnLoad(gameObject); // Persist this object across scenes.

#if UNITY_EDITOR
    EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
#endif
  }

  public void Start()
  {
    LoadGame();
  }

  public void HandleStartButton()
  {
    SceneManager.LoadScene("main");
  }

  public void HandleQuitButton()
  {
#if UNITY_EDITOR
    UnityEditor.EditorApplication.ExitPlaymode();
#else
    Application.Quit();
#endif
  }

  public void HandleNameInput()
  {
    playerName = NameInput.text;
  }

  public void SaveGame()
  {
    // This is where you will add the code to save playerName and bestScore to a file.
    Debug.Log($"Saving data: Player={bestScorePlayerName}, Score={bestScore}");
    SaveData saveData = new()
    {
      bestScore = bestScore,
      bestScorePlayerName = bestScorePlayerName
    };

    string json = JsonUtility.ToJson(saveData);
    string path = Path.Combine(Application.persistentDataPath, "savefile.json");
    File.WriteAllText(path, json);
    Debug.Log($"Saved game to: {path}");
  }

  public void LoadGame()
  {
    string path = Path.Combine(Application.persistentDataPath, "savefile.json");
    if (File.Exists(path))
    {
      string contents = File.ReadAllText(path);
      SaveData saveData = JsonUtility.FromJson<SaveData>(contents);
      bestScore = saveData.bestScore;
      bestScorePlayerName = saveData.bestScorePlayerName;
      Debug.Log($"Loaded game from: {path}");
    }
    else
    {
      Debug.Log($"Failed to load non-existent save file: {path}");
    }

  }

  private void OnApplicationQuit()
  {
    // This method is called when the application is about to quit.
    SaveGame();
  }

#if UNITY_EDITOR
  private void OnPlayModeStateChanged(PlayModeStateChange state)
  {
    // This method is called when the play mode state changes in the editor.
    if (state == PlayModeStateChange.ExitingPlayMode)
    {
      SaveGame();
    }
  }
#endif

  private void OnDestroy()
  {
#if UNITY_EDITOR
    EditorApplication.playModeStateChanged -= OnPlayModeStateChanged;
#endif
  }

  [Serializable]
  class SaveData
  {
    public int bestScore;
    public string bestScorePlayerName;
  }
}
