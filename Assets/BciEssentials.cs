using UnityEngine;
using BCIEssentials.LSLFramework;
using BCIEssentials.Behaviours;
using System.Collections;

[RequireComponent(typeof(MarkerWriter))]
[RequireComponent(typeof(ResponseProvider))]
public class Bci : CoroutineBehaviour
{
    public MarkerWriter markerwriter;
    public ResponseProvider responseProvider;

    public PlayerMovement player;

    public float[] frequencies;

    public float EpochLength = 2f;
    public float pollPeriod = 1f;

    public int latestPrediction = -1;

    void Start()
    {
        if (markerwriter == null)
            markerwriter = GetComponent<MarkerWriter>();

        if (responseProvider == null)
            responseProvider = GetComponent<ResponseProvider>();

        Begin();
        responseProvider.SubscribePredictions(OnPrediction);
    }

    protected override IEnumerator Run()
    {
        while (true)
        {
            markerwriter.PushSSVEPClassificationMarker(EpochLength, frequencies);
            yield return new WaitForSeconds(pollPeriod);
        }
    }

    void OnPrediction(Prediction prediction)
    {
        latestPrediction = prediction.Index;

        Debug.Log($"Prediction Index: {prediction.Index}");

        if (prediction.Probabilities != null)
        {
            for (int i = 0; i < prediction.Probabilities.Length; i++)
            {
                Debug.Log($"Class {i} probability: {prediction.Probabilities[i]}");
            }
        }

        switch (prediction.Index)
        {
            case 0:
                Debug.Log("Selected: UP");
                if (player != null) player.TrySetDirection(Vector3Int.up);
                break;

            case 1:
                Debug.Log("Selected: DOWN");
                if (player != null) player.TrySetDirection(Vector3Int.down);
                break;

            case 2:
                Debug.Log("Selected: LEFT");
                if (player != null) player.TrySetDirection(Vector3Int.left);
                break;

            case 3:
                Debug.Log("Selected: RIGHT");
                if (player != null) player.TrySetDirection(Vector3Int.right);
                break;
        }
    }
}