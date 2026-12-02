using UnityEngine;
using UnityEngine.SceneManagement;

public class DebtCollectionEventRelay : MonoBehaviour
{
    public void AttemptDebtPayment()
    {
        DebtManager debtManager = FindAnyObjectByType<DebtManager>();

        if (debtManager == null)
        {
            Debug.LogError("DebtManager was not found!");
            return;
        }

        debtManager.AttemptDebtPayment();
    }

    public void RegisterMissedPayment()
    {
        DebtManager debtManager = FindAnyObjectByType<DebtManager>();

        if (debtManager == null)
        {
            Debug.LogError("DebtManager was not found!");
            return;
        }

        debtManager.RegisterMissedPayment();
    }

    public void ReturnToMainHub()
    {
        // If the game is paused, assume a bad end or blocking state.
        // Do not force the scene to change.
        if (Time.timeScale <= 0f)
        {
            return;
        }

        Time.timeScale = 1f;
        SceneManager.LoadScene("mainhub");
    }
}