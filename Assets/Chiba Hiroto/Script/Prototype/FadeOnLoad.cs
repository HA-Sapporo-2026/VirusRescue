using System;
using System.Collections;
using UnityEngine;

namespace VirusRescue
{
    public class FadeOnLoad : SingletonMonoBehaviour<FadeOnLoad>
    {
        float timer;
        [SerializeField] float time;
        [SerializeField] string loadSceneName;
        [SerializeField] FadeImage fadeImage;
        public IEnumerator FadeInCoroutine(float time, System.Action action)
        {
            float endTime = Time.timeSinceLevelLoad + time * (fadeImage.Range);

            var endFrame = new WaitForEndOfFrame();

            while (Time.timeSinceLevelLoad <= endTime)
            {
                fadeImage.Range = (endTime - Time.timeSinceLevelLoad) / time;
                yield return endFrame;
            }
            fadeImage.Range = 0;
            if(action != null)
            {
                action();
            }
        }
        //public Coroutine FadeIn(float time, Action action)
        //{
        //    StopAllCoroutines();
        //    return StartCoroutine(FadeInCoroutine(time, action));
        //}
        public Coroutine FadeIn(float time)
        {
            //return FadeIn(time/*, null*/);
                StopAllCoroutines();
                return StartCoroutine(FadeInCoroutine(time, null));
        }
        public Coroutine FadeInCoroutine(float time)
        {
            StopAllCoroutines();
            return StartCoroutine(SceneLoader.Instance.FadeCoroutine(time));
        }
    }
}