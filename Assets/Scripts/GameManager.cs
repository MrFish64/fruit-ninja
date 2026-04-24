using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public ParticleSystem ExplodeEffect;
    public TMP_Text SlicedFruitsText;
    public Blade Blade;
    public Spawner Spawner;
    public Image FadeImage;

    private int _points;

    public void IncreaseScore(int quantity)
    {
        _points += quantity;
        SlicedFruitsText.text = $"Sliced Fruits: {_points}";
    }

    public void NewGame()
    {
        Time.timeScale = 1;
        Blade.enabled = true;
        Spawner.enabled = true;
        ClearScene();
        _points = 0;
        SlicedFruitsText.text = $"Sliced Fruits: {_points}";
    }

    private void ClearScene()
    {
        Fruit[] fruits = FindObjectsOfType<Fruit>();
        foreach (Fruit fruit in fruits)
        {
            Destroy(fruit.gameObject);
        }
        Bomb[] bombs = FindObjectsOfType<Bomb>();
        foreach (Bomb bomb in bombs)
        {
            Destroy(bomb.gameObject);
        }
    }

    private void Start()
    {
        NewGame();
    }

    private IEnumerator ExplodeSequence(Vector3 position)
    {
        Instantiate(ExplodeEffect, position, ExplodeEffect.transform.rotation);
        yield return new WaitForSecondsRealtime(1f);
        NewGame();
        float elapsed = 0f;
        float duration = 0.5f;
        while (elapsed < duration)
        {
            float time = Mathf.Clamp01(elapsed / duration);
            FadeImage.color = Color.Lerp(Color.clear, Color.white, time);
            Time.timeScale = 1 - time;
            elapsed += Time.unscaledDeltaTime;
            yield return null;
        }
        yield return new WaitForSecondsRealtime(1f);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void Explode(Vector3 position)
    {
        Blade.enabled = false;
        Spawner.enabled = false;
        StartCoroutine(ExplodeSequence(position));
    }
}
