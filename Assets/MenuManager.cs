using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MenuManager : MonoBehaviour
{
    [Header("Paneller")]
    public GameObject startMenuPanel; 
    public GameObject gameContainer;  

    [Header("Katalog ve Hafıza Bağlantıları")]
    public PixelGridManager gridManager;       
    public Transform galleryContent;           
    public GameObject savedDrawButtonPrefab;   

    private int drawCount = 0;           
    private int currentDrawingIndex = 0; 

    void Start()
    {
        drawCount = PlayerPrefs.GetInt("TotalDrawings", 0);
        UpdateGalleryUI();
        ShowMainMenu();
    }

    public void ShowMainMenu()
    {
        startMenuPanel.SetActive(true);
        if (gameContainer != null) gameContainer.SetActive(false);
    }

    public void OpenNewCanvas() 
    {
        currentDrawingIndex = 0; 
        gridManager.ClearGrid(); 
        
        startMenuPanel.SetActive(false);
        gameContainer.SetActive(true);
    }

    public void BackToMainMenu() 
    {
        if (currentDrawingIndex == 0) 
        {
            drawCount++;
            PlayerPrefs.SetInt("TotalDrawings", drawCount);
            currentDrawingIndex = drawCount; 
        }

        gridManager.SaveGridData("Drawing_" + currentDrawingIndex);

        UpdateGalleryUI(); 
        ShowMainMenu();    
    }

    void UpdateGalleryUI()
    {
        if (galleryContent == null || savedDrawButtonPrefab == null)
        {
            Debug.LogError("HATA: Canvas'taki MenuManager'da Gallery Content veya Prefab kutusu boş kalmış!");
            return;
        }

        foreach (Transform child in galleryContent)
        {
            Destroy(child.gameObject);
        }

        for (int i = 1; i <= drawCount; i++)
        {
            int index = i; 
            GameObject btnObj = Instantiate(savedDrawButtonPrefab, galleryContent);
            
            TextMeshProUGUI textComp = btnObj.GetComponentInChildren<TextMeshProUGUI>();
            if (textComp != null)
            {
                textComp.text = "Çizim " + index;
            }
            
            RawImage thumbnail = btnObj.GetComponentInChildren<RawImage>();
            if (thumbnail != null)
            {
                thumbnail.texture = GenerateThumbnail("Drawing_" + index);
            }
            else
            {
                Debug.LogWarning("DİKKAT: SavedDrawButton prefabının içinde 'Raw Image' objesi YOK!");
            }
            
            // İŞTE HATA VEREN KISIM BURAYDI, ŞİMDİ ALTTA EKLİ OLDUĞU İÇİN ÇÖZÜLDÜ
            btnObj.GetComponent<Button>().onClick.AddListener(() => LoadOldDrawing(index));
        }
    }

    Texture2D GenerateThumbnail(string saveKey)
    {
        int w = gridManager.gridWidth;
        int h = gridManager.gridHeight;
        
        Texture2D tex = new Texture2D(w, h);
        tex.filterMode = FilterMode.Point; 

        string data = PlayerPrefs.GetString(saveKey, "");
        string[] colors = data.Split('|');

        int colorIndex = 0;
        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                // DEDEKTİF: Eğer sistem rengi okuyamazsa veya hafıza boşsa o pikseli PEMBE yapacak!
                Color pixelColor = Color.magenta; 
                
                if (colorIndex < colors.Length && !string.IsNullOrEmpty(colors[colorIndex]))
                {
                    string hexCode = "#" + colors[colorIndex].Trim();
                    
                    if (ColorUtility.TryParseHtmlString(hexCode, out Color parsedColor))
                    {
                        parsedColor.a = 1f; // Şeffaflığı kesin olarak kapat
                        pixelColor = parsedColor;
                    }
                }
                
                tex.SetPixel(x, (h - 1) - y, pixelColor);
                colorIndex++;
            }
        }
        tex.Apply();
        return tex;
    }

    // YANLIŞLIKLA SİLİNEN FONKSİYONUMUZ BURADA!
    void LoadOldDrawing(int index)
    {
        currentDrawingIndex = index; 
        gridManager.LoadGridData("Drawing_" + index); 
        
        startMenuPanel.SetActive(false);
        gameContainer.SetActive(true);
    }
}