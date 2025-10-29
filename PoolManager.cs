using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;
using UnityEngine.SceneManagement; // Unity의 ObjectPool<T>를 사용하기 위한 네임스페이스

public class PoolManager : MonoBehaviour
{
    // 특정 이름(프리팹 이름)을 키로 가지는 GameObject 풀 딕셔너리
    private Dictionary<string, ObjectPool<GameObject>> poolDic;

    // 풀링된 오브젝트들을 보기 쉽게 담아두기 위한 Transform 컨테이너 딕셔너리
    private Dictionary<string, Transform> poolContainer;

    // 모든 풀링 컨테이너들의 상위 부모 오브젝트
    private Transform poolRoot;
    // 컴포넌트가 생성될 때 호출됨
    private void Awake()
    {
        // 풀과 컨테이너 딕셔너리 초기화
        poolDic = new Dictionary<string, ObjectPool<GameObject>>();
        poolContainer = new Dictionary<string, Transform>();

        // 씬에 정리용 루트 오브젝트 생성
        poolRoot = new GameObject("PoolRoot").transform;
    }
    public void ResetDic()
    {
        poolDic.Clear();
        poolContainer.Clear();
    }

    /// <summary>
    /// 오브젝트 풀에서 GameObject 또는 Component를 가져옴 (위치, 회전, 부모 지정)
    /// </summary>
    public T Get<T>(T original, Vector3 position, Quaternion rotation, Transform parent) where T : Object
    {
        // original이 GameObject일 때
        if (original is GameObject)
        {
            GameObject prefab = original as GameObject;
            string key = prefab.name;

            // 해당 오브젝트의 풀이 없으면 새로 생성
            if (!poolDic.ContainsKey(key))
                CreatePool(key, prefab);

            // 풀에서 꺼냄
            GameObject obj = poolDic[key].Get();

            // 위치 및 부모 설정
            obj.transform.parent = parent;
            obj.transform.position = position;
            obj.transform.rotation = rotation;

            // GameObject를 반환
            return obj as T;
        }

        // original이 Component일 때 (예: SpriteRenderer 등)
        else if (original is Component)
        {
            Component component = original as Component;
            string key = component.gameObject.name;

            if (!poolDic.ContainsKey(key))
                CreatePool(key, component.gameObject);

            GameObject obj = poolDic[key].Get();
            obj.transform.parent = parent;
            obj.transform.position = position;
            obj.transform.rotation = rotation;

            // Component 타입으로 반환 (예: SpriteRenderer)
            return obj.GetComponent<T>();
        }

        // 그 외는 지원하지 않음
        else
        {
            return null;
        }
    }

    // 오버로드: 부모 없이 Get
    public T Get<T>(T original, Vector3 position, Quaternion rotation) where T : Object
    {
        return Get<T>(original, position, rotation, null);
    }

    // 오버로드: 위치/회전 없이 Get (부모만 설정)
    public T Get<T>(T original, Transform parent) where T : Object
    {
        return Get<T>(original, Vector3.zero, Quaternion.identity, parent);
    }

    // 오버로드: 위치/회전/부모 전부 생략
    public T Get<T>(T original) where T : Object
    {
        return Get<T>(original, Vector3.zero, Quaternion.identity, null);
    }

    /// <summary>
    /// 풀에 오브젝트 반환
    /// </summary>
    public bool Release<T>(T instance) where T : Object
    {
        if (instance is GameObject)
        {
            GameObject go = instance as GameObject;
            string key = go.name;

            // 키가 존재하지 않으면 반환 불가
            if (!poolDic.ContainsKey(key))
                return false;

            // 해당 풀에 반환
            poolDic[key].Release(go);
            return true;
        }
        else if (instance is Component)
        {
            Component component = instance as Component;
            string key = component.gameObject.name;

            if (!poolDic.ContainsKey(key))
                return false;

            poolDic[key].Release(component.gameObject);
            return true;
        }
        else
        {
            return false;
        }
    }

    /// <summary>
    /// 특정 오브젝트가 풀에 존재하는지 확인
    /// </summary>
    public bool IsContain<T>(T original) where T : Object
    {
        if (original is GameObject)
        {
            string key = (original as GameObject).name;
            return poolDic.ContainsKey(key);
        }
        else if (original is Component)
        {
            string key = (original as Component).gameObject.name;
            return poolDic.ContainsKey(key);
        }
        else
        {
            return false;
        }
    }

    /// <summary>
    /// 새로운 풀 생성
    /// </summary>
    public void CreatePool(string key, GameObject prefab)
    {
        // 정리 용도의 컨테이너 생성
        GameObject root = new GameObject($"{key}Container");
        root.transform.parent = poolRoot;
        poolContainer.Add(key, root.transform);

        // 풀 생성
        ObjectPool<GameObject> pool = new ObjectPool<GameObject>(
            createFunc: () =>
            {
                // 오브젝트 생성 시
                GameObject obj = Instantiate(prefab);
                obj.name = key; // 이름 통일 (중요)
                return obj;
            },
            actionOnGet: (GameObject obj) =>
            {
                // 풀에서 꺼낼 때
                obj.SetActive(true);
                obj.transform.parent = null; // 씬에서 자유롭게 사용 가능하게
            },
            actionOnRelease: (GameObject obj) =>
            {
                // 풀에 반환될 때
                obj.SetActive(false);
                obj.transform.parent = poolContainer[key]; // 다시 컨테이너로 정리   
            },
            actionOnDestroy: (GameObject obj) =>
            {
                // 파괴 시
                Destroy(obj);
            }
        );
        // 딕셔너리에 풀 등록
        poolDic.Add(key, pool);
    }
}