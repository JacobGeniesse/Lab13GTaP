using System;
using System.Collections.Generic;
using UnityEngine;

public class ImageLoader : MonoBehaviour
{

    [SerializeField] private Material billBoardMat; //Reference to the billboard's material
    [SerializeField, Range(0, 2)] private int currentImage = 0; //Reference to the current image

    private void Start()
    {
        billBoardMat = GetComponent<Renderer>().material; //Get the render's material

        InvokeRepeating("StartUpdating", 2, 2); //start trying to flick between images
    }

    //Func for switching between cached billboard images
    private void UpdateBillBoard()
    {
        //Increment through the cache's array
        if(currentImage + 1 < ImageCache.instance.billboards.Length)
        {
            currentImage++;
        }
        else
        {
            currentImage = 0;
        }
        billBoardMat.mainTexture = ImageCache.instance.billboards[currentImage]; //Switch the texture of the image to be the corresponding cached image
    }

    //Func for trying to start Updating the billboard's image, once all image have been loaded then stop this func and start the Update Billboard one
    private void StartUpdating()
    {
        //Check if all billboards have been loaded
        if(ImageCache.instance.finished.Count >= 3)
        {
            InvokeRepeating("UpdateBillBoard", 0, 3); //Start the updatebillboard func
            CancelInvoke("StartUpdating"); //Stop this func
        }
    }
}
