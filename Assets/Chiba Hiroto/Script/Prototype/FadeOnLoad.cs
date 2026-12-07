using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace VirusRescue
{
    public class FadeOnLoad : SingletonMonoBehaviour<FadeOnLoad>
    {
        [SerializeField] Image fadeImage;
        public void FadeOut(float duration, string sceneName)
        {
            fadeImage.gameObject.SetActive(true);
            StartCoroutine(Fade(0, 1, duration, SceneLoader.Instance.LoadSceneCoroutine(sceneName, duration)));

        }
        public void FadeIn(float duration)
        {
            fadeImage.gameObject.SetActive(true);
            StartCoroutine(Fade(1, 0, duration, null));
        }
        private IEnumerator Fade(float startAlpha, float endAlpha, float duration, IEnumerator load)
        {
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                fadeImage.color = new Color(0f,0f,0f,Mathf.Lerp(startAlpha, endAlpha, elapsed / duration));
                if (Mathf.Lerp(startAlpha, endAlpha, elapsed / duration) <= 0)
                    fadeImage.gameObject.SetActive(false);
                yield return null;
            }
            if (load != null)
                StartCoroutine(load);
        }
    }
}