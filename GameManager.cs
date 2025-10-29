using System.Collections;
using System.Collections.Generic;
using System.Resources;
using UnityEngine;


public class GameManager : MonoBehaviour
{
    private static GameManager instance;
    private static PoolManager poolManager;
    private static SceneLoadManager sceneLoadManager;
    private static DataManager dataManager;
    private static ResourceManager resourceManager;
    private static CocktailComparer cocktailComparer;

    public static GameManager Instance { get { return instance; } }
    public static PoolManager Pool { get { return poolManager; } }
    public static DataManager Data { get { return dataManager; } }
    public static SceneLoadManager Scene { get { return sceneLoadManager; } }
    public static ResourceManager Resource { get { return resourceManager; } }
    public static CocktailComparer Comparer { get { return cocktailComparer; } }
    private void Awake()
    {
        if (instance != null)
        {
            Destroy(this);
            return;
        }

        instance = this;
        DontDestroyOnLoad(this);
        InitManagers();
    }

    private void OnDestroy()
    {
        if (instance == this)
            instance = null;
    }

    private void InitManagers()
    {
        GameObject poolObj = new GameObject();
        poolObj.name = "PoolManager";
        poolObj.transform.parent = transform;
        poolManager = poolObj.AddComponent<PoolManager>();

        GameObject SceneObj = new GameObject();
        SceneObj.name = "SceneManager";
        SceneObj.transform.parent = transform;
        sceneLoadManager = SceneObj.AddComponent<SceneLoadManager>();

        GameObject dataObj = new GameObject();
        dataObj.name = "DataManager";
        dataObj.transform.parent = transform;
        dataManager = dataObj.AddComponent<DataManager>();

        GameObject resourceObj = new GameObject();
        resourceObj.name = "ResourceManager";
        resourceObj.transform.parent = transform;
        resourceManager = resourceObj.AddComponent<ResourceManager>();

        GameObject comparerObj = new GameObject();
        comparerObj.name = "CocktailComparer";
        comparerObj.transform.parent = transform;
        cocktailComparer = comparerObj.AddComponent<CocktailComparer>();
    }
}