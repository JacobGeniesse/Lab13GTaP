using System.IO;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

public class ImageCache : MonoBehaviour
{
    public static ImageCache instance;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Debug.LogWarning("Duplicate ImageCache found!");
            Destroy(this);
        }
    }

    private const string urlA = "https://upload.wikimedia.org/wikipedia/commons/0/0b/19th_Century_advertisement_for_Beecham%27s_Pills.png?utm_source=en.wikipedia.org&utm_campaign=imageinfo&utm_content=thumbnail_unscaled";
    private const string fileNameA = "advert1";
    private const string urlB = "https://images.pdimagearchive.org/essays/propagating-propaganda/aquarium271913phil_0002-edit.jpg?width=1580&height=800";
    private const string fileNameB = "advert2";
    private const string urlC = "https://collectionapi.metmuseum.org/api/collection/v1/iiif/11417/42494/main-image";
    private const string fileNameC = "advert3";


    public Texture2D[] billboards = new Texture2D[3];

    public List<bool> finished = new List<bool>();

    private void Start()
    {
        StartCoroutine(GetWebImage(OnImageLoaded, fileNameA));
        StartCoroutine(GetWebImage(OnImageLoaded, fileNameB));
        StartCoroutine(GetWebImage(OnImageLoaded, fileNameC));

    }

    public IEnumerator GetImage(Action<Texture2D, int> callback, string url, int setImage)
    {
        return DownloadImage(OnImageLoaded, url, setImage);
    }

    private IEnumerator DownloadImage(Action<Texture2D, int> callback, string url, int setImage)
    {
        using (UnityWebRequest request = UnityWebRequestTexture.GetTexture(url))
        {
            yield return request.SendWebRequest();
            callback(DownloadHandlerTexture.GetContent(request), setImage);
        }
    }

    public void OnImageLoaded(Texture2D data, int imageTrack)
    {
        if (data == null)
        {
            Debug.LogError("Failed to obtain image");
            return;
        }

        Texture2D incomingTexture = data;

        switch (imageTrack)
        {
            case 0:
                billboards[0] = incomingTexture;
                finished.Add(true);
                break;
            case 1:
                billboards[1] = incomingTexture;
                finished.Add(true);
                break;
            case 2:
                billboards[2] = incomingTexture;
                finished.Add(true);
                break;
        }
    }
    public IEnumerator GetWebImage(Action<Texture2D, int> callback, string fileName)
    {
        string fullAddress = Application.persistentDataPath + "/" + fileName + ".json";

        Debug.Log(fileName);
        switch (fileName)
        {
            case fileNameA:
                if (billboards[0] != null)
                {
                    yield return billboards[0];
                }
                else
                {
                    yield return GetImage(OnImageLoaded, urlA, 0);
                }
                break;
            case fileNameB:
                if (File.Exists(fullAddress))
                {
                    yield return billboards[1];
                }
                else
                {
                    yield return GetImage(OnImageLoaded, urlB, 1);
                }
                break;
            case fileNameC:
                if (File.Exists(fullAddress))
                {
                    yield return billboards[2];
                }
                else
                {
                    yield return GetImage(OnImageLoaded, urlC, 2);
                }
                break;
        }
    }
}

//    public void CacheImage(string fileName, Texture2D imageToStash)
//    {
//        imageStorage storedImage = new imageStorage(imageToStash);
//        string txt = JsonUtility.ToJson(storedImage);
//        string fileAddress = Application.persistentDataPath + "/" + fileName + ".json";

//        using (StreamWriter sw = new StreamWriter(fileAddress, false))
//        {
//            sw.WriteLine(txt);
//        }
//    }

//    public Texture2D LoadImage(string fileName)
//    {
//        string fileAddress = Application.persistentDataPath + "/" + fileName + ".json";

//        Debug.Log("Attempting to draw data from " + fileAddress);
//        try
//        {
//            using (StreamReader sw = new StreamReader(fileAddress))
//            {
//                string returnedData = sw.ReadToEnd();
//                imageStorage loadedImage = JsonUtility.FromJson<imageStorage>(returnedData);
//                Debug.Log(loadedImage.stashedTexture);
//                return loadedImage.stashedTexture;
//            }
//        }
//        catch
//        {
//            throw new ArgumentException("Unable to find filepath!");
//        }


//    }

//}

//[System.Serializable]
//public class imageStorage
//{
//    [SerializeField] public Texture2D stashedTexture;

//    public imageStorage(Texture2D newTexture)
//    {
//        Debug.Log(newTexture);
//        stashedTexture = newTexture;
//    }
//}