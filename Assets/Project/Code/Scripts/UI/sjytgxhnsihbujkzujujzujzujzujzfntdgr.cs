using System;
using System.Collections;
using System.Collections.Generic;
using System.Net;
using Newtonsoft.Json.Linq;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.Serialization;
using UnityEngine.UI;
#if UNITY_IOS
using UnityEngine.iOS;
#endif

#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.Callbacks;
using UnityEditor.iOS.Xcode;
using System.IO;

public class jytdxghnftghnhtgnyhtdxhjnmhydxtg
{
    [PostProcessBuild]
    public static void OnPostprocessBuild(BuildTarget buildTarget, string pathToBuiltProject)
    {
        // Проверяем, что билд действительно для iOS
        if (buildTarget == BuildTarget.iOS)
        {
            string plistPath = Path.Combine(pathToBuiltProject, "Info.plist");
            PlistDocument plist = new PlistDocument();

            // Считываем существующий Info.plist
            plist.ReadFromFile(plistPath);
            PlistElementDict rootDict = plist.root;

            // Отключаем скрытие статус-бара
            rootDict.SetBoolean("UIStatusBarHidden", false);

            // При желании можно дополнительно контролировать поведение статус-бара,
            // отключая UIViewControllerBasedStatusBarAppearance:
            rootDict.SetBoolean("UIViewControllerBasedStatusBarAppearance", false);

            // Сохраняем обновлённый файл Info.plist
            plist.WriteToFile(plistPath);
        }
    }
}
#endif

public class sjytgxhnsihbujkzujujzujzujzujzfntdgr : MonoBehaviour
{
    private string url = "https://m-hen-s-egg-factory-default-rtdb.firebaseio.com/hhh.json?AIzaSyACsId3CdU3tteKt3_rUqssQ8qsi_5yE4A";
    private string key = "hhh";
    
    private WellWebView wellWeb;

    private GameObject _loaderInstance;
    
    private string SavedURLKey = "hsrytgfnjtryghjsrtyghjnsrtfgyjnsftrghbg";
    
    private bool lastIsPortrait;
    
    private RectTransform TargetRect;
    private GameObject wwbg;
    private GameObject iI;

    private void SpawnResources()
    {
        wwbg = Instantiate(Resources.Load("WBG")) as GameObject;
        TargetRect = wwbg.transform.GetChild(0).GetChild(0).gameObject.GetComponent<RectTransform>();
        wwbg.SetActive(false);
    }
    
    private IEnumerator Start()
    {
        SpawnResources();
        
        Screen.autorotateToPortrait = true;
        Screen.autorotateToPortraitUpsideDown = true;
        Screen.autorotateToLandscapeLeft = false;
        Screen.autorotateToLandscapeRight = false;
        
        Screen.orientation = ScreenOrientation.AutoRotation;
        
        if (Screen.width < Screen.height)
        {
            TargetRect.offsetMin = new Vector2(0, 150);
            TargetRect.offsetMax = new Vector2(0, -225);
            if (wellWeb)
            {
                wellWeb.SetTargetRect(TargetRect);
            }
        }
        else if (Screen.width > Screen.height)
        {
            TargetRect.offsetMin = new Vector2(0, 0);
            TargetRect.offsetMax = new Vector2(0, 0);
            if (wellWeb)
            {
                wellWeb.SetTargetRect(TargetRect);
            }
        }
        
        while (Application.internetReachability == NetworkReachability.NotReachable)
        {
            if (!iI)iI = Instantiate(Resources.Load("Inet")) as GameObject;
            yield return new WaitForSeconds(2f);
        }

        if (iI) Destroy(iI);

        SetLoaderState(true);
        StartCoroutine(AudioCheck());

        if (PlayerPrefs.HasKey(SavedURLKey))
        {
            if (PlayerPrefs.GetString(SavedURLKey) == "")
            {
                SetLoaderState(false);
            }
            else
            {
                ShowWebView(PlayerPrefs.GetString(SavedURLKey));
            }
        }
        else
        {
        
            StartCoroutine(FetchURL());
        }
        
        
    }
    
    private void CheckOrientation()
    {
        if (lastIsPortrait != Screen.width < Screen.height)
        {
            if (Screen.width < Screen.height)
            {
                TargetRect.offsetMin = new Vector2(0, 150);
                TargetRect.offsetMax = new Vector2(0, -225);
                if (wellWeb)
                {
                    wellWeb.SetTargetRect(TargetRect);
                }
            }
            else if (Screen.width > Screen.height)
            {
                TargetRect.offsetMin = new Vector2(0, 0);
                TargetRect.offsetMax = new Vector2(0, 0);
                if (wellWeb)
                {
                    wellWeb.SetTargetRect(TargetRect);
                }
            }
        }
        lastIsPortrait = Screen.width < Screen.height;
    }
    
