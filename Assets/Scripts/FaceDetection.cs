using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using UnityEngine.XR.ARCore;
using Unity.Collections;
using System.Collections.Generic;

public class FaceDetection : MonoBehaviour
{
    [SerializeField] ARFaceManager _arFaceManager;
    [SerializeField] GameObject _eyePrefab;

    List<GameObject> eyes = new List<GameObject>();

    ARCoreFaceSubsystem _subsystem;

    private void Start()
    {
        _arFaceManager = GetComponent<ARFaceManager>();

        for (int i = 0; i < 3; i++)
        {
            GameObject eye = Instantiate(_eyePrefab);
            eyes.Add(eye);
            eye.SetActive(false);
        }

        _arFaceManager.trackablesChanged.AddListener(OnFacesChanged);

        _subsystem = (ARCoreFaceSubsystem)_arFaceManager.subsystem;
    }

    NativeArray<ARCoreFaceRegionData> regionData = new NativeArray<ARCoreFaceRegionData>(3, Allocator.Persistent);

    void OnFacesChanged(ARTrackablesChangedEventArgs<ARFace> args)
    {
        if (args.updated.Count > 0)
        {
            Vector3 vertPos = args.updated[0].vertices[100];

            vertPos = args.updated[0].transform.TransformPoint(vertPos);

            eyes[0].transform.position = vertPos;
            eyes[0].SetActive(true);

            //_subsystem.GetRegionPoses(args.updated[0].trackableId, Allocator.Persistent, ref regionData);

            //for(int i=0;i< regionData.Length; i++)
            //{
            //    if (i < eyes.Count)
            //    {
            //        eyes[i].SetActive(true);
            //        eyes[i].transform.position = regionData[i].pose.position;
            //        eyes[i].transform.rotation = regionData[i].pose.rotation;
            //    }
            //}
        }
        else if(args.removed.Count > 0)
        {
            for (int i = 0; i < regionData.Length; i++)
            {
                eyes[i].SetActive(false);
            }
        }
    }
}
