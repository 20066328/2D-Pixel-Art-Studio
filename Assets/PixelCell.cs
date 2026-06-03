using UnityEngine;
using UnityEngine.UI;

public class PixelCell : MonoBehaviour
{
    [Header("Bağlantılar")]
    public Image cellImage;         
    
    public bool isPainted = false;
    private PixelGridManager gridManager;

    // PixelGridManager'ın çağırdığı yeni Setup fonksiyonu
    public void SetupForFreePaint(PixelGridManager manager)
    {
        gridManager = manager;

        if (cellImage == null) cellImage = GetComponent<Image>();
        
        if (cellImage != null) cellImage.color = Color.white; // İlk başta içi boş (beyaz) tuval
    }

    public void OnCellClicked()
    {
        if (gridManager == null) return;

        // Artık doğru/yanlış kontrolü yok. Doğrudan paletten seçili rengi basıyoruz!
        if (cellImage != null) 
        {
            cellImage.color = gridManager.currentSelectedColor; 
            isPainted = true;
            
            // Tüm resmin boyanıp boyanmadığını kontrol et
            gridManager.CheckWinCondition();
        }
    }
}