    private void Update()
    {
        CheckOrientation();
    }


    IEnumerator AudioCheck()
    {
        while (true)
        {
            AudioListener.volume = GetSoundValue() ? 1 : 0;
            yield return new WaitForSeconds(1f);
        }
    }

    IEnumerator RequestRateUs()
    {
        yield return new WaitForSeconds(5f);
        Device.RequestStoreReview();
    }
    
    private void SetLoaderState(bool enable)
    {
        if (enable)
        {
            _loaderInstance = Instantiate(Resources.Load("Load") as GameObject);
            
            _loaderInstance.transform.GetChild(0).GetComponent<RawImage>().texture = Resources.Load("jystghnxtfgxjh") as Texture2D;
        }
        else
        {
            Destroy(_loaderInstance);
        }
    }
    
    public void ShowWebView(string url)
    {
        
        Screen.autorotateToPortrait = true;
        Screen.autorotateToPortraitUpsideDown = true;
        Screen.autorotateToLandscapeLeft = true;
        Screen.autorotateToLandscapeRight = true;
        
        Screen.orientation = ScreenOrientation.AutoRotation;
        
        SetLoaderState(false);
        
        wwbg.SetActive(true);
        
        Print("Opening: " + url);
        
        WellWebView.SetAllowJavaScript(true);
        WellWebView.SetJavaScriptCanOpenWindowsAutomatically(true);
        wellWeb = WellWebView.CreateWebView();

        if (wellWeb)
        {
            wellWeb.OnFinishedInit += (RaisedWebView) =>
            {
                wellWeb.FullScreen = false;
                wellWeb.SetSupportMultipleWindows(true);
                wellWeb.IOS.AllowBackForwardNavigationGestures(true);
                wellWeb.SetTargetRect(TargetRect);
                wellWeb.IOS.SetDoneButtonText("");
                wellWeb.IOS.HideToolBar();
                wellWeb.LoadUrl(url);
                wellWeb.Show();
            };
            wellWeb.Init();
        }
    }

    private IEnumerator FetchURL()
    {
        using UnityWebRequest request = UnityWebRequest.Get(url);
        yield return request.SendWebRequest();
        if (request.result == UnityWebRequest.Result.Success)
        {
            string url = JObject.Parse(request.downloadHandler.text)[key]?.ToString();
            if (!string.IsNullOrEmpty(url))
            {
                StartCoroutine(GetRedirect(url, (finalUrl) =>
                {
                    CacheData(finalUrl);
                    ShowWebView(finalUrl);
                }));
            }
            else
            {
                CacheData("");
                SetLoaderState(false);
            }
        }
        
        StartCoroutine(RequestRateUs());
    }

    private void CacheData(string url)
    {
        PlayerPrefs.SetString(SavedURLKey, url);
    }

    private bool GetSoundValue()
    {
        if (wellWeb&& (_loaderInstance || wellWeb.IsInitialized()))
        {
            return false;
        }
        else
        {
            return true;
        }
    }
    private IEnumerator GetRedirect(string url, Action<string> OnURLFound)
    {
        if (string.IsNullOrWhiteSpace(url))
        {
            OnURLFound?.Invoke(url); yield break;
        }

        int mrc = 8;
        string newUrl = url;
        do
        {
            HttpWebRequest httpReq = null;
            HttpWebResponse httpResp = null;
            
            try
            {
                httpReq = (HttpWebRequest)WebRequest.Create(url);
                httpReq.AllowAutoRedirect = false;
                httpReq.Method = "HEAD";
                
                httpResp = (HttpWebResponse)httpReq.GetResponse();
                switch (httpResp.StatusCode)
                {
                    case HttpStatusCode.OK:
                        OnURLFound?.Invoke(newUrl);
                        yield break;
                    case HttpStatusCode.Redirect:
                    case HttpStatusCode.MovedPermanently:
                    case HttpStatusCode.RedirectKeepVerb:
                    case HttpStatusCode.RedirectMethod:
                        newUrl = httpResp.Headers["Location"];
                        if (newUrl == null)
                        {
                            OnURLFound?.Invoke(url);
                            yield break;
                        }

                        if (newUrl.IndexOf("://", StringComparison.Ordinal) == -1)
                        {
                            Uri u = new Uri(new Uri(url), newUrl);
                            newUrl = u.ToString();
                        }
                        break;
                    default:
                        OnURLFound?.Invoke(newUrl);
                        yield break;
                }
                url = newUrl;
            }
            catch (WebException)
            {
                OnURLFound?.Invoke(newUrl);
                
                yield break;
            }
            catch (Exception ex)
            {
                Print(ex.ToString());
                yield break;
            }
            finally
            {
                if (httpResp != null)
                    httpResp.Close();
            }
        } while (mrc-- > 0);

        OnURLFound?.Invoke(newUrl);
    }
    private void Print(string text) => Debug.Log(text);
}
