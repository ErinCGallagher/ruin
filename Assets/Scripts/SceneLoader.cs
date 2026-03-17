using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class SceneLoader: MonoBehaviour {

	CompleteMenu completeMenu;
	int finalSceneIndex = 7;
	
	public void loadScene(string scene) { //Loads the scene with the name given
		if (scene == "StartMenu")
			Destroy(gameObject.GetComponent<SceneControls>().pauseMenu);
		SceneManager.LoadScene(scene);
	}

	public void loadNextScene() {
		int currentIndex = SceneManager.GetActiveScene().buildIndex;
		if (currentIndex < finalSceneIndex) {
			if (gameObject != null && gameObject.GetComponent<SceneControls>() != null) {
				gameObject.GetComponent<SceneControls>().enablePause = true;
				gameObject.GetComponent<SceneControls>().paused = false;
			}
			SceneManager.LoadScene(currentIndex + 1);
		} else {
			Debug.Log ("LOADING MENU");
			Debug.Log (currentIndex);
			SceneManager.LoadScene(0);
		}
	}

}
