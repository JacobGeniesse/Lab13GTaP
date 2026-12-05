using System;
using System.Collections.Generic;
using UnityEngine;

public class ImageLoader : MonoBehaviour
{

    [SerializeField] private Material billBoardMat;
    [SerializeField, Range(0, 2)] private int currentImage = 0;

    private void Start()
    {
        billBoardMat = GetComponent<Renderer>().material;

        InvokeRepeating("StartUpdating", 2, 2);
    }

    private void UpdateBillBoard()
    {
        if(currentImage + 1 < ImageCache.instance.billboards.Length)
        {
            currentImage++;
        }
        else
        {
            currentImage = 0;
        }
        billBoardMat.mainTexture = ImageCache.instance.billboards[currentImage];
    }

    private void StartUpdating()
    {
        if(ImageCache.instance.billboards.Length >= 3)
        {
            InvokeRepeating("UpdateBillBoard", 0, 5);
        }
    }
}
