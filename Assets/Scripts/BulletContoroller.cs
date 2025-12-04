using System;
using System.IO;
using UnityEngine;
using static UnityEditor.PlayerSettings;

public class BulletContoroller : MonoBehaviour
{
    public GameObject explosionPrefab;   //爆発エフェクトのPrefab

    public float OnePoint = 0f;

    [Serializable]
    public class SaveData
    {
        public int id;
        public string p_name;
        public float point;
    }

    private string savePath;
    private void Start()
    {
        savePath = Path.Combine(Application.persistentDataPath, "save.json");
        LoadAndTeleport();
    }
    void Update()
    {
        transform.Translate(0, 0.02f, 0);

        if (transform.position.y > 5)
        {
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter2D(Collider2D coll)
    {
        SavePosition(OnePoint);

        // 衝突したときにスコアを更新する
        GameObject.Find("Canvas").GetComponent<UIController>().AddScore();

        // 爆発エフェクトを生成する	
        GameObject effect = Instantiate(explosionPrefab, transform.position, Quaternion.identity) as GameObject;
        Destroy(effect, 1.0f);

        Destroy(coll.gameObject);
        Destroy(gameObject);
    }

    void SavePosition(float a)
    {
        SaveData data = new SaveData
        {
            id = 1,
            p_name = "p-1",
            point = a,
        };
        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(savePath, json);
    }

    void LoadAndTeleport()
    {
        if (!File.Exists(savePath))
        {
            Debug.LogWarning("ファイルが見つかりません"); return;
        }
        string json = File.ReadAllText(savePath);
        SaveData data = JsonUtility.FromJson<SaveData>(json);
        OnePoint = 1;
    }
}
