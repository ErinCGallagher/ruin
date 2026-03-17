using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelMusicController : MonoBehaviour {

	public static LevelMusicController instance;
	AudioSource audioSource;

	void Awake() {
		if (instance == null) {
			DontDestroyOnLoad(gameObject);
			instance = this;
			audioSource = GetComponent<AudioSource>();
			SceneManager.sceneLoaded += OnSceneLoaded;
		} else if (instance != this) {
			Destroy(gameObject);
		}
	}

	void OnDestroy() {
		SceneManager.sceneLoaded -= OnSceneLoaded;
	}

	void OnSceneLoaded(Scene scene, LoadSceneMode mode) {
		if (scene.name == "StartMenu") {
			Destroy(gameObject);
		}
	}
}
