using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.UIElements;

public class DataManager : MonoBehaviour
{
    public SaveData saveData = new SaveData();
    public string dataFileName = "SaveData.json";
    void Awake()
    {
       // LoadGameData();
    }
    public void LoadGameData()
    {
        string filePath = Application.persistentDataPath + "/" + dataFileName;

        // 저장된 게임이 있다면
        if (File.Exists(filePath))
        {
            // 저장된 파일 읽어오고 Json을 클래스 형식으로 전환해서 할당
            string FromJsonData = File.ReadAllText(filePath);
            print(filePath);
            saveData = JsonUtility.FromJson<SaveData>(FromJsonData);
            RestorePlacedFurniture();

            print(filePath);
            print("불러오기 완료");
        }
        else
        {
            SaveGameData();
            LoadGameData();
        }
    }
    // 저장하기
    public void SaveGameData()
    {
        // 클래스를 Json 형식으로 전환 (true : 가독성 좋게 작성)
        string ToJsonData = JsonUtility.ToJson(saveData, true);
        string filePath = Application.persistentDataPath + "/" + dataFileName;

        // 이미 저장된 파일이 있다면 덮어쓰고, 없다면 새로 만들어서 저장
        File.WriteAllText(filePath, ToJsonData);

        // 올바르게 저장됐는지 확인 (자유롭게 변형)
        print("저장 완료");
        print(filePath);
    }
    public void ResetData()
    {
        if (File.Exists(Application.persistentDataPath + "/" + dataFileName))
        {
            File.Delete(Application.persistentDataPath + "/" + dataFileName);
            saveData = new SaveData();
        }
        else
            Debug.Log("파일없으");
    }

    public void RestorePlacedFurniture()
    {
        if (saveData == null || saveData.placedFurniture == null || saveData.placedFurniture.Count == 0)
        {
            Debug.Log("복원할 가구가 없습니다.");
            return;
        }

        foreach (var f in saveData.placedFurniture)
        {
            string itemPath = $"ShopItem/{f.furnitureName}";

            GameObject interiorItem = GameManager.Resource.Instantiate<GameObject>(
                itemPath,
                f.position,
                f.rotation,
                true
            );

            if (interiorItem == null)
            {
                Debug.LogWarning($"가구 '{f.furnitureName}' 프리팹을 찾지 못했습니다. (경로: {itemPath})");
                continue;
            }
        }

        Debug.Log("모든 저장된 가구 복원 완료");
    }

}
