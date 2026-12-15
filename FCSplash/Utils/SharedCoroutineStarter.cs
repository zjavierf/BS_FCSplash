using UnityEngine;

namespace FCSplash.Utils;

public class SharedCoroutineStarter : MonoBehaviour
{
    private static SharedCoroutineStarter? _instance;

    public static SharedCoroutineStarter Instance
    {
        get
        {
            if (_instance == null)
            {
                GameObject obj = new("FCSplash_SharedCoroutineStarter");
                _instance = obj.AddComponent<SharedCoroutineStarter>();
                DontDestroyOnLoad(obj);
            }
            return _instance;
        }
    }
}