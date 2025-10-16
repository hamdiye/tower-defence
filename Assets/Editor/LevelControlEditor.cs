using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(LevelControl))]
public class LevelControlEditor : Editor
{
    // Hedef objeye (LevelControl) erişim sağlarız
    private LevelControl _LevelControl;

    // Inspector'da çizimden önce çağrılır
    private void OnEnable()
    {
        _LevelControl = (LevelControl)target;
    }

    // Inspector'daki çizimi yönetir
    public override void OnInspectorGUI()
    {
        // Değişiklikleri dinlemeye başla
        EditorGUI.BeginChangeCheck();

        // Default inspector'u çiz
        DrawDefaultInspector();

        // Eğer değişiklik olduysa yakala
        if (EditorGUI.EndChangeCheck())
        {
            // Undo desteği için
            Undo.RecordObject(_LevelControl, "LevelControl Changed");

            // Burada LevelControl içindeki fonksiyonu çağır
            _LevelControl.OnSizeChanged();

            // Scriptteki değişiklikleri kaydet
            EditorUtility.SetDirty(_LevelControl);
        }



        EditorGUI.BeginChangeCheck();
        // Harita verisi için bir başlık oluşturur
        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Harita Düzenleyici", EditorStyles.boldLabel);

        // Genişlik ve yüksekliğin doğru ayarlandığından emin oluruz
        if (_LevelControl.width * _LevelControl.height > 0)
        {
            // Liste boyutunu harita boyutuna göre ayarlar
            if (_LevelControl.tileTypes.Count != _LevelControl.width * _LevelControl.height)
            {
                _LevelControl.tileTypes.Clear();
                for (int i = 0; i < _LevelControl.width * _LevelControl.height; i++)
                {
                    _LevelControl.tileTypes.Add(TileType.Grass); // Varsayılan değer
                }
            }

            // Harita gridini oluşturmak için iç içe döngüler
            for (int y = 0; y < _LevelControl.height; y++) // satır
            {
                EditorGUILayout.BeginHorizontal(); // yatayda x değerleri
                for (int x = 0; x < _LevelControl.width; x++) // sütun
                {
                    int index = y * _LevelControl.width + x;

                    _LevelControl.tileTypes[index] =
                        (TileType)EditorGUILayout.EnumPopup(_LevelControl.tileTypes[index], GUILayout.Width(50));
                }
                EditorGUILayout.EndHorizontal();
            }
        }
        if (EditorGUI.EndChangeCheck())
        {

            // Burada LevelControl içindeki fonksiyonu çağır
            _LevelControl.OnMapChanged();

            // Scriptteki değişiklikleri kaydet
            EditorUtility.SetDirty(_LevelControl);
        }


    }
}
