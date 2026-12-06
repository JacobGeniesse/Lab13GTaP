using System.IO;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

public class ImageCache : MonoBehaviour
{
    public static ImageCache instance; //Singleton Definition

    //Singleton Creation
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

    //URL for image A
    private const string urlA = "https://upload.wikimedia.org/wikipedia/commons/0/0b/19th_Century_advertisement_for_Beecham%27s_Pills.png?utm_source=en.wikipedia.org&utm_campaign=imageinfo&utm_content=thumbnail_unscaled";
    private const string fileNameA = "advert1"; //Unused Filename for image 1, used instead for identifying which image to try and pull
    //URL for image B
    private const string urlB = "https://images.pdimagearchive.org/essays/propagating-propaganda/aquarium271913phil_0002-edit.jpg?width=1580&height=800";
    private const string fileNameB = "advert2"; //Unused Filename for image 2, used instead for identifying which image to try and pull
    //URL for image C
    private const string urlC = "https://collectionapi.metmuseum.org/api/collection/v1/iiif/11417/42494/main-image";
    private const string fileNameC = "advert3"; //Unused Filename for image 3, used instead for identifying which image to try and pull

    public Texture2D[] billboards = new Texture2D[3]; //Array of cached images

    public List<bool> finished = new List<bool>(); //List of images finished being cached

    private void Start()
    {
        StartCoroutine(GetWebImage(OnImageLoaded, fileNameA)); //Get image A
        StartCoroutine(GetWebImage(OnImageLoaded, fileNameB)); //Get image B
        StartCoroutine(GetWebImage(OnImageLoaded, fileNameC)); //Get image C

    }

    //Coroutine to grab the image
    public IEnumerator GetImage(Action<Texture2D, int> callback, string url, int setImage)
    {
        return DownloadImage(OnImageLoaded, url, setImage); //Call the download image Coroutine
    }

    //Coroutine for downloading an image via webrequest
    private IEnumerator DownloadImage(Action<Texture2D, int> callback, string url, int setImage)
    {
        //Make the webrequest
        using (UnityWebRequest request = UnityWebRequestTexture.GetTexture(url))
        {
            yield return request.SendWebRequest(); //Return the data pulled from the website
            callback(DownloadHandlerTexture.GetContent(request), setImage); //Use that returned data to provide the Texture2D the program is looking for
        }
    }


    //Function for loading an image
    public void OnImageLoaded(Texture2D data, int imageTrack)
    {
        //If the texture 2D provided is null then return the func early and print a debug message
        if (data == null)
        {
            Debug.LogError("Failed to obtain image");
            return;
        }

        Texture2D incomingTexture = data; //Define the incoming texture as data

        //Based on which slot this image should go into
        switch (imageTrack)
        {
            case 0:
                billboards[0] = incomingTexture; //For slot one cache the image into slot one
                break;
            case 1:
                billboards[1] = incomingTexture; //For slot 2 cache the image into slot 2
                break;
            case 2:
                billboards[2] = incomingTexture; //For slot 3 cache the image into slot 3
                break;
        }
        finished.Add(true); //Add a true to finished so that the billboards can start rotating through images once all are finished downloading
    }

    //Coroutine for getting the image if needed
    public IEnumerator GetWebImage(Action<Texture2D, int> callback, string fileName)
    {
        //Unused part from when still pulling from a file directly
        //string fullAddress = Application.persistentDataPath + "/" + fileName + ".json";

        //Debug.Log(fileName); //Debug line

        //Based on the file name provided initiate the corresponding coroutine
        switch (fileName)
        {
            case fileNameA:
                if (billboards[0] != null)
                {
                    yield return billboards[0]; //Pull from the first billboard cache
                }
                else
                {
                    yield return GetImage(OnImageLoaded, urlA, 0); //If the cache is empty load the image from the web
                }
                break;
            case fileNameB:
                if (billboards[1] != null)
                {
                    yield return billboards[1]; //Pull from the second billboard cache
                }
                else
                {
                    yield return GetImage(OnImageLoaded, urlB, 1);//If the cache is empty load the image from the web
                }
                break;
            case fileNameC:
                if (billboards[2] != null)
                {
                    yield return billboards[2]; //Pull from the third billboard cache
                }
                else
                {
                    yield return GetImage(OnImageLoaded, urlC, 2);//If the cache is empty load the image from the web
                }
                break;
        }
    }
}


//Unused save system for caching the files on disk via JSON file. Scrapped due to not working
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