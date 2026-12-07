using TMPro;
using UnityEngine;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] private GameController _gameController;
    // Add member variables to store references to the Text Components for the
    //      various points texts.
    [SerializeField] private TextMeshProUGUI _finalcommon;
    [SerializeField] private TextMeshProUGUI _finaluncommon;
    [SerializeField] private TextMeshProUGUI _finalrare;
    [SerializeField] private TextMeshProUGUI _finalscore;
    private string _itemString = "Final score: ";

    // ------------------------------------------------------------------------
    public void Activate(int commonPoints, int uncommonPoints, int rarePoints, int finalPoints)
    {
        Debug.Log("end");
        gameObject.SetActive(true);

        // Update the points text with the final scores.
        //_gameTime.text = timeLeft.ToString();
        _finalcommon.text = "Common: " + commonPoints;
        _finaluncommon.text = "Uncommon: " + uncommonPoints;
        _finalrare.text = "Rare: " + rarePoints;
        _finalscore.text = "Final Score: " + finalPoints;

    }

    // ------------------------------------------------------------------------
    // You don't need to code in this method :)
    public void RestartButton()
    {
        _gameController.RestartGame();
    }
}   
